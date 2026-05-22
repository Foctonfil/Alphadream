using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GazeProgressUI : MonoBehaviour
{
    
   public Image progressImage;

    public void SetProgress(float value)
    {
        progressImage.fillAmount = value;
    }

    public void ResetProgress()
    {
        progressImage.fillAmount = 0f;
    }
}
