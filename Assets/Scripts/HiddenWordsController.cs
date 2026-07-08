using System.Collections;
using TMPro;
using UnityEngine;

public class HiddenWordsController : MonoBehaviour
{
    [SerializeField]
    private TextMeshPro[] words;

    [SerializeField]
    private float delayBetweenWords = 0.5f;

    [SerializeField]
    private float fadeDuration = 0.75f;

    private bool revealed = false;

    private void OnEnable()
    {
        if (!revealed)
        {
            StartCoroutine(RevealWordsRoutine());
        }
    }

    private IEnumerator RevealWordsRoutine()
    {
        revealed = true;

        foreach (var word in words)
        {
            SetAlpha(word, 0);

            yield return StartCoroutine(FadeIn(word));

            yield return new WaitForSeconds(delayBetweenWords);
        }
    }

    private IEnumerator FadeIn(TextMeshPro text)
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);

            SetAlpha(text, alpha);

            yield return null;
        }

        SetAlpha(text, 1f);
    }

    private void SetAlpha(TextMeshPro text, float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}