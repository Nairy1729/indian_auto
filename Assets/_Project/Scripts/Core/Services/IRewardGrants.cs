namespace AutoSim.Core.Services
{
    /// <summary>
    /// Reward side of a placement. Economy implements this. Monetisation never references Economy.
    /// </summary>
    public interface IRewardGrants
    {
        void CreditRupees(int amount, string reason);
        void GrantFuelLitres(float litres, string reason);
        void SkipRepairWait();
    }
}
