// This script should be used to 

using UnityEngine;
using Photon.Pun;


public class NetworkRigidbodyProxy : MonoBehaviour
{

    Rigidbody rb;
    PhotonView view;
    RigidbodyInterpolation ownerInterpolation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        view = GetComponentInParent<PhotonView>();
        ownerInterpolation = rb.interpolation;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Apply();
    }

    public void Apply()
    {
        bool mine = view.IsMine;

        rb.isKinematic = mine ? false : true;
        rb.useGravity = mine;
        rb.interpolation = mine ? ownerInterpolation : RigidbodyInterpolation.None;
    }
}
