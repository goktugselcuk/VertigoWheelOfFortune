using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RewardRowView : MonoBehaviour
{
    [SerializeField] private Image rewardIconRef;
    [SerializeField] private TMP_Text rewardAmountRef;

    public bool isEmpty{ get; private set; }
    public RewardType assignedRewardType{ get; private set; }
    

    public void Show(RewardType rewType, Sprite rewIcon, int rewAmount)
    {
        rewardIconRef.sprite = rewIcon;

        assignedRewardType = rewType;

        rewardAmountRef.text = "x"+rewAmount;

        isEmpty = false;

        gameObject.SetActive(true);
    }

    public void UpdateAmount(int rewAmount)
    {
        rewardAmountRef.text = "x" + rewAmount;
    }

    public void Clear()
    {
        rewardIconRef.sprite = null;

        rewardAmountRef.text = "";

        isEmpty = true;

        gameObject.SetActive(false);
    }
}

