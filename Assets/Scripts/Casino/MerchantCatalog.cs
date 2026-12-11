using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "House of Overkill/Merchant Catalog")]
public sealed class MerchantCatalog : ScriptableObject
{
    [SerializeField] private MerchantOffer[] statOffers = Array.Empty<MerchantOffer>();
    [SerializeField] private MerchantOffer weaponOffer;

    public MerchantStock OpenStock(RunSession run)
    {
        var choices = new List<MerchantOffer>();
        var seen = new HashSet<UpgradeDefinition> { weaponOffer?.Upgrade };
        foreach (MerchantOffer offer in statOffers)
            if (offer?.Upgrade != null && seen.Add(offer.Upgrade))
                choices.Add(offer);

        var stock = new MerchantStock(run);
        for (int i = 0; i < 3 && choices.Count > 0; i++)
        {
            int index = UnityEngine.Random.Range(0, choices.Count);
            stock.AddOffer(choices[index]);
            choices.RemoveAt(index);
        }

        if (weaponOffer?.Upgrade != null)
            stock.AddOffer(weaponOffer);

        return stock;
    }
}

[Serializable]
public sealed class MerchantOffer
{
    [SerializeField] private UpgradeDefinition upgrade;
    [SerializeField, Min(1)] private int price = 25;

    public UpgradeDefinition Upgrade => upgrade;
    public int Price => Mathf.Max(1, price);
}

public sealed class MerchantStock
{
    public enum OfferState { Available, TooExpensive, MaxStacks, Sold }

    private readonly RunSession run;
    private readonly List<Listing> listings = new List<Listing>();

    private sealed class Listing
    {
        public MerchantOffer Offer { get; }
        public bool Sold { get; set; }

        public Listing(MerchantOffer offer)
        {
            Offer = offer;
        }
    }

    public int Count => listings.Count;

    internal MerchantStock(RunSession run)
    {
        this.run = run;
    }

    internal void AddOffer(MerchantOffer offer)
    {
        listings.Add(new Listing(offer));
    }

    public MerchantOffer GetOffer(int index) => listings[index].Offer;

    public OfferState GetState(int index)
    {
        Listing listing = listings[index];
        if (listing.Sold)
            return OfferState.Sold;
        if (!run.Rewards.CanGrantUpgrade(listing, listing.Offer.Upgrade))
            return OfferState.MaxStacks;
        return run.Wallet.Balance >= listing.Offer.Price ? OfferState.Available : OfferState.TooExpensive;
    }

    public bool TryBuy(int index)
    {
        if (index < 0 || index >= Count || GetState(index) != OfferState.Available)
            return false;

        Listing listing = listings[index];
        if (!run.Rewards.TryPurchaseUpgrade(listing, listing.Offer.Upgrade, run.ArenaIndex + 1, listing.Offer.Price))
            return false;

        listing.Sold = true;
        return true;
    }
}
