using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CubeColorSequence : MonoBehaviour
{
    [Header("Sequence Settings")]
    [SerializeField] private int sequenceLength = 5;
    [SerializeField] private float colorDisplayDuration = 0.8f;
    [SerializeField] private float delayBetweenColors = 0.3f;

    [Header("Visual Settings")]
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material redMaterial;
    [SerializeField] private Material blueMaterial;
    [SerializeField] private Material greenMaterial;
    [SerializeField] private Material yellowMaterial;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip colorChangeSound;

    private MeshRenderer meshRenderer;
    private bool isShowingSequence = false;
    private List<ColorType> currentSequence = new List<ColorType>();

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void StartSequenceDisplay()
    {
        if (!isShowingSequence)
        {
            StartCoroutine(DisplaySequenceCoroutine());
        }
    }

    private IEnumerator DisplaySequenceCoroutine()
    {
        isShowingSequence = true;

        GenerateRandomSequence();

        ColorSequenceManager.Instance.SetCurrentSequence(currentSequence);
        ColorSequenceManager.Instance.ClearPlayerInput();

        UIManager.Instance.ShowSequenceHint($"Mémorisez la séquence de {sequenceLength} couleurs!");

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < currentSequence.Count; i++)
        {
            SetCubeColor(currentSequence[i]);

            if (audioSource != null && colorChangeSound != null)
            {
                audioSource.PlayOneShot(colorChangeSound);
            }

            UIManager.Instance.UpdateSequenceProgress(i + 1, currentSequence.Count);

            yield return new WaitForSeconds(colorDisplayDuration);

            ResetCubeColor();

            yield return new WaitForSeconds(delayBetweenColors);
        }

        UIManager.Instance.ShowSequenceHint("Reproduisez la séquence sur les socles!");
        UIManager.Instance.UpdateSequenceProgress(0, currentSequence.Count);

        isShowingSequence = false;
    }

    private void GenerateRandomSequence()
    {
        currentSequence.Clear();

        ColorType[] availableColors = { ColorType.Red, ColorType.Blue, ColorType.Green, ColorType.Yellow };

        for (int i = 0; i < sequenceLength; i++)
        {
            ColorType randomColor = availableColors[Random.Range(0, availableColors.Length)];
            currentSequence.Add(randomColor);
        }
    }

    private void SetCubeColor(ColorType colorType)
    {
        if (meshRenderer == null)
            return;

        Material targetMaterial = null;

        switch (colorType)
        {
            case ColorType.Red:
                targetMaterial = redMaterial;
                break;
            case ColorType.Blue:
                targetMaterial = blueMaterial;
                break;
            case ColorType.Green:
                targetMaterial = greenMaterial;
                break;
            case ColorType.Yellow:
                targetMaterial = yellowMaterial;
                break;
        }

        if (targetMaterial != null)
        {
            meshRenderer.material = targetMaterial;
        }
    }

    private void ResetCubeColor()
    {
        if (meshRenderer != null && defaultMaterial != null)
        {
            meshRenderer.material = defaultMaterial;
        }
    }

    public bool IsShowingSequence()
    {
        return isShowingSequence;
    }
}
