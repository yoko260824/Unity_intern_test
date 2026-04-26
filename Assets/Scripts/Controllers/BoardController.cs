using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BoardController : MonoBehaviour
{
    public event Action OnMoveEvent = delegate { };
    public event Action BoardClearedEvent = delegate { };
    public event Action TrayFullEvent = delegate { };

    public bool IsBusy { get; private set; }

    private Board m_board;
    private Camera m_cam;
    private BottomTrayController m_bottomTray;
    private Transform m_boardRoot;
    private int m_itemsLeftOnBoard;
    private bool m_gameOver;

    public void StartGame(GameManager gameManager, GameSettings gameSettings, BottomTrayController bottomTray, Transform boardRoot)
    {
        gameManager.StateChangedAction += OnGameStateChange;
        m_cam = Camera.main;
        m_bottomTray = bottomTray;
        m_boardRoot = boardRoot == null ? this.transform : boardRoot;

        m_board = new Board(m_boardRoot, gameSettings);
        m_board.Fill();
        m_itemsLeftOnBoard = gameSettings.BoardSizeX * gameSettings.BoardSizeY;

        IsBusy = false;
        m_gameOver = false;
    }

    private void OnGameStateChange(GameManager.eStateGame state)
    {
        switch (state)
        {
            case GameManager.eStateGame.GAME_STARTED:
                IsBusy = false;
                break;
            case GameManager.eStateGame.PAUSE:
                IsBusy = true;
                break;
            case GameManager.eStateGame.GAME_WIN:
            case GameManager.eStateGame.GAME_LOSE:
                m_gameOver = true;
                break;
        }
    }

    public void Update()
    {
        if (m_gameOver) return;
        if (IsBusy) return;
        if (m_bottomTray == null) return;

        if (!Input.GetMouseButtonDown(0)) return;

        var hit = Physics2D.Raycast(m_cam.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
        if (hit.collider == null) return;

        Cell cell = hit.collider.GetComponent<Cell>();
        if (cell == null || cell.IsEmpty) return;

        MoveItemToBottomTray(cell);
    }

    private void MoveItemToBottomTray(Cell cell)
    {
        Item item = cell.Item;
        cell.Free();

        bool wasAdded = m_bottomTray.TryAdd(item);
        if (!wasAdded)
        {
            TrayFullEvent();
            return;
        }

        m_itemsLeftOnBoard--;
        if (m_itemsLeftOnBoard <= 0)
        {
            BoardClearedEvent();
            return;
        }

        if (m_bottomTray.IsFull)
        {
            TrayFullEvent();
        }
    }

    public bool AutoMoveForWin()
    {
        if (m_gameOver || IsBusy || m_bottomTray == null) return false;

        List<Cell> cells = m_board.GetFilledCells();
        if (cells.Count == 0) return false;

        Cell best = cells
            .Where(x => x.Item is NormalItem)
            .OrderByDescending(x =>
            {
                NormalItem normal = x.Item as NormalItem;
                return m_bottomTray.GetCountByType(normal.ItemType);
            })
            .ThenBy(_ => UnityEngine.Random.value)
            .FirstOrDefault();

        if (best == null)
        {
            best = cells[UnityEngine.Random.Range(0, cells.Count)];
        }

        MoveItemToBottomTray(best);
        return true;
    }

    public bool AutoMoveForLose()
    {
        if (m_gameOver || IsBusy || m_bottomTray == null) return false;
        if (m_bottomTray.IsFull) return false;

        List<Cell> cells = m_board.GetFilledCells();
        if (cells.Count == 0) return false;

        Cell safe = cells
            .Where(x => x.Item is NormalItem)
            .Where(x =>
            {
                NormalItem normal = x.Item as NormalItem;
                return !m_bottomTray.WouldCreateTriple(normal.ItemType);
            })
            .OrderBy(_ => UnityEngine.Random.value)
            .FirstOrDefault();

        Cell target = safe ?? cells[UnityEngine.Random.Range(0, cells.Count)];
        MoveItemToBottomTray(target);
        return true;
    }

    internal void Clear()
    {
        m_board.Clear();
    }
}
