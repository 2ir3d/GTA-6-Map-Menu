using UnityEngine;

public class CameraHandling : MonoBehaviour{

    [SerializeField] Transform camTransform;


    [Header("Values")]
    [SerializeField] private float maxHeight;
    [SerializeField] private float maxCloseHeight;
    [SerializeField] private float maxthirdDimensionHeight;
    [SerializeField] private float minHeight;

    [SerializeField] private float maxAngle = 0;
    [SerializeField] private float minAngle = -80;

    enum cameraState
    {
        far,
        close,
        veryClose
    };
    [SerializeField] cameraState camState;
    [SerializeField] bool thirdDimensionOn;
    [SerializeField] bool thirdDimensionToggled;
    [SerializeField] bool isTransitioning;


    void Update(){
        // When low enough and thirdDimensionToggled on
        if (camState == cameraState.veryClose && thirdDimensionToggled){

            // Value between 0 -> 1
            float targetXRotationInvLerp = Mathf.InverseLerp(maxthirdDimensionHeight, minHeight, camTransform.localPosition.y);
            // Transitioning between the max and min angle depending on the height ratio (targetXRotationInvLerp) :)
            float targetXRotationValue = Mathf.Lerp(maxAngle, minAngle, targetXRotationInvLerp);

            // I could replace targetRotation with transform.localRotation, but looks prettier in code ig
            Quaternion targetRotation = Quaternion.Euler(targetXRotationValue, transform.eulerAngles.y, transform.eulerAngles.z);
            //transform.localRotation = targetRotation; // I guess I needed targetRotation anyways lol
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, 2.5f * Time.deltaTime);

            if (transform.localRotation.x > targetRotation.x - 0.1f) isTransitioning = true;
            else isTransitioning = false;

            thirdDimensionOn = true;
        }else{
            Quaternion topDownRotation = Quaternion.Euler(0, 0, 0);
            transform.localRotation = Quaternion.Lerp(transform.localRotation, topDownRotation, 2.5f * Time.deltaTime);

            if (transform.localRotation.x > topDownRotation.x - 0.1f) isTransitioning = true;
            else isTransitioning = false;

            thirdDimensionOn = false;
        }
    }

    public void adjustPosition(float input){

    }

    public void adjustHeight(float input){
        currentState();
        
        // R2 lower, L2 higher
        float targetHeight = camTransform.localPosition.y + (input * 10);
        targetHeight = Mathf.Clamp(targetHeight, minHeight, maxHeight);
        camTransform.position = new Vector3(camTransform.localPosition.x, targetHeight, transform.localPosition.z);

        // When low enough and thirdDimensionToggled on
        if (camState == cameraState.veryClose && thirdDimensionToggled && !isTransitioning){
            // Value between 0 -> 1
            float targetXRotationInvLerp = Mathf.InverseLerp(maxthirdDimensionHeight, minHeight, camTransform.localPosition.y);
            // Transitioning between the max and min angle depending on the height ratio (targetXRotationInvLerp) :)
            float targetXRotationValue = Mathf.Lerp(maxAngle, minAngle, targetXRotationInvLerp);

            // I could replace targetRotation with transform.localRotation, but looks prettier in code ig
            Quaternion targetRotation = Quaternion.Euler(targetXRotationValue, transform.eulerAngles.y, transform.eulerAngles.z);
            transform.localRotation = targetRotation;

            thirdDimensionOn = true;
        }
    }

    void currentState(){ // Checking currentState (maybe shouldn't update depending on input; could create bugs idk)
        if(camTransform.localPosition.y <= maxthirdDimensionHeight){
            camState = cameraState.veryClose;
        }else if(camTransform.localPosition.y <= maxCloseHeight){
            camState = cameraState.close;
        }else{
            camState = cameraState.far;
        }
    }

    public void rotateYCameraObjective(float input){
        // When 3D mode y rotation able
        if(thirdDimensionOn){
            // Logic here

        }
    }

    public void toggle3D(){
        if (thirdDimensionToggled) thirdDimensionToggled = false;
        else thirdDimensionToggled = true;
    }
}
