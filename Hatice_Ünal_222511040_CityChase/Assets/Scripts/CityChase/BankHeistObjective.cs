using UnityEngine;

namespace CityChase
{
    [RequireComponent(typeof(Collider))]
    public sealed class BankHeistObjective : MonoBehaviour
    {
        [SerializeField] private int rewardScore = 500;

        public void Setup(int reward)
        {
            rewardScore = reward;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerCarController>() == null)
            {
                return;
            }

            CityChaseGame.Instance?.HandleBankRobbed(rewardScore);
        }
    }
}
