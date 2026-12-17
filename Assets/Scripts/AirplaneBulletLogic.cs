using UnityEngine;

public class AirplaneBulletLogic : MonoBehaviour
{
    public int airplaneGunBulletDamage = 25;
    public float explosionRadius = 1f;
    Rigidbody rb;
    CreatePlaneBullet createPlaneBullet;
    int id;
    bool isAuthority;

    public void Init(Vector3 velocity, bool authority, CreatePlaneBullet createPlaneBullet, int id)
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = velocity;

        this.createPlaneBullet = createPlaneBullet;
        this.id = id;
        isAuthority = authority;

        // Remote bullets are visual only: no collider, so they never decide anything
        if (!authority) GetComponent<Collider>().enabled = false;

        Destroy(gameObject, 5f);
    }

    void OnCollisionEnter(Collision c)
    {
        if (!isAuthority) return;

        // apply damage if there is a health script
        DamageUtility.CalculateExplosionDamage(c.GetContact(0).point, explosionRadius, airplaneGunBulletDamage);

        createPlaneBullet.reportHit(id, c.GetContact(0).point);
        Destroy(gameObject);
    }
}
