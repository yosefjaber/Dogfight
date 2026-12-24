using Photon.Pun;
using UnityEngine;
using Photon.Pun.UtilityScripts;
using System.Collections.Generic;

public class PlaneHealth : Health
{
    public Transform FlamePoint;
    public EnterPlaneLogic enterPlaneLogic;
    public PlaneLogic planeLogic;
    public List<PlayerHealth> ocupants;
    public GameObject flame;
    public GameObject planeExplosion;
    public GameObject planeObj;
    public PhotonView planeView;
    private bool dead;
    private PhotonMessageInfo finalBlowViewInfo;
    private GameObject activeFlame;
    
    protected override void OnDamaged(PhotonMessageInfo info)
    {
        base.OnDamaged(info);
        // Object took faltal damage
        if (health <= 0)
        {
            finalBlowViewInfo = info;
            Die(info);
        }
    }

    // Eject piolit and kill all players
    protected override void Die(PhotonMessageInfo info)
    {
        if (dead) return;
        dead = true;

        planeLogic.TurnOffFlight();
        planeView.RPC(nameof(AttachFlame), RpcTarget.AllBuffered);

        // Make sure it can fall and hit things
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!dead) return;
        if (!planeView.IsMine) return; // handle the crash only once

        Debug.LogWarning("Crashed into " + collision.gameObject.name);
        ExplodePlane();
        planeLogic.ExitPilot();
        KillAllOcupants(finalBlowViewInfo);
        DamageUtility.CalculateExplosionDamage(FlamePoint.position, 10, 50);
    }

    private void KillAllOcupants(PhotonMessageInfo info)
    {
        foreach (PlayerHealth playerHealth in ocupants)
        {
            playerHealth.TakeDamage(9999, info);
        }
    }

    [PunRPC]
    public override void ConfirmKill()
    {
        //kill
        RoomManager.instance.kills++;
        RoomManager.instance.SetHashes();
        PhotonNetwork.LocalPlayer.AddScore(100);
    }

    private void ExplodePlane()
    {
        PhotonNetwork.Instantiate(planeExplosion.name, transform.position, Quaternion.identity);
        planeView.RPC(nameof(RemoveFlame), RpcTarget.AllBuffered);
        PhotonNetwork.Destroy(planeObj);
    }

    [PunRPC]
    private void AttachFlame()
    {
        if (activeFlame != null) return;

        activeFlame = Instantiate(flame, FlamePoint.position, FlamePoint.rotation, FlamePoint);
    }

    [PunRPC]
    private void RemoveFlame()
    {
        if (activeFlame != null) Destroy(activeFlame);
    }
}
