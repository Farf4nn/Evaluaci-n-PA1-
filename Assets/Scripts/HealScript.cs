using UnityEngine;

public class HealScript : MonoBehaviour
{
    public abstract class HealthScript : MonoBehaviour
    {
        [SerializeField, Range(-10, 10)] protected int healthModifier = 1;

        protected virtual void OnEnable()
        {
            LifeManager.OnHandleHealthObject += CheckCollision;
        }

        protected abstract void CheckCollision(HealScript script, LifeManager manager);

        protected virtual void OnDisable()
        {
            LifeManager.OnHandleHealthObject -= CheckCollision;
        }

        protected abstract void CheckCollision(HealthScript healthScript, LifeManager lifeManager);
    }
}
