using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Pun.UtilityScripts;

public class Explode : MonoBehaviour, IPunInstantiateMagicCallback
{
    [Header("Explode effect")]
    public GameObject explosionFx;
    public float radius = 100f;
    public int damage = 100;
    public PhotonView photonView;
    public bool isCaseBomb;
    public bool isPlaneBomb;
    private bool exploded;

    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        if (isPlaneBomb)
        {
            int planeViewId = (int)info.photonView.InstantiationData[0];
            PhotonView planeView = PhotonView.Find(planeViewId); // Find the plane photonView that dropped this bomb by using info
            if (planeView == null) return;

            Collider bombCol = GetComponent<Collider>();
            foreach (Collider c in planeView.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(bombCol, c); // Physics engine will act like the plane colliders and the bomb collider dont exist when interacting with eachother
        }
    }

    void OnCollisionEnter(Collision c)
    {
        // Do nothing if the collider we are interacting with is our parent (and this is a caseBomb)
        // .transform.root returns the topmost transform of the object (itself if it has no parent)
        // so we are checking if we are colliding with our parent and this is a caseBomb so we are essentially checking if we are colliding with the bomb case
        if (isCaseBomb && c.collider.transform.root == transform.root) return; 

        // This photonView will always be the master's
        if (!photonView.IsMine || exploded) return;
        exploded = true;

        photonView.RPC("Explosion", RpcTarget.All, transform.position, radius, damage);
    }
    
    [PunRPC]
    public void Explosion(Vector3 pos)
    {
        if (photonView.IsMine)
        {
            DamageUtility.CalculateExplosionDamage(pos, radius, damage);
            PhotonNetwork.Destroy(gameObject);
        }

        Destroy(Instantiate(explosionFx, pos, Quaternion.identity), 10f);
    }
}
