using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;

public class AirplaneGun : MonoBehaviour
{
    public GameObject gunBullet;
    public GameObject plane;
    public Transform bulletSpawnPoint;
    public float bulletSpeed = 1000f;
    public float shootingRate = 0.5f;
    public GameObject bulletExplosion;
    public Rigidbody planeRb;
    private float shootingTimer = 0.5f;
    public int maxAmmo = 40;
    public int currentAmmo = 40;
    public PhotonView photonView;
    int nextBulletId;
    readonly Dictionary<int, AirplaneBulletLogic> bullets = new Dictionary<int, AirplaneBulletLogic>();

    void Start()
    {
        Debug.Log("Airplane script has started");
    }

    void Update()
    {
        shootingTimer -= Time.deltaTime;
    }

    public void Shoot()
    {
        if(shootingTimer <= 0)
        {
            shootingTimer = shootingRate;
            // photonView.RPC("updateAmmo", RpcTarget.All, currentAmmo - 1);
            currentAmmo -= 1;
            int id = nextBulletId++;
            Vector3 velocity = bulletSpawnPoint.forward * bulletSpeed + planeRb.linearVelocity;
            photonView.RPC("createBullet", RpcTarget.All, id, bulletSpawnPoint.position, bulletSpawnPoint.rotation, velocity);
        }
        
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
        // spawn impact effect at 'point' here
        GameObject bulletExplosionEffect = Instantiate(bulletExplosion, point, Quaternion.identity);
        Destroy(bulletExplosionEffect, 2f);   // match your effect's length
    }
    
    [PunRPC]
    private void updateAmmo(int ammo)
    {
        currentAmmo = ammo;
        Debug.Log("Current Ammo: " + currentAmmo);
    }
    
    public void Reload()
    {
        photonView.RPC("updateAmmo", RpcTarget.All, maxAmmo);
        Debug.Log("Reloaded");
    }
}
