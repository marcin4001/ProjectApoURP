using UnityEngine;
using UnityEngine.InputSystem;

public class EscController : MonoBehaviour
{
    public static EscController instance;
    private bool block = false;
    private MainInputSystem inputActions;
    private void Awake()
    {
        instance = this;
        inputActions = new MainInputSystem();
        inputActions.Player.Pause.performed += OnEscClick;
        inputActions.Enable();
    }

    private void OnEnable()
    {
        inputActions.Player.Pause.performed += OnEscClick;
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Pause.performed -= OnEscClick;
        inputActions.Disable();
    }

    public void OnEscClick(InputAction.CallbackContext ctx)
    {
        if (block)
            return;

        if(StatsPanelNewLevel.instance.GetActive())
        {
            StatsPanelNewLevel.instance.Close();
            return;
        }

        if(BookReader.instance.GetActive())
        {
            BookReader.instance.Hide();
            return;
        }

        if(TradeUI.instance.GetActive())
        {
            TradeUI.instance.Hide();
            return;
        }

        if(InventoryUI.instance.GetActive())
        {
            InventoryUI.instance.Hide();
            return;
        }

        if(CabinetUI.instance.GetActive())
        {
            CabinetUI.instance.Hide();
            return;
        }

        if(DialogueUI.instance.GetActive())
        {
            DialogueUI.instance.Hide();
            return;
        }

        if(SavePanelUI.instance.GetActive())
        {
            SavePanelUI.instance.Close();
            return;
        }

        if(LoadPanelUI.instance.GetActive())
        {
            LoadPanelUI.instance.Close();
            return;
        }

        if(QuestListUI.instance.IsActive())
        {
            QuestListUI.instance.Hide();
            return;
        }

        if(SettingsUI.instance.GetActive())
        {
            SettingsUI.instance.Close();
            return;
        }

        if(StoveMenu.instance.IsActive())
        {
            StoveMenu.instance.Hide();
            return;
        }

        if (PauseMenuDemo.instance.GetActive()) 
        {
            if(MessagePanel.instance.GetActive())
                return;
            if(MessagePanelOk.instance != null && MessagePanelOk.instance.GetActive())
                return;
            PauseMenuDemo.instance.Hide();
        }
        else
        {
            PauseMenuDemo.instance.Show();
        }
    }

    public bool IsBlock()
    {
        return block;
    }

    public void SetBlock(bool _block)
    {
        block = _block;
    }
}
