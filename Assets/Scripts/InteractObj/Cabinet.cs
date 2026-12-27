using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cabinet : MonoBehaviour, IUsableObj
{
    [SerializeField] private string isOpenParam = "isOpen";
    [SerializeField] private bool isOpen = false;
    [SerializeField] private Transform nearPoint;
    [SerializeField] private string cabinetName = "cabinet";
    [SerializeField] private int idCabinet = 0;
    [SerializeField] private List<SlotItem> items = new List<SlotItem>();
    [SerializeField] private bool isLock = false;
    [SerializeField] private string cabinetID;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;
    [SerializeField] private float timeOpen = 0.5f;
    private AudioSource source;
    private int keyID = 243;
    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        source = GetComponent<AudioSource>();
        StartCoroutine(AfterStart());
        if(isLock)
        {
            isLock = !GameParam.instance.CabinetOnList(cabinetID);
        }
    }

    private IEnumerator AfterStart()
    {
        yield return new WaitForSeconds(0.1f);
        items = ListCabinet.instance.GetListItem(idCabinet);
    }

    public void Use()
    {
        if (isLock)
        {
            return;
        }
        StartCoroutine(Open());
    }

    public IEnumerator Open()
    {
        isOpen = true;
        if (animator != null)
        {
            animator.SetBool(isOpenParam, isOpen);
            if(source != null)
            {
                source.clip = openClip;
                source.Play();
            }
            yield return new WaitForSeconds(timeOpen);
        }
        yield return null;
        CabinetUI.instance.Show(this);
    }

    public void Close()
    {
        isOpen = false;
        if(animator != null)
            animator.SetBool(isOpenParam, isOpen);
        if (source != null)
        {
            source.clip = closeClip;
            source.Play();
        }
    }

    public Vector3 GetNearPoint()
    {
        if(nearPoint != null)
            return nearPoint.position;
        return transform.position;
    }

    public GameObject GetMainGameObject()
    {
        return gameObject;
    }

    public bool CanUse()
    {
        return true;
    }

    public bool CheckKey(int _keyID)
    {
        return keyID == _keyID;
    }

    public void Unlock()
    {
        int randomNum = Random.Range(0, 10000) % 100;
        Debug.Log($"Random num: {randomNum} Chance: {PlayerStats.instance.GetLockpickChance()}");
        if(randomNum > PlayerStats.instance.GetLockpickChance())
        {
            HUDController.instance.AddConsolelog("You failed to pick the");
            HUDController.instance.AddConsolelog("lock.");
            return;
        }
        isLock = false;
        GameParam.instance.AddCabinet(cabinetID);
        HUDController.instance.AddConsolelog("You successfully picked");
        HUDController.instance.AddConsolelog("the lock.");
    }

    public bool IsLock()
    {
        return isLock;
    }

    public string GetCabinetName()
    {
        return cabinetName;
    }

    public void ShowLockedMessage()
    {
        string newName = char.ToUpper(cabinetName[0]) + cabinetName.Substring(1);
        HUDController.instance.AddConsolelog($"{newName} is locked.");
        HUDController.instance.AddConsolelog("Use a lockpick.");
    }

    public void ShowUnlockedMessage()
    {
        HUDController.instance.AddConsolelog("This item doesn’t fit.");
        //string newName = char.ToUpper(cabinetName[0]) + cabinetName.Substring(1);
        //HUDController.instance.AddConsolelog($"{newName} is not locked.");
    }

    public List<SlotItem> GetItems()
    {
        return items;
    }

    public void AddItem(SlotItem item)
    {
        if (item.GetItem() is WeaponItem)
        {
            items.Add(item);
            return;
        }
        if(item.GetItem() is ArmorItem)
        {
            items.Add(item);
            return;
        }
        bool itemExist = items.Exists(x => x.GetItem().id == item.GetItem().id);
        if(itemExist)
        {
            SlotItem foundItem = items.Find(x => x.GetItem().id == item.GetItem().id);
            int newAmount = foundItem.GetAmount() + item.GetAmount();
            foundItem.SetAmount(newAmount);
            return;
        }
        items.Add(item);
    }

    public void AddNonStackableItem(Item item)
    {
        SlotItem newSlot = new SlotItem(item, 1);
        items.Add(newSlot);
    }

    public void RemoveItem(SlotItem item)
    {
        bool itemExist = items.Exists(x => x.GetItem().id == item.GetItem().id);
        if(itemExist)
        {
            SlotItem foundItem = items.Find(x => x.GetItem().id == item.GetItem().id);
            int newAmount = foundItem.GetAmount() - item.GetAmount();
            if(newAmount > 0)
            {
                foundItem.SetAmount(newAmount);
                return;
            }
            items.Remove(foundItem);
        }
    }

    public void RemoveAllItems()
    {
        items.Clear();
    }

    public void SaveItems()
    {
        ListCabinet.instance.SetListItem(idCabinet, items);
    }
}
