using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public static class DamageUtility
{
    static readonly Collider[] buffer = new Collider[256];
    static readonly HashSet<Health> alreadyHit = new HashSet<Health>();
    static readonly int healthLayerBitMask = 1 << LayerMask.NameToLayer("Health");

    public static void CalculateExplosionDamage(Vector3 position, float radius, int damage)
    {
        alreadyHit.Clear();
        int count = Physics.OverlapSphereNonAlloc(position, radius, buffer, healthLayerBitMask);
        Debug.LogWarning("It was called" + count);

        for (int i = 0; i < count; i++)
        {
            Health health = buffer[i].GetComponentInParent<Health>();
            Debug.LogWarning(buffer[i]);
            Debug.LogWarning(health);
            if (health == null || !alreadyHit.Add(health)) continue;

            PhotonView view = health.GetComponent<PhotonView>();
            view.RPC("TakeDamage", view.Controller, damage);
        }
    }   
}