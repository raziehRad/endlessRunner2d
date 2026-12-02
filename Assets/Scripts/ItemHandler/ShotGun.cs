using System;
using DefaultNamespace;
using System.Collections.Generic;
using UnityEngine;


public class ShotGun : Weapon
{
    [SerializeField] private int speed;
    [SerializeField] private GameObject _bolletPrefab;
    [SerializeField] private Transform _instancePosition;
    private const int MaxRetainedBullets = 16;
    private readonly Queue<Bullet> inactiveBullets = new();
    private Action<Bullet> returnBullet;

    private void Awake() => returnBullet = ReturnBullet;
   


    public void FireButton()
    {
        Fire();
    }
    public override void Fire()
    {
        if (HUDGameMenu.State != HUDGameMenu.RunState.Running)
            return;

        Bullet bullet = inactiveBullets.Count > 0
            ? inactiveBullets.Dequeue()
            : Instantiate(_bolletPrefab, _instancePosition.position, Quaternion.identity, transform).GetComponent<Bullet>();
        bullet.Launch(_instancePosition.position, Quaternion.Euler(0, 0, 90f), speed, Damage, returnBullet);
        AudioManager.instance?.Play(SoundType.gun);
    }

    private void ReturnBullet(Bullet bullet)
    {
        if (inactiveBullets.Count >= MaxRetainedBullets)
        {
            Destroy(bullet.gameObject);
            return;
        }

        bullet.gameObject.SetActive(false);
        inactiveBullets.Enqueue(bullet);
    }

    public override void TakeDamage(IDamageable target)
    {
        target.TakeDamage(Damage);
    }
}
