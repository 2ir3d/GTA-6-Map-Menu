using UnityEngine;
using UnityEngine.InputSystem;

public class CameraInputManager : MonoBehaviour{

    [SerializeField] CameraHandling handling;


    [Header("Camera")]
    [SerializeField] InputAction moveAction;
    [SerializeField] InputAction rotateAction;
    [SerializeField] InputAction lowerAction;
    [SerializeField] InputAction riseAction;
    [SerializeField] InputAction toggle3DAction;


    void Start(){
        findAllActions();
    }

    void findAllActions(){
        moveAction = InputSystem.actions.FindAction("Camera/MoveCamera");
        rotateAction = InputSystem.actions.FindAction("Camera/RotateCamera");
        lowerAction = InputSystem.actions.FindAction("Camera/LowerCamera");
        riseAction = InputSystem.actions.FindAction("Camera/RiseCamera");
        toggle3DAction = InputSystem.actions.FindAction("Camera/Toggle3D");
    }


    void Update(){
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        handling.AdjustPosition(moveValue.y, moveValue.x);

        Vector2 rotateValue = rotateAction.ReadValue<Vector2>();
        handling.RotateYCameraObjective(rotateValue.x);
        handling.RotateXCameraObjective(-rotateValue.y);

        float lowerValue = lowerAction.ReadValue<float>();
        float riseValue = riseAction.ReadValue<float>();
        handling.AdjustHeight(-lowerValue);
        handling.AdjustHeight(riseValue);

        if (toggle3DAction.WasPressedThisFrame()) handling.Toggle3D();

        temporaryKeyboardInputs();
    }

    void temporaryKeyboardInputs(){ // I'll let this stay incase I am not able to use my controller for testing or might actually have to bind the keys in the InputSystem
        if(Input.GetKey(KeyCode.E)) handling.AdjustHeight(1);        
        if(Input.GetKey(KeyCode.Q)) handling.AdjustHeight(-1);

        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");
        handling.AdjustPosition(verticalInput, horizontalInput);

        if(Input.GetKey(KeyCode.C)) handling.RotateYCameraObjective(1);
        if(Input.GetKey(KeyCode.X)) handling.RotateYCameraObjective(-1);


        if(Input.GetKeyDown(KeyCode.Space)) handling.Toggle3D();
    }
}
