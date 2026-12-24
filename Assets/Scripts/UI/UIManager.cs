using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour{

    [Header("Scripts")]
    [SerializeField] CameraHandling camHandling;

    [Header("Map UI")]
    [SerializeField] TMP_Text dimensionToggleText;

    void LateUpdate(){
        UpdateToggleDimensionText();    
    }

    void UpdateToggleDimensionText(){
        if (camHandling.isInThirdDimension()){
            dimensionToggleText.text = "2D VIEW";
        }else{
            dimensionToggleText.text = "3D VIEW";
        }
    }

}
