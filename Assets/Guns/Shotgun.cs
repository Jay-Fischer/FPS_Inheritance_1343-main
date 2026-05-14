using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shotgun : Gun
{
    [SerializeField] Transform gunBarrelEndB;
    public override bool AttemptFire()
    {
        
        if (!base.AttemptFire())
            return false;

        var b = Instantiate(bulletPrefab, gunBarrelEnd.transform.position, gunBarrelEnd.rotation);
        b.GetComponent<Projectile>().Initialize(10, 100, 0.5f, 15, null);
        b = Instantiate(bulletPrefab, gunBarrelEndB.transform.position, gunBarrelEndB.rotation);
        b.GetComponent<Projectile>().Initialize(10, 100, 0.5f, 15, null);


        anim.SetTrigger("shoot");
        elapsed = 0;
        ammo -= 1;

        return true;
    }
}
