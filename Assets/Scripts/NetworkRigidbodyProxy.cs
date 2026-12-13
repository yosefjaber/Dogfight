using UnityEngine;
using Photon.Pun;



public class NetworkRigidbodyProxy : MonoBehaviour
{

    Rigidbody rb;
    PhotonView view;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        view = GetComponentInParent<PhotonView>();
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
        //rb.interpolation = mine ? ownerInterpolation : RigidbodyInterpolation.None;
    }
}
