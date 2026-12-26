using Cinemachine;
using UnityEngine;

// Extension Cinemachine untuk getaran kamera tipis (Screen Shake) saat memecahkan bata, menginjak Goomba, atau kena hit.
[AddComponentMenu("")]
public class CinemachineScreenShake : CinemachineExtension
{
    private static CinemachineScreenShake activeInstance;

    private float shakeTimer;
    private float shakeDuration;
    private float shakeIntensity;

    protected override void OnEnable()
    {
        base.OnEnable();
        activeInstance = this;
    }

    protected override void OnDestroy()
    {
        if (activeInstance == this) activeInstance = null;
        base.OnDestroy();
    }

    public static void Shake(float intensity = 0.14f, float duration = 0.14f)
    {
        if (activeInstance == null) return;
        // Ambil intensitas terbesar jika terjadi shake beruntun
        if (intensity >= activeInstance.shakeIntensity || activeInstance.shakeTimer <= 0f)
        {
            activeInstance.shakeIntensity = intensity;
            activeInstance.shakeDuration = Mathf.Max(0.01f, duration);
            activeInstance.shakeTimer = activeInstance.shakeDuration;
        }
    }

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage,
        ref CameraState state,
        float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Body) return;
        if (shakeTimer <= 0f || Time.timeScale <= 0f) return;

        shakeTimer -= Mathf.Max(0f, deltaTime);
        float progress = Mathf.Clamp01(shakeTimer / shakeDuration);
        float currentMag = shakeIntensity * progress;

        Vector3 offset = new Vector3(
            Random.Range(-1f, 1f) * currentMag,
            Random.Range(-1f, 1f) * currentMag,
            0f);

        state.PositionCorrection += offset;
    }
}
