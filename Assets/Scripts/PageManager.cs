using System.Collections.Generic;
using UnityEngine;

public class PageManager : MonoBehaviour
{
    public GameObject[] pages;
    readonly Stack<int> history = new();
    int current = -1;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && history.Count > 0)
            Back();
    }

    public void Show(int index)
    {
        history.Push(current);
        Activate(index);
    }

    public void Back()
    {
        if (history.Count > 0) Activate(history.Pop());
    }

    public void ResetTo(int index, params int[] previousPages)
    {
        history.Clear();

        for (int i = 0; i < previousPages.Length; i++)
            history.Push(previousPages[i]);

        Activate(index);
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
