using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private const float ShakeIntensity = 1.3f;
    private const float ShakeTime = 0.3f;
    private float timer;
    private CinemachineBasicMultiChannelPerlin noise;

    private void Awake()
    {
        Instance = this;
        noise = GetComponentInChildren<CinemachineBasicMultiChannelPerlin>(true);
    }

    private void Start()
    {
        StopShake();
    }

    private void Update()
    {
        if (timer <= 0f) return;
        timer = Mathf.Max(0f, timer - Time.deltaTime);
        if (noise != null)
            noise.AmplitudeGain = ShakeIntensity * (timer / ShakeTime);
    }

    public void ShakeCamera()
    {
        if (noise == null)
            noise = GetComponentInChildren<CinemachineBasicMultiChannelPerlin>(true);
        if (noise == null) return;
        noise.AmplitudeGain = ShakeIntensity;
        timer = ShakeTime;
    }

    private void StopShake()
    {
        timer = 0f;
        if (noise != null) noise.AmplitudeGain = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
