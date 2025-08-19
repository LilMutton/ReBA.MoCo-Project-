using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// By Keeghan Matthews & Mykaela Anne
public class StoryGenerator : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject storyUIRoot; // The parent UI object to show/hide
    public TMP_InputField storyInputField; // Editable text for current page
    public Button generateButton;
    public Button prevButton;
    public Button nextButton;
    public Button saveButton;

    string[] settings = { "Forrest", "Desert", "Cave" };
    string[] objectsList = { "bucket", "chair", "stool", "hammer" };
    string[] weather = { "Rain", "Snow", "Hurricane" };
    string[] dayPhases = { "day", "night", "fullmoon", "sunset", "sunrise", "nightfall" };
    string[] characterNames = { "Alex", "Jordan", "Mia", "Kai", "Riley" };

    List<string> currentStoryPages = new List<string>();
    int currentPageIndex = 0;

    bool isVisible = false; // Tracks if UI is currently shown

    void Start()
    {
        // Hide UI by default
        if (storyUIRoot != null)
            storyUIRoot.SetActive(false);

        generateButton.onClick.AddListener(GenerateNewStory);
        prevButton.onClick.AddListener(PrevPage);
        nextButton.onClick.AddListener(NextPage);
        saveButton.onClick.AddListener(SavePageEdits);

        UpdateUIButtons();
    }

    void Update()
    {
        // Ctrl key toggles the UI
        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
        {
            isVisible = !isVisible;
            if (storyUIRoot != null)
                storyUIRoot.SetActive(isVisible);
        }
    }

    void GenerateNewStory()
    {
        currentStoryPages.Clear();
        currentPageIndex = 0;

        string setting = settings[Random.Range(0, settings.Length)];
        string obj = objectsList[Random.Range(0, objectsList.Length)];
        string charName = characterNames[Random.Range(0, characterNames.Length)];
        string weatherType = weather[Random.Range(0, weather.Length)];
        string dayPhase = dayPhases[Random.Range(0, dayPhases.Length)];

        currentStoryPages.Add("In the " + setting + ", during a " + dayPhase + ", " + charName +
                              " carried a " + obj + " while facing a " + weatherType +
                              ". Nobody knew what would happen next...");
        currentStoryPages.Add(charName + " looked around nervously as the " + weatherType.ToLower() +
                              " intensified, making the " + setting.ToLower() +
                              " feel more dangerous by the minute.");
        currentStoryPages.Add(charName + " took a deep breath, gripping the " + obj +
                              " tightly, and stepped deeper into the unknown part of the " +
                              setting.ToLower() + ".");

        DisplayCurrentPage();
        UpdateUIButtons();
    }

    void DisplayCurrentPage()
    {
        if (currentStoryPages.Count > 0)
        {
            storyInputField.text = currentStoryPages[currentPageIndex];
        }
        else
        {
            storyInputField.text = "No story yet. Click Generate to create one!";
        }
    }

    void SavePageEdits()
    {
        if (currentStoryPages.Count > 0)
        {
            currentStoryPages[currentPageIndex] = storyInputField.text;
        }
    }

    void PrevPage()
    {
        if (currentPageIndex > 0)
        {
            SavePageEdits();
            currentPageIndex--;
            DisplayCurrentPage();
            UpdateUIButtons();
        }
    }

    void NextPage()
    {
        if (currentPageIndex < currentStoryPages.Count - 1)
        {
            SavePageEdits();
            currentPageIndex++;
            DisplayCurrentPage();
            UpdateUIButtons();
        }
    }

    void UpdateUIButtons()
    {
        prevButton.interactable = currentPageIndex > 0;
        nextButton.interactable = currentPageIndex < currentStoryPages.Count - 1;
        saveButton.interactable = currentStoryPages.Count > 0;
    }
}
