
using UnityEngine;

// Handles the behavior of a flying enemy that can damage the player
// and be defeated by taking enough damage.
public class FlyingDamage : Enemy
{
    private float currentHealth;
    private bool contactedPlayer;
    [SerializeField] private ParticleSystem _deathFX;
    private void OnEnable()
    {
        contactedPlayer = false;
        currentHealth = Data != null ? Data.health : 0f;
    }

    public override void Attack(Player player)
    {
        base.Attack(player);
    }

    public override void TakeDamage(int damage)
    {
        if (contactedPlayer || currentHealth <= 0 || damage <= 0 || HUDGameMenu.State != HUDGameMenu.RunState.Running)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            int reward = Data.score;
            Vector3 position = transform.position;
            gameObject.SetActive(false);
            GameEvents.OnScoreChanged?.Invoke(reward);

            // Spawn death effect independently from the enemy
            if (_deathFX != null)
            {
                ParticleSystem deathEffect = Instantiate(_deathFX, position, Quaternion.identity);
                deathEffect.Play();
                var main = deathEffect.main;
                Destroy(deathEffect.gameObject, main.duration + main.startLifetime.constantMax);
            }
            if (AudioManager.instance != null)
                AudioManager.instance.Play(SoundType.enemyDie);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Attack the player when the flying enemy collides with them.
        if (!contactedPlayer && HUDGameMenu.State == HUDGameMenu.RunState.Running && currentHealth > 0 &&
            other.CompareTag("Player") && other.TryGetComponent(out Player player))
        {
            contactedPlayer = true;
            gameObject.SetActive(false);
            Attack(player);
        }
    }
}
