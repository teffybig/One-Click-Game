using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetActive : MonoBehaviour
{
    public GameObject targetImage;
    [SerializeField] private AudioObject voiceLine;

    public void ToggleActiveState()
    {
        if (targetImage != null)
        {
            targetImage.SetActive(!targetImage.activeSelf);
            PlayVoiceLine(voiceLine);
        }
    }

    private void PlayVoiceLine(AudioObject voiceLine)
    {
        if (Vocals.instance != null && voiceLine != null)
        {
            Vocals.instance.Say(voiceLine);
        }
    }
}
