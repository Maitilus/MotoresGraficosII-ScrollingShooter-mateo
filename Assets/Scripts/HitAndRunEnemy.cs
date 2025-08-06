using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;


public class HitAndRunEnemyBehaviour : AbstractEnemies, IRecieveDamage
{
    private float LeftMaxPosition;
    private float RightMaxPosition;

    private bool NotMoving;
    [SerializeField] private int RNG;
    private bool CanFire;
    [SerializeField] private Transform ProjectileSpawn;
    [SerializeField] private GameObject ProjectilePrefab;
    [SerializeField] private LevelUpManager LevelUp;

    protected override void Start()
    {
        base.Start();
       
        CanFire = true;
        LevelUp = GameObject.Find("LevelUpManager").GetComponent<LevelUpManager>();

    }

    public void GetDamaged(float DamageRecieved)
    {
        CurrentHealth -= DamageRecieved;

        if (CurrentHealth <= 0)
        {
            LevelUp.EnemiesToLevelUp -= 1;
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (CanFire) { Fire(); }
    }


    #region Attacking

    private void Fire()
    {
        CanFire = false;
        Aim();
        Instantiate(ProjectilePrefab, ProjectileSpawn.transform.position, ProjectileSpawn.transform.rotation);

        Destroy(gameObject, 1f);
    }

    private void Aim()
    {
        transform.LookAt(player.transform.position);
    }


    #endregion
}
