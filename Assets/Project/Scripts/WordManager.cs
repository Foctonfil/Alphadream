using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class WordManager : MonoBehaviour
{
   public static WordManager Instance;
    //public Transform wordSlots;   // área da palavra
    [SerializeField] private WordSlotGenerator slotGenerator;
    public GameObject letterPrefab; // prefab da letra
    private float rotationSonBlock; // rotação para alinhar a letra ao slot
    private string targetWord;
    private string currentWord = "";

    public Transform[] wordSlots; // array de slots para as letras

    private List<GameObject> spawnedLetters = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    public void SetWord(string word)
    {
        targetWord = word;
        currentWord = "";

        ClearWord();

        slotGenerator.GenerateSlots(word);

        wordSlots = slotGenerator.generatedSlots.ToArray();

        if (wordSlots.Length == 0)
            Debug.LogError("Nenhum slot gerado para a palavra: " + word);
    }

    public void AddLetter(string letter)
    {
        currentWord += letter;

        SpawnLetterVisual(letter);

        Debug.Log("Palavra atual: " + currentWord);

        if(currentWord.Length >= targetWord.Length)
            ValidateWord();
    }
void SpawnLetterVisual(string letter)
{
    int index = spawnedLetters.Count;

    if (wordSlots == null || index >= wordSlots.Length)
        return;

    Transform slot = wordSlots[index];

    // posição e rotação vêm do SLOT
    Vector3 spawnPosition = slot.position;
    Quaternion spawnRotation = slot.rotation;

    // instancia independente do prefab
    GameObject obj = Instantiate(
        letterPrefab,
        spawnPosition,
        spawnRotation
    );

    // agora apenas organiza na hierarquia
    obj.transform.SetParent(slot);

    // garante alinhamento absoluto
    obj.transform.localPosition = Vector3.zero;
    obj.transform.localRotation = Quaternion.identity;

    LetterBlock block = obj.GetComponent<LetterBlock>();

    if (block != null)
        block.SetLetter(letter);

    spawnedLetters.Add(obj);
}
    void ValidateWord()
    {
        if(currentWord == targetWord)
        {
            Debug.Log("Palavra correta!");
            Invoke(nameof(NextLevel), 2f);
        }
        else
        {
            Debug.Log("Palavra errada!");
            Invoke(nameof(ResetAttempt), 2f);
        }
    }
    void ResetAttempt()
    {
        currentWord = "";
        ClearWord();
    }
    void ClearWord()
    {
        foreach(var obj in spawnedLetters)
            Destroy(obj);

        spawnedLetters.Clear();
    }
    void NextLevel()
    {
        GameManager.Instance.StartLevel();
    }
    public void SetLetterPrefab(GameObject prefab)
    {
        letterPrefab = prefab;
    }
}



