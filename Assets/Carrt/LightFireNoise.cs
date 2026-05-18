using UnityEngine;

public class LightFireNoise : MonoBehaviour
{
    [Header("Intensity Flicker")]
    public float minIntensity = 1.5f;
    public float maxIntensity = 2.5f;
    public float flickerSpeed = 2f;

    [Header("Range Flicker (Opcional)")]
    public bool affectRange = false;
    public float minRange = 7f;
    public float maxRange = 9f;

    [Header("Color Flicker")]
    public Color colorA = new Color(1f, 0.45f, 0.1f);  // naranja
    public Color colorB = new Color(1f, 0.2f, 0.05f);  // rojo fuerte
    public float colorSpeed = 1.5f;

    private Light fireLight;

    void Start()
    {
        fireLight = GetComponent<Light>();
    }

    void Update()
    {
        // --- FLICKER INTENSIDAD ---
        float noiseIntensity = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        fireLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noiseIntensity);

        // --- FLICKER RANGO (OPCIONAL) ---
        if (affectRange)
        {
            float noiseRange = Mathf.PerlinNoise(Time.time * flickerSpeed, 50f);
            fireLight.range = Mathf.Lerp(minRange, maxRange, noiseRange);
        }

        // --- FLICKER COLOR ---
        float noiseColor = Mathf.PerlinNoise(Time.time * colorSpeed, 100f);
        fireLight.color = Color.Lerp(colorA, colorB, noiseColor);
    }
}
