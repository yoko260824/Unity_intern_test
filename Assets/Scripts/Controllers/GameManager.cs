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
    private Coroutine m_timeAttackCoroutine;
    private ePlayMode m_playMode;

    private UIMainManager m_uiMenu;
    public enum ePlayMode
    {
        MANUAL,
        AUTO_WIN,
        AUTO_LOSE,
        TIME_ATTACK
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
        m_playMode = ePlayMode.MANUAL;
        LoadLevel();
    }

    public void StartAutoPlayWin()
    {
        m_playMode = ePlayMode.AUTO_WIN;
        LoadLevel();
    }

    public void StartAutoPlayLose()
    {
        m_playMode = ePlayMode.AUTO_LOSE;
        LoadLevel();
    }

    public void StartTimeAttack()
    {
        m_playMode = ePlayMode.TIME_ATTACK;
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

        bool loseOnTrayFull = m_playMode != ePlayMode.TIME_ATTACK;
        bool canReturnFromTray = m_playMode == ePlayMode.TIME_ATTACK;
        m_boardController.StartGame(
            this,
            m_gameSettings,
            m_bottomTrayController,
            m_uiMenu.GetBoardRoot(),
            loseOnTrayFull,
            canReturnFromTray);

        State = eStateGame.GAME_STARTED;

        if (m_autoPlayCoroutine != null)
        {
            StopCoroutine(m_autoPlayCoroutine);
            m_autoPlayCoroutine = null;
        }

        if (m_autoPlayCoroutine != null)
        {
            StopCoroutine(m_autoPlayCoroutine);
            m_autoPlayCoroutine = null;
        }

        if (m_playMode == ePlayMode.AUTO_WIN || m_playMode == ePlayMode.AUTO_LOSE)
        {
            m_autoPlayCoroutine = StartCoroutine(AutoPlayRoutine(m_playMode));
        }

        if (m_timeAttackCoroutine != null)
        {
            StopCoroutine(m_timeAttackCoroutine);
            m_timeAttackCoroutine = null;
        }

        if (m_playMode == ePlayMode.TIME_ATTACK)
        {
            m_timeAttackCoroutine = StartCoroutine(TimeAttackCountdownRoutine(60f));
        }
    }

    private IEnumerator AutoPlayRoutine(ePlayMode mode)
    {
        while (State == eStateGame.GAME_STARTED && m_boardController != null)
        {
            bool moved = mode == ePlayMode.AUTO_WIN
                ? m_boardController.AutoMoveForWin()
                : m_boardController.AutoMoveForLose();

            if (!moved)
            {
                yield break;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator TimeAttackCountdownRoutine(float duration)
    {
        float remaining = duration;
        while (remaining > 0f && State == eStateGame.GAME_STARTED)
        {
            remaining -= Time.deltaTime;
            yield return null;
        }

        if (State == eStateGame.GAME_STARTED)
        {
            SetState(eStateGame.GAME_LOSE);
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

        if (m_timeAttackCoroutine != null)
        {
            StopCoroutine(m_timeAttackCoroutine);
            m_timeAttackCoroutine = null;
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
