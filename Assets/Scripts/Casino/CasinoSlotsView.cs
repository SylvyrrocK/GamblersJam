using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class CasinoSlotsView : MonoBehaviour
{
    [SerializeField] private CasinoHubController hub;
    [SerializeField] private GameObject overlay;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text balance;
    [SerializeField] private TMP_Text reels;
    [SerializeField] private TMP_Text result;
    [SerializeField] private TMP_Text paytable;
    [SerializeField] private Button open;
    [SerializeField] private Button spin;
    [SerializeField] private TMP_Text spinLabel;
    [SerializeField] private Button close;
    private int lastFrame = -1;
    private bool wasOpen;
    private static readonly string[] SpinFrames = { "BAR  |  7  |  CHERRY", "7  |  CHERRY  |  BAR", "CHERRY  |  BAR  |  7" };

    private void OnEnable()
    {
        hub.Changed += Refresh;
        open.onClick.AddListener(Open);
        spin.onClick.AddListener(Spin);
        close.onClick.AddListener(hub.CloseSlots);
    }

    private void OnDisable()
    {
        hub.Changed -= Refresh;
        open.onClick.RemoveListener(Open);
        spin.onClick.RemoveListener(Spin);
        close.onClick.RemoveListener(hub.CloseSlots);
    }

    private void Start()
    {
        CasinoGameDefinition game = hub.SlotGame;
        if (game != null && game.TryValidate(out int total, out _))
        {
            title.text = game.DisplayName;
            var table = new StringBuilder("TOTAL RETURNS (stake included)\n");
            bool hasUpgradePool = false;
            for (int i = 0; i < game.OutcomeCount; i++)
            {
                var outcome = game.GetOutcome(i);
                hasUpgradePool |= outcome.UpgradeCount > 0;
                table.Append(outcome.DisplayName).Append("   $").Append(outcome.Payout)
                    .Append(outcome.UpgradeCount > 0 ? " + UPGRADE*" : "")
                    .Append("   /   ").Append((100f * outcome.Weight / total).ToString("0.#")).Append("%\n");
            }
            if (hasUpgradePool) table.Append("*One unowned upgrade; cash only when all are owned.");
            paytable.text = table.ToString();
        }
        Refresh();
    }

    private void Update()
    {
        if (!hub.SlotsOpen || !hub.Spinning)
            return;
        int frame = (int)(Time.unscaledTime * 10f) % SpinFrames.Length;
        if (frame == lastFrame)
            return;
        lastFrame = frame;
        reels.text = SpinFrames[frame];
    }

    private void Open() => hub.TryOpenSlots();
    private void Spin()
    {
        if (hub.Spinning) hub.TryStopReels();
        else hub.TrySpin();
    }

    private void Refresh()
    {
        bool opened = hub.SlotsOpen;
        overlay.SetActive(opened);
        open.gameObject.SetActive(hub.NearSlots && !hub.ModalOpen);
        balance.text = "$" + hub.Balance;
        spin.interactable = hub.Spinning || hub.CanSpin;
        spinLabel.text = hub.Spinning ? "STOP REELS" : "SPIN  $" + (hub.SlotGame != null ? hub.SlotGame.Stake : 0);
        if (hub.Spinning)
            result.text = "GOOD LUCK!";
        else if (hub.LastRound != null)
        {
            CasinoRound round = hub.LastRound;
            reels.text = round.Outcome.Reels;
            result.text = round.Outcome.DisplayName + "   /   RETURNED $" + round.Payout
                + "   /   NET " + (round.Payout >= round.Stake ? "+$" : "-$") + Mathf.Abs(round.Payout - round.Stake);
            if (round.Upgrade != null) result.text += "\nUPGRADE: " + round.Upgrade.DisplayName;
            else if (round.Outcome.UpgradeCount > 0) result.text += "\nAll jackpot upgrades owned: cash payout only.";
        }
        else
        {
            reels.text = "7  |  7  |  7";
            result.text = "BET $" + (hub.SlotGame != null ? hub.SlotGame.Stake : 0) + ". CHASE THE JACKPOT.";
        }
        if (!hub.Spinning && hub.SlotGame != null && hub.Balance < hub.SlotGame.Stake)
            result.text += "\nNot enough cash to spin. The arena exit is free.";

        if (opened && !wasOpen && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(spin.interactable ? spin.gameObject : close.gameObject);
        else if (!opened && wasOpen && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(open.gameObject.activeInHierarchy ? open.gameObject : null);
        wasOpen = opened;
    }
}
