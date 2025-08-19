using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Button nextButton;

    private void Awake()
    {
        SetNextButtonState(false);
    }


    public void SetNextButtonState(bool isActive)
    {
        nextButton.interactable = isActive;
        nextButton.image.color = isActive ? Color.white : new Color(0.27f, 0.27f, 0.27f, 1f);
        //Debug.Log("UIManager SetNextButtonState()");
    }

    public void OnNextButtonClicked()
    {
        SceneManager.LoadScene("minsudevelop"); // 씬 변경
        
    }
}
