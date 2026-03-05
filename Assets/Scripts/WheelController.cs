using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using random = UnityEngine.Random;
using UnityEngine.UI;

public class WheelController : MonoBehaviour
{

    [Header("References")]

    [SerializeField] private WheelView wheelViewRef;
    [SerializeField] private ObtainedRewardsPanelView rewPanelRef;
    [SerializeField] private GameObject backgroundPanel;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private GameObject survivePanel;
    [SerializeField] private int numberOfSlices;

    [Header("Wheel Scriptable Objects")]

    [SerializeField] WheelDefinition bronzeWheel;
    [SerializeField] WheelDefinition silverWheel;
    [SerializeField] WheelDefinition goldWheel;
    private WheelDefinition activeWheel;

    [Header("Collections")]

    Dictionary<RewardType, int> obtainedRewards = new();
    [SerializeField] private WheelSlice[] displayedSlices;

    [Header("Buttons")]

    private Button spinButton;
    private Button deathPanelButton;
    private Button survivePanelButton;
    private Button exitButton;


    private int selectedSliceIndex;
    private int numberOfFullSpins;
    private int level = 1;
    public bool isSpinning;

    [SerializeField] private Color goldenColor;
    [SerializeField] private Color silverColor;
    [SerializeField] private Color bronzeColor;

    private void Awake()
    {
        spinButton.onClick.AddListener(GiveSpinCommand);
        exitButton.onClick.AddListener(OpenSurvivePanel);

    }

    private void OnValidate() 
    {
        spinButton = transform.Find("ui_button_spin").GetComponent<Button>();
        exitButton= transform.Find("ui_button_exit").GetComponent<Button>();

        //should get it like this because the buttons are inactive.
        deathPanelButton = deathPanel.GetComponentInChildren<Button>(true); 
        survivePanelButton = survivePanel.GetComponentInChildren<Button>(true);

    }

    private void OnEnable()
    {
        deathPanelButton.onClick.AddListener(StartGame);
        survivePanelButton.onClick.AddListener(StartGame);
    }

    private void OnDisable()
    {
        deathPanelButton.onClick.RemoveListener(StartGame);
        survivePanelButton.onClick.RemoveListener(StartGame);
    }

    private void Start()
    {
        StartGame();
    }

    private void StartGame()
    {
        level = 1;
        obtainedRewards.Clear();
        rewPanelRef.ClearAllRows();
        wheelViewRef.ResetWheelRotation();
        isSpinning = false;

        PrepareNextWheel(level);
        
        wheelViewRef.RenderWheel(activeWheel, displayedSlices);
        wheelViewRef.RenderTexts(level);

        backgroundPanel.SetActive(false);
        survivePanel.SetActive(false);
        deathPanel.SetActive(false);
        spinButton.gameObject.SetActive(true);
    }

    private void OpenDeathPanel()
    {

        backgroundPanel.SetActive(true);
        deathPanel.SetActive(true);
        
        deathPanelButton.onClick.AddListener(StartGame);
    }

    private void OpenSurvivePanel()
    {
        backgroundPanel.SetActive(true);
        survivePanel.SetActive(true);
       
        
    }
    

    private int GetRandomSlice()
    {
        Debug.Log($"[RANDOM SLICE] frame={Time.frameCount} idx(before)={selectedSliceIndex}");
        selectedSliceIndex = random.Range(0, numberOfSlices);
        //selectedSliceIndex = 1;
        Debug.Log($"[RANDOM SLICE] frame={Time.frameCount} idx(after)={selectedSliceIndex}");
        return selectedSliceIndex;
    }

    private int GetRandomFullSpins()
    {
        numberOfFullSpins = random.Range(6, 11);
        return numberOfFullSpins;
    }

    private float GetSpinningAngle()
    {
        return WheelMath.GetSpinAngle(GetRandomSlice() , GetRandomFullSpins(),  numberOfSlices , wheelViewRef.GetCurrentAngle());
    }

    public void GiveSpinCommand()
    {
        Debug.Log($"[GIVE SPIN CMD] frame={Time.frameCount} isSpinning={isSpinning}");
        if (!isSpinning)
        {
            isSpinning = true;
            spinButton.gameObject.SetActive(false);
            Debug.Log($"[SPIN START] SelectedIndex: {selectedSliceIndex}");
            wheelViewRef.Spin(GetSpinningAngle(), AfterSpin); 
        }
    }

    private void AfterSpin()
    {
       
        WheelSlice winningSlice= displayedSlices[selectedSliceIndex]; // the result of that spin

        

        if (winningSlice.kind == SliceKind.Bomb) // end of round
        {
            OpenDeathPanel();
            
        }

        else
        {
            obtainedRewards.TryGetValue(winningSlice.rewardType, out int current);
            obtainedRewards[winningSlice.rewardType] = current + winningSlice.amount;
            rewPanelRef.OnNewRewardObtained(winningSlice.rewardType, obtainedRewards[winningSlice.rewardType]);
            level += 1;

        }

        isSpinning = false;

        PrepareNextWheel(level);
        wheelViewRef.RenderWheel(activeWheel, displayedSlices);
        wheelViewRef.RenderTexts(level);

        spinButton.gameObject.SetActive(true);

        
    }

   private void PrepareNextWheel( int level)
    {
        activeWheel = SelectWheel(level);

        for(int i=0; i< displayedSlices.Length; i++)
        {
            WheelSlice templateSlice = activeWheel.slices[i];

            displayedSlices[i].kind = templateSlice.kind;

            if( templateSlice.kind != SliceKind.Bomb)
            {
                displayedSlices[i].kind = SliceKind.Reward;

                displayedSlices[i].rewardType = templateSlice.rewardType;

                displayedSlices[i].amount = templateSlice.amount + RewardProgressionHandler.GetValue(templateSlice.rewardType,level,activeWheel.wheelType);
            }

            else
            {
                displayedSlices[i].kind = SliceKind.Bomb;
            }

        }

    }
     

    private WheelDefinition SelectWheel(int level)
    {
        if ( level % 30 == 0 )
        {
            wheelViewRef.SetZoneTextColor(goldenColor);
            return goldWheel;
        }

        else if ( level %5 == 0)
        {
            wheelViewRef.SetZoneTextColor(silverColor);
            return silverWheel;

        }

        else
        {
            wheelViewRef.SetZoneTextColor(bronzeColor);
            return bronzeWheel;

        }
    }
}
