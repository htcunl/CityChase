using UnityEngine;
using UnityEngine.SceneManagement;

namespace CityChase
{
    public sealed class CityChaseGame : MonoBehaviour
    {
        public static CityChaseGame Instance { get; private set; }

        private PlayerCarController player;
        private PoliceCarAI police;
        private BankHeistObjective bank;
        private string message = "Ok tuslari ile kac, BANKA'ya gir, Space ile ates et.";
        private float messageUntil = 4f;
        private float startTime;
        private bool playerWon;
        private bool bankRobbed;

        public int GoldCount { get; private set; }
        public int Score { get; private set; }
        public float PlayerHealth { get; private set; } = 100f;
        public bool IsGameOver { get; private set; }
        public bool BankRobbed => bankRobbed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            startTime = Time.time;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void BindActors(PlayerCarController playerController, PoliceCarAI policeController, BankHeistObjective bankObjective)
        {
            player = playerController;
            police = policeController;
            bank = bankObjective;
        }

        public void HandlePoliceDefeated()
        {
            if (IsGameOver)
            {
                return;
            }

            if (bankRobbed)
            {
                playerWon = true;
                IsGameOver = true;
                ShowMessage("Banka soyuldu, polis durdu. Kazandin. R ile yeniden basla.");
                return;
            }

            ShowMessage("Polis durdu. Simdi final icin BANKA'ya gir.");
        }

        public void HandleBankRobbed(int rewardScore)
        {
            if (IsGameOver || bankRobbed)
            {
                return;
            }

            bankRobbed = true;
            Score += rewardScore;

            if (police != null && police.CurrentHealth <= 0)
            {
                playerWon = true;
                IsGameOver = true;
                ShowMessage("Banka soyuldu, polis durdu. Kazandin. R ile yeniden basla.");
                return;
            }

            ShowMessage("Banka soyuldu. Simdi polis arabasini durdur.");
        }

        public void AddGold(int amount)
        {
            GoldCount += amount;
            Score += amount * 100;
            ShowMessage("Altin toplandi.");
        }

        public void AddScore(int amount)
        {
            Score += amount;
        }

        public void DamagePlayer(float amount)
        {
            if (IsGameOver)
            {
                return;
            }

            PlayerHealth = Mathf.Max(0f, PlayerHealth - amount);
            if (PlayerHealth <= 0f)
            {
                IsGameOver = true;
                ShowMessage("Polis seni yakaladi. R ile yeniden basla.");
            }
        }

        public void ShowMessage(string value)
        {
            message = value;
            messageUntil = Time.time + 2.4f;
        }

        private void Update()
        {
            if (IsGameOver && Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        private void OnGUI()
        {
            GUI.color = Color.white;
            GUI.Box(new Rect(16f, 16f, 300f, 160f), "City Chase");

            string distanceText = police == null || player == null
                ? "-"
                : Mathf.RoundToInt(Vector3.Distance(player.transform.position, police.transform.position)).ToString();
            string bankDistanceText = bank == null || player == null
                ? "-"
                : Mathf.RoundToInt(Vector3.Distance(player.transform.position, bank.transform.position)).ToString();

            GUI.Label(new Rect(30f, 44f, 260f, 22f), $"Can: {Mathf.CeilToInt(PlayerHealth)}");
            GUI.Label(new Rect(30f, 64f, 260f, 22f), $"Altin: {GoldCount}    Skor: {Score}");
            GUI.Label(new Rect(30f, 84f, 260f, 22f), $"Polis Mesafesi: {distanceText} m");
            string policeHealth = police == null ? "-" : police.CurrentHealth + "/" + police.MaxHealth;
            GUI.Label(new Rect(30f, 104f, 280f, 22f), $"Polis Can: {policeHealth}");
            GUI.Label(new Rect(30f, 124f, 280f, 22f), $"Banka Mesafesi: {bankDistanceText} m");
            GUI.Label(new Rect(30f, 144f, 280f, 22f), $"Sure: {Time.time - startTime:0.0} sn");

            GUI.Box(new Rect(16f, 182f, 360f, 106f), "Kontroller");
            GUI.Label(new Rect(30f, 210f, 320f, 22f), "Ok tuslari: hareket");
            GUI.Label(new Rect(30f, 230f, 320f, 22f), "Space veya Right Ctrl: ates");
            GUI.Label(new Rect(30f, 250f, 320f, 22f), "Shift: sert fren");
            GUI.Label(new Rect(30f, 270f, 330f, 22f), bankRobbed ? "Son Hedef: Polisi durdur" : "Son Hedef: BANKA'ya gir");

            if (Time.time < messageUntil && !string.IsNullOrEmpty(message))
            {
                GUI.Box(new Rect(16f, 298f, 360f, 48f), message);
            }

            if (IsGameOver)
            {
                string endTitle = playerWon ? "Kazandin" : "Oyun Bitti";
                GUI.Box(new Rect(Screen.width * 0.5f - 160f, 28f, 320f, 60f), endTitle + "\nR ile yeniden basla");
            }
        }
    }
}
