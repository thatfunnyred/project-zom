using UnityEngine;
using Unity.Cinemachine;

public class CameraBehaviour : MonoBehaviour
{

    [SerializeField] private UserBehaviour userBehaviour;
    [SerializeField] private CinemachineCamera virtualCamera;
    private CinemachineBasicMultiChannelPerlin noise;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        noise = virtualCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    private void FixedUpdate()
    {
        if(!noise) return;

        float amplitude = userBehaviour.IsMoving() ? 1f : 0f;
        noise.AmplitudeGain = Mathf.Lerp(noise.AmplitudeGain, amplitude, Time.fixedDeltaTime);
    }
}
