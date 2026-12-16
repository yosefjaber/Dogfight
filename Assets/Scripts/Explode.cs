using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Pun.UtilityScripts;

public class Explode : MonoBehaviour
{
    [Header("Explode effect")]
    public GameObject explosionFx;
    public float radius = 100f;
    public int damage = 100;
    public PhotonView photonView;

    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        // runs on every client; find the plane that dropped this bomb
        int planeViewId = (int)info.photonView.InstantiationData[0];
        PhotonView planeView = PhotonView.Find(planeViewId);
        if (planeView == null) return;

        Collider bombCol = GetComponent<Collider>();
        foreach (Collider c in planeView.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(bombCol, c);
    }

    void OnCollisionEnter(Collision c)
    {
        Debug.LogWarning(photonView.Owner);
        if (!photonView.IsMine) return;   // only the owner decides

        DamageUtility.CalculateExplosionDamage(transform.position, radius, damage);
        photonView.RPC("Explosion", RpcTarget.All, transform.position);
        PhotonNetwork.Destroy(gameObject);
    }
    
    [PunRPC]
    public void Explosion(Vector3 pos)
    {
        Destroy(Instantiate(explosionFx, pos, Quaternion.identity), 10f);
    }
}
