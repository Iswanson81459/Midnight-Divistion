using UnityEngine;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour
{
    public bool shouldHideSelf = false; // Option to hide the button after opening the menu

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenMenu(GameObject menu)
    {
        // Check if the menu GameObject is assigned before trying to open it
        if (menu != null)
        {
            menu.SetActive(true);
            Debug.Log("Menu opened!");

            // Optionally hide the button after opening the menu
            if (shouldHideSelf)
            {
                this.transform.parent.gameObject.SetActive(false); // Assuming the button is a child of the menu
            }
                
        }
        else
        {
            Debug.LogError("Menu GameObject is not assigned!");
        }
    }

    // method to specifically close the menu, and not open another menu
    public void CloseMenu()
    {
        // Code to close the menu goes here
        Debug.Log("Menu closed!");
    }

    public void LoadLevel(GameObject level)
    {
        // Might want to add the loading screen, we input our level in the loading scene and then load the level from there, so we can have a loading screen in between

        Debug.Log("Loading level...");
    }
}
