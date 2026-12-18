using UnityEngine;

public class UserBehaviour : MonoBehaviour
{

    [SerializeField] private CameraBehaviour cameraBehaviour;
    [SerializeField] private float lerpSmoothness;

    private void FixedUpdate()
    {
        Vector2 moveInput = InputBehaviour.Instance.GetInputMoveVector2();

        Vector3 forward = cameraBehaviour.transform.forward;
        Vector3 right = cameraBehaviour.transform.right;

        Vector3 lookDir = (moveInput.x * right + moveInput.y * forward);
        forward.y = 0f;
        lookDir.y = 0f;
        forward.Normalize();
        lookDir.Normalize();

        bool firePressed = InputBehaviour.Instance.GetFirePressed();

        if (lookDir.sqrMagnitude > 0.001f || firePressed)
        {
            Quaternion targetRotation = Quaternion.LookRotation(firePressed ? forward : lookDir);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.fixedDeltaTime * lerpSmoothness
            );
        }

        GetComponent<Rigidbody>().linearVelocity = firePressed ?
        lookDir * Mathf.Abs(moveInput.magnitude) * 5f :
        transform.forward * Mathf.Abs(moveInput.magnitude) * 10f;

    }

    public bool IsMoving()
    {
        Vector2 moveInput = InputBehaviour.Instance.GetInputMoveVector2();
        bool isMoving = Mathf.Abs(moveInput.magnitude) > 0f;
        return isMoving;
    }
}
