using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public sealed class PlayerController : MonoBehaviour
{
    public const float DefaultMoveSpeed = 2.3f * 0.9f;
    [SerializeField, Min(0.1f)] private float moveSpeed = DefaultMoveSpeed;

    private Rigidbody2D body;
    private Health health;
    [SerializeField] private WeaponController weapon;
    [SerializeField] private Camera aimCamera;
    [SerializeField] private ArenaLoop arenaLoop;
    [SerializeField] private CasinoHubController casinoHub;
    private InputAction moveAction;
    private InputAction aimAction;
    private InputAction fireAction;
    private InputAction reloadAction;
    private InputAction[] weaponActions;
    private Vector2 movement;
    private Vector2 aimDirection = Vector2.up;
    private float arenaMoveSpeed;
    private bool requireFireRelease;

    public Health Health => health;
    public Vector2 AimDirection => aimDirection;
    public float MoveSpeed => arenaMoveSpeed;
    private bool CanMove => casinoHub != null ? casinoHub.CanControlPlayer : arenaLoop != null && arenaLoop.CanMove;
    private bool CanAttack => casinoHub != null ? casinoHub.CanUseWeapons : arenaLoop != null && arenaLoop.CanAttack;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        arenaMoveSpeed = moveSpeed;

        moveAction = PlayerMovementInput.Create();

        aimAction = new InputAction("Aim", InputActionType.Value, expectedControlType: "Vector2");
        aimAction.AddBinding("<Pointer>/position");

        fireAction = new InputAction("Fire", InputActionType.Button);
        fireAction.AddBinding("<Mouse>/leftButton");
        fireAction.AddBinding("<Gamepad>/rightTrigger");
        reloadAction = new InputAction("Reload", InputActionType.Button);
        reloadAction.AddBinding("<Keyboard>/r");
        reloadAction.AddBinding("<Gamepad>/buttonWest");
        weaponActions = new InputAction[3];
        string[] directions = { "left", "up", "right" };
        for (int i = 0; i < weaponActions.Length; i++)
        {
            weaponActions[i] = new InputAction("Weapon " + (i + 1), InputActionType.Button);
            weaponActions[i].AddBinding("<Keyboard>/" + (i + 1));
            weaponActions[i].AddBinding("<Gamepad>/dpad/" + directions[i]);
        }
    }

    private void OnEnable()
    {
        moveAction.Enable();
        aimAction.Enable();
        fireAction.Enable();
        reloadAction.Enable();
        foreach (var action in weaponActions) action.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        aimAction.Disable();
        fireAction.Disable();
        reloadAction.Disable();
        foreach (var action in weaponActions) action.Disable();
    }

    private void OnDestroy()
    {
        moveAction.Dispose();
        aimAction.Dispose();
        fireAction.Dispose();
        reloadAction.Dispose();
        foreach (var action in weaponActions) action.Dispose();
    }

    public void Configure(WeaponController weaponController, Camera cameraForAim, ArenaLoop gameLoop, float speed)
    {
        weapon = weaponController;
        aimCamera = cameraForAim;
        arenaLoop = gameLoop;
        moveSpeed = Mathf.Max(0.1f, speed);
    }

    public void ResetPlayer()
    {
        health.ResetHealth();
        body.position = Vector2.zero;
        body.linearVelocity = Vector2.zero;
    }

    public void PrepareForArena(RunSession run)
    {
        ResetPlayer();
        ApplyPlayerStats(run, run.ArenaIndex);
        weapon.ApplyRunStats(run);
    }

    public void PrepareForHub(RunSession run)
    {
        int nextArena = run.HasNextArena ? run.ArenaIndex + 1 : run.ArenaIndex;
        ApplyPlayerStats(run, nextArena);
        weapon.ApplyRunStats(run, nextArena);
        run.RecordHealth(health);
    }

    public void RefreshHubStats(RunSession run)
    {
        ApplyPlayerStats(run, run.HasNextArena ? run.ArenaIndex + 1 : run.ArenaIndex);
        run.RecordHealth(health);
        weapon.RefreshStats();
    }

    private void ApplyPlayerStats(RunSession run, int arenaIndex)
    {
        int maxHealth = Mathf.Max(1, Mathf.RoundToInt(run.Rewards.ResolveStat(RunStat.MaxHealth, health.BaseMaximumHealth, arenaIndex)));
        int extraCapacity = Mathf.Max(0, maxHealth - run.MaximumHealth);
        int currentHealth = run.CurrentHealth.HasValue ? run.CurrentHealth.Value + extraCapacity : maxHealth;
        health.RestoreForArena(maxHealth, currentHealth);
        arenaMoveSpeed = Mathf.Max(0.1f, run.Rewards.ResolveStat(RunStat.MoveSpeed, moveSpeed, arenaIndex));
    }

    private void Update()
    {
        if (!CanMove)
        {
            movement = Vector2.zero;
            requireFireRelease = true;
            return;
        }

        movement = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        if (!CanAttack)
            return;
        if (!fireAction.IsPressed()) requireFireRelease = false;
        for (int i = 0; i < weaponActions.Length; i++)
            if (weaponActions[i].WasPressedThisFrame()) weapon.TryEquip(i);
        if (reloadAction.WasPressedThisFrame()) weapon.TryReload();
        Vector2 pointerScreen = aimAction.ReadValue<Vector2>();
        Vector3 pointerWorld = aimCamera.ScreenToWorldPoint(new Vector3(pointerScreen.x, pointerScreen.y, -aimCamera.transform.position.z));
        Vector2 toPointer = (Vector2)pointerWorld - body.position;
        if (toPointer.sqrMagnitude > 0.02f)
        {
            aimDirection = toPointer.normalized;
            transform.up = aimDirection;
        }

        if (fireAction.IsPressed() && !requireFireRelease)
            weapon.TryFire(body.position, aimDirection);
    }

    private void FixedUpdate()
    {
        if (CanMove)
        {
            Vector2 position = body.position + movement * arenaMoveSpeed * Time.fixedDeltaTime;
            if (casinoHub != null) position = casinoHub.ClampPlayerPosition(position);
            body.MovePosition(position);
        }
    }

    public void ReceiveContactDamage(int damage)
    {
        if (arenaLoop != null && arenaLoop.IsRunning)
            health.ApplyDamage(damage);
    }
}
