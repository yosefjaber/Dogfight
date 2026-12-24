using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using Photon.Pun;

public class PlaneLogic : MonoBehaviour
{
    //Plane Variables
    public GameObject planeCamera;
    public GameObject backCamera;
    public Transform playerPoint;
    private RoomManager roomManager;
    private BombLogic bombLogic;
    
    //Mouse Flight
    public GameObject MouseFlightRig;
    public GameObject MouseFlightHud;
    public GameObject plane;

    //Gun Variables
    public AirplaneGun airplaneGun;
    public float reloadTime = 2f;
    private float reloadTimeCounter = 0f;
    public PhotonView photonView;

    private void Start() 
    {
        roomManager = GameObject.Find("RoomManager").GetComponent<RoomManager>();
        bombLogic = GameObject.Find("BombShoot").GetComponent<BombLogic>();
    }

    private void Update() 
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            ExitPilot();
        }

        if(Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Drop Bomb");
            bombLogic.dropBomb();
        }

        if(Input.GetKeyDown(KeyCode.F))
        {
            if(backCamera.activeSelf)
            {
                backCamera.SetActive(false);
                planeCamera.SetActive(true);
            }
            else
            {
                backCamera.SetActive(true);
                planeCamera.SetActive(false);
            }
        }
    }
    
    public void ReloadPlane()
    {
        if (Input.GetKey(KeyCode.E))
        {
            reloadTimeCounter += Time.deltaTime;
            if (reloadTimeCounter >= reloadTime)
            {
                photonView.RPC("Reload", RpcTarget.All);
                reloadTimeCounter = 0f;
                Debug.Log("Reloaded");
            }
            Debug.Log(reloadTimeCounter);
        }
    }
    
    public void ExitPilot()
    {
        planeCamera.SetActive(false);
        roomManager.SpawnPlayer(playerPoint.position);
        this.enabled = false;
        
        MouseFlightHud.SetActive(false);
        MouseFlightRig.SetActive(false);
        TurnOffFlight();

        airplaneGun.SyncAmmo();
        airplaneGun.enabled = false;
    }

    public void TurnOffFlight()
    {
        //MouseFlightHud.SetActive(false);
        //MouseFlightRig.SetActive(false);
        plane.GetComponent<MFlight.Demo.Plane>().SetEnabledState(false);
        plane.GetComponent<Rigidbody>().useGravity = true;
        plane.GetComponent<Rigidbody>().linearDamping = 0.1f;
        plane.GetComponent<Rigidbody>().angularDamping = 0.1f;
    }
}
