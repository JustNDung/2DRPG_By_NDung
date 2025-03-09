using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class UI : MonoBehaviour
{
    public UI_ItemToolTip itemToolTip;
    public UI_StatToolTip statToolTip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Switch to the given menu, and hide all other menus.
    /// </summary>
    /// <param name="menu">The menu to switch to. If null, all menus will be hidden.</param>
    public void SwitchTo(GameObject menu) {
        for (int i = 0; i < transform.childCount; i++) {
            transform.GetChild(i).gameObject.SetActive(false);
        }

        if (menu != null) {
            menu.SetActive(true);
        }
    }
}
