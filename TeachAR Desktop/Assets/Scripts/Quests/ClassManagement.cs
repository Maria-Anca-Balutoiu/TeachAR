using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuestBuilding;

public class ClassManagement : MonoBehaviour
{
    public static ClassManagement Instance { get; private set; }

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
        if (MenuButtons.Instance.classesPanel != null)
        {
            StartCoroutine(http.Instance.GetClasses("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", true));
            StartCoroutine(http.Instance.GetUsers("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", false));
            StartCoroutine(http.Instance.GetQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", false));
        }
        else
        {
            if (http.Instance.currentClass != "")
            {
                DisplayClass();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddClass()
    {
        string classTitle = MenuButtons.Instance.cTitle.transform.GetComponent<TMP_InputField>().text;
        string users = "[";
        string quests = "[";
        bool first = true;

        for (int i = 0; i < MenuButtons.Instance.cUsers.transform.childCount; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                users += ", ";
            }

            users += "\"" + MenuButtons.Instance.cUsers.transform.GetChild(i).GetChild(1).GetComponent<TMP_Text>().text + "\"";
        }

        first = true;

        for (int i = 0; i < MenuButtons.Instance.cQuests.transform.childCount; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                quests += ", ";
            }

            quests += "\"" + MenuButtons.Instance.cQuests.transform.GetChild(i).GetChild(1).GetComponent<TMP_Text>().text + "\"";
        }

        users += "]";
        quests+= "]";

        if (http.Instance.currentClass == "")
        {
            StartCoroutine(http.Instance.AddClass("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", classTitle, users, quests));
        }
        else
        {
            StartCoroutine(http.Instance.UpdateClass("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", classTitle, users, quests));
        }

        
    }

    public void DisplayClass()
    {
        for (int i = 0; i < http.Instance.classes.documents.Count; i++)
        {
            if (http.Instance.currentClass == http.Instance.classes.documents[i]._id)
            {
                MenuButtons.Instance.cTitle.transform.GetComponent<TMP_InputField>().text = http.Instance.classes.documents[i].title;

                if (http.Instance.classes.documents[i].users.Count != 0)
                {
                    for (int j = 0; j < http.Instance.classes.documents[i].users.Count; j++)
                    {
                        int userIndex = -1;

                        for (int k = 0; k < http.Instance.userList.Count; k++)
                        {
                            if (http.Instance.classes.documents[i].users[j] == http.Instance.userList[k]._id)
                            {
                                userIndex = k;
                                break;
                            }
                        }

                        GameObject newUser = Instantiate(ClassStudentManagement.Instance.userPrefab, ClassStudentManagement.Instance.studentListPanel.transform);
                        newUser.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.classes.documents[i].users[j];
                        newUser.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.userList[userIndex].username;
                        newUser.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.userList[userIndex].email;
                        newUser.transform.GetChild(0).GetChild(4).GetComponent<TMP_Text>().text = http.Instance.userList[i].score.ToString();
                        newUser.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (ClassStudentManagement.Instance.studentListPanel.transform.childCount - 1));
                        int index = i;
                        newUser.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            ClassStudentManagement.Instance.DeleteUser(index);
                        });

                        ClassStudentManagement.Instance.noStudentsMessage.SetActive(false);
                    }
                }
                else
                {
                    ClassStudentManagement.Instance.noStudentsMessage.SetActive(true);
                }

                if (http.Instance.classes.documents[i].quests.Count != 0)
                {
                    for (int j = 0; j < http.Instance.classes.documents[i].quests.Count; j++)
                    {
                        int questIndex = -1;

                        for (int k = 0; k < http.Instance.quests.documents.Count; k++)
                        {
                            if (http.Instance.classes.documents[i].quests[j] == http.Instance.quests.documents[k]._id)
                            {
                                questIndex = k;
                                break;
                            }
                        }

                        GameObject newQuest = Instantiate(ClassQuestManagement.Instance.questPrefab, ClassQuestManagement.Instance.questListPanel.transform);
                        newQuest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.classes.documents[i].quests[j];
                        newQuest.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[questIndex].title;
                        newQuest.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.quests.documents[questIndex].preview;
                        newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (ClassQuestManagement.Instance.questListPanel.transform.childCount - 1));
                        int index = i;
                        newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            ClassQuestManagement.Instance.DeleteQuest(index);
                        });

                        ClassQuestManagement.Instance.noQuestsMessage.SetActive(false);
                    }
                }
                else
                {
                    ClassQuestManagement.Instance.noQuestsMessage.SetActive(true);
                }

                break;
            }
        }
    }
}
