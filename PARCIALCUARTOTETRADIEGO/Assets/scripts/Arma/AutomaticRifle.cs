using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutomaticRifle : Weapon
{
    private RayCotsco shooter;

    private void Awake()
    {
        shooter = GetComponent<RayCotsco>();
    }

    public override void Shoot()
    {
        shooter.TryShoot();
    }
}
