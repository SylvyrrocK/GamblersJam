public sealed class RunWallet
{
    public int Balance { get; private set; }
    public long TotalEarned { get; private set; }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || amount > Balance)
            return false;

        Balance -= amount;
        return true;
    }

    internal bool TryCredit(int amount)
    {
        if (amount <= 0 || amount > int.MaxValue - Balance)
            return false;

        Balance += amount;
        TotalEarned += amount;
        return true;
    }
}
