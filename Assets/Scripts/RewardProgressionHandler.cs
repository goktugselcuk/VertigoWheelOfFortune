using System;

public static class RewardProgressionHandler
{ 
    // bronze/Silver per-level growth 
    private const int CoinPerLevel = 1;
    private const int CashPerLevel = 50;
    private const int PointsPerLevel = 1;
   

    
    // bigger growth every 30 levels
    private const int GoldCoinBoostPer30Levels = 20;
    private const int GoldCashBoostPer30Levels = 5000;
    private const int GoldPointsBoostPer30Levels = 10;
   
    

    
    // Returns the final value for the given reward at the given level.
    
    public static int GetValue(RewardType rewardType, int level, WheelType wheelType)
    {
        

        // Bronze & Silver share the same progression.
        bool isGold = wheelType == WheelType.Gold;

        int goldMilestone = (level - 1) / 30;



        // Base + perLevelGrowth
        int progressionBonus = rewardType switch
        {
            RewardType.Coin =>  (level - 1) * CoinPerLevel,
            RewardType.Cash =>  (level - 1) * CashPerLevel,
            RewardType.Points => (level - 1) * PointsPerLevel,
            RewardType.Item => 0,
            RewardType.Chest => 0,
            _ => throw new ArgumentOutOfRangeException(nameof(rewardType), rewardType, "Unknown reward type.")
        };

        // handle extra boost for gold wheel 
        if (isGold)
        {
            progressionBonus = rewardType switch
            {
                RewardType.Coin => goldMilestone* GoldCoinBoostPer30Levels,
                RewardType.Cash => goldMilestone * GoldCashBoostPer30Levels,
                RewardType.Points => goldMilestone * GoldPointsBoostPer30Levels,
                RewardType.Item => 0,
                RewardType.Chest => 5,
                _ => 0
            };
        }

        return progressionBonus;
    }

    
}
