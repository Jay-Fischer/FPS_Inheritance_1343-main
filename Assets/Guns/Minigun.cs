using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minigun : Gun
{
    [SerializeField] float windUp = 0;
    [SerializeField] GameObject gunBarrel;
    [SerializeField] Transform rotationPoint;
    float speed;
    public override bool AttemptFire()
    {
        if (windUp < 5)
        {
            windUp += 2 * Time.deltaTime;
            speed = windUp * 300;


            rotationPoint.transform.Rotate(speed * Time.deltaTime, 0, 0);


            Debug.Log("Speeding Up");
        }
        
        if (!base.AttemptFire())
            return false;
        
            
        if (windUp >= 3)
        {
            var b = Instantiate(bulletPrefab, gunBarrelEnd.transform.position, gunBarrelEnd.rotation);
            b.GetComponent<Projectile>().Initialize(5, 150, 2, 5, null);
            elapsed = 0;
            ammo -= 1;
        }
        

        anim.SetTrigger("shoot");        

        return true;
    }
    protected override void Update()
    {
        base.Update();
        if (windUp > 0)
        {
            Debug.Log("Slowing Down");
            windUp -= 1 * Time.deltaTime;
            speed = windUp * 300;
            rotationPoint.transform.Rotate(speed * Time.deltaTime, 0, 0);
            if (windUp < 0)
            {
                windUp = 0;
            }
        }
    }

    
}
