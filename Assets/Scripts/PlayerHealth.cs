using Photon.Pun;
using TMPro;
using UnityEngine;
using Photon.Pun.UtilityScripts;

public class PlayerHealth : Health
{
    public bool IsLocalPlayer;
    public bool testPlayer;
    public Material hurtColor;
    private Material originalColor;
    private bool dead;

    [Header("UI")]
    public TextMeshProUGUI healthText;

    protected override void Start()
    {
        base.Start();
        originalColor = GetComponent<Renderer>().material;
    }

    // Can be called if another player wants to know the health of another player
    [PunRPC]
    void ShowHealth(int value) => health = value;

    [PunRPC]
    public override void TakeDamage(int damage, PhotonMessageInfo info)
    {
        if (dead) return;

        base.TakeDamage(damage, info); // Reduce health and call OnDamaged
    }

    protected override void OnDamaged(int damage, PhotonMessageInfo info)
    {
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
            Die(info);
        }
    }

    protected override void Die(PhotonMessageInfo info)
    {
        dead = true;
        RoomManager.instance.SpawnPlayer();
        RoomManager.instance.deaths++;
        RoomManager.instance.SetHashes();
        PhotonNetwork.LocalPlayer.AddScore(-100);

        if (!info.Sender.IsLocal) info.photonView.RPC("ConfirmKill", info.Sender);

        PhotonNetwork.Destroy(gameObject);
    }

    [PunRPC]
    public override void ConfirmKill()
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
