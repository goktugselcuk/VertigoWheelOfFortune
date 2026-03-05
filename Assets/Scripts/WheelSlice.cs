public enum SliceKind
{
    Reward,
    Bomb
}

public enum RewardType
{
    Coin,
    Cash,
    Chest,
    Item,
    Points

}

[System.Serializable]
public class WheelSlice
{
    public SliceKind kind;

    public RewardType rewardType;

    public int amount; // amount must be >=0
}
