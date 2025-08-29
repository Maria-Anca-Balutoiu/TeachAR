using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SearchDestination : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Search()
    {
        //Debug.Log(MenuButtons.Instance.searchMenu.transform.GetChild(1));
        //Debug.Log(MenuButtons.Instance.searchMenu.transform.GetChild(1).GetComponent<InputField>());
        CheckSearch(MenuButtons.Instance.searchMenu.transform.GetChild(1).GetComponent<InputField>().text);
    }

    public void CheckSearch(string searchedWord)
    {
        int buildings = 0;

        for (int i = 0; i < MenuButtons.Instance.searchMenu.transform.GetChild(2).GetChild(0).GetChild(0).childCount; i++)
        {
            int destinations = 0;

            for (int j = 0; j < MenuButtons.Instance.searchMenu.transform.GetChild(2).GetChild(0).GetChild(0).GetChild(i).GetChild(1).GetChild(0).GetChild(0).childCount; j++)
            {
                if (MenuButtons.Instance.searchMenu.transform.GetChild(2).GetChild(0).GetChild(0).GetChild(i).GetChild(1).GetChild(0).GetChild(0).GetChild(j).GetChild(0).GetComponent<TMP_Text>().text.Contains(searchedWord))
                {
                    MenuButtons.Instance.searchMenu.transform.GetChild(2).GetChild(0).GetChild(0).GetChild(i).GetChild(1).GetChild(0).GetChild(0).GetChild(j).GetComponent<Button>().interactable = true;
                    destinations += 1;
                }
                else
                {
                    MenuButtons.Instance.searchMenu.transform.GetChild(2).GetChild(0).GetChild(0).GetChild(i).GetChild(1).GetChild(0).GetChild(0).GetChild(j).GetComponent<Button>().interactable = false;
                }
            }

            if (destinations != 0)
            {
                buildings += 1;
            }
        }

        if (buildings == 0)
        {
            MenuButtons.Instance.searchMenu.transform.GetChild(2).gameObject.SetActive(false);
            MenuButtons.Instance.searchMenu.transform.GetChild(3).gameObject.SetActive(true);
        }
        else
        {
            MenuButtons.Instance.searchMenu.transform.GetChild(2).gameObject.SetActive(true);
            MenuButtons.Instance.searchMenu.transform.GetChild(3).gameObject.SetActive(false);
        }
    }
}
