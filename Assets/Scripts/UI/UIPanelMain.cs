using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPanelMain : MonoBehaviour, IMenu
{
    [SerializeField] private Button btnPlay;
    [SerializeField] private Button btnAutoPlay;
    [SerializeField] private Button btnAutoLose;
    [SerializeField] private Button btnTimeAttack;

    private UIMainManager m_mngr;

    private void Awake()
    {
        if (btnPlay) btnPlay.onClick.AddListener(OnClickPlay);
        if (btnAutoPlay) btnAutoPlay.onClick.AddListener(OnClickAutoPlay);
        if (btnAutoLose) btnAutoLose.onClick.AddListener(OnClickAutoLose);
        if (btnTimeAttack) btnTimeAttack.onClick.AddListener(OnClickTimeAttack);
    }

    private void OnDestroy()
    {
        if (btnPlay) btnPlay.onClick.RemoveAllListeners();
        if (btnAutoPlay) btnAutoPlay.onClick.RemoveAllListeners();
        if (btnAutoLose) btnAutoLose.onClick.RemoveAllListeners();
        if (btnTimeAttack) btnTimeAttack.onClick.RemoveAllListeners();
    }

    public void Setup(UIMainManager mngr)
    {
        m_mngr = mngr;
    }

    private void OnClickPlay()
    {
        m_mngr.StartManualGame();
    }

    private void OnClickAutoPlay()
    {
        m_mngr.StartAutoPlayWin();
    }

    private void OnClickAutoLose()
    {
        m_mngr.StartAutoPlayLose();
    }

    private void OnClickTimeAttack()
    {
        m_mngr.StartTimeAttack();
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }
}
