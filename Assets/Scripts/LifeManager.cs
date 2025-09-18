using System;
using UnityEngine;

public class LifeManager : MonoBehaviour
{
    [Header("Life components")]
    [SerializeField] private int maxHP;
    [SerializeField] private int currentHP = 10;

    [Header("Other Components")]
    [SerializeField] private GameManager gameManager;

    public static Action<HealScript, LifeManager> OnHandleHealthObject;

    public static event Action<HealModifier, LifeManager> OnHealModifier;

    public static event Action OnChangeHealth;

    public void HandleLife(GameObject lifeObject)
    {
        if (lifeObject.TryGetComponent<HealModifier>(out HealModifier healthScript))
        {
            OnHealModifier?.Invoke(healthScript, this);
        }
    }

    public void ChangeLife(int modifier)
    {
        OnChangeHealth?.Invoke();

        currentHP = Mathf.Clamp(currentHP + modifier, 0, maxHP);
    }
}
