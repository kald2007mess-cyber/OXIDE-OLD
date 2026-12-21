using UnityEngine;

namespace OxideOld
{
    public sealed class SurvivalStats : MonoBehaviour
    {
        [Header("Vitals")]
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField, Min(1f)] private float maxHunger = 100f;
        [SerializeField, Min(1f)] private float maxThirst = 100f;
        [SerializeField, Min(0f)] private float hungerDrainPerMinute = 1.5f;
        [SerializeField, Min(0f)] private float thirstDrainPerMinute = 2.2f;

        public float Health { get; private set; }
        public float Hunger { get; private set; }
        public float Thirst { get; private set; }

        private void Awake()
        {
            Health = maxHealth;
            Hunger = maxHunger;
            Thirst = maxThirst;
        }

        private void Update()
        {
            float minuteScale = Time.deltaTime / 60f;
            Hunger = Mathf.Max(0f, Hunger - hungerDrainPerMinute * minuteScale);
            Thirst = Mathf.Max(0f, Thirst - thirstDrainPerMinute * minuteScale);

            if (Hunger <= 0f || Thirst <= 0f)
                Health = Mathf.Max(0f, Health - 2f * Time.deltaTime);
        }

        public void TakeDamage(float amount)
        {
            if (amount > 0f) Health = Mathf.Max(0f, Health - amount);
        }

        public void RestoreHealth(float amount) =>
            Health = Mathf.Clamp(Health + Mathf.Max(0f, amount), 0f, maxHealth);

        public void ConsumeFood(float hunger, float health = 0f)
        {
            Hunger = Mathf.Clamp(Hunger + Mathf.Max(0f, hunger), 0f, maxHunger);
            RestoreHealth(health);
        }

        public void Drink(float thirst) =>
            Thirst = Mathf.Clamp(Thirst + Mathf.Max(0f, thirst), 0f, maxThirst);
    }
}
