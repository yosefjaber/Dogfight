using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class RoomList : MonoBehaviourPunCallbacks
{
    public static RoomList Instance;
    public GameObject roomManagerGameObject;
    public RoomManager roomManager;

    [Header("UI")]
    public Transform roomListParent;
    public GameObject roomListItemPrefab;

    private readonly Dictionary<string, RoomInfo> cachedRooms = new Dictionary<string, RoomInfo>();

    public void ChangeRoomtoCreateName(string name)
    {
        roomManager.roomNameToJoin = name;
    }

    private void Awake()
    {
        Instance = this;
    }

    IEnumerator Start()
    {
        // Leave any existing room first.
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            yield return new WaitUntil(() => !PhotonNetwork.InRoom);
        }

        // If we are already connected to the master server, just join the lobby.
        // Otherwise start a fresh connection. OnConnectedToMaster also joins the lobby.
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else if (PhotonNetwork.Server == ServerConnection.MasterServer)
        {
            PhotonNetwork.JoinLobby();
        }
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();

        PhotonNetwork.JoinLobby();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        // The first call contains the full room list. Later calls contain only changes.
        foreach (RoomInfo room in roomList)
        {
            if (room.RemovedFromList)
            {
                cachedRooms.Remove(room.Name);
            }
            else
            {
                cachedRooms[room.Name] = room;
            }
        }

        Debug.LogWarning("I will kill you");

        UpdateUI();
    }

    void UpdateUI()
    {
        for (int i = roomListParent.childCount - 1; i >= 0; i--)
        {
            Destroy(roomListParent.GetChild(i).gameObject);
        }

        foreach (RoomInfo room in cachedRooms.Values)
        {
            GameObject roomItem = Instantiate(roomListItemPrefab, roomListParent);

            roomItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = room.Name;
            roomItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text =
                room.PlayerCount + " / " + room.MaxPlayers;

            roomItem.GetComponent<RoomItemButton>().RoomName = room.Name;
        }
    }

    public void JoinRoomByName(string name)
    {
        roomManager.roomNameToJoin = name;
        roomManager.joiningRoom = true;
        roomManagerGameObject.SetActive(true);
        gameObject.SetActive(false);

        roomManager.JoinRoomButtonPressed();
    }

    /// <summary>
    /// Returns a room name that is not already present in the lobby.
    /// </summary>
    public string GetUniqueRoomName(string baseName)
    {
        if (string.IsNullOrWhiteSpace(baseName))
        {
            baseName = "Room";
        }

        baseName = baseName.Trim();
        string candidate = baseName;
        int suffix = 1;

        while (cachedRooms.ContainsKey(candidate))
        {
            candidate = $"{baseName} ({suffix})";
            suffix++;
        }

        return candidate;
    }
}
