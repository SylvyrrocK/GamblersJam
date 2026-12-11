using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CasinoHubView : MonoBehaviour
{
    [Serializable]
    private sealed class OfferRow
    {
        public GameObject root;
        public TMP_Text title;
        public TMP_Text details;
        public TMP_Text priceLabel;
        public Button buy;
    }

    [SerializeField] private CasinoHubController hub;
    [SerializeField] private TMP_Text cashText;
    [SerializeField] private TMP_Text shopCashText;
    [SerializeField] private TMP_Text prompt;
    [SerializeField] private GameObject shop;
    [SerializeField] private Button openShop;
    [SerializeField] private Button leave;
    [SerializeField] private TMP_Text leaveLabel;
    [SerializeField] private Button closeShop;
    [SerializeField] private OfferRow[] rows;

    private void Awake()
    {
        openShop.onClick.AddListener(() => hub.TryOpenShop());
        leave.onClick.AddListener(() => hub.TryLeave());
        closeShop.onClick.AddListener(hub.CloseShop);
        for (int i = 0; i < rows.Length; i++)
        {
            int offerIndex = i;
            rows[i].buy.onClick.AddListener(() => hub.TryBuy(offerIndex));
        }
    }

    private void OnEnable() => hub.Changed += Refresh;
    private void OnDisable() => hub.Changed -= Refresh;
    private void Start() => Refresh();

    private void Refresh()
    {
        cashText.text = "$" + hub.Balance + (hub.RunComplete ? "     /     RUN COMPLETE" : "     /     NEXT ARENA " + hub.NextArena);
        shopCashText.text = "$" + hub.Balance;
        shop.SetActive(hub.ShopOpen);
        openShop.gameObject.SetActive(hub.NearMerchant && !hub.ModalOpen);
        leave.gameObject.SetActive((hub.NearExit || !hub.HasRun) && !hub.ModalOpen);
        leaveLabel.text = hub.RunComplete ? "RUN IT BACK" : hub.HasRun ? "ENTER ARENA" : "START NEW RUN";
        prompt.gameObject.SetActive(!hub.ModalOpen);
        prompt.text = !hub.HasRun ? "Start a run in the arena to visit the merchant."
            : hub.RunComplete ? (hub.NearExit ? "E  /  START A NEW RUN" : "WASD  /  WALK TO THE EXIT")
            : hub.NearMerchant ? "E  /  OPEN MERCHANT"
            : hub.NearSlots ? "E  /  PLAY OVERKILL SLOTS"
            : hub.NearExit ? "E  /  ENTER NEXT ARENA"
            : "WASD  /  WALK TO THE MERCHANT, SLOTS OR EXIT";

        MerchantStock stock = hub.Stock;
        for (int i = 0; i < rows.Length; i++)
        {
            OfferRow row = rows[i];
            bool present = stock != null && i < stock.Count;
            row.root.SetActive(present);
            if (!present)
                continue;

            MerchantOffer offer = stock.GetOffer(i);
            MerchantStock.OfferState state = stock.GetState(i);
            row.title.text = offer.Upgrade.DisplayName;
            row.details.text = offer.Upgrade.Rarity + "   /   " + offer.Upgrade.Description;
            row.buy.interactable = state == MerchantStock.OfferState.Available;
            row.priceLabel.text = state switch
            {
                MerchantStock.OfferState.Sold => "SOLD",
                MerchantStock.OfferState.MaxStacks => "MAXED",
                MerchantStock.OfferState.Available => "BUY  $" + offer.Price,
                _ => "$" + offer.Price
            };
        }
    }
}
