using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour{

    [SerializeField] CameraHandling handling;
    [SerializeField] UIManager uiManager;


    [Header("Camera")]
    [SerializeField] InputAction moveAction;
    [SerializeField] InputAction rotateAction;
    [SerializeField] InputAction lowerAction;
    [SerializeField] InputAction riseAction;
    [SerializeField] InputAction toggle3DAction;
    [SerializeField] InputAction rightAction;
    [SerializeField] InputAction leftAction;
    [SerializeField] InputAction downAction;
    [SerializeField] InputAction upAction;
    [SerializeField] InputAction closeAction;


    void Start(){
        findAllActions();
    }

    void findAllActions(){
        moveAction = InputSystem.actions.FindAction("Camera/MoveCamera");
        rotateAction = InputSystem.actions.FindAction("Camera/RotateCamera");
        lowerAction = InputSystem.actions.FindAction("Camera/LowerCamera");
        riseAction = InputSystem.actions.FindAction("Camera/RiseCamera");
        toggle3DAction = InputSystem.actions.FindAction("Camera/Toggle3D");
        rightAction = InputSystem.actions.FindAction("Camera/Right");
        leftAction = InputSystem.actions.FindAction("Camera/Left");
        downAction = InputSystem.actions.FindAction("Camera/Down");
        upAction = InputSystem.actions.FindAction("Camera/Up");
        closeAction = InputSystem.actions.FindAction("Camera/Close");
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

        if(toggle3DAction.WasPressedThisFrame()) handling.Toggle3D();

        if(rightAction.WasPressedThisFrame()) uiManager.rightArrow();
        if(leftAction.WasPressedThisFrame()) uiManager.leftArrow();
        if(downAction.WasPressedThisFrame()) uiManager.downArrow();
        if(upAction.WasPressedThisFrame()) uiManager.upArrow();

        if (closeAction.WasPressedThisFrame()) uiManager.closeMenu();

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
