using UnityEngine;

namespace OxideOld
{
    public sealed class ResourceNode : MonoBehaviour
    {
        [SerializeField] private string resourceId = "wood";
        [SerializeField, Min(1)] private int remaining = 5;
        [SerializeField, Min(1)] private int amountPerHit = 1;

        public string ResourceId => resourceId;
        public int Remaining => remaining;

        public int Gather()
        {
            if (remaining <= 0) return 0;
            int amount = Mathf.Min(amountPerHit, remaining);
            remaining -= amount;
            if (remaining == 0) gameObject.SetActive(false);
            return amount;
        }
    }
}
