using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using QRCodeShareMain;
using SimpleFileBrowser;
using static QuestEdit;
using System.Threading.Tasks;

public class MenuButtons : MonoBehaviour
{
    public InputField username;
    public InputField password;
    public GameObject userViewPanel;
    public GameObject userEditPanel;
    public GameObject userAddPanel;
    public GameObject buildingPanel;

    public GameObject editQuestPanel;
    public GameObject qTitle;
    public GameObject qPreview;
    public GameObject qDescription;
    public GameObject qNumberOfStudents;
    public GameObject qTime;
    public GameObject qStart;
    public GameObject qStartCoordinates;
    public GameObject qSkippable;
    public GameObject qScore;
    public GameObject qBadge;
    public GameObject qPrize;
    public GameObject qCheckpointsPanel;

    public GameObject editCheckpointPanel;
    public GameObject cpTitle;
    public GameObject cpTask;
    public GameObject cpCoordinates;
    public GameObject cpScore;
    public GameObject cpHint;
    public GameObject cpScoreToSkip;
    public GameObject cpCheckpointsPanel;
    public GameObject cpExperiment;
    public GameObject cpQR;
    public GameObject cpImage;
    public GameObject cpQuiz;
    public GameObject cpPlayer;

    public GameObject editQuestionPanel;
    public GameObject qQuestion;
    public GameObject qAnswers;

    public GameObject ground;
    public GameObject building;
    public GameObject floor;

    public GameObject questButton;
    public GameObject questsPanel;
    public GameObject classesPanel;

    public GameObject cTitle;
    public GameObject cUsers;
    public GameObject cQuests;

    public static MenuButtons Instance { get; private set; }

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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Login()
    {
        StartCoroutine(http.Instance.Login("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", 
            username.text, password.text));
    }

    public void Users()
    {
        SceneManager.LoadScene(3);
    }

    public void AddUser()
    {
        GameObject newAddUserPanel = Instantiate(userAddPanel);
        newAddUserPanel.transform.SetParent(userAddPanel.transform.parent);
        newAddUserPanel.SetActive(true);

        GameObject newViewUserPanel = Instantiate(userViewPanel);
        newViewUserPanel.transform.SetParent(userViewPanel.transform.parent);
        newViewUserPanel.SetActive(false);
        UsersInit.Instance.viewUserPanels.Add(newViewUserPanel);

        GameObject newEditUserPanel = Instantiate(userEditPanel);
        newEditUserPanel.transform.SetParent(userEditPanel.transform.parent);
        newEditUserPanel.SetActive(false);
        UsersInit.Instance.editUserPanels.Add(newEditUserPanel);

        GameObject delete = new GameObject();
        GameObject save = new GameObject();

        foreach (Transform component in newViewUserPanel.GetComponentsInChildren<Transform>())
        {
            if (component.gameObject.name == "EditButton")
            {
                component.gameObject.GetComponent<Button>().onClick.AddListener(delegate { UsersInit.Instance.EditUser(newViewUserPanel, newEditUserPanel); });
            }

            if (component.gameObject.name == "DeleteButton")
            {
                delete = component.gameObject;
            }
        }

        foreach (Transform component in newEditUserPanel.GetComponentsInChildren<Transform>())
        {
            if (component.gameObject.name == "SaveButton")
            {
                save = component.gameObject;
            }
        }

        foreach (Transform component in newAddUserPanel.GetComponentsInChildren<Transform>())
        {
            if (component.gameObject.name == "Password")
            {
                const string glyphs = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()-_=+[]{}:;',.?";
                int charAmount = UnityEngine.Random.Range(5, 10);
                component.gameObject.GetComponent<TMP_Text>().text = "";

                for (int i = 0; i < charAmount; i++)
                {
                    component.gameObject.GetComponent<TMP_Text>().text += glyphs[UnityEngine.Random.Range(0, glyphs.Length)];
                }

            }

            if (component.gameObject.name == "Username")
            {
                foreach (Transform usernameComponent in newAddUserPanel.GetComponentsInChildren<Transform>())
                {
                    if (usernameComponent.gameObject.name == "Name")
                    {
                        usernameComponent.gameObject.GetComponent<TMP_InputField>().onValueChanged.AddListener(delegate { UpdateUsername(component.gameObject, usernameComponent.gameObject); });
                        break;
                    }
                }
            }

            if (component.gameObject.name == "SaveButton")
            {
                component.gameObject.GetComponent<Button>().onClick.AddListener(delegate { UsersInit.Instance.CreateUser(newViewUserPanel, newEditUserPanel, newAddUserPanel, delete, save, buildingPanel, http.Instance.userList.Count); });
            }

            if (component.gameObject.name == "RemoveBuildings")
            {
                Transform newParent = newAddUserPanel.transform.Find("AddBuildings");

                for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
                {
                    StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                        http.Instance.currentUser.buildings[i], component.GetChild(0).GetChild(0).GetChild(0).transform, 
                        newParent.GetChild(0).GetChild(0).GetChild(0).transform, buildingPanel, i, http.Instance.userList.Count, true, null, false));
                }            
            }
        }
    }

    public void UpdateUsername(GameObject username, GameObject name)
    {
        username.GetComponent<TMP_Text>().text = name.GetComponent<TMP_InputField>().text.ToLower().Replace(' ', '.');
    }

    public void BackAdminMenu()
    {
        SceneManager.LoadScene(2);
    }    

    public void Buildings()
    {
        SceneManager.LoadScene(1);
    }

    public void Statistics()
    {
        SceneManager.LoadScene(10);
    }

    public void Classes()
    {
        SceneManager.LoadScene(9);
    }

    public void AddClass()
    {
        SceneManager.LoadScene(8);
    }

    public void Quests()
    {
        SceneManager.LoadScene(5);
    }

    public void Grades()
    {
        SceneManager.LoadScene(7);
    }

    public void EnrollUsers()
    {
        ClassStudentManagement.Instance.AddUser();
    }

    public void AddQuestToClass()
    {
        ClassQuestManagement.Instance.AddQuest();
    }

    public void CancelAddUserContent()
    {
        ClassStudentManagement.Instance.addContent.SetActive(false);
    }

    public void AddQuest()
    {
        SceneManager.LoadScene(6);
    }

    public void SaveQuest()
    {
        QuestEdit.Instance.AddQuest();
    }

    public void SaveClass()
    {
        ClassManagement.Instance.AddClass();
    }

    public void SelectStartPoint()
    {
        editQuestPanel.SetActive(false);
        editCheckpointPanel.SetActive(false);
        ground.SetActive(true);
        building.SetActive(true);
        floor.SetActive(true);
    }

    public void AddOption(int index, GameObject parent)
    {
        if (parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 1 == index &&
            parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(index).GetComponent<TMP_InputField>().text != null &&
            parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(index).GetComponent<TMP_InputField>().text != "")
        {
            GameObject newOption = Instantiate(parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).gameObject,
                parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
            newOption.transform.GetComponent<TMP_InputField>().text = "";
            newOption.transform.SetParent(parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
            newOption.GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, 127 - 35 * (parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 1), 0);
            int option = parent.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 1;
            newOption.transform.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                AddOption(option, parent);
            });
        }
    }

    public void DeleteQuest(int index)
    {
        for (int i = index + 1; i < http.Instance.quests.documents.Count; i++)
        {
            questsPanel.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (i - 1), 0);
        }

        string id = http.Instance.quests.documents[index]._id;
        http.Instance.quests.documents.RemoveAt(index);
        Destroy(questsPanel.transform.GetChild(index).gameObject);
        StartCoroutine(http.Instance.DeleteQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", id));
    }

    public void DeleteClass(int index)
    {
        for (int i = index + 1; i < http.Instance.classes.documents.Count; i++)
        {
            classesPanel.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (i - 1), 0);
        }

        string id = http.Instance.classes.documents[index]._id;
        http.Instance.classes.documents.RemoveAt(index);
        Destroy(classesPanel.transform.GetChild(index).gameObject);
        StartCoroutine(http.Instance.DeleteClass("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", id));
    }

    public void AddCheckpoint()
    {
        editQuestPanel.SetActive(false);
        editCheckpointPanel.SetActive(true);
        QuestEdit.Instance.checkpoint = true;
        QuestEdit.Instance.newCheckpoint = -1;
        QuestEdit.Instance.AddCheckpoint(-1);
    }

    public void SaveCheckpoint()
    {
        editQuestPanel.SetActive(true);
        editCheckpointPanel.SetActive(false);
        QuestEdit.Instance.checkpoint = false;
        StartCoroutine(QuestEdit.Instance.AddCheckpoint());
    }

    public void AddQuestion()
    {
        editCheckpointPanel.SetActive(false);
        editQuestionPanel.SetActive(true);
        QuestEdit.Instance.AddQuestion(-1);
    }

    public void SaveQuestion()
    {
        editCheckpointPanel.SetActive(true);
        editQuestionPanel.SetActive(false);
        QuestEdit.Instance.SaveQuestion();
    }

    public void Experiment()
    {
        if (cpExperiment.transform.GetComponent<Toggle>().isOn)
        {
            cpQR.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpQR.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
            cpImage.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpImage.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
            cpQuiz.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpQuiz.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
        }
    }

    public async void QRCode()
    {
        if (cpQR.transform.GetComponent<Toggle>().isOn)
        {
            cpQR.transform.GetChild(1).GetChild(0).gameObject.SetActive(true);
            cpQR.transform.GetChild(1).GetChild(1).gameObject.SetActive(true);

            Texture2D QRCodeImage = new Texture2D(1, 1);

            if (QuestEdit.Instance.newCheckpoint == -1)
            {
                QRImageProperties properties = new QRImageProperties(500, 500, 50);
                QRCodeImage = QRCodeShare.CreateQRCodeImage(cpTitle.transform.GetComponent<TMP_InputField>().text + " " + cpCoordinates.GetComponent<Text>().text, properties);
                ShowImage(cpQR.transform.GetChild(1).GetChild(1).GetComponent<Image>(), QRCodeImage);
            }
            else
            {
                if (QuestEdit.Instance.checkpoints[QuestEdit.Instance.newCheckpoint].qr != "" && QuestEdit.Instance.checkpoints[QuestEdit.Instance.newCheckpoint].qr != null)
                {
                    byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(QuestEdit.Instance.checkpoints[QuestEdit.Instance.newCheckpoint].qr);
                    QRCodeImage.LoadImage(byteArray);
                    ShowImage(cpQR.transform.GetChild(1).GetChild(1).GetComponent<Image>(), QRCodeImage);
                }
                else
                {
                    QRImageProperties properties = new QRImageProperties(500, 500, 50);
                    QRCodeImage = QRCodeShare.CreateQRCodeImage(cpTitle.transform.GetComponent<TMP_InputField>().text + " " + cpCoordinates.GetComponent<Text>().text, properties);
                    ShowImage(cpQR.transform.GetChild(1).GetChild(1).GetComponent<Image>(), QRCodeImage);
                }
            }

            cpQR.transform.GetChild(1).GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
            cpQR.transform.GetChild(1).GetChild(0).GetComponent<Button>().onClick.AddListener( delegate {
                FileBrowser.SetFilters(true, new FileBrowser.Filter("Images", ".png", ".jpg"));
                FileBrowser.ShowSaveDialog((path) =>
                {
                    byte[] bytes = QRCodeImage.EncodeToPNG();
                    System.IO.File.WriteAllBytes(path[0], bytes);
                },
                () => { Debug.Log("Canceled"); }, FileBrowser.PickMode.FilesAndFolders,
                false, null, null, "Save Image", "Save");
            });

            cpImage.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpImage.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
            cpQuiz.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpQuiz.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
        }
    }

    public void Quiz()
    {
        if (cpQuiz.transform.GetComponent<Toggle>().isOn)
        {
            cpQR.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpQR.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
            cpImage.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpImage.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
            cpQuiz.transform.GetChild(1).GetChild(0).gameObject.SetActive(true);
            cpQuiz.transform.GetChild(1).GetChild(1).gameObject.SetActive(true);
        }
    }

    public async void Image()
    {
        if (cpImage.transform.GetComponent<Toggle>().isOn)
        {
            cpImage.transform.GetChild(1).GetChild(0).gameObject.SetActive(true);

            if (QuestEdit.Instance.newCheckpoint == -1)
            {
                cpImage.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
            }
            else
            {
                if (QuestEdit.Instance.checkpoints[QuestEdit.Instance.newCheckpoint].image != "" && QuestEdit.Instance.checkpoints[QuestEdit.Instance.newCheckpoint].image != null)
                {
                    cpImage.transform.GetChild(1).GetChild(1).gameObject.SetActive(true);
                    Texture2D tex = new Texture2D(1, 1);
                    byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(QuestEdit.Instance.checkpoints[QuestEdit.Instance.newCheckpoint].image);
                    tex.LoadImage(byteArray);
                    ShowImage(cpImage.transform.GetChild(1).GetChild(1).GetComponent<Image>(), tex);
                }
                else
                {
                    cpImage.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
                }
            }

            cpImage.transform.GetChild(1).GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
            cpImage.transform.GetChild(1).GetChild(0).GetComponent<Button>().onClick.AddListener(delegate {
                StartCoroutine(ShowLoadDialogCoroutine());
            });

            cpQR.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpQR.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
            cpQuiz.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            cpQuiz.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
        }
    }

    IEnumerator ShowLoadDialogCoroutine()
    {
        FileBrowser.SetFilters(true, new FileBrowser.Filter("Images", ".png", ".jpg"));
        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, false, null, null, "Load Images", "Upload");

        if (FileBrowser.Success)
        {
            for (int i = 0; i < FileBrowser.Result.Length; i++)
            {
                cpImage.transform.GetChild(1).GetChild(1).gameObject.SetActive(true);
                Texture2D tex = new Texture2D(1, 1);
                tex.LoadImage(FileBrowserHelpers.ReadBytesFromFile(FileBrowser.Result[i]));
                ShowImage(cpImage.transform.GetChild(1).GetChild(1).GetComponent<Image>(), tex);
            }
        }
    }

    private void ShowImage(Image showImage, Texture2D image)
    {
        showImage.sprite = ImageProcessing.ConvertTexture2DToSprite(image);
        float imageSize = Mathf.Max(showImage.GetComponent<RectTransform>().sizeDelta.x, showImage.GetComponent<RectTransform>().sizeDelta.y);

        showImage.GetComponent<RectTransform>().sizeDelta = image.width <= image.height ?
            new Vector2(imageSize / image.height * image.width, imageSize) :
            new Vector2(imageSize, imageSize * image.height / image.width);
    }

    public void AddNewQuestion(int index)
    {
        if (qAnswers.transform.childCount - 1 == index &&
            qAnswers.transform.GetChild(index).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text != null &&
            qAnswers.transform.GetChild(index).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text != "")
        {
            GameObject newQuestion = Instantiate(qAnswers.transform.GetChild(0).gameObject, qAnswers.transform);
            newQuestion.transform.GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text = "";
            newQuestion.transform.GetChild(0).GetComponent<Toggle>().isOn = false;
            newQuestion.GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, -30 - 35 * (qAnswers.transform.childCount - 1), 0);
            int option = qAnswers.transform.childCount - 1;
            newQuestion.transform.GetChild(0).GetChild(1).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                AddNewQuestion(option);
            });
        }
    }
}
