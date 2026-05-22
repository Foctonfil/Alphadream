using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WordSlotGenerator : MonoBehaviour{
    [Header("Setup")]
    public GameObject slotPrefab;
    public Transform alignPoint;
    public Transform centerPoint; // ponto central para posicionar os slots

    [Header("Layout")]
    public float spacing = 0.5f;

    public List<Transform> generatedSlots = new List<Transform>();

    public void GenerateSlots(string word)
    {
        
    ClearSlots();

    int length = word.Length;

    float spacing = 0.5f;
    // centraliza a palavra
    float startOffset = -(length - 1) * spacing * 0.5f;

    for(int i = 0; i < length; i++)
        {
            Vector3 position =
                centerPoint.position +
                centerPoint.forward* (-1) * (startOffset + i * spacing);

            GameObject slot =
                Instantiate(slotPrefab, position, alignPoint.rotation);

            generatedSlots.Add(slot.transform);
        }
    }
    void ClearSlots()
    {
        foreach (Transform slot in generatedSlots)
            Destroy(slot.gameObject);

        generatedSlots.Clear();
    }
}
