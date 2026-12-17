using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class CreatePlaneBullet : MonoBehaviour
{
    public PhotonView photonView;
    public GameObject gunBullet;
    public GameObject bulletExplosion;
    public Transform bulletSpawnPoint;
    public float bulletSpeed = 1000f;
    public Rigidbody planeRb;
    private int nextBulletId;
    private readonly Dictionary<int, AirplaneBulletLogic> bullets = new Dictionary<int, AirplaneBulletLogic>();

    // Shoot plane bullets from a spawn point
    public void Shoot(float bulletXOffset)
    {
        int id = nextBulletId++;

        Vector3 velocity = bulletSpawnPoint.forward * bulletSpeed + planeRb.linearVelocity;
        Vector3 SpawnPoint = bulletSpawnPoint.position + (bulletSpawnPoint.right * bulletXOffset);

        photonView.RPC(nameof(createBullet), RpcTarget.All, id, SpawnPoint, bulletSpawnPoint.rotation, velocity); 
    }

    [PunRPC]
    public void createBullet(int id, Vector3 bulletSpawnPoint, Quaternion rot, Vector3 velocity, PhotonMessageInfo info)
    {
        float lag = Mathf.Max(0f, (float)(PhotonNetwork.Time - info.SentServerTime));
        Quaternion bulletRot = rot * Quaternion.Euler(90, 0, 0);
        var airplaneBulletLogic = Instantiate(gunBullet, bulletSpawnPoint + velocity * lag, bulletRot).GetComponent<AirplaneBulletLogic>();
        airplaneBulletLogic.Init(velocity, photonView.IsMine, this, id);
        bullets[id] = airplaneBulletLogic;
    }

    public void reportHit(int id, Vector3 point)
    {
        photonView.RPC("hit", RpcTarget.All, id, point);
    }

    [PunRPC]
    void hit(int id, Vector3 point)
    {
        if (bullets.TryGetValue(id, out AirplaneBulletLogic b))
        {
            if (b != null) Destroy(b.gameObject);
            bullets.Remove(id);
        }

        GameObject bulletExplosionEffect = Instantiate(bulletExplosion, point, Quaternion.identity);
        Destroy(bulletExplosionEffect, 2f);
    }
}
