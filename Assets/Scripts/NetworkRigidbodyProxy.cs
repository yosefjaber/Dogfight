using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class NetworkRigidbodyProxy : MonoBehaviour, IOnPhotonViewControllerChange
{
    Rigidbody rb;
    PhotonView view;
    bool ownerGravity;
    RigidbodyInterpolation ownerInterpolation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        view = GetComponentInParent<PhotonView>();

        // Save the prefab's settings
        ownerGravity = rb.useGravity;
        ownerInterpolation = rb.interpolation;
    }

    void OnEnable() => view.AddCallbackTarget(this);
    void OnDisable() => view.RemoveCallbackTarget(this);
    void Start() => Apply();

    public void OnControllerChange(Player newController, Player previousController) => Apply();

    public void Apply()
    {
        bool mine = view.IsMine;

        rb.isKinematic = !mine;
        rb.useGravity = mine && ownerGravity;
        rb.interpolation = mine ? ownerInterpolation : RigidbodyInterpolation.None;

    }
}