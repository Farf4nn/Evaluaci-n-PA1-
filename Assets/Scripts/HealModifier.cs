using UnityEngine;

public class HealModifier : MonoBehaviour
{
    public class HealthModifier : MonoBehaviour
    {
        [SerializeField] private int lifeModifier;
        [SerializeField] private bool destroyOnTouch;

        private void OnEnable()
        {
            LifeManager.OnHealModifier += CheckCollision;
        }

        private void OnDisable()
        {
            LifeManager.OnHealModifier -= CheckCollision;
        }

        private void CheckCollision(HealModifier healScript, LifeManager lifeManager)
        {
            if (healScript != this) return;

            lifeManager.ChangeLife(lifeModifier);

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }
}
