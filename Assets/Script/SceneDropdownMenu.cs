using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SceneDropdownMenu : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown sceneDropdown; // Reference to the Dropdown UI component

    private void Start()
    {
        PopulateDropdown();
        SetCurrentSceneAsSelected();
        sceneDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    private void PopulateDropdown()
    {
        // Clear existing options
        sceneDropdown.ClearOptions();

        // Get scene names from Build Settings
        var sceneNames = new System.Collections.Generic.List<string>();
        int sceneCount = SceneManager.sceneCountInBuildSettings;

        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath); // Extract scene name
            sceneNames.Add(sceneName);
        }

        // Add scene names to dropdown options
        sceneDropdown.AddOptions(sceneNames);
    }

    private void SetCurrentSceneAsSelected()
    {
        // Get the name of the currently active scene
        string currentSceneName = SceneManager.GetActiveScene().name;

        // Find the index of the current scene in the dropdown options
        int currentIndex = sceneDropdown.options.FindIndex(option => option.text == currentSceneName);

        // Set the dropdown value to the current scene index
        if (currentIndex != -1)
        {
            sceneDropdown.value = currentIndex;
        }
    }

    private void OnDropdownValueChanged(int index)
    {
        // Load the selected scene
        SceneManager.LoadScene(index);
    }

    private void OnDestroy()
    {
        // Remove listener to avoid memory leaks
        sceneDropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
    }
}