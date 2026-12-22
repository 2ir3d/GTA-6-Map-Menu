using UnityEngine;

public class CameraInputManager : MonoBehaviour{

    [SerializeField] CameraHandling handling;

    void Update(){
        if(Input.GetKey(KeyCode.E)) handling.adjustHeight(1);        
        if(Input.GetKey(KeyCode.Q)) handling.adjustHeight(-1);

        if (Input.GetKeyDown(KeyCode.Space)) handling.toggle3D();
    }
}
