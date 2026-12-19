using System.Collections.Generic;
using UnityEngine;

public class PageManager : MonoBehaviour
{
    public GameObject[] pages;
    readonly Stack<int> history = new();
    int current = -1;

    public void Show(int index)
    {
        if (current >= 0) history.Push(current);
        Activate(index);
    }

    public void Back()
    {
        if (history.Count > 0) Activate(history.Pop());
    }

    public void Clear()
    {
        while(history.TryPop(out int _removed)){}
        Activate(-1);
    }

    void Activate(int index)
    {
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == index);
        current = index;
    }
}
