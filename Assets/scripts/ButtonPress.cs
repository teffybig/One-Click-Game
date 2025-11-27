using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ButtonPress : MonoBehaviour
{
    public TMP_Text counterText;
    public GameObject targetObject;
    public GameObject targetObject50;
    public GameObject targetObject100;
    public GameObject targetObject150;
    public GameObject targetObject200;
    [SerializeField] private AudioObject voiceLineClick;
    [SerializeField] private AudioObject voiceLine50;
    [SerializeField] private AudioObject voiceLine100;
    [SerializeField] private AudioObject voiceLine150;
    [SerializeField] private AudioObject voiceLine200;
    [SerializeField] private AudioObject voiceLine250;
    [SerializeField] Animator transitionAnim;

    private int counter = 0;

    public void IncrementCounter()
    {
        counter++;
        counterText.text = counter.ToString();
        PlayVoiceLine(voiceLineClick);

        if (counter == 50 && targetObject50 != null)
        {
            targetObject50.SetActive(true);
            PlayVoiceLine(voiceLine50);
        }

        if (counter == 100 && targetObject100 != null)
        {
            targetObject100.SetActive(true);
            PlayVoiceLine(voiceLine100);
        }

        if (counter == 150 && targetObject150 != null)
        {
            targetObject150.SetActive(true);
            PlayVoiceLine(voiceLine150);
        }

        if (counter == 200 && targetObject200 != null)
        {
            targetObject200.SetActive(true);
            PlayVoiceLine(voiceLine200);
        }

        if (counter == 250)
        {
            PlayVoiceLine(voiceLine250);
            NextLevel();
        }
    }

    public void NextLevel()
    {
        StartCoroutine(LoadStreet());
    }

    IEnumerator LoadStreet()
    {
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("Street", LoadSceneMode.Single);
        transitionAnim.SetTrigger("Start");
    }

    private void PlayVoiceLine(AudioObject voiceLine)
    {
        if (Vocals.instance != null && voiceLine != null)
        {
            Vocals.instance.Say(voiceLine);
        }
    }
}
