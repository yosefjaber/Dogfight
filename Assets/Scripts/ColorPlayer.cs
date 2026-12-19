using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class ColorPlayer : MonoBehaviourPun
{
    public Material red;
    public Material green;
    public Material blue;
    public Material yellow;

    private Leaderboard leaderboard;
    private bool colorSent;

    void Start()
    {
        leaderboard = FindAnyObjectByType<Leaderboard>(FindObjectsInactive.Include);
        if (leaderboard == null)
            Debug.LogError("ColorPlayer: no Leaderboard found in the scene");
    }

    void Update()
    {
        if (!photonView.IsMine || colorSent) return;
        UpdateColor();
    }

    private void UpdateColor()
    {
        if (leaderboard == null) return;

        List<Team> teams = leaderboard.teams;
        if (teams == null || teams.Count < 4) return;  // not ready yet

        int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
        string materialName = "";

        if (IsPlayerInTeam(teams[0], actorNumber)) materialName = "red";
        else if (IsPlayerInTeam(teams[1], actorNumber)) materialName = "blue";
        else if (IsPlayerInTeam(teams[2], actorNumber)) materialName = "green";
        else if (IsPlayerInTeam(teams[3], actorNumber)) materialName = "yellow";

        if (materialName == "") return; // retry next frame

        photonView.RPC(nameof(SyncColor), RpcTarget.AllBuffered, materialName);
        colorSent = true;
    }

    private bool IsPlayerInTeam(Team team, int actorNumber)
    {
        return team.Players.Exists(player => player.ActorNumber == actorNumber);
    }

    [PunRPC]
    private void SyncColor(string materialName)
    {
        Material material = GetMaterialByName(materialName);
        if (material != null)
            GetComponent<Renderer>().sharedMaterial = material;
    }

    private Material GetMaterialByName(string materialName)
    {
        switch (materialName)
        {
            case "red": return red;
            case "green": return green;
            case "blue": return blue;
            case "yellow": return yellow;
            default: return null;
        }
    }
}