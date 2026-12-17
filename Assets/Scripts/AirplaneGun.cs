using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;
using TMPro;

public class AirplaneGun : MonoBehaviour
{
    public GameObject plane;
    public float shootingRate = 0.08f;
    public GameObject bulletExplosion;
    public TextMeshProUGUI planeAmmoText;
    public int maxAmmo = 400;
    public PhotonView photonView;
    public float xOffset = 4f;
    public CreatePlaneBullet createPlaneBullet;

    private int currentAmmo = 400;
    private float shootingTimer = 0f;

    void Start()
    {
        UpdatePlaneAmmoText(currentAmmo);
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
            createPlaneBullet.Shoot(xOffset);
            createPlaneBullet.Shoot(-xOffset);
            shootingTimer = shootingRate;
            currentAmmo -= 1;
            planeAmmoText.text = (currentAmmo).ToString() + "/" + maxAmmo.ToString();
        }

        if (Input.GetKeyDown("r"))
        {
            currentAmmo = maxAmmo;
            UpdatePlaneAmmoText(currentAmmo);
        }
    }

    private void UpdatePlaneAmmoText(int Ammo)
    {
        planeAmmoText.text = currentAmmo.ToString() + "/" + maxAmmo.ToString();
    }
    
    [PunRPC]
    public void updateAmmo(int ammo)
    {
        currentAmmo = ammo;
    }
    public void SyncAmmo()
    {
        photonView.RPC(nameof(updateAmmo), RpcTarget.Others, currentAmmo);
    }
    
    public void Reload()
    {
        photonView.RPC("updateAmmo", RpcTarget.All, maxAmmo);
    }

    public int getAmmo()
    {
        return currentAmmo;
    }
}
