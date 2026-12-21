using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PageManager : MonoBehaviour
{
    public GameObject[] pages;
    readonly Stack<int> history = new();
    int current = -1;

    private void Awake()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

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

    /// <summary>
    /// Jumps to a page and rebuilds the back history instead of pushing the failed page.
    /// </summary>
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
