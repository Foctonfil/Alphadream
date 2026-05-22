using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HintUIController : MonoBehaviour
{
   public static HintUIController Instance;

    public Image hintImageUI;

    private bool hintShowing = false;

    void Awake()
    {
        Instance = this;
        hintImageUI.gameObject.SetActive(false);
    }

    public void ShowHint(Sprite sprite, AudioClip audio){
        // impede reiniciar infinitamente
        if (hintShowing)
            return;

        hintShowing = true;

        hintImageUI.sprite = sprite;
        hintImageUI.gameObject.SetActive(true);

        GameManager.Instance.PlayHintAudio(audio);

        StartCoroutine(HideRoutine());
    }

    IEnumerator HideRoutine()
    {
        yield return new WaitForSeconds(7f);

        hintImageUI.gameObject.SetActive(false);

        hintShowing = false;
    }
}
