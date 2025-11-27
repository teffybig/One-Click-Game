using UnityEngine;

public class DeactivateOthers : MonoBehaviour
{
    public GameObject targetObject1;
    public GameObject targetObject2;
    public GameObject targetObject3;

    void OnEnable()
    {
        if (targetObject1 != null)
        {
            targetObject1.SetActive(false);
        }

        if (targetObject2 != null)
        {
            targetObject2.SetActive(false);
        }

        if (targetObject3 != null)
        {
            targetObject3.SetActive(true);
        }
    }

    void OnDisable()
    {
        if (targetObject1 != null)
        {
            targetObject1.SetActive(true);
        }

        if (targetObject2 != null)
        {
            targetObject2.SetActive(true);
        }

        if (targetObject3 != null)
        {
            targetObject3.SetActive(false);
        }
    }
}
