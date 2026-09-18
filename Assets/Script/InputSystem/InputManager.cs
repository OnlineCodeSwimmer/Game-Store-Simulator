using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]

public class InputManager : MonoBehaviour
{
    public InputSystem inputSystem;
    public static InputManager instance;

    //Continuous input
   [HideInInspector] public Vector2 moveInput;
   [HideInInspector] public Vector2 lookInput;
   [HideInInspector] public float facilityRotateInput;


    private void Awake()
    {
        Init();
    }

    private void Update()
    {
        InputCheck();
    }






    private void Init()
    {
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
            inputSystem = new InputSystem();
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }


    }


    private void InputCheck()
    {
        moveInput = inputSystem.Player.Move.ReadValue<Vector2>().normalized;
        lookInput = inputSystem.Player.Look.ReadValue<Vector2>();
        facilityRotateInput = inputSystem.Player.FacilityRotation.ReadValue<float>();
    }

}
