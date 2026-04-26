using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BottomTrayController : MonoBehaviour
{
    public event Action<int, int> TrayCountChangedEvent = delegate { };

    [SerializeField] private Transform[] m_slotPoints;
    [SerializeField] private int m_capacity = 7;
    [SerializeField] private float m_moveDuration = 0.2f;
    [SerializeField] private Text m_countText;

    private readonly List<Item> m_items = new List<Item>();
    public bool IsFull => m_items.Count >= m_capacity;
    public int CurrentCount => m_items.Count;

    public void Setup(Transform[] slotPoints, int capacity, Text countText)
    {
        m_slotPoints = slotPoints;
        m_capacity = Mathf.Max(1, capacity);
        m_countText = countText;
        UpdateTrayText();
    }

    public bool TryAdd(Item item)
    {
        if (item == null) return true;
        if (m_items.Count >= m_capacity)
        {
            return false;
        }

        m_items.Add(item);
        MoveToSlot(item, m_items.Count - 1);
        ClearExactlyThree();
        RelayoutItems();
        NotifyTrayChanged();
        return true;
    }

    public int GetCountByType(NormalItem.eNormalType type)
    {
        int count = 0;
        for (int i = 0; i < m_items.Count; i++)
        {
            NormalItem normal = m_items[i] as NormalItem;
            if (normal != null && normal.ItemType == type)
            {
                count++;
            }
        }

        return count;
    }

    public bool WouldCreateTriple(NormalItem.eNormalType type)
    {
        return GetCountByType(type) == 2;
    }

    public void Clear()
    {
        for (int i = 0; i < m_items.Count; i++)
        {
            Item item = m_items[i];
            if (item != null)
            {
                item.Clear();
            }
        }

        m_items.Clear();
        NotifyTrayChanged();
    }

    private void MoveToSlot(Item item, int slotIndex)
    {
        if (item == null || item.View == null) return;
        if (m_slotPoints == null || m_slotPoints.Length == 0) return;

        int safeIndex = Mathf.Clamp(slotIndex, 0, m_slotPoints.Length - 1);
        item.View.DOMove(m_slotPoints[safeIndex].position, m_moveDuration);
    }

    private void RelayoutItems()
    {
        for (int i = 0; i < m_items.Count; i++)
        {
            MoveToSlot(m_items[i], i);
        }
    }

    private void ClearExactlyThree()
    {
        while (true)
        {
            var group = m_items
                .OfType<NormalItem>()
                .GroupBy(x => x.ItemType)
                .FirstOrDefault(x => x.Count() == 3);

            if (group == null) break;

            var toRemove = group.Cast<Item>().ToList();
            for (int i = 0; i < toRemove.Count; i++)
            {
                Item item = toRemove[i];
                if (item != null)
                {
                    m_items.Remove(item);
                    item.ExplodeView();
                }
            }
        }
    }

    private void NotifyTrayChanged()
    {
        UpdateTrayText();
        TrayCountChangedEvent(m_items.Count, m_capacity);
    }

    private void UpdateTrayText()
    {
        if (m_countText == null) return;
        m_countText.text = string.Format("BOTTOM:\n{0}/{1}", m_items.Count, m_capacity);
    }
}
