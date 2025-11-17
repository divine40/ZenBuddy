using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AnimalInfoUI : MonoBehaviour
{
    public TextMeshProUGUI animalNameText;
    public TextMeshProUGUI animalDescriptionText;
    public Button closeButton;

    void Start()
    {
        // Close button hides the panel
        closeButton.onClick.AddListener(() => gameObject.SetActive(false));
        gameObject.SetActive(false);
    }

    public void ShowInfo(string name, string description)
    {
        animalNameText.text = name;
        animalDescriptionText.text = description;
        gameObject.SetActive(true);
    }
}
