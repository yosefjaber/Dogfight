using Photon.Pun;
using UnityEngine;

public abstract class Health : MonoBehaviour
{
    public PhotonView photonView;
    [SerializeField] protected float maxHealth = 100f;
    protected float health;


    protected virtual void Awake() => health = maxHealth;

    protected virtual void Start()
    {
        int healthLayerInt = LayerMask.NameToLayer("Health");
        gameObject.layer = healthLayerInt;
    }

    // Can be called if another player wants to know the health of another player
    [PunRPC]
    void ShowHealth(int value) => health = value;

    [PunRPC]
    public virtual void TakeDamage(int damage, PhotonMessageInfo info)
    {
        if (!GetComponent<PhotonView>().IsMine) return; // If the health script is not yours dont take damage

        health -= damage;
        Debug.LogWarning(health);
        OnDamaged(info);
    }


    protected virtual void OnDamaged(PhotonMessageInfo info) { }   // optional hook, empty by default
    protected abstract void Die(PhotonMessageInfo info);                       // every subclass MUST implement this
    public abstract void ConfirmKill();
}
