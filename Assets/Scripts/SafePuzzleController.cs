using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SafePuzzleController : MonoBehaviour
{
    public static SafePuzzleController Instance;

    [Header("Code")]
    [SerializeField] private string correctCode = "758";

    [Header("UI")]
    [SerializeField] private GameObject safeUI;
    [SerializeField] private GameObject openSafeButton;
    [SerializeField] private TMP_Text displayText;
    [SerializeField] private Image errorPanel;

    private string currentInput = "";
    private bool safeOpened = false;

    private SafeController activeSafe;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (safeUI != null) safeUI.SetActive(false);
        if (displayText != null) displayText.text = "";
        if (errorPanel != null) errorPanel.gameObject.SetActive(false);
        if (openSafeButton != null) openSafeButton.SetActive(false);
    }

    public void RegisterSafe(SafeController safe)
    {
        activeSafe = safe;
    }

    public void ShowUI()
    {
        if (safeOpened) return;
        if (safeUI != null) safeUI.SetActive(true);
    }

    public void CloseUI()
    {
        if (safeUI != null) safeUI.SetActive(false);
    }

    public void ShowOpenButton()
    {
        if (safeOpened) return;
        if (openSafeButton != null)
            openSafeButton.SetActive(true);
    }

    public void HideOpenButton()
    {
        if (openSafeButton != null)
            openSafeButton.SetActive(false);
    }

    public void AddDigit(string digit)
    {
        if (safeOpened) return;

        currentInput += digit;
        if (displayText != null)
            displayText.text = currentInput;
    }

    public void ClearInput()
    {
        currentInput = "";
        if (displayText != null)
            displayText.text = "";
    }

    public void CheckCode()
    {
        if (currentInput == correctCode)
        {
            OpenSafe();
        }
        else
        {
            StartCoroutine(WrongCode());
        }
    }

    private IEnumerator WrongCode()
    {
        if (errorPanel != null)
            errorPanel.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        if (errorPanel != null)
            errorPanel.gameObject.SetActive(false);

        ClearInput();
    }

    private void OpenSafe()
    {
        safeOpened = true;

        if (safeUI != null) safeUI.SetActive(false);
        if (openSafeButton != null) openSafeButton.SetActive(false);

        if (activeSafe != null)
        {
            activeSafe.OpenSafe();
        }
        else
        {
            Debug.LogError("No Safe registered from ImageTracking!");
        }
    }
}