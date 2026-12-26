using System.Collections.Generic;
using TMPro;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour{

    [Header("Scripts")]
    [SerializeField] CameraHandling camHandling;

    [Header("UpperPanel")]
    [SerializeField] RectTransform upperPanel;
    [SerializeField] List<GameObject> upperPanelItems = new List<GameObject>();
    [SerializeField] float upperPanelOpenHeight;
    [SerializeField] float upperPanelClosedHeight;
    [SerializeField] float heightVariable;


    [Header("Activities Panel")]

    [SerializeField] RectTransform activitiesPanel;
    [SerializeField] RectTransform miniActivitiesPanel;
    [SerializeField] TMP_Text typeOfActivitiesText;
    float activitiesTextValue;
    enum CurrentActivity{
        personal,
        story, 
        robberies,
        activities,
        exploration,
        vehicles,
        ammunation,
        style,
        foodanddrink
    };
    [SerializeField] CurrentActivity currentActivity; 


    [SerializeField] float activitiesOpenWidth = 545f;
    [SerializeField] float activitiesCloseWidth;

    [SerializeField] float targetWidthVariable;
    [SerializeField] float widthVariable;

    [SerializeField] bool activitiesMenuOpen;
    [SerializeField] bool closeAble;

    [Header("Map UI")]
    [SerializeField] TMP_Text dimensionToggleText;
    [SerializeField] TMP_Text exitNCloseText;


    [Header("Colors")]
    [SerializeField] Color normalColor;
    [SerializeField] Color pinkColor;
    [SerializeField] Color whiteTransparentColor;
    [SerializeField] Color blackTransparentColor;
    [SerializeField] float colorVariable;

    void Start(){
        currentActivity = CurrentActivity.story;
    }


    void LateUpdate(){
        UpdateToggleDimensionText();
        UpdateExitText();

        if (activitiesMenuOpen) ShowBigActivitiesPanel();
        else HideBigActivitiesPanel();
    }

    // Bottom Right text
    void UpdateToggleDimensionText(){
        if (camHandling.isInThirdDimension()){
            dimensionToggleText.text = "2D VIEW";
        }else{
            dimensionToggleText.text = "3D VIEW";
        }
    }

    void UpdateExitText(){
        if(activitiesMenuOpen){
            exitNCloseText.text = "CLOSE MENU";
        }else{
            exitNCloseText.text = "EXIT";
        }
    }

    void ShowBigActivitiesPanel(){
        HideUpperPanel();

        miniActivitiesPanel.transform.GetComponent<Image>().enabled = false;

        widthVariable = Mathf.MoveTowards(widthVariable, 1, Time.deltaTime * 3f);
        targetWidthVariable = Mathf.Lerp(targetWidthVariable, activitiesOpenWidth, widthVariable);
        activitiesPanel.sizeDelta = new Vector2(targetWidthVariable, activitiesPanel.sizeDelta.y);

        // Fade in of text top left
        activitiesTextValue = Mathf.MoveTowards(activitiesTextValue, 1, Time.deltaTime * 10f);
        typeOfActivitiesText.color = Color.Lerp(whiteTransparentColor, normalColor, activitiesTextValue);

        // Text front left based on current activity
        if(currentActivity == CurrentActivity.foodanddrink) typeOfActivitiesText.text = "FOOD & DRINK";
        else if(currentActivity == CurrentActivity.ammunation) typeOfActivitiesText.text = "AMMU-NATIONS";
        else typeOfActivitiesText.text = currentActivity.ToString().ToUpper();
    }


    void HideBigActivitiesPanel(){
        ShowUpperPanel();

        miniActivitiesPanel.transform.GetComponent<Image>().enabled = true;

        widthVariable = Mathf.MoveTowards(widthVariable, 0, Time.deltaTime * 3f);
        targetWidthVariable = Mathf.Lerp(targetWidthVariable, activitiesCloseWidth, widthVariable);
        activitiesPanel.sizeDelta = new Vector2(targetWidthVariable, activitiesPanel.sizeDelta.y);

        // Fade out of text top left
        activitiesTextValue = Mathf.MoveTowards(activitiesTextValue, 0, Time.deltaTime * 10f);
        typeOfActivitiesText.color = Color.Lerp(whiteTransparentColor, normalColor, activitiesTextValue);
    }

    void HideUpperPanel(){
        colorVariable = Mathf.MoveTowards(colorVariable, 1, 10f * Time.deltaTime);
        heightVariable = Mathf.MoveTowards(heightVariable, 1, 10f * Time.deltaTime);

        foreach(GameObject item in upperPanelItems){
            if(item.GetComponent<Image>() != null){
                item.GetComponent<Image>().color = Color.Lerp(item.GetComponent<Image>().color, whiteTransparentColor, colorVariable);
            }else if(item.GetComponent<TMP_Text>() != null){
                item.GetComponent<TMP_Text>().color = Color.Lerp(item.GetComponent<TMP_Text>().color, whiteTransparentColor, colorVariable);
            }
        }

        float targetHeight = Mathf.Lerp(upperPanelOpenHeight, upperPanelClosedHeight, heightVariable);
        upperPanel.sizeDelta = new Vector2(upperPanel.sizeDelta.x, targetHeight);
    }

    void ShowUpperPanel(){
        colorVariable = Mathf.MoveTowards(colorVariable, 0, 10f * Time.deltaTime);
        heightVariable = Mathf.MoveTowards(heightVariable, 0, 10f * Time.deltaTime);
        
        foreach(GameObject item in upperPanelItems){
            if(item.GetComponent<Image>() != null){
                item.GetComponent<Image>().color = Color.Lerp(normalColor, whiteTransparentColor, colorVariable);
            }
            else if(item.GetComponent<TMP_Text>() != null){
                Color targetColor = (item.name == "MapText") ? pinkColor : normalColor;
                item.GetComponent<TMP_Text>().color = Color.Lerp(targetColor, whiteTransparentColor, colorVariable);
            }
        }

        float targetHeight = Mathf.Lerp(upperPanelOpenHeight, upperPanelClosedHeight, heightVariable);
        upperPanel.sizeDelta = new Vector2(upperPanel.sizeDelta.x, targetHeight);
    }

    public void closeMenu(){
        if (activitiesMenuOpen){
            activitiesMenuOpen = false;
        }
    }

    public void rightArrow(){
        if (!activitiesMenuOpen){
            activitiesMenuOpen = true;
            closeAble = false;
        }else if(activitiesMenuOpen && closeAble) closeAble = true;
        
    }

    public void leftArrow(){
        if(activitiesMenuOpen && closeAble) activitiesMenuOpen = false;
        else if(activitiesMenuOpen && !closeAble) closeAble = true;
    }

    public void upArrow(){
        if (activitiesMenuOpen && closeAble){
            int currentActivityIndex = (int) currentActivity;
            if(currentActivityIndex != 0){
                currentActivity = (CurrentActivity)currentActivityIndex - 1;
            }
        }
    }

    public void downArrow(){
        if (activitiesMenuOpen && closeAble){
            int currentActivityIndex = (int)currentActivity;
            if (currentActivityIndex != 8){
                currentActivity = (CurrentActivity)currentActivityIndex + 1;
            }
        }
    }
}
