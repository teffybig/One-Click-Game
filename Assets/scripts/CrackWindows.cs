using UnityEngine;

public class CrackWindows : MonoBehaviour
{
    [SerializeField] private AudioObject voiceLine;
    public GameObject targetImage;
    private bool hasActivated = false;

    public void ToggleActiveState()
    {
        if (targetImage != null && !hasActivated)
        {
            targetImage.SetActive(true);
            hasActivated = true;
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
