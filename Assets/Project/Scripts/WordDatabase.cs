using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WordData
{
    public string word;
    public Sprite hintImage;

    public AudioClip hintAudio;
}

public class WordDatabase : MonoBehaviour
{
   public WordData[] words;

    private int currentIndex = 0;

    public WordData GetNextWord()
    {
        if (words.Length == 0)
        {
            Debug.LogError("WordDatabase vazio!");
            return null;
        }

        if (currentIndex >= words.Length)
            currentIndex = 0;

        WordData data = words[currentIndex];
        currentIndex++;

        return data;
    }
}
