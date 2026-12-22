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
        handling.adjustPosition(moveValue.y, moveValue.x);

        Vector2 rotateValue = rotateAction.ReadValue<Vector2>();
        handling.rotateYCameraObjective(rotateValue.x);

        float lowerValue = lowerAction.ReadValue<float>();
        float riseValue = riseAction.ReadValue<float>();
        handling.adjustHeight(-lowerValue);
        handling.adjustHeight(riseValue);

        if (toggle3DAction.WasPressedThisFrame()) handling.toggle3D();

        temporaryKeyboardInputs();
    }

    void temporaryKeyboardInputs(){
        if(Input.GetKey(KeyCode.E)) handling.adjustHeight(1);        
        if(Input.GetKey(KeyCode.Q)) handling.adjustHeight(-1);

        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");
        handling.adjustPosition(verticalInput, horizontalInput);

        if(Input.GetKey(KeyCode.C)) handling.rotateYCameraObjective(1);
        if(Input.GetKey(KeyCode.X)) handling.rotateYCameraObjective(-1);


        if(Input.GetKeyDown(KeyCode.Space)) handling.toggle3D();
    }
}
