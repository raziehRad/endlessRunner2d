
    using UnityEngine;

    public class Item : MonoBehaviour
    {
        [SerializeField] private ItemData data;
        public ItemData Data => data;
        private bool collected;

        private void OnEnable() => collected = false;

        // Handle item collection and trigger its effect
        public void Collect(Player player, Collider2D other=null)
        {
            if (collected || data == null || HUDGameMenu.State != HUDGameMenu.RunState.Running)
                return;

            collected = true;
            try
            {
                GameEvents.OnItemCollected?.Invoke(data, other);
                if (data.effect == ItemEffect.Jump && TryGetComponent(out Animator animator))
                    animator.CrossFade("jumpTable", 0.5f);
            }
            finally
            {
                GameEvents.OnReleaseItem?.Invoke(gameObject);
            }
        }
    }
