using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClassStudentManagement : MonoBehaviour
{
    public GameObject studentListPanel;
    public GameObject noStudentsMessage;
    public GameObject addContent;

    public GameObject userPrefab;

    public static ClassStudentManagement Instance { get; private set; }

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
        //    for (int i = 0; i < http.Instance.classes.documents[http.Instance.currentClassIndex].users.Count; i++)
        //    {
        //        int userIndex = -1;

        //        for (int j = 0; j < http.Instance.userList.Count; j++)
        //        {
        //            if (http.Instance.classes.documents[http.Instance.currentClassIndex].users[i] == http.Instance.userList[j]._id)
        //            {
        //                userIndex = j;
        //                break;
        //            }
        //        }

        //        GameObject newUser = Instantiate(userPrefab, studentListPanel.transform);
        //        newUser.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.userList[userIndex]._id;
        //        newUser.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.userList[userIndex].username;
        //        newUser.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.userList[userIndex].email;
        //        newUser.transform.GetChild(0).GetChild(4).GetComponent<TMP_Text>().text = http.Instance.userList[userIndex].score.ToString();
        //        newUser.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (studentListPanel.transform.childCount - 1));
        //        int index = userIndex;
        //        newUser.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
        //        {
        //            DeleteUser(index);
        //        });
        //    }
        //}

        //if (studentListPanel.transform.childCount == 0)
        //{
        //    noStudentsMessage.SetActive(true);
        //}
        //else
        //{
        //    noStudentsMessage.SetActive(false);
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddUser()
    {
        addContent.SetActive(true);
        addContent.transform.GetChild(1).GetComponent<TMP_Text>().text = "Add Students";
        addContent.transform.GetChild(2).GetComponent<TMP_InputField>().text = "Search students...";
        int childCount = addContent.transform.GetChild(3).GetChild(0).GetChild(0).childCount;

        for (int i = 0; i < childCount; i++)
        {
            DestroyImmediate(addContent.transform.GetChild(3).GetChild(0).GetChild(0).GetChild(i).gameObject);
            i -= 1;
            childCount -= 1;
        }

        for (int i = 0; i < http.Instance.userList.Count; i++)
        {
            bool found = false;

            if (http.Instance.currentClassIndex != -1)
            {
                for (int j = 0; j < http.Instance.classes.documents[http.Instance.currentClassIndex].users.Count; j++)
                {
                    if (http.Instance.classes.documents[http.Instance.currentClassIndex].users[j] == http.Instance.userList[i]._id)
                    {
                        found = true;
                        break;
                    }
                }
            }
            else
            {
                for (int j = 0; j < studentListPanel.transform.childCount; j++)
                {
                    if (studentListPanel.transform.GetChild(j).GetChild(1).GetComponent<TMP_Text>().text == http.Instance.userList[i]._id)
                    {
                        found = true;
                        break;
                    }
                }
            }

            if (found == false && http.Instance.userList[i].userCategory == "student")
            {
                GameObject newUser = Instantiate(userPrefab, addContent.transform.GetChild(3).GetChild(0).GetChild(0));
                newUser.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.userList[i]._id;
                newUser.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.userList[i].username;
                newUser.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.userList[i].email;
                newUser.transform.GetChild(0).GetChild(4).GetComponent<TMP_Text>().text = http.Instance.userList[i].score.ToString();
                newUser.transform.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (addContent.transform.GetChild(3).GetChild(0).GetChild(0).childCount - 1));
                int userIndex = i;
                newUser.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() =>
                {
                    AddUser(userIndex);
                });
            }
        }

        if (addContent.transform.GetChild(3).GetChild(0).GetChild(0).childCount == 0)
        {
            addContent.transform.GetChild(4).gameObject.SetActive(true);
            addContent.transform.GetChild(4).GetComponent<TMP_Text>().text = "No students found";
        }
        else
        {
            addContent.transform.GetChild(4).gameObject.SetActive(false);
        }
    }

    public void AddUser(int index)
    {
        addContent.SetActive(false);

        GameObject newUser = Instantiate(userPrefab, studentListPanel.transform);
        newUser.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.userList[index]._id;
        newUser.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.userList[index].username;
        newUser.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = http.Instance.userList[index].email;
        newUser.transform.GetChild(0).GetChild(4).GetComponent<TMP_Text>().text = http.Instance.userList[index].score.ToString();
        newUser.GetComponent<RectTransform>().anchoredPosition = new Vector3(-4, 565 - 105 * (studentListPanel.transform.childCount - 1));
        int userIndex = studentListPanel.transform.childCount - 1;
        newUser.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
        {
            DeleteUser(userIndex);
        });

        if (studentListPanel.transform.childCount == 0)
        {
            noStudentsMessage.SetActive(true);
        }
        else
        {
            noStudentsMessage.SetActive(false);
        }
    }

    public void DeleteUser(int index)
    {
        for (int i = index + 1; i < studentListPanel.transform.childCount; i++)
        {
            studentListPanel.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector3(-4f, 565 - 105 * (i - 1), 0);
        }

        if (http.Instance.currentClassIndex != -1)
        {
            http.Instance.classes.documents[http.Instance.currentClassIndex].users.RemoveAt(index);
        }

        Destroy(studentListPanel.transform.GetChild(index).gameObject);

        if (studentListPanel.transform.childCount == 0)
        {
            noStudentsMessage.SetActive(true);
        }
        else
        {
            noStudentsMessage.SetActive(false);
        }
    }
}
