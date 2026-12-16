using Photon.Pun;
using UnityEngine;

public class AirplaneBulletLogic : MonoBehaviour
{
    Rigidbody rb;
    AirplaneGun gun;
    int id;
    bool isAuthority;

    public void Init(Vector3 velocity, bool authority, AirplaneGun gun, int id)
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = velocity;

        this.gun = gun;
        this.id = id;
        isAuthority = authority;

        // Remote bullets are visual only: no collider, so they never decide anything
        if (!authority) GetComponent<Collider>().enabled = false;

        Debug.LogWarning($"Bullet {id} authority={authority} collider enabled={GetComponent<Collider>().enabled}");
        Collider col = GetComponent<Collider>();
        Debug.LogWarning($"isTrigger={col.isTrigger} kinematic={rb.isKinematic} layer={LayerMask.LayerToName(gameObject.layer)} speed={velocity.magnitude}");

        Destroy(gameObject, 5f);
    }

    void OnCollisionEnter(Collision c)
    {
        Debug.LogWarning($"Bullet hit {c.collider.name}");
        if (!isAuthority) return;

        // apply damage here (your Health RPC to view.Controller)
        gun.reportHit(id, c.GetContact(0).point);
        Destroy(gameObject);
    }
}
