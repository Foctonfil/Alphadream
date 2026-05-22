using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WordDisplayController : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform layout;
    public GameObject letterPrefab;

    public float spacing = 0.45f;

    private List<GameObject> letters = new();

    public void ShowWord(string word)
    {
        Clear();

        float startOffset =
            -(word.Length - 1) * spacing * 0.5f;

        for(int i = 0; i < word.Length; i++)
        {
            Vector3 localPos =
                new Vector3(startOffset + i * spacing, 0, 0);

            GameObject obj =
                Instantiate(letterPrefab, layout);

            obj.transform.localPosition = localPos;
            obj.transform.localRotation =
                Quaternion.Euler(0,-90,0);

            obj.GetComponent<LetterBlock>()
               ?.SetLetter(word[i].ToString());

            letters.Add(obj);
        }
    }
    void Clear()
    {
        foreach(var l in letters)
            Destroy(l);

        letters.Clear();
    }
}
