using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObtainedRewardsPanelView : MonoBehaviour
{

    [SerializeField] RewardRowView[] rewRows;

    Dictionary<RewardType, int> rewardToRowMap;
    Dictionary<RewardType, Sprite> iconMap;

    [SerializeField] Sprite coinIcon, cashIcon, pointsIcon, chestIcon, itemIcon;

    private void Awake()
    {
        rewardToRowMap = new();

        iconMap = new();
        
        iconMap[RewardType.Coin] = coinIcon;
        iconMap[RewardType.Cash] = cashIcon;
        iconMap[RewardType.Points] = pointsIcon;
        iconMap[RewardType.Item] = itemIcon;
        iconMap[RewardType.Chest] = chestIcon;
    }
    

    public void OnNewRewardObtained(RewardType rewType , int newTotal)
    {
        if (rewardToRowMap.ContainsKey(rewType))
        {
            int rowIndex = rewardToRowMap[rewType];

            rewRows[rowIndex].UpdateAmount(newTotal);
            return;
        }

        else
        {
            for(int i=0; i < rewRows.Length; i++)
            {
                if (rewRows[i].isEmpty)
                {
                    Sprite icon = iconMap[rewType];

                    rewRows[i].Show(rewType, icon, newTotal);

                    rewardToRowMap[rewType] = i;
                    return;
                }
            }
            //Debug.Log("No empty rows left!  (impossible)");
        }
    }

    public void ClearAllRows()
    {
        rewardToRowMap.Clear();

        foreach (RewardRowView row in rewRows)
        {
            row.Clear();
        }
    }
}
