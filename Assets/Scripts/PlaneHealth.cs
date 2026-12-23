using Photon.Pun;
using UnityEngine;

public class PlaneHealth : Health
{
    public Transform FlamePoint;
    public EnterPlaneLogic enterPlaneLogic;
    public PlaneLogic planeLogic;
    private bool dead;
    
    protected virtual void OnDamaged(PhotonMessageInfo info)
    {
        // Object took faltal damage
        if (health <= 0)
        {
            Die(info);
        }
    }

    // Leave Plane and 
    protected override void Die(PhotonMessageInfo info)
    {
        planeLogic.ExitPilot();
    }

}
