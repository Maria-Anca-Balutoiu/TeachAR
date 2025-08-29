using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClassQuestManagement : MonoBehaviour
{
    public GameObject questListPanel;
    public GameObject noQuestsMessage;
    public GameObject addContent;

    public GameObject questPrefab;

    public static ClassQuestManagement Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        //if (http.Instance.currentClassIndex != -1)
        //{
        //    for (int i = 0; i < http.Instance.classes.documents[http.Instance.currentClassIndex].quests.Count; i++)
        //    {
        //        int questIndex = -1;

        //        for (int j = 0; j < http.Instance.quests.documents.Count; j++)
        //        {
        //            if (http.Instance.classes.documents[http.Instance.currentClassIndex].quests[i] == http.Instance.quests.documents[j]._id)
        //            {
        //                questIndex = j;
        //                break;
        //            }
        //        }

        //        GameObject newQuest = Instantiate(questPrefab, questListPanel.transform);
        //        newQuest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[questIndex]._id;
        //        newQuest.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[questIndex].title;
        //        newQuest.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.quests.documents[questIndex].preview;
        //        newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (questListPanel.transform.childCount - 1));
        //        int index = questIndex;
        //        newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
        //        {
        //            DeleteQuest(index);
        //        });
        //    }
        //}

        //if (questListPanel.transform.childCount == 0)
        //{
        //    noQuestsMessage.SetActive(true);
        //}
        //else
        //{
        //    noQuestsMessage.SetActive(false);
        //}
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddQuest()
    {
        addContent.SetActive(true);
        addContent.transform.GetChild(1).GetComponent<TMP_Text>().text = "Add Quests";
        addContent.transform.GetChild(2).GetComponent<TMP_InputField>().text = "Search quests...";
        int childCount = addContent.transform.GetChild(3).GetChild(0).GetChild(0).childCount;

        for (int i = 0; i < childCount; i++)
        {
            DestroyImmediate(addContent.transform.GetChild(3).GetChild(0).GetChild(0).GetChild(i).gameObject);
            i -= 1;
            childCount -= 1;
        }

        for (int i = 0; i < http.Instance.quests.documents.Count; i++)
        {
            bool found = false;

            if (http.Instance.currentClassIndex != -1)
            {
                for (int j = 0; j < http.Instance.classes.documents[http.Instance.currentClassIndex].quests.Count; j++)
                {
                    if (http.Instance.classes.documents[http.Instance.currentClassIndex].quests[j] == http.Instance.quests.documents[i]._id)
                    {
                        found = true;
                        break;
                    }
                }
            }
            else
            {
                for (int j = 0; j < questListPanel.transform.childCount; j++)
                {
                    if (questListPanel.transform.GetChild(j).GetChild(1).GetComponent<TMP_Text>().text == http.Instance.quests.documents[i]._id)
                    {
                        found = true;
                        break;
                    }
                }
            }

            if (found == false)
            { 
                GameObject newQuest = Instantiate(questPrefab, addContent.transform.GetChild(3).GetChild(0).GetChild(0));
                newQuest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i]._id;
                newQuest.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].title;
                newQuest.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].preview;
                newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (addContent.transform.GetChild(3).GetChild(0).GetChild(0).childCount - 1));
                int questIndex = i;
                newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                {
                    AddQuest(questIndex);
                });
            }
        }

        if (addContent.transform.GetChild(3).GetChild(0).GetChild(0).childCount == 0)
        {
            addContent.transform.GetChild(4).gameObject.SetActive(true);
            addContent.transform.GetChild(4).GetComponent<TMP_Text>().text = "No quests found";
        }
        else
        {
            addContent.transform.GetChild(4).gameObject.SetActive(false);
        }
    }

    public void AddQuest(int index)
    {
        addContent.SetActive(false);

        GameObject newQuest = Instantiate(questPrefab, questListPanel.transform);
        newQuest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[index]._id;
        newQuest.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].title;
        newQuest.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].preview;
        newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (questListPanel.transform.childCount - 1));
        int questIndex = questListPanel.transform.childCount - 1;
        newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
        {
            DeleteQuest(questIndex);
        });

        if (questListPanel.transform.childCount == 0)
        {
            noQuestsMessage.SetActive(true);
        }
        else
        {
            noQuestsMessage.SetActive(false);
        }
    }

    public void DeleteQuest(int index)
    {
        for (int i = index + 1; i < questListPanel.transform.childCount; i++)
        {
            questListPanel.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector3(-4f, 565 - 105 * (i - 1), 0);
        }

        if (http.Instance.currentClassIndex != -1)
        { 
            http.Instance.classes.documents[http.Instance.currentClassIndex].quests.RemoveAt(index);
        }

        Destroy(questListPanel.transform.GetChild(index).gameObject);

        if (questListPanel.transform.childCount == 0)
        {
            noQuestsMessage.SetActive(true);
        }
        else
        {
            noQuestsMessage.SetActive(false);
        }
    }
}
