using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class CasinoHubController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private PlayerController character;
    [SerializeField] private Transform merchant;
    [SerializeField] private Transform exit;
    [SerializeField] private Transform slotMachine;
    [SerializeField] private CasinoGameDefinition slotGame;
    [SerializeField] private MerchantCatalog catalog;
    [SerializeField] private string arenaScenePath;
    [SerializeField, Min(0.1f)] private float walkSpeed = 5f;
    [SerializeField, Min(0.1f)] private float interactionRadius = 1.65f;
    [SerializeField] private Vector2 walkBounds = new Vector2(8f, 4f);

    private InputAction move;
    private InputAction interact;
    private InputAction close;
    private RunSession run;
    private bool loading;
    private bool canShop;
    private bool canExit;
    private bool canGamble;
    private float revealEndsAt;
    private readonly System.Random random = new System.Random();

    public event Action Changed;
    public MerchantStock Stock { get; private set; }
    public bool ShopOpen { get; private set; }
    public bool SlotsOpen { get; private set; }
    public bool ModalOpen => ShopOpen || SlotsOpen;
    public bool Spinning { get; private set; }
    public CasinoRound LastRound { get; private set; }
    public CasinoGameDefinition SlotGame => slotGame;
    public bool NearSlots => canGamble;
    public bool CanSpin => !loading && SlotsOpen && !Spinning && HasRun && !RunComplete
        && slotGame != null && slotGame.TryValidate(out _, out _) && Balance >= slotGame.Stake;
    public bool HasRun => run != null;
    public bool RunComplete => HasRun && !run.HasNextArena;
    public int Balance => run?.Wallet.Balance ?? 0;
    public int NextArena => run != null ? run.ArenaIndex + 2 : 1;
    public bool NearMerchant => canShop;
    public bool NearExit => canExit;
    public bool CanControlPlayer => !loading && !ModalOpen;
    public bool CanUseWeapons => HasRun && CanControlPlayer;

    public Vector2 ClampPlayerPosition(Vector2 position) => new Vector2(
        Mathf.Clamp(position.x, -walkBounds.x, walkBounds.x), Mathf.Clamp(position.y, -walkBounds.y, walkBounds.y));

    private void Start()
    {
        if (character != null && run != null)
            character.PrepareForHub(run);
    }

    private void RefreshCharacter()
    {
        if (character != null && run != null)
            character.RefreshHubStats(run);
    }

    private void Awake()
    {
        run = RunSession.TakeIncomingCasino();
        if (run != null && run.HasNextArena)
            Stock = catalog.OpenStock(run);

        move = PlayerMovementInput.Create();
        interact = new InputAction("Interact", InputActionType.Button);
        interact.AddBinding("<Keyboard>/e");
        interact.AddBinding("<Gamepad>/buttonWest");
        close = new InputAction("Close Shop", InputActionType.Button);
        close.AddBinding("<Keyboard>/escape");
        close.AddBinding("<Gamepad>/buttonEast");
    }

    private void OnEnable()
    {
        move.Enable();
        interact.Enable();
        close.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
        interact.Disable();
        close.Disable();
    }

    private void OnDestroy()
    {
        move.Dispose();
        interact.Dispose();
        close.Dispose();
    }

    private void Update()
    {
        if (loading)
            return;

        if (Spinning && Time.unscaledTime >= revealEndsAt)
        {
            Spinning = false;
            Changed?.Invoke();
        }

        if (ModalOpen)
        {
            if (close.WasPressedThisFrame())
            {
                CloseShop();
                CloseSlots();
            }
            return;
        }

        if (character == null)
        {
            Vector2 direction = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            Vector2 position = ClampPlayerPosition((Vector2)player.position + direction * walkSpeed * Time.deltaTime);
            player.position = new Vector3(position.x, position.y, player.position.z);
        }

        bool nearMerchant = Stock != null && IsNearby(merchant);
        bool nearExit = !HasRun || IsNearby(exit);
        bool nearSlots = HasRun && !RunComplete && slotGame != null && IsNearby(slotMachine);
        if (canShop != nearMerchant || canExit != nearExit || canGamble != nearSlots)
        {
            canShop = nearMerchant;
            canExit = nearExit;
            canGamble = nearSlots;
            Changed?.Invoke();
        }

        if (interact.WasPressedThisFrame() && !TryOpenShop() && !TryOpenSlots())
            TryLeave();
    }

    public bool TryOpenShop()
    {
        if (loading || ModalOpen || Stock == null || !IsNearby(merchant))
            return false;

        ShopOpen = true;
        Changed?.Invoke();
        return true;
    }

    public void CloseShop()
    {
        if (!ShopOpen)
            return;

        ShopOpen = false;
        Changed?.Invoke();
    }

    public bool TryBuy(int index)
    {
        if (loading || !ShopOpen || !Stock.TryBuy(index))
            return false;

        RefreshCharacter();
        Changed?.Invoke();
        return true;
    }

    public bool TryLeave()
    {
        if (loading || ModalOpen || (HasRun && !IsNearby(exit)))
            return false;

        int buildIndex = HasRun ? run.ReturnArenaBuildIndex : SceneUtility.GetBuildIndexByScenePath(arenaScenePath);
        if (buildIndex < 0)
            return false;

        if (!HasRun || RunComplete)
            RunSession.End();
        else if (!run.PrepareNextArena())
            return false;

        loading = true;
        SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single);
        return true;
    }

    private bool IsNearby(Transform station)
    {
        return player != null && station != null
            && ((Vector2)(player.position - station.position)).sqrMagnitude <= interactionRadius * interactionRadius;
    }

    public bool TryOpenSlots()
    {
        if (loading || ModalOpen || !HasRun || RunComplete || slotGame == null || !IsNearby(slotMachine))
            return false;
        SlotsOpen = true;
        Changed?.Invoke();
        return true;
    }

    public void CloseSlots()
    {
        if (!SlotsOpen)
            return;
        SlotsOpen = false;
        Changed?.Invoke();
    }

    public bool TrySpin()
    {
        if (!CanSpin || !CasinoRound.TryAccept(run, slotGame, random, out CasinoRound round))
            return false;
        // Settlement and acceptance share the same call. Animation never owns an unpaid wager.
        round.TrySettle();
        RefreshCharacter();
        LastRound = round;
        Spinning = true;
        revealEndsAt = Time.unscaledTime + slotGame.RevealSeconds;
        Changed?.Invoke();
        return true;
    }

    public bool TryStopReels()
    {
        if (loading || !SlotsOpen || !Spinning)
            return false;
        Spinning = false;
        Changed?.Invoke();
        return true;
    }
}
