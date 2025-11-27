using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class NextScene : MonoBehaviour
{
    [SerializeField] Animator transitionAnim;
    [SerializeField] private AudioObject voiceLine;

    public void NextLevel()
    {
        StartCoroutine(LoadShop());
    }

    IEnumerator LoadShop()
    {
        PlayVoiceLine(voiceLine);
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("Shop", LoadSceneMode.Single);
        transitionAnim.SetTrigger("Start");
    }

    public void NextLevelDesk()
    {
        StartCoroutine(LoadDesk());
    }

    IEnumerator LoadDesk()
    {
        PlayVoiceLine(voiceLine);
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("InShop", LoadSceneMode.Single);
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
