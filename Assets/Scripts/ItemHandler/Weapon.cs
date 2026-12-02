using DefaultNamespace;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private ItemData data;

    [SerializeField] private SpriteRenderer gunImage;
    public ItemData Data => data;
    private bool isPowerUp;
    private int powerUpDamage;
    protected int Damage => Mathf.Max(data != null ? data.value : 0, isPowerUp ? powerUpDamage : 0);
    public virtual void Fire() { }

    public virtual void TakeDamage(IDamageable iDamageable)
    {
        iDamageable.TakeDamage(Damage);
    }

    public void SetPowerUp(ItemData itemData, bool enable)
    {
        if (enable && itemData == null)
            return;

        isPowerUp = enable;
        powerUpDamage = enable ? itemData.value : 0;
        if (gunImage != null)
            gunImage.sprite = enable ? itemData.icon : data != null ? data.icon : null;
    }
}
