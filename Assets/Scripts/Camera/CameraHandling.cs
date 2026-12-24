using UnityEngine;

public class CameraHandling : MonoBehaviour{

    [SerializeField] Transform camTransform;

    [Header("Values")]
    [SerializeField] private float maxHeight;               // Highest point the camera can go
    [SerializeField] private float maxCloseHeight;          // Maximum height of the "close" state before transitioning to "veryClose"
    [SerializeField] private float maxthirdDimensionHeight; // Maximum height of the "veryClose" state before transitioning to "close"
    [SerializeField] private float minHeight;               // Lowest point the camera can go

    [SerializeField] private float maxAngle = 0;            // Standard Top down rotation
    [SerializeField] private float minAngle = -80;          // Lowest angle the camera can take in the 3D View
    float xInput;
    float targetYRotation;

    enum cameraState
    {
        far,
        close,
        veryClose
    };

    [Header("Camera State")]
    [SerializeField] cameraState camState;
    [SerializeField] bool thirdDimensionOn;
    [SerializeField] bool thirdDimensionToggled;

    public void AdjustPosition(float verticalInput, float horizontalInput){ // Moves the camera on the x,y axis depending on the input 
        // Depending on the rotation of this object you go forward and to the side if you are able to understand this masterpiece :3
        Quaternion direction = Quaternion.Euler(0, transform.eulerAngles.y, 0);
        Vector3 targetPosition = transform.localPosition;

        float heightMultiplicator = Mathf.InverseLerp(minHeight, maxHeight, camTransform.position.y) * 10 + 5;

        targetPosition += direction * new Vector3(horizontalInput * heightMultiplicator, 0, verticalInput * heightMultiplicator);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, 2.5f * Time.deltaTime);

        // If this I wouldn't have found out how to fix the position of the camera bug with this line I would've lost my shit tbh
        camTransform.localPosition = new Vector3(0, camTransform.localPosition.y, 0);
    }
    
    public void AdjustHeight(float input){ // Moves the camera on the y axis depending on the input and handles the rotation and also toggling behaviour
        ChangeCurrentState();

        // R2 lower, L2 higher
        float targetHeight = camTransform.localPosition.y + input;
        targetHeight = Mathf.Clamp(targetHeight, minHeight, maxHeight);
        camTransform.localPosition = new Vector3(camTransform.localPosition.x, targetHeight, transform.localPosition.z);

        Quaternion endRotation;
        // When low enough and thirdDimensionToggled on
        if (ThirdDimensionEnabled()){
            // Value between 0 -> 1
            float targetXRotationInvLerp = Mathf.InverseLerp(maxthirdDimensionHeight, minHeight, camTransform.localPosition.y);
            // Transitioning between the max and min angle depending on the height ratio (targetXRotationInvLerp) :)
            float targetXRotationValue = Mathf.Lerp(maxAngle, minAngle, targetXRotationInvLerp);
            targetXRotationValue = Mathf.Clamp(targetXRotationValue + xInput, minAngle - 5, maxAngle);

            // I could replace targetRotation with transform.localRotation, but looks prettier in code ig (this comment actually doesn't make any sense logically anymore idk what I was on)
            Quaternion targetRotation = Quaternion.Euler(targetXRotationValue, targetYRotation, 0);
            endRotation = Quaternion.Lerp(transform.localRotation, targetRotation, 2.5f * Time.deltaTime);

            thirdDimensionOn = true;
        }else{
            Quaternion topDownRotation = Quaternion.Euler(0, 0, 0);
            endRotation = Quaternion.Lerp(transform.localRotation, topDownRotation, 2.5f * Time.deltaTime);

            // return to standard y rotation when toggling back
            targetYRotation = 0;

            thirdDimensionOn = false;
        }

        //Applying all the rotation values gathered in the end :)
        transform.rotation = Quaternion.Euler(endRotation.eulerAngles.x, endRotation.eulerAngles.y, 0);
    }

    bool ThirdDimensionEnabled(){ // method just for cleaning up if statement
        return camState == cameraState.veryClose && thirdDimensionToggled;
    }

    void ChangeCurrentState(){ // Checking changeCurrentState (maybe shouldn't update depending on input; could create bugs idk; Tested it, currently no bugs occuring, so it can stay; Alright, it should not cause ANY issues now)
        if(camTransform.localPosition.y <= maxthirdDimensionHeight){
            camState = cameraState.veryClose;
        }else if(camTransform.localPosition.y <= maxCloseHeight){
            camState = cameraState.close;
        }else{
            camState = cameraState.far;
        }
    }

    public void RotateYCameraObjective(float input){ // Rotates the camera along the y axis depending on the input
        // When 3D mode y rotation able
        if(thirdDimensionOn){
            targetYRotation += input;
        }
    }

    public void RotateXCameraObjective(float input){ // Rotates the camera along the x axis depending on the input
        if (thirdDimensionOn){
            if(input > 0.1f){ // 0.25f is the input deadzone of the controller
                xInput = Mathf.Lerp(0, 20, input);
                Debug.Log(xInput);
            }
            else if(input < -0.1f){
                xInput = Mathf.Lerp(0, -20, -input);
                Debug.Log(xInput);
            }
            else{
                xInput = 0;
            }
        }
    }

    public void Toggle3D(){ // Simple toggling
        if (thirdDimensionToggled) thirdDimensionToggled = false;
        else thirdDimensionToggled = true;
    }

    // -------------------------------- Missing features ----------------------------------

    // void centerCamera(){ }

    // Method that adjusts when in 3D for terrain that might be higher/lower to avoid clipping or other unwanted stuff
    // void setCameraToGroundHeight() { }

    // ------------------------------------ Getters ---------------------------------------

    public bool isVeryClose() { return camState == cameraState.veryClose; }
    public bool isClose() { return camState == cameraState.close; }
    public bool isFar() { return camState == cameraState.far; }

    public bool isInThirdDimension() {
        if(isVeryClose()) return thirdDimensionOn;
        return thirdDimensionToggled;
    }
}
