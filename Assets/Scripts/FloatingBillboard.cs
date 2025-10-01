using UnityEngine;
public class FloatingBillboard : MonoBehaviour
{
    public float amplitude = 0.02f;
    public float frequency = 0.9f;
    Vector3 startLocal;

    void Start() => startLocal = transform.localPosition;

    void Update()
    {
        transform.localPosition = startLocal + Vector3.up * Mathf.Sin(Time.time * frequency) * amplitude;
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180f, 0);
        }
    }
}
