using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;
using TMPro;

public class AirplaneGun : MonoBehaviour
{
    public GameObject gunBullet;
    public GameObject plane;
    public Transform bulletSpawnPoint;
    public float bulletSpeed = 1000f;
    public float shootingRate = 0.5f;
    public GameObject bulletExplosion;
    public Rigidbody planeRb;
    public TextMeshProUGUI planeAmmoText;
    private float shootingTimer = 0.5f;
    public int maxAmmo = 40;
    public int currentAmmo = 80;
    public PhotonView photonView;
    public float xOffset = 6f;
    int nextBulletId;
    readonly Dictionary<int, AirplaneBulletLogic> bullets = new Dictionary<int, AirplaneBulletLogic>();

    void Start()
    {
        Debug.Log("Airplane script has started");
        planeAmmoText.text = currentAmmo.ToString() + "/" + maxAmmo.ToString();
    }

    void Update()
    {
        if (!photonView.IsMine) return;
        
        if (shootingTimer >= 0)
        {
            shootingTimer -= Time.deltaTime;
        }

        //Shoot
        if(Input.GetMouseButton(0) && currentAmmo > 0 && shootingTimer <= 0)
        {
            // Timer in shoot so no need to worry about rate of fire
            Shoot(xOffset);
            Shoot(-xOffset);
            planeAmmoText.text = (currentAmmo).ToString() + "/" + maxAmmo.ToString();
        }
    }

    // Shoot plane bullets from a spawn point
    public void Shoot(float bulletXOffset)
    {
        shootingTimer = shootingRate;
        // photonView.RPC("updateAmmo", RpcTarget.All, currentAmmo - 1);
        currentAmmo -= 1;
        int id = nextBulletId++;

        Vector3 velocity = bulletSpawnPoint.forward * bulletSpeed + planeRb.linearVelocity;
        Vector3 SpawnPoint = bulletSpawnPoint.position + (bulletSpawnPoint.right * bulletXOffset);

        photonView.RPC("createBullet", RpcTarget.All, id, SpawnPoint, bulletSpawnPoint.rotation, velocity); 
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
