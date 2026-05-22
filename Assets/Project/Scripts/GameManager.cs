using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public WordDatabase database;
    public GameObject letterPrefab;
    public Transform spawnCenter;
    public WordManager wordManager;

    public HintUIController hintUI;
    public AudioSource hintAudioSource;
    public WordData currentWord;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartLevel();
    }

    public void StartLevel()
    {
        currentWord = database.GetNextWord();

        WordManager.Instance.SetWord(currentWord.word);

        HintUIController.Instance.ShowHint(
            currentWord.hintImage,
            currentWord.hintAudio
            );

        PlayHintAudio(currentWord.hintAudio);

        SpawnLetters(currentWord.word);
    }

    void SpawnLetters(string word)
    {
        float radius = 2f;
        float angleStep = 25f;

        for(int i = 0; i < word.Length; i++)
        {
            float angle = -angleStep * (word.Length - 1) / 2 + angleStep * i;

            Vector3 pos =
                spawnCenter.position +
                Quaternion.Euler(0, angle, 0) *
                spawnCenter.forward * radius;

            Instantiate(letterPrefab, pos, Quaternion.identity);
        }
    }

    public void PlayHintAudio(AudioClip clip)
    {
        if (clip == null)
            return;

        hintAudioSource.Stop();
        hintAudioSource.clip = clip;
        hintAudioSource.Play();
    }
}
