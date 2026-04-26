using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public event Action<eStateGame> StateChangedAction = delegate { };

    public enum eStateGame
    {
        SETUP,
        MAIN_MENU,
        GAME_STARTED,
        PAUSE,
        GAME_WIN,
        GAME_LOSE,
    }

    private eStateGame m_state;
    public eStateGame State
    {
        get { return m_state; }
        private set
        {
            m_state = value;

            StateChangedAction(m_state);
        }
    }


    private GameSettings m_gameSettings;


    private BoardController m_boardController;
    private BottomTrayController m_bottomTrayController;
    private Coroutine m_autoPlayCoroutine;
    private eAutoMode m_autoMode;

    private UIMainManager m_uiMenu;
    public enum eAutoMode
    {
        NONE,
        WIN,
        LOSE
    }

    private void Awake()
    {
        State = eStateGame.SETUP;

        m_gameSettings = Resources.Load<GameSettings>(Constants.GAME_SETTINGS_PATH);

        m_uiMenu = FindObjectOfType<UIMainManager>();
        m_uiMenu.Setup(this);
    }

    void Start()
    {
        State = eStateGame.MAIN_MENU;
    }

    internal void SetState(eStateGame state)
    {
        State = state;

        if(State == eStateGame.PAUSE)
        {
            DOTween.PauseAll();
        }
        else
        {
            DOTween.PlayAll();
        }
    }

    public void StartManualGame()
    {
        m_autoMode = eAutoMode.NONE;
        LoadLevel();
    }

    public void StartAutoPlayWin()
    {
        m_autoMode = eAutoMode.WIN;
        LoadLevel();
    }

    public void StartAutoPlayLose()
    {
        m_autoMode = eAutoMode.LOSE;
        LoadLevel();
    }

    private void LoadLevel()
    {
        ClearLevel();

        m_boardController = new GameObject("BoardController").AddComponent<BoardController>();
        m_bottomTrayController = new GameObject("BottomTrayController").AddComponent<BottomTrayController>();
        m_bottomTrayController.Setup(m_uiMenu.GetBottomTraySlots(), m_uiMenu.GetBottomTrayCapacity(), m_uiMenu.GetLevelConditionView());

        m_boardController.BoardClearedEvent += OnBoardCleared;
        m_boardController.TrayFullEvent += OnTrayFull;

        m_boardController.StartGame(this, m_gameSettings, m_bottomTrayController, m_uiMenu.GetBoardRoot());

        State = eStateGame.GAME_STARTED;

        if (m_autoPlayCoroutine != null)
        {
            StopCoroutine(m_autoPlayCoroutine);
            m_autoPlayCoroutine = null;
        }

        if (m_autoMode != eAutoMode.NONE)
        {
            m_autoPlayCoroutine = StartCoroutine(AutoPlayRoutine(m_autoMode));
        }
    }

    private IEnumerator AutoPlayRoutine(eAutoMode mode)
    {
        while (State == eStateGame.GAME_STARTED && m_boardController != null)
        {
            bool moved = mode == eAutoMode.WIN
                ? m_boardController.AutoMoveForWin()
                : m_boardController.AutoMoveForLose();

            if (!moved)
            {
                yield break;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private void OnBoardCleared()
    {
        if (State != eStateGame.GAME_STARTED) return;
        SetState(eStateGame.GAME_WIN);
    }

    private void OnTrayFull()
    {
        if (State != eStateGame.GAME_STARTED) return;
        SetState(eStateGame.GAME_LOSE);
    }

    internal void ClearLevel()
    {
        if (m_bottomTrayController)
        {
            m_bottomTrayController.Clear();
            Destroy(m_bottomTrayController.gameObject);
            m_bottomTrayController = null;
        }

        if (m_autoPlayCoroutine != null)
        {
            StopCoroutine(m_autoPlayCoroutine);
            m_autoPlayCoroutine = null;
        }

        if (m_boardController)
        {
            m_boardController.BoardClearedEvent -= OnBoardCleared;
            m_boardController.TrayFullEvent -= OnTrayFull;
            m_boardController.Clear();
            Destroy(m_boardController.gameObject);
            m_boardController = null;
        }
    }
}
