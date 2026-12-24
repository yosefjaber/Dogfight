using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using PhotonNetwork = Photon.Pun.PhotonNetwork;

public class EnterPlaneLogic : MonoBehaviour
{
    [Header("References")]
    public GameObject planeRoom;
    public GameObject plane;
    public GameObject planeCamera;
    public GameObject MosuseFlightRig;
    public GameObject MouseFlightHud;
    public GameObject backCamera;
    public PlaneLogic planeLogic;
    public AirplaneGun airplaneGun;
    public PhotonView airplaneGunView;
    public PlaneHealth planeHealth;

    //private bool onPlane = false;
    [Space]
    [Header("Time Thresholds")]
    private float timeSinceEntered = 0f;
    private float timeThreshold = 0.1f;

    private bool entering;

    public void EnterPlane(GameObject player)
    {
        if (entering) return;

        PhotonView view = plane.GetComponent<PhotonView>();
        if (view == null)
        {
            Debug.LogError("No PhotonView found on the plane GameObject!");
            return;
        }

        StartCoroutine(EnterRoutine(player, view));
    }

    private IEnumerator EnterRoutine(GameObject player, PhotonView view)
    {
        planeHealth.ocupants.Add(player.GetComponent<PlayerHealth>());
        entering = true;

        if (!view.IsMine) view.RequestOwnership();
        if (!airplaneGunView.IsMine) airplaneGunView.RequestOwnership();

        float giveUpAt = Time.time + 2f;
        while (!(view.IsMine && airplaneGunView.IsMine))
        {
            if (Time.time > giveUpAt)
            {
                Debug.LogWarning("Could not get ownership of the plane.");
                entering = false;
                yield break;
            }
            yield return null;
        }

        MouseFlightHud.SetActive(true);
        MosuseFlightRig.SetActive(true);
        planeCamera.SetActive(true);
        backCamera.SetActive(false);

        planeLogic.enabled = true;
        plane.GetComponent<MFlight.Demo.Plane>().SetEnabledState(true);

        Rigidbody rb = plane.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = false;
        rb.linearDamping = 2f;
        rb.angularDamping = 5f;

        airplaneGun.enabled = true;

        entering = false;
        PhotonNetwork.Destroy(player);
    }
}
