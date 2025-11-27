using UnityEngine;

public class CallVocalsAfterStart : MonoBehaviour
{
    [SerializeField] private AudioObject voiceLine;

    private void Start()
    {
        Invoke(nameof(PlayVoiceLine), 2f);
    }

    private void PlayVoiceLine()
    {
        if (Vocals.instance != null)
        {
            Vocals.instance.Say(voiceLine);
        }
    }
}
