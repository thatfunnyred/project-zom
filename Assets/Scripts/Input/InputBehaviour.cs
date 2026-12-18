using UnityEngine;

public class InputBehaviour : MonoBehaviour
{
    public static InputBehaviour Instance { get; private set; }

    private UserInput userInput;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }

        Instance = this;
        
        userInput = new UserInput();
    }

    private void OnEnable()
    {
        userInput.Enable();
    }

    private void OnDisable()
    {
        userInput.Disable();
    }

    public Vector2 GetInputMoveVector2()
    {
        Vector2 moveInput = userInput.Player.Move.ReadValue<Vector2>();

        return moveInput;
    }

    public bool GetFirePressed()
    {
        bool firePressed = userInput.Player.Attack.ReadValue<float>() == 1f;

        return firePressed;
    }
}
