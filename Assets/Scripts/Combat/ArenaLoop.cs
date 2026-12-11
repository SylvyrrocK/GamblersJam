using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class ArenaLoop : MonoBehaviour
{
    public enum RunState { Ready, Running, Won, Lost, Loading }

    [SerializeField] private PlayerController player;
    [SerializeField] private ArenaSpawner spawner;
    [SerializeField] private ArenaCampaign campaign;

    private InputAction startAction;
    private RunState state = RunState.Ready;
    private RunSession run;
    private readonly object clearRewardSource = new object();
    private UpgradeDefinition clearReward;
    private int defeated;
    private float returnCountdown;
    private bool returningAfterClear;
    private Health subscribedHealth;

    public RunState State => state;
    public bool IsRunning => state == RunState.Running;
    public bool CanMove => IsRunning || returningAfterClear;
    public bool CanAttack => CanMove;
    public int Cash => run?.Wallet.Balance ?? 0;
    public int Defeated => defeated;
    public float ReturnCountdown => returnCountdown;
    public int EnemyTarget => CurrentLevel?.EnemyCount ?? spawner.EnemyTarget;
    public int ArenaNumber => (run?.ArenaIndex ?? 0) + 1;
    private ArenaLevel CurrentLevel => campaign != null ? campaign.GetLevel(ArenaNumber - 1) : null;

    private void Awake()
    {
        startAction = new InputAction("Start or Restart", InputActionType.Button);
        startAction.AddBinding("<Keyboard>/space");
        startAction.AddBinding("<Keyboard>/enter");
        startAction.AddBinding("<Gamepad>/buttonSouth");
        run = RunSession.TakeIncoming(campaign);
    }

    private void OnEnable()
    {
        startAction.Enable();
        SubscribeToPlayer();
    }

    private void Start()
    {
        SubscribeToPlayer();
        if (run != null)
            player.PrepareForArena(run);
    }

    private void OnDisable()
    {
        startAction.Disable();
        if (subscribedHealth != null)
        {
            subscribedHealth.Damaged -= HandlePlayerDamage;
            subscribedHealth.Died -= HandlePlayerDeath;
            subscribedHealth = null;
        }
    }

    private void OnDestroy()
    {
        startAction.Dispose();
    }

    public void Configure(PlayerController playerController, ArenaSpawner arenaSpawner)
    {
        player = playerController;
        spawner = arenaSpawner;
    }

    private void SubscribeToPlayer()
    {
        if (subscribedHealth != null || player == null || player.Health == null)
            return;

        subscribedHealth = player.Health;
        subscribedHealth.Damaged += HandlePlayerDamage;
        subscribedHealth.Died += HandlePlayerDeath;
    }

    private void Update()
    {
        if (state == RunState.Won && returningAfterClear)
        {
            returnCountdown = Mathf.Max(0f, returnCountdown - Time.deltaTime);
            if (returnCountdown <= 0f)
            {
                returningAfterClear = false;
                LoadArena(true);
            }
            return;
        }

        if ((state == RunState.Ready || state == RunState.Won || state == RunState.Lost) && startAction.WasPressedThisFrame())
            StartRun();
    }

    public void StartRun()
    {
        if (state == RunState.Won && returningAfterClear)
            return;

        if (state == RunState.Won || state == RunState.Lost)
        {
            LoadArena(state == RunState.Won && run.HasNextArena);
            return;
        }

        if (state != RunState.Ready)
            return;

        run ??= RunSession.Begin(campaign);
        defeated = 0;
        player.PrepareForArena(run);
        run.RecordHealth(player.Health);
        spawner.ApplyLevel(CurrentLevel);
        state = RunState.Running;
        spawner.BeginSpawning();
    }

    private void LoadArena(bool advance)
    {
        int buildIndex = gameObject.scene.buildIndex;
        if (buildIndex < 0)
        {
            Debug.LogError("Add the Arena scene to the build scene list to enable progression.", this);
            return;
        }

        if (advance)
        {
            if (!string.IsNullOrEmpty(campaign.CasinoScenePath))
            {
                int casinoIndex = SceneUtility.GetBuildIndexByScenePath(campaign.CasinoScenePath);
                if (casinoIndex < 0)
                {
                    Debug.LogError("Add the campaign's casino scene to the build scene list.", this);
                    return;
                }

                if (!run.PrepareCasino(buildIndex))
                    return;

                buildIndex = casinoIndex;
            }
            else if (!run.PrepareNextArena())
            {
                return;
            }
        }
        else
        {
            RunSession.End();
        }

        state = RunState.Loading;
        SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single);
    }

    public void RegisterEnemyDefeated()
    {
        if (!IsRunning)
            return;

        defeated++;
        run.RecordDefeat();
        if (defeated >= EnemyTarget)
            FinishArena();
    }

    public bool TryCollectCash(object rewardSource, int amount)
    {
        return CanMove && run.Rewards.TryGrantCash(rewardSource, amount);
    }

    private void FinishArena()
    {
        state = RunState.Won;
        returningAfterClear = run.HasNextArena || !string.IsNullOrEmpty(campaign?.CasinoScenePath);
        returnCountdown = returningAfterClear ? 3f : 0f;
        UpgradeDefinition reward = CurrentLevel?.ClearUpgrade;
        if (run.HasNextArena && run.Rewards.TryGrantUpgrade(clearRewardSource, reward, run.ArenaIndex + 1))
            clearReward = reward;
    }

    private void HandlePlayerDamage(Health damagedHealth)
    {
        if (IsRunning)
            run.RecordHealth(damagedHealth);
    }

    private void HandlePlayerDeath(Health deadHealth)
    {
        if (IsRunning)
            state = RunState.Lost;
    }

    private void OnGUI()
    {
        GUI.color = new Color(0.055f, 0.045f, 0.09f, 0.91f);
        GUI.Box(new Rect(14f, 14f, 265f, 104f), GUIContent.none);
        GUI.color = new Color(1f, 0.82f, 0.38f);
        GUI.Label(new Rect(28f, 24f, 235f, 25f), "HOUSE OF OVERKILL  /  ARENA " + ArenaNumber);

        if (player != null && player.Health != null)
        {
            GUI.color = Color.white;
            GUI.Label(new Rect(28f, 53f, 235f, 22f), "HEALTH   " + player.Health.CurrentHealth + " / " + player.Health.MaximumHealth);
            GUI.Label(new Rect(28f, 78f, 235f, 22f), "$" + Cash + "       KILLS   " + defeated + " / " + EnemyTarget);
        }

        if (state == RunState.Running || state == RunState.Loading)
            return;

        if (returningAfterClear)
        {
            float bannerWidth = Mathf.Min(350f, Screen.width - 32f);
            Rect banner = new Rect((Screen.width - bannerWidth) * 0.5f, 18f, bannerWidth, 56f);
            GUI.Box(banner, GUIContent.none);
            var countdownStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 17,
                fontStyle = FontStyle.Bold
            };
            GUI.Label(banner, "GRAB CASH  /  RETURNING IN " + Mathf.CeilToInt(ReturnCountdown), countdownStyle);
            return;
        }

        bool continuing = state == RunState.Won && run.HasNextArena;
        float width = Mathf.Min(440f, Screen.width - 32f);
        const float height = 238f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.color = new Color(0.07f, 0.04f, 0.13f, 0.96f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = new Color(1f, 0.82f, 0.38f);
        GUIStyle title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.82f, 0.38f) } };
        string heading = state == RunState.Ready ? CurrentLevel?.Title ?? "HOUSE OF OVERKILL"
            : continuing ? "ARENA CLEARED" : state == RunState.Won ? "TABLE SMASHER!" : "BUSTED";
        GUI.Label(new Rect(panel.x + 20f, panel.y + 22f, width - 40f, 38f), heading, title);
        GUI.color = Color.white;
        GUIStyle message = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 15, wordWrap = true, normal = { textColor = Color.white } };
        string copy = state == RunState.Ready
            ? "Defeat " + EnemyTarget + " enemies and collect their cash. WASD to move. Aim and hold left mouse to attack. 1 / 2 / 3 switch weapons. R reloads the pistol."
            : "Run takedowns: " + run.TotalDefeated + "   |   Cash: $" + Cash;
        if (clearReward != null)
            copy += "\n" + clearReward.DisplayName + ": " + clearReward.Description;
        GUI.Label(new Rect(panel.x + 32f, panel.y + 70f, width - 64f, 75f), copy, message);
        GUI.color = Color.white;
        string action = continuing
            ? (string.IsNullOrEmpty(campaign.CasinoScenePath) ? "NEXT ARENA" : "TO THE CASINO")
            : state == RunState.Ready ? "DEAL ME IN" : "RUN IT BACK";
        if (GUI.Button(new Rect(panel.x + width * 0.25f, panel.y + height - 66f, width * 0.5f, 42f), action))
            StartRun();
        GUIStyle hint = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 11, normal = { textColor = new Color(0.73f, 0.69f, 0.81f) } };
        GUI.Label(new Rect(panel.x + 20f, panel.y + height - 22f, width - 40f, 18f), "SPACE / ENTER OR CLICK", hint);
    }
}
