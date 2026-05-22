using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LetterBlock : MonoBehaviour
{
    public string letter;

    private TextMeshPro textMesh;

    public GameObject letterPrefabVisual; // prefab da letra

    void Awake()
    {
        textMesh = GetComponentInChildren<TextMeshPro>();
    }

    
    public void SetLetter(string newLetter)
    {
        letter = newLetter;

        if (textMesh != null)
            textMesh.text = letter;
    }

    
    void OnGazeSelect()
    {
        WordManager.Instance.SetLetterPrefab(letterPrefabVisual); // Define o prefab da letra no WordManager

        WordManager.Instance.AddLetter(letter);       

    }
}
