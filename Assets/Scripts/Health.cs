using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine;
using Photon.Pun.UtilityScripts;

public class Health : MonoBehaviour
{
    public int health;
    public bool IsLocalPlayer;
    public bool testPlayer;
    public Material hurtColor;
    private Material originalColor;
    private bool dead;

    [Header("UI")]
    public TextMeshProUGUI healthText;

    private void Start()
    {
        originalColor = GetComponent<Renderer>().material;
        int healthLayerInt = LayerMask.NameToLayer("Health");
        gameObject.layer = healthLayerInt;
    }

    // Can be called if another player wants to know the health of another player
    [PunRPC]
    void ShowHealth(int value) => health = value;

    [PunRPC]
    public void TakeDamage(int damage, PhotonMessageInfo info)
    {
        if (!GetComponent<PhotonView>().IsMine || dead) return;

        health -= damage;
        
        if(testPlayer)
        {
            Debug.Log("Health: " + health);
            GetComponent<Renderer>().material = hurtColor;
            Invoke("ResetColor", 0.3f);
        }
        else
        {
            healthText.text = health.ToString();
        }

        // Object took faltal damage
        if (health <= 0 && !testPlayer)
        {
            dead = true;
            RoomManager.instance.SpawnPlayer();
            RoomManager.instance.deaths++;
            RoomManager.instance.SetHashes();
            PhotonNetwork.LocalPlayer.AddScore(-100);

            if (!info.Sender.IsLocal) info.photonView.RPC("ConfirmKill", info.Sender);

            PhotonNetwork.Destroy(gameObject);
        }
    }

    [PunRPC]
    public void ConfirmKill()
    {
        //kill
        RoomManager.instance.kills++;
        RoomManager.instance.SetHashes();
        PhotonNetwork.LocalPlayer.AddScore(100);
    }

    private void ResetColor()
    {
        GetComponent<Renderer>().material = originalColor;
    }
}
