using System.Collections;
using UnityEngine;

public class SafeController : MonoBehaviour
{
    [SerializeField] private Animator safeAnimator;
    [SerializeField] private ParticleSystem confettiParticles;
    [SerializeField] private AudioClip openSound;

    private AudioSource audioSource;
    private bool opened = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void OpenSafe()
    {
        if (opened) return;

        opened = true;

        safeAnimator.SetTrigger("Open");

        StartCoroutine(PlayEffects());
    }

    private IEnumerator PlayEffects()
    {
        yield return new WaitForSeconds(2f);

        if (confettiParticles != null)
            confettiParticles.Play();

        if (openSound != null && audioSource != null)
            audioSource.PlayOneShot(openSound);
    }
}