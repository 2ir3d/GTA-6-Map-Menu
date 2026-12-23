using UnityEngine;

public class CameraHandling : MonoBehaviour{

    [SerializeField] Transform camTransform;

    float targetYRotation;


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
        /*Quaternion endRotation;

        // When low enough and thirdDimensionToggled on
        // Might have to put this if function in a seperate method (idk how I'd call it so I guess it stays here)
        if (camState == cameraState.veryClose && thirdDimensionToggled){

            // Value between 0 -> 1
            float targetXRotationInvLerp = Mathf.InverseLerp(maxthirdDimensionHeight, minHeight, camTransform.localPosition.y);
            // Transitioning between the max and min angle depending on the height ratio (targetXRotationInvLerp) :)
            float targetXRotationValue = Mathf.Lerp(maxAngle, minAngle, targetXRotationInvLerp);

            // I could replace targetRotation with transform.localRotation, but looks prettier in code ig
            Quaternion targetRotation = Quaternion.Euler(targetXRotationValue, targetYRotation, 0);
            //transform.localRotation = targetRotation; // I guess I needed targetRotation anyways lol
            endRotation = Quaternion.Slerp(transform.localRotation, targetRotation, 2.5f * Time.deltaTime);

            // Prevents the camera from jittering randomly
            if (transform.localEulerAngles.x - 360 > targetXRotationValue + 0.05f) isTransitioning = true;
            else isTransitioning = false;

            thirdDimensionOn = true;
        }else{
            Quaternion topDownRotation = Quaternion.Euler(0, 0, 0);
            endRotation = Quaternion.Lerp(transform.localRotation, topDownRotation, 2.5f * Time.deltaTime);

            targetYRotation = 0;

            // Prevents the camera from jittering randomly again
            if (transform.localRotation.x < topDownRotation.x - 0.1f) isTransitioning = true;
            else isTransitioning = false;


            thirdDimensionOn = false;
        }

        transform.rotation = Quaternion.Euler(endRotation.eulerAngles.x, endRotation.eulerAngles.y, 0);*/
    }

    public void adjustPosition(float verticalInput, float horizontalInput){
        // Depending on the rotation of this object you go forward and to the side if you are able to understand this masterpiece :3
        Quaternion direction = Quaternion.Euler(0, transform.eulerAngles.y, 0);
        Vector3 targetPosition = transform.localPosition;

        float heightMultiplicator = Mathf.InverseLerp(minHeight, maxHeight, camTransform.position.y) + 2;

        targetPosition += direction * new Vector3(horizontalInput * heightMultiplicator, 0, verticalInput * heightMultiplicator);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, 2.5f * Time.deltaTime);

        // If this I wouldn't have found out how to fix the position of the camera bug with this line I would've lost my shit tbh
        camTransform.localPosition = new Vector3(0, camTransform.localPosition.y, 0);
    }

    public void adjustHeight(float input){
        currentState();

        // R2 lower, L2 higher
        float targetHeight = camTransform.localPosition.y + (input);
        targetHeight = Mathf.Clamp(targetHeight, minHeight, maxHeight);
        camTransform.localPosition = new Vector3(camTransform.localPosition.x, targetHeight, transform.localPosition.z);

        Quaternion endRotation;
        // When low enough and thirdDimensionToggled on
        if (camState == cameraState.veryClose && thirdDimensionToggled && !isTransitioning){
            // Value between 0 -> 1
            float targetXRotationInvLerp = Mathf.InverseLerp(maxthirdDimensionHeight, minHeight, camTransform.localPosition.y);
            // Transitioning between the max and min angle depending on the height ratio (targetXRotationInvLerp) :)
            float targetXRotationValue = Mathf.Lerp(maxAngle, minAngle, targetXRotationInvLerp);
            
            // I could replace targetRotation with transform.localRotation, but looks prettier in code ig
            Quaternion targetRotation = Quaternion.Euler(targetXRotationValue, targetYRotation, 0);
            endRotation = Quaternion.Lerp(transform.localRotation, targetRotation, 2.5f * Time.deltaTime);

            thirdDimensionOn = true;
        }else{
            Quaternion topDownRotation = Quaternion.Euler(0, 0, 0);
            endRotation = Quaternion.Lerp(transform.localRotation, topDownRotation, 2.5f * Time.deltaTime);

            targetYRotation = 0;

            thirdDimensionOn = false;
        }

        transform.rotation = Quaternion.Euler(endRotation.eulerAngles.x, endRotation.eulerAngles.y, 0);

    }

    void currentState(){ // Checking currentState (maybe shouldn't update depending on input; could create bugs idk; Tested it, currently no bugs occuring, so it can stay)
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
            targetYRotation += input;
        }
    }

    public void toggle3D(){ // Simple toggling
        if (thirdDimensionToggled) thirdDimensionToggled = false;
        else thirdDimensionToggled = true;
    }
}
