using UnityEngine;

public class ColorSmoke : MonoBehaviour
{
    [Header("Smoke Settings")]
    [SerializeField] private ParticleSystem smokeParticles;
    [SerializeField] private Light smokeLight;

    private void Start()
    {
        if (smokeParticles == null)
        {
            smokeParticles = GetComponent<ParticleSystem>();
        }

        if (smokeLight == null)
        {
            smokeLight = GetComponentInChildren<Light>();
        }
    }

    public void SetColor(ColorType colorType)
    {
        Color targetColor = GetColorFromType(colorType);

        if (smokeParticles != null)
        {
            ParticleSystem.MainModule main = smokeParticles.main;
            main.startColor = targetColor;
        }

        if (smokeLight != null)
        {
            smokeLight.color = targetColor;
        }

        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.material.color = targetColor;
            renderer.material.SetColor("_EmissionColor", targetColor * 2f);
        }
    }

    private Color GetColorFromType(ColorType colorType)
    {
        switch (colorType)
        {
            case ColorType.Red:
                return Color.red;
            case ColorType.Blue:
                return Color.blue;
            case ColorType.Green:
                return Color.green;
            case ColorType.Yellow:
                return Color.yellow;
            default:
                return Color.white;
        }
    }
}
