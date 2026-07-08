using System.Collections;
using UnityEngine;

public class TrackedObject : MonoBehaviour
{
    [SerializeField]
    private float hideDelay = 1.5f;

    private Coroutine hideCoroutine;

    public void Show()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        hideCoroutine = StartCoroutine(HideRoutine());
    }

    public void ForceHide()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator HideRoutine()
    {
        yield return new WaitForSeconds(hideDelay);

        gameObject.SetActive(false);
    }
}