using UnityEngine;
using Photon.Pun;

public class BombLogic : MonoBehaviour
{
    public Transform bombShoot;
    public GameObject bomb;
    public Rigidbody planeRb;
    public PhotonView planeView;

    public void dropBomb()
    {
        if (!planeView.IsMine) return;

        object[] data = { planeView.ViewID };
        GameObject b = PhotonNetwork.Instantiate(bomb.name, bombShoot.position, planeRb.rotation * Quaternion.Euler(90, 0, 0), 0, data);

        b.GetComponent<Rigidbody>().linearVelocity = planeRb.linearVelocity;
    }
}
