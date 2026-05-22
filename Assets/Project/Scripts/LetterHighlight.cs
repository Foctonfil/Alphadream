using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterHighlight : MonoBehaviour
{
    private Vector3 originalScale;
    private Renderer rend;

    public float scaleMultiplier = 1.2f;
    public Color highlightColor = Color.yellow;

    private Color originalColor;

    void Start()
    {
        originalScale = transform.localScale;
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;

    }

    public void OnGazeEnter()
    {
        transform.localScale = originalScale * scaleMultiplier;
        rend.material.color = highlightColor;
    }

    public void OnGazeExit()
    {
        transform.localScale = originalScale;
        rend.material.color = originalColor;
    }
}
