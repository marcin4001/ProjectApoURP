using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class CombatController : MonoBehaviour
{
    public static CombatController instance;
    [SerializeField] private EnemyController[] enemies;
    [SerializeField] private int currentIndex = 0;
    [SerializeField] private int actionPoint = 2;
    [SerializeField] private GameObject bloodPrefab;
    [SerializeField] private Vector3[] slots;
    [SerializeField] private string deathSceneName = "DeathScene";
    [SerializeField] private GameObject slotDebug;
    [SerializeField] private bool skipTurnPlayer = false;
    [SerializeField] private UnityEvent OnStartCombat;
    [SerializeField] private UnityEvent OnStopCombat;
    private PlayerController player;
    private List<GameObject> debugSlots = new List<GameObject>();
    private bool getDamage;
    private LocalizationCollector loc;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        loc = new LocalizationCollector();
    }

    public void StartCombat(bool firstPlayer)
    {
        if (GameParam.instance.pacifistMode)
            return;
        Debug.Log("StartCombat");
        if (enemies.Length == 0)
            return;
        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].SetIndexSlot(i);
        }
        GameParam.instance.inCombat = true;
        OnStartCombat?.Invoke();
        HUDController.instance.ShowFightPanel();
        if(firstPlayer)
        {
            Debug.Log("firstPlayer");
            if (!CameraMovement.instance.ObjectInFov(player.transform))
                CameraMovement.instance.CenterCameraToPlayer();
            currentIndex = -1;
            actionPoint = PlayerStats.instance.GetMaxAP();
            foreach(EnemyController enemy in enemies)
                enemy.SetActiveAgent(false);
            HUDController.instance.AddConsolelogWarning("It’s your turn");
            ShowAp();
        }
        else
        {
            CreateSlots();
            player.SetBlock(true);
            foreach (EnemyController enemy in enemies)
                enemy.SetActiveAgent(true);
            currentIndex = 0;
            enemies[currentIndex].StartTurn();
            ShowZeroAP();
        }
    }

    public void StopCombat()
    {
        Debug.Log("StopCombat");
        GameParam.instance.inCombat = false;
        HUDController.instance.HideFightPanel();
        OnStopCombat?.Invoke();
    }

    public void SkipTurnPlayer()
    {
        if (currentIndex < 0)
        {
            skipTurnPlayer = true;
            ShowZeroAP();
            NextTurn();
        }
    }

    public void NextTurn()
    {
        Debug.Log("NextTurn");
        if (PlayerStats.instance.isDeath())
        {
            GameParam.instance.inCombat = false;
            HUDController.instance.HideFightPanel();
            StartCoroutine(AfterDeath());
            return;
        }
        if (isEndCombat())
        {
            GameParam.instance.inCombat = false;
            OnStopCombat?.Invoke();
            HUDController.instance.HideFightPanel();
            player.SetBlock(false);
            enemies = new EnemyController[0];
            return;
        }
        currentIndex++;
        if (currentIndex >= enemies.Length)
            currentIndex = -1;
        if(currentIndex < 0)
        {
            if (!CameraMovement.instance.ObjectInFov(player.transform))
                CameraMovement.instance.CenterCameraToPlayer();
            foreach (EnemyController enemy in enemies)
                enemy.SetActiveAgent(false);
            player.SetBlock(false);
            actionPoint = PlayerStats.instance.GetMaxAP();
            HUDController.instance.AddConsolelogWarning("It’s your turn");
            ShowAp();
        }
        else
        {
            if(currentIndex == 0)
                CreateSlots();
            player.SetBlock(true);
            foreach (EnemyController enemy in enemies)
                enemy.SetActiveAgent(true);
            enemies[currentIndex].StartTurn();
        }
    }

    public void DeathPlayer()
    {
        GameParam.instance.inCombat = false;
        HUDController.instance.HideFightPanel();
        StartCoroutine(AfterDeath());
    }

    public void RemoveAP(int point)
    {
        actionPoint -= point;
        if (actionPoint > 0)
        {
            if (isEndCombat())
            {
                GameParam.instance.inCombat = false;
                OnStopCombat?.Invoke();
                HUDController.instance.HideFightPanel();
                player.SetBlock(false);
                enemies = new EnemyController[0];
                return;
            }
            ShowAp();
        }
        if(actionPoint <= 0)
        {
            HUDController.instance.AddConsolelogWarning("Your turn has ended.");
            ShowAp();
            actionPoint = 0;
            NextTurn();
        }
        
    }

    public void ShowAp()
    {
        string result = $"{loc.LoadTranslate("AP:")} ";
        if(actionPoint == 0)
        {
            HUDController.instance.SetAPCounterText(result);
            return;
        }
        for (int i = 0; i < actionPoint; i++)
        {
            result += "■ ";
        }
        //HUDController.instance.AddConsolelogWarning(result);
        HUDController.instance.SetAPCounterText(result);
    }

    public void ShowZeroAP()
    {
        string result = $"{loc.LoadTranslate("AP:")} ";
        HUDController.instance.SetAPCounterText(result);
    }
    
    public bool PlayerHaveAP()
    {
        if(actionPoint <= 0)
            return false;
        else return true;
    }

    public bool PlayerHaveAp(int _point)
    {
        if (actionPoint >= _point)
        {
            return true;
        }
        else
        {
            HUDController.instance.AddConsolelog("You don't have enough AP");
            return false; 
        }
    }

    public void SetGroup(EnemyGroup group)
    {
        if(GameParam.instance.pacifistMode)
            return;
        enemies = group.GetEnemies();
    }

    public bool IsSkipTurnPlayer()
    {
        return skipTurnPlayer;
    }

    public void UnsetSkipTurnPlayer()
    {
        skipTurnPlayer = false;
    }

    public int CalculateDamage(int baseDamage, int chanceToHit, int chanceToCrit, out bool isCrit)
    {
        isCrit = false;
        int hitChance = Random.Range(0, 10000) % 100;
        float chanceToHitF = chanceToHit;
        float dodgeChance = PlayerStats.instance.GetDodgeChance();
        int finalChanceToHit = Mathf.FloorToInt(chanceToHitF * (chanceToHitF/ (chanceToHit + dodgeChance)));
        
        if (hitChance > finalChanceToHit)
        {
            return 0;
        }
        int critChance = Random.Range(0, 10000) % 100;
        if (critChance > chanceToCrit)
        {
            int defenceDamage = Mathf.FloorToInt(baseDamage * (PlayerClothes.instance.GetDefence() / 100f));
            Debug.Log("Defence Damage: " +  defenceDamage);
            return baseDamage - defenceDamage;
        }
        else
        {
            int defenceDamage = Mathf.FloorToInt((baseDamage * 2) * (PlayerClothes.instance.GetDefence() / 100f));
            Debug.Log("Defence Damage: " + defenceDamage);
            isCrit = true;
            return (baseDamage * 2) - defenceDamage;
        }
    }

    public bool AddRadAttack(int chanceToRad)
    {
        int radChance = Random.Range(0, 10000) % 100;
        return radChance <= chanceToRad;
    }

    public int CalculateDamagePlayer(int baseDamage, out bool isCrit)
    {
        isCrit = false;
        int hitChance = Random.Range(0, 10000) % 100;
        Debug.Log("Hit Chance: " + PlayerStats.instance.GetHitChance() + " Random Number: " + hitChance);
        
        if (hitChance > PlayerStats.instance.GetHitChance())
        {
            return 0;
        }
        int critChance = Random.Range(0, 10000) % 100;
        if (critChance > PlayerStats.instance.GetCritChance())
        {
            return baseDamage;
        }
        else
        {
            isCrit = true;
            return baseDamage * 2;
        }
    }

    public int CalculateDamageMultiPlayer(int baseDamage, out bool isCrit)
    {
        isCrit = false;
        int hitChance = Random.Range(0, 10000) % 100;
        Debug.Log("Hit Chance: " + PlayerStats.instance.GetHitChance() + " Random Number: " + hitChance);

        if (hitChance > PlayerStats.instance.GetHitChance())
        {
            return 0;
        }
        int critChance = Random.Range(0, 10000) % 100;
        if (critChance > (PlayerStats.instance.GetCritChance() * 2))
        {
            return baseDamage;
        }
        else
        {
            isCrit = true;
            return baseDamage * 2;
        }
    }

    public int CalculateDamagePlayerMelee(int baseDamage, out bool isCrit)
    {
        Debug.Log("Melee Damage");
        isCrit = false;
        int hitChance = Random.Range(0, 10000) % 100;
        if (hitChance > GameParam.instance.chanceToHit)
        {
            return 0;
        }
        int critChance = Random.Range(0, 10000) % 100;
        if (critChance > PlayerStats.instance.GetCritChance())
        {
            return baseDamage;
        }
        else
        {
            isCrit = true;
            return baseDamage * 2;
        }
    }

    public int CalculateDamagePlayerOnlyCrit(int baseDamage, out bool isCrit)
    {
        isCrit = false;
        int critChance = Random.Range(0, 10000) % 100;
        if (critChance > PlayerStats.instance.GetCritChance())
        {
            return baseDamage;
        }
        else
        {
            isCrit = true;
            return baseDamage * 2;
        }
    }

    public int GetCritDamage(int baseDamage, out bool isCrit)
    {
        isCrit = true;
        return baseDamage * 2;
    }

    private IEnumerator AfterDeath()
    {
        yield return new WaitForSeconds(2f);
        Vector3 spawnBlood = player.transform.position - player.transform.forward * 1f;
        spawnBlood.y = 0.01f;
        Instantiate(bloodPrefab, spawnBlood, Quaternion.identity);
        yield return new WaitForSeconds(3f);
        FadeController.instance.SetFadeIn(true);
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(deathSceneName);
    }

    private bool isEndCombat()
    {
        bool result = true;
        foreach(EnemyController enemy in enemies)
        {
            result &= enemy.IsDeath();
        }
        return result;
    }

    private void CreateSlots()
    {
        slots = new Vector3[4];
        for (int i = 0; i < slots.Length; i++)
        {
            float angle = i * 90f;
            float x = Mathf.Cos(Mathf.Deg2Rad * angle) * 0.5f;
            float y = 0f;
            float z = Mathf.Sin(Mathf.Deg2Rad * angle) * 0.5f;
            slots[i] = new Vector3(x, y, z);
        }
        if (slotDebug == null)
            return;
        foreach(GameObject debugSlot in debugSlots)
        {
            Destroy(debugSlot);
        }
        debugSlots.Clear();
        foreach(Vector3 slot in slots)
        {
            GameObject debugSlot = Instantiate(slotDebug, player.transform.position + slot, Quaternion.identity);
            debugSlots.Add(debugSlot);
        }
    }

    public Vector3 GetSlot(int index)
    {
        return slots[index] + player.transform.position;
    }

    public bool IsGetDamge()
    {
        return getDamage;
    }

    public void SetGetDamage(bool value)
    {
        getDamage = value;
    }

    public GameObject GetBloodPrefab()
    {
        return bloodPrefab;
    }
}
