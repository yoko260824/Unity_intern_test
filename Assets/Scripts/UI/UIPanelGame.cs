using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPanelGame : MonoBehaviour,IMenu
{
    public Text LevelConditionView;
    public Transform BoardRoot;
    public Transform[] BottomTraySlots;
    public int BottomTrayCapacity = 5;

    [SerializeField] private Button btnPause;

    private UIMainManager m_mngr;

    private void Awake()
    {
        if (btnPause) btnPause.onClick.AddListener(OnClickPause);
    }

    private void OnClickPause()
    {
        m_mngr.ShowPauseMenu();
    }

    public void Setup(UIMainManager mngr)
    {
        m_mngr = mngr;
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public Transform[] GetBottomTraySlots()
    {
        return BottomTraySlots;
    }

    public int GetBottomTrayCapacity()
    {
        return BottomTrayCapacity;
    }

    public Transform GetBoardRoot()
    {
        return BoardRoot;
    }
}
