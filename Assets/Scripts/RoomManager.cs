using System.Collections;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class RoomManager : MonoBehaviourPunCallbacks
{
    #region Fields
    public static RoomManager instance;
    public RoomList roomList;

    [Header("Player")]
    public GameObject player;
    public Transform[] spawnPoints;
    public Transform[] spawnPlanePoints;

    [Header("UI")]
    public GameObject lobby;
    public int connectingUIIndex;
    public int nameUIIndex;
    public PageManager pageManager;

    [Header("Player Stats")]
    private string nickname = "anonymous";
    public string roomNameToJoin = "test";
    public bool ClientRender = false;
    public bool joiningRoom = true;
    [HideInInspector] public int kills = 0;
    [HideInInspector] public int deaths = 0;
    [HideInInspector] public bool isAddedToTeam = false;

    [Header("Plane")] 
    public GameObject plane;

    [Header("Map Generation")]
    public GameObject test;
    public GameObject[] assets;
    public float detailScale = 20f;
    [Range(0f, 1f)] public float chanceOfSpawn = 0.5f;
    [Range(0f, 1f)] public float chanceofBombSpawn = 0.1f;
    public float offSet = 5f;
    public bool spawnAssets = true;
    #endregion

    private const int MaxPlayersPerRoom = 16;
    private const float RoomOperationTimeoutSeconds = 10f;
    private Coroutine roomOperationTimeout;

    private void Awake() => instance = this;

    void Start ()
    {
        PhotonNetwork.SendRate = 30;
        PhotonNetwork.SerializationRate = 20;
    }

    public void ChangeNickname(string name) => nickname = name;

    public void JoinRoomButtonPressed()
    {
        if (!PhotonNetwork.IsConnectedAndReady || !PhotonNetwork.InLobby)
        {
            Debug.LogWarning("Cannot create or join a room yet: still connecting to the lobby.");
            return;
        }

        if (joiningRoom && string.IsNullOrWhiteSpace(roomNameToJoin))
        {
            Debug.LogError("No room name specified.");
            return;
        }

        // nameUI.SetActive(false);
        // connectingUI.SetActive(true);
        pageManager.Show(connectingUIIndex);

        bool operationStarted = joiningRoom
            ? PhotonNetwork.JoinRoom(roomNameToJoin)
            : CreateRoom();

        if (!operationStarted)
        {
            Debug.LogError(joiningRoom
                ? $"Failed to start joining room '{roomNameToJoin}'."
                : "Failed to start creating a room.");

            ResetConnectingUI(joiningRoom ? 1 : 2);
            return;
        }

        StartRoomOperationTimeout();
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();
        CancelRoomOperationTimeout();
        // connectingUI.SetActive(false);
        Debug.Log("We're connected and in a room");

        SpawnPlayer();
        SpawnPlane();
        GenerateAssets();

        lobby.SetActive(false);
        pageManager.Clear();
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError($"Create room failed ({returnCode}): {message}");
        ResetConnectingUI(2);
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError($"Join room failed ({returnCode}): {message}");
        ResetConnectingUI(1);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        base.OnDisconnected(cause);
        Debug.LogError($"Disconnected from Photon: {cause}");
        ResetConnectingUI(0);
    }

    private void SetupPlayer(GameObject playerInstance)
    {
        playerInstance.GetComponent<PlayerSetup>().IsLocalPlayer();
        playerInstance.GetComponent<PlayerHealth>().IsLocalPlayer = true;
        playerInstance.GetComponent<PhotonView>().RPC("SetNickname", RpcTarget.AllBuffered, nickname);
        PhotonNetwork.LocalPlayer.NickName = nickname;
    }

    public void SpawnPlayer()
    {
        Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        GameObject playerInstance = PhotonNetwork.Instantiate(player.name, spawnPoint.position, Quaternion.identity);
        SetupPlayer(playerInstance);
    }

    public void SpawnPlayer(Vector3 spawnLocation)
    {
        GameObject playerInstance = PhotonNetwork.Instantiate(player.name, spawnLocation, Quaternion.identity);
        SetupPlayer(playerInstance);
    }

    public void SpawnPlane()
    {
        Debug.Log("Spawning plane");
        Transform spawnPlanePoint = spawnPlanePoints[UnityEngine.Random.Range(0, spawnPlanePoints.Length)];
        PhotonNetwork.Instantiate(plane.name, spawnPlanePoint.position, Quaternion.identity);
    }

    public void SetHashes()
    {
        try
        {
            Hashtable hash = PhotonNetwork.LocalPlayer.CustomProperties;
            hash["kills"] = kills;
            hash["deaths"] = deaths;
            PhotonNetwork.LocalPlayer.SetCustomProperties(hash);
        }
        catch { /* Ignore */ }
    }

    private Vector3 CalculateAssetPosition(int x, int y, float randomOffset)
    {
        float xPos = -875 + (1 / detailScale) * 1750 * x;
        float zPos = 875 - (1 / detailScale) * 1750 * y;
        return new Vector3(
            xPos + Random.Range(-randomOffset, randomOffset),
            0,
            zPos + Random.Range(-randomOffset, randomOffset)
        );
    }

    private void SpawnAsset(GameObject prefab, Vector3 position, float rotation, ref int numSpawned, ref int caseBomb)
    {
        if(prefab == assets[14])
        {
            if (!PhotonNetwork.IsMasterClient) return;

            PhotonNetwork.InstantiateRoomObject(assets[14].name, position, Quaternion.Euler(0, rotation, 0));
            caseBomb++;
        }
        else
        {
            Instantiate(prefab, position, Quaternion.Euler(0, rotation, 0));
        }
        numSpawned++;
    }

    void GenerateAssets()
    {
        int numSpawned = 0;
        int caseBomb = 0;
        Random.InitState(PhotonNetwork.CurrentRoom.Name.GetHashCode());

        for(int y = 0; y < detailScale; y++)
        {
            for(int x = 0; x < detailScale; x++)
            {
                if(Random.Range(0f, 1f) < chanceOfSpawn && spawnAssets)
                {
                    float randomRotation = Random.Range(0f, 360f);
                    int assetIndex = Random.Range(0, assets.Length);
                    GameObject assetPrefab = assets[assetIndex];
                    Vector3 spawnPosition = CalculateAssetPosition(x, y, offSet);

                    if(assetIndex == 14 && Random.Range(0f, 1f) >= chanceofBombSpawn)
                    {
                        assetIndex = Random.Range(0, assets.Length - 1);
                        assetPrefab = assets[assetIndex];
                    }

                    SpawnAsset(assetPrefab, spawnPosition, randomRotation, ref numSpawned, ref caseBomb);
                }
            }
        }

        Debug.Log($"Spawned {numSpawned} assets");
        Debug.Log($"Spawned {caseBomb} case bombs");
        spawnAssets = false;
    }

    private bool CreateRoom()
    {
        string baseName = string.IsNullOrWhiteSpace(roomNameToJoin) ? "Room" : roomNameToJoin.Trim();
        string finalRoomName = roomList != null ? roomList.GetUniqueRoomName(baseName) : baseName;

        roomNameToJoin = finalRoomName;

        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = MaxPlayersPerRoom,
            IsVisible = true,
            IsOpen = true
        };

        Debug.Log($"Creating room '{finalRoomName}'");
        return PhotonNetwork.CreateRoom(finalRoomName, roomOptions, null);
    }

    private void StartRoomOperationTimeout()
    {
        CancelRoomOperationTimeout();
        roomOperationTimeout = StartCoroutine(RoomOperationTimeoutRoutine());
    }

    private IEnumerator RoomOperationTimeoutRoutine()
    {
        float deadline = Time.unscaledTime + RoomOperationTimeoutSeconds;

        while (Time.unscaledTime < deadline && !PhotonNetwork.InRoom)
        {
            yield return null;
        }

        if (!PhotonNetwork.InRoom)
        {
            Debug.LogWarning("Room operation timed out.");
            ResetConnectingUI(joiningRoom ? 1 : 2);
        }

        roomOperationTimeout = null;
    }

    private void CancelRoomOperationTimeout()
    {
        if (roomOperationTimeout != null)
        {
            StopCoroutine(roomOperationTimeout);
            roomOperationTimeout = null;
        }
    }

    private void ResetConnectingUI(int pageIndex)
    {
        CancelRoomOperationTimeout();

        if (lobby != null) lobby.SetActive(true);

        if (pageIndex == 1)
            pageManager.ResetTo(1, 0);
        else if (pageIndex == 2)
            pageManager.ResetTo(2, 1, 0);
        else
            pageManager.ResetTo(pageIndex);
    }
}
