
using UnityEngine;

// Handles the behavior of a flying enemy that can damage the player
// and be defeated by taking enough damage.
public class FlyingDamage : Enemy
{
    private float currentHealth;
    [SerializeField] private ParticleSystem _deathFX;
    private void OnEnable()
    {
        currentHealth = Data.health;
    }

    public override void Attack(Player player)
    {
        base.Attack(player);
    }

    public override void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            GameEvents.OnScoreChanged?.Invoke(Data.score);

            // Spawn death effect independently from the enemy
            ParticleSystem deathEffect = Instantiate(
                _deathFX,
                transform.position,
                Quaternion.identity
            );

            deathEffect.Play();

            // Destroy the effect after its particles finish
            var main = deathEffect.main;
            Destroy(
                deathEffect.gameObject,
                main.duration + main.startLifetime.constantMax
            );
            AudioManager.instance.Play(SoundType.enemyDie);
            currentHealth = Data.health;
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Attack the player when the flying enemy collides with them.
        if (other.CompareTag("Player"))
        {
            Attack(other.transform.GetComponent<Player>());
            gameObject.SetActive(false);
        }
    }
}