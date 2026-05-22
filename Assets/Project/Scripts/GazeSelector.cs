using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GazeSelector : MonoBehaviour
{
    public float gazeTime = 2f;
    public float maxDistance = 10f;
    public GazeProgressUI progressUI;

    public GameObject identifierLetter;

    private float timer;
    private GameObject currentTarget;
    private GameObject lastTarget;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            currentTarget = hit.collider.gameObject;

            if (currentTarget != lastTarget)
            {
                if (lastTarget != null)
                    lastTarget.SendMessage("OnGazeExit", SendMessageOptions.DontRequireReceiver);

                currentTarget.SendMessage("OnGazeEnter", SendMessageOptions.DontRequireReceiver);

                timer = 0;
            }

            timer += Time.deltaTime;

            float progress = timer / gazeTime;
            progressUI.SetProgress(progress);

            if (timer >= gazeTime)
            {
                currentTarget.SendMessage("OnGazeSelect", SendMessageOptions.DontRequireReceiver);
                timer = 0;
                progressUI.ResetProgress();
            }

            lastTarget = currentTarget;
        }
        else
        {
            if (lastTarget != null)
                lastTarget.SendMessage("OnGazeExit", SendMessageOptions.DontRequireReceiver);

            progressUI.ResetProgress();

            lastTarget = null;
            timer = 0;
        }
    }

}
