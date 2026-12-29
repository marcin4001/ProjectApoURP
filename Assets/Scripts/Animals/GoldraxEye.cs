using System.Collections;
using UnityEngine;

public class GoldraxEye : MonoBehaviour
{
    [SerializeField] private float fallAngle = -80f;
    [SerializeField] private float fallDuration = 1f;

    private Quaternion startRot;
    void Start()
    {
        startRot = transform.localRotation;
    }

    public void FallEye()
    {
        StartCoroutine(FallingEye());
    }

    private IEnumerator FallingEye()
    {
        Quaternion target = startRot * Quaternion.Euler(0, 0, fallAngle);
        float elapsed = 0f;
        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            float time = Mathf.Clamp01(elapsed / fallDuration);
            time = time * time * (3f - 2f * time);
            transform.localRotation = Quaternion.Slerp(startRot, target, time);
            yield return null;
        }
        transform.localRotation = target;
    }
}
