using UnityEngine;

public class ShowLeaderboard : MonoBehaviour
{

    public PageManager pageManager;
    public int leaderboardIndex;

    void Start()
    {
        pageManager = FindAnyObjectByType<PageManager>(FindObjectsInactive.Include);
        if (pageManager == null)
            Debug.LogError("balls");
    }

    void Update()
    {
        // Fires once on the frame Tab is pressed down
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Debug.Log("Tab pressed down");
            pageManager.Show(leaderboardIndex);
        }

        // Fires once on the frame Tab is released
        if (Input.GetKeyUp(KeyCode.Tab))
        {
            Debug.Log("Tab released");
            pageManager.Back();
        }
    }
}
