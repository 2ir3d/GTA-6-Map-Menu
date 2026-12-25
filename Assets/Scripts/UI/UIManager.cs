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



    [SerializeField] float activitiesOpenWidth = 545f;
    [SerializeField] float activitiesCloseWidth;

    [SerializeField] float targetWidthVariable;
    [SerializeField] float widthVariable;

    [SerializeField] bool activitiesMenuOpen;
    bool closeAble = true; // Sollte nh methode werden und fürs testen erstmal noch true bevor wir die missionen und activitäten hinzufügen

    [Header("Map UI")]
    [SerializeField] TMP_Text dimensionToggleText;




    [Header("Colors")]
    [SerializeField] Color normalColor;
    [SerializeField] Color pinkColor;
    [SerializeField] Color whiteTransparentColor;
    [SerializeField] Color blackTransparentColor;
    [SerializeField] float colorVariable;


    void LateUpdate(){
        UpdateToggleDimensionText();

        if(activitiesMenuOpen) ShowBigActivitiesPanel();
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

    void ShowBigActivitiesPanel(){
        HideUpperPanel();

        miniActivitiesPanel.transform.GetComponent<Image>().enabled = false;

        if(widthVariable <= 1) widthVariable = Mathf.MoveTowards(widthVariable, 1, Time.deltaTime * 3f);
        targetWidthVariable = Mathf.Lerp(targetWidthVariable, activitiesOpenWidth, widthVariable);
        activitiesPanel.sizeDelta = new Vector2(targetWidthVariable, activitiesPanel.sizeDelta.y);
    }


    void HideBigActivitiesPanel(){
        ShowUpperPanel();

        miniActivitiesPanel.transform.GetComponent<Image>().enabled = true;

        if (widthVariable >= 0) widthVariable = Mathf.MoveTowards(widthVariable, 0, Time.deltaTime * 3f);
        targetWidthVariable = Mathf.Lerp(targetWidthVariable, activitiesCloseWidth, widthVariable);
        activitiesPanel.sizeDelta = new Vector2(targetWidthVariable, activitiesPanel.sizeDelta.y);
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

    public void rightArrow(){
        if (!activitiesMenuOpen){
            activitiesMenuOpen = true;
        }
    }

    public void leftArrow(){
        if (activitiesMenuOpen && closeAble){
            activitiesMenuOpen = false;
        }
    }

}
