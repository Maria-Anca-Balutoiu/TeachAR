using QRCodeShareMain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuestEdit : MonoBehaviour
{
    public class Checkpoint
    {
        public string id;
        public string title;
        public string task;
        public string floor;
        public Vector2 position;
        public string score;
        public string hint;
        public string scoreToSkip;
        public List<int> nextCheckpoint;
        public int experiment;
        public string qr;
        public string image;
        public List<Question> questions;
        public int player1;
        public int player2;
        public int player3;
        public int player4;
    }

    public class Question
    {
        public string id;
        public bool toDelete;
        public string question;
        public List<string> options;
        public List<int> answers;
    }

    public List<Checkpoint> checkpoints;
    public List<Question> questions;
    int qFloor = -1;
    Vector2 qPosition = new Vector2(0, 0);
    int cpFloor = -100;
    Vector2 cpPosition = new Vector2(0, 0);
    public bool checkpoint = false;
    public int newCheckpoint = -1;
    public int newQuestion = -1;

    public static QuestEdit Instance { get; private set; }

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
        if (MenuButtons.Instance.questsPanel != null)
        {
            StartCoroutine(http.Instance.GetQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", true));
        }
        else
        {
            checkpoints = new List<Checkpoint>();
            questions = new List<Question>();

            for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
            {
                StartCoroutine(http.Instance.GetBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.currentUser.buildings[i], true, false));
            }

            MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                MenuButtons.Instance.AddOption(0, MenuButtons.Instance.qBadge);
            });

            MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                MenuButtons.Instance.AddOption(0, MenuButtons.Instance.qPrize);
            });

            if (http.Instance.currentQuest != "")
            {
                StartCoroutine(DisplayQuest());
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && !EventSystem.current.IsPointerOverGameObject())
            {
                if (hit.transform.gameObject.name == "Ground")
                {
                    MenuButtons.Instance.ground.SetActive(false);
                    MenuButtons.Instance.building.SetActive(false);
                    MenuButtons.Instance.floor.SetActive(false);

                    if (checkpoint == false)
                    {
                        MenuButtons.Instance.editQuestPanel.SetActive(true);
                        MenuButtons.Instance.qStartCoordinates.SetActive(true);
                        MenuButtons.Instance.qStartCoordinates.GetComponent<Text>().text = "Floor: " + QuestBuilding.Instance.floors[QuestBuilding.Instance.currentFloor].level +
                            "\nPosition: (" + hit.point.x.ToString("0.00") + ", " + hit.point.z.ToString("0.00") + ")";
                        qFloor = QuestBuilding.Instance.floors[QuestBuilding.Instance.currentFloor].level;
                        qPosition = new Vector2(hit.point.x, hit.point.z);
                    }
                    else
                    {
                        MenuButtons.Instance.editCheckpointPanel.SetActive(true);
                        MenuButtons.Instance.cpCoordinates.SetActive(true);
                        MenuButtons.Instance.cpCoordinates.GetComponent<Text>().text = "Floor: " + QuestBuilding.Instance.floors[QuestBuilding.Instance.currentFloor].level +
                            "\nPosition: (" + hit.point.x.ToString("0.00") + ", " + hit.point.z.ToString("0.00") + ")";
                        cpFloor = QuestBuilding.Instance.floors[QuestBuilding.Instance.currentFloor].level;
                        cpPosition = new Vector2(hit.point.x, hit.point.z);
                    }
                }
            }
        }
    }

    public void AddQuest()
    {
        string questTitle = MenuButtons.Instance.qTitle.transform.GetComponent<TMP_InputField>().text;
        string questPreview = MenuButtons.Instance.qPreview.transform.GetComponent<TMP_InputField>().text;
        string questDescription = MenuButtons.Instance.qDescription.transform.GetComponent<TMP_InputField>().text;
        string questNumberOfStudents = "";
        string questTime = "";
        string questStartFloor = "";
        Vector2 questStartPosition = new Vector2(0, 0);
        string questSkippable = "";
        string questScore = "0";
        string questBadges;
        string questPrize;

        foreach (var toggle in MenuButtons.Instance.qNumberOfStudents.transform.GetComponent<ToggleGroup>().ActiveToggles())
        {
            if (toggle.transform.GetChild(1).GetComponent<Text>().text == "Solo")
            {
                questNumberOfStudents = "1";
            }
            else
            {
                if (toggle.transform.GetChild(1).GetComponent<Text>().text == "2 students")
                {
                    questNumberOfStudents = "2";
                }
                else
                {
                    if (toggle.transform.GetChild(1).GetComponent<Text>().text == "3 students")
                    {
                        questNumberOfStudents = "3";
                    }
                    else
                    {
                        if (toggle.transform.GetChild(1).GetComponent<Text>().text == "4 students")
                        {
                            questNumberOfStudents = "4";
                        }
                    }
                }
            }
        }

        foreach (var toggle in MenuButtons.Instance.qTime.transform.GetComponent<ToggleGroup>().ActiveToggles())
        {
            if (toggle.transform.GetChild(1).GetComponent<Text>().text == "Unlimited")
            {
                questTime = "0";
            }
            else
            {
                questTime = toggle.transform.GetChild(1).GetChild(0).GetComponent<TMP_InputField>().text;
            }
        }

        foreach (var toggle in MenuButtons.Instance.qStart.transform.GetComponent<ToggleGroup>().ActiveToggles())
        {
            if (toggle.transform.GetChild(1).GetComponent<Text>().text == "Anywhere")
            {
                questStartFloor = "-100";
            }
            else
            {
                questStartFloor = qFloor.ToString();
                questStartPosition = qPosition;
            }
        }

        foreach (var toggle in MenuButtons.Instance.qSkippable.transform.GetComponent<ToggleGroup>().ActiveToggles())
        {
            if (toggle.transform.GetChild(1).GetComponent<Text>().text == "No")
            {
                questSkippable = "-1";
            }
            else
            {
                questSkippable = toggle.transform.GetChild(1).GetChild(0).GetComponent<TMP_InputField>().text;
            }
        }

        if (MenuButtons.Instance.qScore.GetComponent<Toggle>().isOn)
        {
            questScore = MenuButtons.Instance.qScore.transform.GetChild(1).GetChild(0).GetComponent<TMP_InputField>().text;
        }

        questBadges = "[";

        if (MenuButtons.Instance.qBadge.GetComponent<Toggle>().isOn)
        {
            bool first = true;

            for (int i = 0; i < MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount; i++)
            {
                if (MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetComponent<TMP_InputField>().text != null &&
                    MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetComponent<TMP_InputField>().text != "")
                {
                    if (first == true)
                    {
                        first = false;
                    }
                    else
                    { 
                        questBadges += ", ";
                    }

                    questBadges += "\"" + MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetComponent<TMP_InputField>().text + "\"";
                }
            }
        }

        questBadges += "]";
        questPrize = "[";

        if (MenuButtons.Instance.qPrize.GetComponent<Toggle>().isOn)
        {
            bool first = true;

            for (int i = 0; i < MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount; i++)
            {
                if (MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetComponent<TMP_InputField>().text != null &&
                    MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetComponent<TMP_InputField>().text != "")
                {
                    if (first == true)
                    {
                        first = false;
                    }
                    else
                    { 
                        questPrize += ", ";
                    }

                    questPrize += "\"" + MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetComponent<TMP_InputField>().text + "\"";
                }
            }
        }

        questPrize += "]";

        if (http.Instance.currentQuest == "")
        {
            StartCoroutine(http.Instance.AddQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", questTitle, questPreview, questDescription,
                questNumberOfStudents, questTime, questStartFloor, questStartPosition, questSkippable, questScore, questBadges, questPrize));
        }
        else
        {
            StartCoroutine(http.Instance.UpdateQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", questTitle, questPreview, questDescription,
                questNumberOfStudents, questTime, questStartFloor, questStartPosition, questSkippable, questScore, questBadges, questPrize));
        }
    }

    public IEnumerator DisplayQuest()
    {
        for (int i = 0; i < http.Instance.quests.documents.Count; i++)
        {
            if (http.Instance.currentQuest == http.Instance.quests.documents[i]._id)
            {
                for (int j = 0; j < http.Instance.quests.documents[i].checkpoints.Count; j++)
                {
                    yield return StartCoroutine(http.Instance.GetCheckpoints("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.quests.documents[i].checkpoints[j]));
                }

                for (int j = 0; j < http.Instance.checkpoints.documents.Count; j++)
                {
                    Checkpoint checkpoint = new Checkpoint();
                    checkpoint.id = http.Instance.checkpoints.documents[j]._id;
                    checkpoint.title = http.Instance.checkpoints.documents[j].title;
                    checkpoint.task = http.Instance.checkpoints.documents[j].task;
                    checkpoint.floor = http.Instance.checkpoints.documents[j].floor;
                    checkpoint.position = new Vector2(http.Instance.checkpoints.documents[j].positionX, http.Instance.checkpoints.documents[j].positionY);
                    checkpoint.score = http.Instance.checkpoints.documents[j].score.ToString();
                    checkpoint.hint = http.Instance.checkpoints.documents[j].hint;
                    checkpoint.scoreToSkip = http.Instance.checkpoints.documents[j].scoreToSkip.ToString();
                    checkpoint.nextCheckpoint = new List<int>();
                    checkpoint.experiment = http.Instance.checkpoints.documents[j].experiment;
                    checkpoint.qr = http.Instance.checkpoints.documents[j].qr;
                    checkpoint.image = http.Instance.checkpoints.documents[j].image;
                    checkpoint.player1 = http.Instance.checkpoints.documents[j].player1;
                    checkpoint.player2 = http.Instance.checkpoints.documents[j].player2;
                    checkpoint.player3 = http.Instance.checkpoints.documents[j].player3;
                    checkpoint.player4 = http.Instance.checkpoints.documents[j].player4;
                    checkpoint.questions = new List<Question>();

                    for (int k = 0; k < http.Instance.checkpoints.documents[j].questions.Count; k++)
                    {
                        yield return StartCoroutine(http.Instance.GetQuestion("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.checkpoints.documents[j].questions[k]));

                        Question newQuestion = new Question();
                        newQuestion.id = http.Instance.question.documents[0]._id;
                        newQuestion.question = http.Instance.question.documents[0].question;
                        newQuestion.toDelete = false;
                        newQuestion.options = new List<string>();
                        newQuestion.answers = new List<int>();

                        for (int ii = 0; ii < http.Instance.question.documents[0].options.Count; ii++)
                        {
                            newQuestion.options.Add(http.Instance.question.documents[0].options[ii]);
                            newQuestion.answers.Add(http.Instance.question.documents[0].answers[ii]);
                        }

                        checkpoint.questions.Add(newQuestion);
                    }

                    for (int k = 0; k < http.Instance.checkpoints.documents[j].nextCheckpoints.Count; k++)
                    {
                        for (int ii = 0; ii < http.Instance.checkpoints.documents.Count; ii++)
                        {
                            if (http.Instance.checkpoints.documents[ii]._id == http.Instance.checkpoints.documents[j].nextCheckpoints[k])
                            {
                                checkpoint.nextCheckpoint.Add(ii);
                                break;
                            }
                        }
                    }

                    checkpoints.Add(checkpoint);

                    GameObject newCheckpoint = Instantiate(MenuButtons.Instance.questButton, MenuButtons.Instance.qCheckpointsPanel.transform);
                    newCheckpoint.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = checkpoint.title;
                    newCheckpoint.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (MenuButtons.Instance.qCheckpointsPanel.transform.childCount - 1), 0);
                    int index = checkpoints.Count - 1;
                    newCheckpoint.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        AddCheckpoint(index);
                    });
                    newCheckpoint.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        DeleteCheckpoint(index);
                    });
                }

                MenuButtons.Instance.qTitle.transform.GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].title;
                MenuButtons.Instance.qPreview.transform.GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].preview;
                MenuButtons.Instance.qDescription.transform.GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].description;
                
                if (http.Instance.quests.documents[i].students == 1)
                {
                    MenuButtons.Instance.qNumberOfStudents.transform.GetChild(0).GetComponent<Toggle>().isOn = true;
                }
                else
                {
                    if (http.Instance.quests.documents[i].students == 2)
                    {
                        MenuButtons.Instance.qNumberOfStudents.transform.GetChild(1).GetComponent<Toggle>().isOn = true;
                    }
                    else
                    {
                        if (http.Instance.quests.documents[i].students == 3)
                        {
                            MenuButtons.Instance.qNumberOfStudents.transform.GetChild(2).GetComponent<Toggle>().isOn = true;
                        }
                        else
                        {
                            if (http.Instance.quests.documents[i].students == 4)
                            {
                                MenuButtons.Instance.qNumberOfStudents.transform.GetChild(3).GetComponent<Toggle>().isOn = true;
                            }
                        }
                    }
                }

                if (http.Instance.quests.documents[i].deadline == 0)
                {
                    MenuButtons.Instance.qTime.transform.GetChild(0).GetComponent<Toggle>().isOn = true;
                }
                else
                {
                    MenuButtons.Instance.qTime.transform.GetChild(1).GetComponent<Toggle>().isOn = true;
                    MenuButtons.Instance.qTime.transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].deadline.ToString();
                }

                if (http.Instance.quests.documents[i].floor == -100)
                {
                    MenuButtons.Instance.qStart.transform.GetChild(0).GetComponent<Toggle>().isOn = true;
                }
                else
                {
                    MenuButtons.Instance.qStart.transform.GetChild(1).GetComponent<Toggle>().isOn = true;
                    MenuButtons.Instance.qStart.transform.GetChild(1).GetChild(1).GetChild(1).GetComponent<Text>().text = "Floor: " + http.Instance.quests.documents[i].floor.ToString() +
                        "\nPosition: (" + http.Instance.quests.documents[i].positionX.ToString("0.00") + ", " + http.Instance.quests.documents[i].positionY.ToString("0.00") + ")";
                }

                if (http.Instance.quests.documents[i].skippable == -1)
                {
                    MenuButtons.Instance.qSkippable.transform.GetChild(0).GetComponent<Toggle>().isOn = true;
                }
                else
                {
                    MenuButtons.Instance.qSkippable.transform.GetChild(1).GetComponent<Toggle>().isOn = true;
                    MenuButtons.Instance.qSkippable.transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].skippable.ToString();
                }

                if (http.Instance.quests.documents[i].score == 0)
                {
                    MenuButtons.Instance.qScore.transform.GetComponent<Toggle>().isOn = false;
                }
                else
                {
                    MenuButtons.Instance.qScore.transform.GetComponent<Toggle>().isOn = true;
                    MenuButtons.Instance.qScore.transform.GetChild(1).GetChild(0).GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].score.ToString();
                }

                if (http.Instance.quests.documents[i].badges.Count != 0)
                {
                    MenuButtons.Instance.qBadge.transform.GetComponent<Toggle>().isOn = true;
                    MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, 127 - 35 * http.Instance.quests.documents[i].badges.Count);

                    for (int j = 0; j < http.Instance.quests.documents[i].badges.Count; j++)
                    {
                        GameObject newOption = Instantiate(MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).gameObject,
                            MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
                        newOption.transform.GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].badges[j];
                        newOption.transform.SetParent(MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
                        newOption.GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, 127 - 35 * (MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 2));
                        int option = MenuButtons.Instance.qBadge.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 1;
                        newOption.transform.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                        {
                            MenuButtons.Instance.AddOption(option, MenuButtons.Instance.qBadge);
                        });
                    }
                }
                else
                {
                    MenuButtons.Instance.qBadge.transform.GetComponent<Toggle>().isOn = false;
                }

                if (http.Instance.quests.documents[i].prize.Count != 0)
                {
                    MenuButtons.Instance.qPrize.transform.GetComponent<Toggle>().isOn = true;
                    MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, 127 - 35 * http.Instance.quests.documents[i].prize.Count);

                    for (int j = 0; j < http.Instance.quests.documents[i].prize.Count; j++)
                    {
                        GameObject newOption = Instantiate(MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).gameObject,
                            MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
                        newOption.transform.GetComponent<TMP_InputField>().text = http.Instance.quests.documents[i].prize[j];
                        newOption.transform.SetParent(MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
                        newOption.GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, 127 - 35 * (MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 2));
                        int option = MenuButtons.Instance.qPrize.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 1;
                        newOption.transform.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                        {
                            MenuButtons.Instance.AddOption(option, MenuButtons.Instance.qPrize);
                        });
                    }
                }
                else
                {
                    MenuButtons.Instance.qPrize.transform.GetComponent<Toggle>().isOn = false;
                }

                break;
            }
        }
    }

    public IEnumerator AddCheckpoint()
    {
        if (newCheckpoint == -1)
        {
            Checkpoint checkpoint = new Checkpoint();
            checkpoint.id = "";
            checkpoint.title = MenuButtons.Instance.cpTitle.transform.GetComponent<TMP_InputField>().text;
            checkpoint.task = MenuButtons.Instance.cpTask.transform.GetComponent<TMP_InputField>().text;
            checkpoint.floor = "";
            checkpoint.position = new Vector2(0, 0);
            checkpoint.score = MenuButtons.Instance.cpScore.transform.GetComponent<TMP_InputField>().text;
            checkpoint.hint = MenuButtons.Instance.cpHint.transform.GetComponent<TMP_InputField>().text;
            checkpoint.scoreToSkip = MenuButtons.Instance.cpScoreToSkip.transform.GetComponent<TMP_InputField>().text;
            checkpoint.nextCheckpoint = new List<int>();
            checkpoint.questions = new List<Question>();

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(0).GetComponent<Toggle>().isOn == true)
            {
                checkpoint.player1 = 1;
            }
            else
            {
                checkpoint.player1 = 0;
            }

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(1).gameObject.activeSelf == true)
            {
                if (MenuButtons.Instance.cpPlayer.transform.GetChild(1).GetComponent<Toggle>().isOn == true)
                {
                    checkpoint.player2 = 1;
                }
                else
                {
                    checkpoint.player2 = 0;
                }
            }
            else
            {
                checkpoint.player2 = 0;
            }

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(2).gameObject.activeSelf == true)
            {
                if (MenuButtons.Instance.cpPlayer.transform.GetChild(2).GetComponent<Toggle>().isOn == true)
                {
                    checkpoint.player3 = 1;
                }
                else
                {
                    checkpoint.player3 = 0;
                }
            }
            else
            {
                checkpoint.player3 = 0;
            }

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(3).gameObject.activeSelf == true)
            {
                if (MenuButtons.Instance.cpPlayer.transform.GetChild(3).GetComponent<Toggle>().isOn == true)
                {
                    checkpoint.player4 = 1;
                }
                else
                {
                    checkpoint.player4 = 0;
                }
            }
            else
            {
                checkpoint.player4 = 0;
            }

            if (cpFloor == -100)
            {
                checkpoint.floor = "-100";
            }
            else
            {
                checkpoint.floor = cpFloor.ToString();
                checkpoint.position = cpPosition;
            }

            if (MenuButtons.Instance.cpExperiment.transform.GetComponent<Toggle>().isOn)
            {
                checkpoint.experiment = 1;
                checkpoint.qr = "";
                checkpoint.image = "";
                checkpoint.questions.Clear();
            }

            if (MenuButtons.Instance.cpQR.transform.GetComponent<Toggle>().isOn)
            {
                checkpoint.experiment = 0;
                checkpoint.image = "";
                QRImageProperties properties = new QRImageProperties(500, 500, 50);
                Texture2D QRCodeImage = QRCodeShare.CreateQRCodeImage(MenuButtons.Instance.cpTitle.transform.GetComponent<TMP_InputField>().text + " " + MenuButtons.Instance.cpCoordinates.transform.GetComponent<Text>().text, properties);
                byte[] fileData = QRCodeImage.EncodeToPNG();
                Task<string> uploadTask = http.Instance.fileUploader.UploadFileInChunksAsync(fileData, "Checkpoint " + checkpoint.title);
                yield return new WaitUntil(() => uploadTask.IsCompleted);
                checkpoint.qr = uploadTask.Result;
                checkpoint.questions.Clear();
            }

            if (MenuButtons.Instance.cpImage.transform.GetComponent<Toggle>().isOn)
            {
                checkpoint.experiment = 0;
                checkpoint.qr = "";
                Texture2D tex = MenuButtons.Instance.cpImage.transform.GetChild(1).GetChild(1).GetComponent<Image>().sprite.texture;
                byte[] fileData = tex.EncodeToPNG();
                Task<string> uploadTask = http.Instance.fileUploader.UploadFileInChunksAsync(fileData, "Checkpoint " + checkpoint.title);
                yield return new WaitUntil(() => uploadTask.IsCompleted);
                checkpoint.image = uploadTask.Result;
                checkpoint.questions.Clear();
            }

            if (MenuButtons.Instance.cpQuiz.transform.GetComponent<Toggle>().isOn)
            {
                checkpoint.experiment = 0;
                checkpoint.qr = "";
                checkpoint.image = "";

                for (int i = 0; i < questions.Count; i++)
                {
                    Question newQuestion = new Question();
                    newQuestion.question = questions[i].question;
                    newQuestion.options = new List<string>();
                    newQuestion.answers = new List<int>();
                    newQuestion.id = questions[i].id;
                    newQuestion.toDelete = questions[i].toDelete;

                    for (int j = 0; j < questions[i].options.Count; j++)
                    {
                        if (questions[i].toDelete == false)
                        {
                            newQuestion.options.Add(questions[i].options[j]);
                            newQuestion.answers.Add(questions[i].answers[j]);
                        }
                    }

                    checkpoint.questions.Add(newQuestion);
                }
            }

            for (int i = 0; i < MenuButtons.Instance.cpCheckpointsPanel.transform.childCount; i++)
            {
                if (MenuButtons.Instance.cpCheckpointsPanel.transform.GetChild(i).GetChild(0).GetComponent<Image>().color == new Color(111.0f / 255.0f, 135.0f / 255.0f, 205.0f / 255.0f))
                {
                    checkpoint.nextCheckpoint.Add(int.Parse(MenuButtons.Instance.cpCheckpointsPanel.transform.GetChild(i).name));
                }
            }

            checkpoints.Add(checkpoint);

            GameObject newCheckpoint = Instantiate(MenuButtons.Instance.questButton, MenuButtons.Instance.qCheckpointsPanel.transform);
            newCheckpoint.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = checkpoint.title;
            int childCount = 0;

            for (int i = 0; i < MenuButtons.Instance.qCheckpointsPanel.transform.childCount - 1; i++)
            {
                if (checkpoints[i].floor != "-1000")
                {
                    childCount += 1;
                }
            }

            newCheckpoint.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * childCount, 0);
            int index = checkpoints.Count - 1;
            newCheckpoint.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
            {
                AddCheckpoint(index);
            });
            newCheckpoint.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(delegate
            {
                DeleteCheckpoint(index);
            });
        }
        else
        {
            checkpoints[newCheckpoint].title = MenuButtons.Instance.cpTitle.transform.GetComponent<TMP_InputField>().text;
            checkpoints[newCheckpoint].task = MenuButtons.Instance.cpTask.transform.GetComponent<TMP_InputField>().text;
            checkpoints[newCheckpoint].floor = "";
            checkpoints[newCheckpoint].position = new Vector2(0, 0);
            checkpoints[newCheckpoint].score = MenuButtons.Instance.cpScore.transform.GetComponent<TMP_InputField>().text;
            checkpoints[newCheckpoint].hint = MenuButtons.Instance.cpHint.transform.GetComponent<TMP_InputField>().text;
            checkpoints[newCheckpoint].scoreToSkip = MenuButtons.Instance.cpScoreToSkip.transform.GetComponent<TMP_InputField>().text;
            checkpoints[newCheckpoint].nextCheckpoint.Clear();

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(0).GetComponent<Toggle>().isOn == true)
            {
                checkpoints[newCheckpoint].player1 = 1;
            }
            else
            {
                checkpoints[newCheckpoint].player1 = 0;
            }

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(1).GetComponent<Toggle>().isOn == true)
            {
                checkpoints[newCheckpoint].player2 = 1;
            }
            else
            {
                checkpoints[newCheckpoint].player2 = 0;
            }

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(2).GetComponent<Toggle>().isOn == true)
            {
                checkpoints[newCheckpoint].player3 = 1;
            }
            else
            {
                checkpoints[newCheckpoint].player3 = 0;
            }

            if (MenuButtons.Instance.cpPlayer.transform.GetChild(3).GetComponent<Toggle>().isOn == true)
            {
                checkpoints[newCheckpoint].player4 = 1;
            }
            else
            {
                checkpoints[newCheckpoint].player4 = 0;
            }

            if (MenuButtons.Instance.cpExperiment.transform.GetComponent<Toggle>().isOn)
            {
                checkpoints[newCheckpoint].experiment = 1;
                checkpoints[newCheckpoint].qr = "";
                checkpoints[newCheckpoint].image = "";
                checkpoints[newCheckpoint].questions.Clear();
            }

            if (MenuButtons.Instance.cpQR.transform.GetComponent<Toggle>().isOn)
            {
                checkpoints[newCheckpoint].experiment = 0;
                checkpoints[newCheckpoint].image = "";
                QRImageProperties properties = new QRImageProperties(500, 500, 50);
                Texture2D QRCodeImage = QRCodeShare.CreateQRCodeImage(MenuButtons.Instance.cpTitle.transform.GetComponent<TMP_InputField>().text + " " + MenuButtons.Instance.cpCoordinates.transform.GetComponent<Text>().text, properties);
                byte[] fileData = QRCodeImage.EncodeToPNG();

                if (checkpoints[newCheckpoint].qr != "" && checkpoints[newCheckpoint].qr != null)
                {
                    Task<string> uploadTask = http.Instance.fileUploader.UpdateFileAsync(checkpoints[newCheckpoint].qr, fileData, "Checkpoint " + checkpoints[newCheckpoint].title);
                    yield return new WaitUntil(() => uploadTask.IsCompleted);
                    checkpoints[newCheckpoint].qr = uploadTask.Result;
                }
                else
                {
                    Task<string> uploadTask = http.Instance.fileUploader.UploadFileInChunksAsync(fileData, "Checkpoint " + checkpoints[newCheckpoint].title);
                    yield return new WaitUntil(() => uploadTask.IsCompleted);
                    checkpoints[newCheckpoint].qr = uploadTask.Result;
                }

                checkpoints[newCheckpoint].questions.Clear();
            }

            if (MenuButtons.Instance.cpImage.transform.GetComponent<Toggle>().isOn)
            {
                checkpoints[newCheckpoint].experiment = 0;
                checkpoints[newCheckpoint].qr = "";
                Texture2D tex = MenuButtons.Instance.cpImage.transform.GetChild(1).GetChild(1).GetComponent<Image>().sprite.texture;
                byte[] fileData = tex.EncodeToPNG();

                if (checkpoints[newCheckpoint].image != "" && checkpoints[newCheckpoint].image != null)
                {
                    Task<string> uploadTask = http.Instance.fileUploader.UpdateFileAsync(checkpoints[newCheckpoint].image, fileData, "Checkpoint " + checkpoints[newCheckpoint].title);
                    yield return new WaitUntil(() => uploadTask.IsCompleted);
                    checkpoints[newCheckpoint].image = uploadTask.Result;
                }
                else
                {
                    Task<string> uploadTask = http.Instance.fileUploader.UploadFileInChunksAsync(fileData, "Checkpoint " + checkpoints[newCheckpoint].title);
                    yield return new WaitUntil(() => uploadTask.IsCompleted);
                    checkpoints[newCheckpoint].image = uploadTask.Result;
                }

                checkpoints[newCheckpoint].questions.Clear();
            }

            if (MenuButtons.Instance.cpQuiz.transform.GetComponent<Toggle>().isOn)
            {
                checkpoints[newCheckpoint].experiment = 0;
                checkpoints[newCheckpoint].qr = "";
                checkpoints[newCheckpoint].image = "";

                for (int i = 0; i < checkpoints[newCheckpoint].questions.Count; i++)
                {
                    if (checkpoints[newCheckpoint].questions[i].toDelete == false)
                    {
                        checkpoints[newCheckpoint].questions[i].options.Clear();
                        checkpoints[newCheckpoint].questions[i].answers.Clear();
                    }
                }

                checkpoints[newCheckpoint].questions.Clear();

                for (int i = 0; i < questions.Count; i++)
                {
                    Question newQuestion = new Question();
                    newQuestion.question = questions[i].question;
                    newQuestion.id = questions[i].id;
                    newQuestion.toDelete = questions[i].toDelete;
                    newQuestion.options = new List<string>();
                    newQuestion.answers = new List<int>();

                    for (int j = 0; j < questions[i].options.Count; j++)
                    {
                        newQuestion.options.Add(questions[i].options[j]);
                        newQuestion.answers.Add(questions[i].answers[j]);
                    }

                    checkpoints[newCheckpoint].questions.Add(newQuestion);
                }
            }

            for (int i = 0; i < MenuButtons.Instance.cpCheckpointsPanel.transform.childCount; i++)
            {
                if (MenuButtons.Instance.cpCheckpointsPanel.transform.GetChild(i).GetChild(0).GetComponent<Image>().color == new Color(111.0f / 255.0f, 135.0f / 255.0f, 205.0f / 255.0f))
                {
                    checkpoints[newCheckpoint].nextCheckpoint.Add(int.Parse(MenuButtons.Instance.cpCheckpointsPanel.transform.GetChild(i).name));
                }
            }

            if (cpFloor == -100)
            {
                checkpoints[newCheckpoint].floor = "-100";
            }
            else
            {
                checkpoints[newCheckpoint].floor = cpFloor.ToString();
                checkpoints[newCheckpoint].position = cpPosition;
            }

            MenuButtons.Instance.qCheckpointsPanel.transform.GetChild(newCheckpoint).GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = checkpoints[newCheckpoint].title;
        }


        MenuButtons.Instance.editQuestPanel.SetActive(true);
        MenuButtons.Instance.editCheckpointPanel.SetActive(false);
    }

    public void AddCheckpoint(int index)
    {
        MenuButtons.Instance.editQuestPanel.SetActive(false);
        MenuButtons.Instance.editCheckpointPanel.SetActive(true);
        checkpoint = true;
        newCheckpoint = index;

        if (MenuButtons.Instance.qNumberOfStudents.transform.GetChild(0).GetComponent<Toggle>().isOn == true)
        {
            MenuButtons.Instance.cpPlayer.transform.GetChild(0).gameObject.SetActive(true);
            MenuButtons.Instance.cpPlayer.transform.GetChild(1).gameObject.SetActive(false);
            MenuButtons.Instance.cpPlayer.transform.GetChild(2).gameObject.SetActive(false);
            MenuButtons.Instance.cpPlayer.transform.GetChild(3).gameObject.SetActive(false);
        }
        else
        {
            if (MenuButtons.Instance.qNumberOfStudents.transform.GetChild(1).GetComponent<Toggle>().isOn == true)
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(0).gameObject.SetActive(true);
                MenuButtons.Instance.cpPlayer.transform.GetChild(1).gameObject.SetActive(true);
                MenuButtons.Instance.cpPlayer.transform.GetChild(2).gameObject.SetActive(false);
                MenuButtons.Instance.cpPlayer.transform.GetChild(3).gameObject.SetActive(false);
            }
            else
            {
                if (MenuButtons.Instance.qNumberOfStudents.transform.GetChild(2).GetComponent<Toggle>().isOn == true)
                {
                    MenuButtons.Instance.cpPlayer.transform.GetChild(0).gameObject.SetActive(true);
                    MenuButtons.Instance.cpPlayer.transform.GetChild(1).gameObject.SetActive(true);
                    MenuButtons.Instance.cpPlayer.transform.GetChild(2).gameObject.SetActive(true);
                    MenuButtons.Instance.cpPlayer.transform.GetChild(3).gameObject.SetActive(false);
                }
                else
                {
                    if (MenuButtons.Instance.qNumberOfStudents.transform.GetChild(3).GetComponent<Toggle>().isOn == true)
                    {
                        MenuButtons.Instance.cpPlayer.transform.GetChild(0).gameObject.SetActive(true);
                        MenuButtons.Instance.cpPlayer.transform.GetChild(1).gameObject.SetActive(true);
                        MenuButtons.Instance.cpPlayer.transform.GetChild(2).gameObject.SetActive(true);
                        MenuButtons.Instance.cpPlayer.transform.GetChild(3).gameObject.SetActive(true);
                    }
                }
            }
        }

        if (newCheckpoint != -1)
        {
            for (int i = 0; i < questions.Count; i++)
            {
                questions[i].options.Clear();
                questions[i].answers.Clear();
            }

            questions.Clear();

            for (int i = 0; i < checkpoints[newCheckpoint].questions.Count; i++)
            {
                Question newQuestion = new Question();
                newQuestion.question = checkpoints[newCheckpoint].questions[i].question;
                newQuestion.options = new List<string>();
                newQuestion.answers = new List<int>();
                newQuestion.id = checkpoints[newCheckpoint].questions[i].id;
                newQuestion.toDelete = checkpoints[newCheckpoint].questions[i].toDelete;

                for (int j = 0; j < checkpoints[newCheckpoint].questions[i].options.Count; j++)
                {
                    newQuestion.options.Add(checkpoints[newCheckpoint].questions[i].options[j]);
                    newQuestion.answers.Add(checkpoints[newCheckpoint].questions[i].answers[j]);
                }

                questions.Add(newQuestion);
            }

            MenuButtons.Instance.cpTitle.transform.GetComponent<TMP_InputField>().text = checkpoints[index].title;
            MenuButtons.Instance.cpTask.transform.GetComponent<TMP_InputField>().text = checkpoints[index].task;
            MenuButtons.Instance.cpScore.transform.GetComponent<TMP_InputField>().text = checkpoints[index].score;
            MenuButtons.Instance.cpHint.transform.GetComponent<TMP_InputField>().text = checkpoints[index].hint;
            MenuButtons.Instance.cpScoreToSkip.transform.GetComponent<TMP_InputField>().text = checkpoints[index].scoreToSkip;

            if (checkpoints[index].player1 == 1)
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(0).GetComponent<Toggle>().isOn = true;
            }
            else
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(0).GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].player2 == 1)
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(1).GetComponent<Toggle>().isOn = true;
            }
            else
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(1).GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].player3 == 1)
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(2).GetComponent<Toggle>().isOn = true;
            }
            else
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(2).GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].player4 == 1)
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(3).GetComponent<Toggle>().isOn = true;
            }
            else
            {
                MenuButtons.Instance.cpPlayer.transform.GetChild(3).GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].experiment == 1)
            {
                MenuButtons.Instance.cpExperiment.transform.GetComponent<Toggle>().isOn = true;
                MenuButtons.Instance.Experiment();
            }
            else
            {
                MenuButtons.Instance.cpExperiment.transform.GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].qr != "" && checkpoints[index].qr != null)
            {
                MenuButtons.Instance.cpQR.transform.GetComponent<Toggle>().isOn = true;
                MenuButtons.Instance.QRCode();
            }
            else
            {
                MenuButtons.Instance.cpQR.transform.GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].image != "" && checkpoints[index].image != null)
            {
                MenuButtons.Instance.cpImage.transform.GetComponent<Toggle>().isOn = true;
                MenuButtons.Instance.Image();
            }
            else
            {
                MenuButtons.Instance.cpImage.transform.GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].questions.Count != 0)
            {
                MenuButtons.Instance.cpQuiz.transform.GetComponent<Toggle>().isOn = true;
                MenuButtons.Instance.Quiz();
            }
            else
            {
                MenuButtons.Instance.cpQuiz.transform.GetComponent<Toggle>().isOn = false;
            }

            if (checkpoints[index].floor == "-100")
            {
                MenuButtons.Instance.cpCoordinates.GetComponent<Text>().text = "";
            }
            else
            {
                MenuButtons.Instance.cpCoordinates.GetComponent<Text>().text = "Floor: " + checkpoints[index].floor +
                                    "\nPosition: (" + checkpoints[index].position.x.ToString("0.00") + ", " + checkpoints[index].position.y.ToString("0.00") + ")";
            }

            cpFloor = int.Parse(checkpoints[index].floor);
            cpPosition = checkpoints[index].position;
        }
        else
        {
            MenuButtons.Instance.cpTitle.transform.GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.cpTask.transform.GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.cpScore.transform.GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.cpHint.transform.GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.cpScoreToSkip.transform.GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.cpCoordinates.GetComponent<Text>().text = "";
            MenuButtons.Instance.cpExperiment.transform.GetComponent<Toggle>().isOn = true;
            MenuButtons.Instance.cpQR.transform.GetComponent<Toggle>().isOn = false;
            MenuButtons.Instance.cpImage.transform.GetComponent<Toggle>().isOn = false;
            MenuButtons.Instance.cpQuiz.transform.GetComponent<Toggle>().isOn = false;
            MenuButtons.Instance.cpPlayer.transform.GetChild(0).GetComponent<Toggle>().isOn = true;
            MenuButtons.Instance.cpPlayer.transform.GetChild(1).GetComponent<Toggle>().isOn = true;
            MenuButtons.Instance.cpPlayer.transform.GetChild(2).GetComponent<Toggle>().isOn = true;
            MenuButtons.Instance.cpPlayer.transform.GetChild(3).GetComponent<Toggle>().isOn = true;

            cpFloor = -100;
            cpPosition = new Vector2(0, 0);
        }

        int childCount = MenuButtons.Instance.cpCheckpointsPanel.transform.childCount;

        for (int j = 0; j < childCount; j++)
        {
            DestroyImmediate(MenuButtons.Instance.cpCheckpointsPanel.transform.GetChild(j).gameObject);
            j -= 1;
            childCount -= 1;
        }

        for (int i = 0; i < checkpoints.Count; i++)
        {
            if (checkpoints[i].floor != "-1000")
            {
                if (index != i || index == -1)
                {
                    GameObject nextCheckpoint = Instantiate(MenuButtons.Instance.questButton, MenuButtons.Instance.cpCheckpointsPanel.transform);
                    nextCheckpoint.name = i.ToString();
                    nextCheckpoint.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = checkpoints[i].title;
                    nextCheckpoint.transform.GetChild(1).gameObject.SetActive(false);
                    nextCheckpoint.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (MenuButtons.Instance.cpCheckpointsPanel.transform.childCount - 1), 0);
                    Image button = nextCheckpoint.transform.GetChild(0).GetComponent<Image>();
                    nextCheckpoint.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        SelectCheckpoint(button);
                    });
                }
            }
        }

        if (newCheckpoint != -1)
        {
            for (int i = 0; i < checkpoints[newCheckpoint].nextCheckpoint.Count; i++)
            {
                for (int j = 0; j < MenuButtons.Instance.cpCheckpointsPanel.transform.childCount; j++)
                {
                    if (checkpoints[newCheckpoint].nextCheckpoint[i] == int.Parse(MenuButtons.Instance.cpCheckpointsPanel.transform.GetChild(j).gameObject.name))
                    {
                        MenuButtons.Instance.cpCheckpointsPanel.transform.GetChild(j).GetChild(0).GetComponent<Image>().color = new Color(111.0f / 255.0f, 135.0f / 255.0f, 205.0f / 255.0f);
                    }
                }
            }
        }

        childCount = MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount;

        for (int j = 0; j < childCount; j++)
        {
            DestroyImmediate(MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(j).gameObject);
            j -= 1;
            childCount -= 1;
        }

        if (newCheckpoint != -1)
        {
            for (int i = 0; i < checkpoints[newCheckpoint].questions.Count; i++)
            {
                if (checkpoints[newCheckpoint].questions[i].toDelete == false)
                {
                    GameObject newQuestion = Instantiate(MenuButtons.Instance.questButton, MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
                    newQuestion.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = "Question " + (i + 1).ToString();
                    newQuestion.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 1), 0);

                    int questionIndex = i;
                    newQuestion.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        AddQuestion(questionIndex);
                    });
                    newQuestion.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        DeleteQuestion(questionIndex);
                    });
                }
            }
        }
    }

    public void SelectCheckpoint(Image button)
    {
        if (button.color == new Color(1, 1, 1))
        {
            button.color = new Color(111.0f / 255.0f, 135.0f / 255.0f, 205.0f / 255.0f);
        }
        else
        {
            button.color = new Color(1, 1, 1);
        }
    }

    public void DeleteCheckpoint(int index)
    {
        for (int i = index + 1; i < MenuButtons.Instance.qCheckpointsPanel.transform.childCount; i++)
        {
            MenuButtons.Instance.qCheckpointsPanel.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (i - 1), 0);
        }

        MenuButtons.Instance.qCheckpointsPanel.transform.GetChild(index).gameObject.SetActive(false);
        checkpoints[index].floor = "-1000";
    }

    public void AddQuestion(int index)
    {
        MenuButtons.Instance.editCheckpointPanel.SetActive(false);
        MenuButtons.Instance.editQuestionPanel.SetActive(true);
        newQuestion = index;

        if (index == -1)
        {
            MenuButtons.Instance.qAnswers.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, -30, 0);
            MenuButtons.Instance.editQuestionPanel.transform.GetChild(0).GetChild(0).GetComponent<Text>().text = "Question " +
                (MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount + 1).ToString();
            MenuButtons.Instance.qQuestion.transform.GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.qAnswers.transform.GetChild(0).GetChild(0).GetComponent<Toggle>().isOn = false;
            MenuButtons.Instance.qAnswers.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.qAnswers.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                MenuButtons.Instance.AddNewQuestion(0);
            });

            int childCount = MenuButtons.Instance.qAnswers.transform.childCount;

            for (int i = 1; i < childCount; i++)
            {
                DestroyImmediate(MenuButtons.Instance.qAnswers.transform.GetChild(i).gameObject);
                i -= 1;
                childCount -= 1;
            }
        }
        else
        {
            MenuButtons.Instance.editQuestionPanel.transform.GetChild(0).GetChild(0).GetComponent<Text>().text = "Question " + (index + 1).ToString();
            MenuButtons.Instance.qQuestion.transform.GetComponent<TMP_InputField>().text = questions[index].question;

            int childCount = MenuButtons.Instance.qAnswers.transform.childCount;

            for (int i = 0; i < childCount - 1; i++)
            {
                DestroyImmediate(MenuButtons.Instance.qAnswers.transform.GetChild(i).gameObject);
                i -= 1;
                childCount -= 1;
            }

            for (int i = 0; i < questions[index].options.Count; i++)
            {
                GameObject newQuestion = Instantiate(MenuButtons.Instance.qAnswers.transform.GetChild(0).gameObject, MenuButtons.Instance.qAnswers.transform);
                newQuestion.transform.GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text = questions[index].options[i];
                newQuestion.GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, -30 - 35 * (MenuButtons.Instance.qAnswers.transform.childCount - 2), 0);
                int option = MenuButtons.Instance.qAnswers.transform.childCount - 2;
                newQuestion.transform.GetChild(0).GetChild(1).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                {
                    MenuButtons.Instance.AddNewQuestion(option);
                });

                if (questions[index].answers[i] == 1)
                {
                    newQuestion.transform.GetChild(0).GetComponent<Toggle>().isOn = true;
                }
                else
                {
                    newQuestion.transform.GetChild(0).GetComponent<Toggle>().isOn = false;
                }
            }

            MenuButtons.Instance.qAnswers.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text = "";
            MenuButtons.Instance.qAnswers.transform.GetChild(0).GetChild(0).GetComponent<Toggle>().isOn = false;
            MenuButtons.Instance.qAnswers.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector3(-1, -30 - 35 * (MenuButtons.Instance.qAnswers.transform.childCount - 1), 0);
        }
    }

    public void SaveQuestion()
    {
        MenuButtons.Instance.editCheckpointPanel.SetActive(true);
        MenuButtons.Instance.editQuestionPanel.SetActive(false);

        if (newQuestion == -1)
        {
            Question question = new Question();
            question.id = "";
            question.question = MenuButtons.Instance.qQuestion.transform.GetComponent<TMP_InputField>().text;
            question.options = new List<string>();
            question.answers = new List<int>();
            question.toDelete = false;

            for (int i = 0; i < MenuButtons.Instance.qAnswers.transform.childCount; i++)
            {
                if (MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text != null &&
                    MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text != "")
                {
                    question.options.Add(MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text);

                    if (MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetComponent<Toggle>().isOn)
                    {
                        question.answers.Add(1);
                    }
                    else
                    {
                        question.answers.Add(0);
                    }
                }
            }

            questions.Add(question);

            GameObject newQuestion = Instantiate(MenuButtons.Instance.questButton, MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0));
            newQuestion.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = MenuButtons.Instance.editQuestionPanel.transform.GetChild(0).GetChild(0).GetComponent<Text>().text;
            int childCount = MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount - 1;

            for (int i = 0; i < MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount; i++)
            {
                if (MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).gameObject.activeSelf == false)
                {
                    childCount -= 1;
                }
            }

            newQuestion.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * childCount, 0);
            int index = questions.Count - 1;
            newQuestion.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
            {
                AddQuestion(index);
            });
            newQuestion.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(delegate
            {
                DeleteQuestion(index);
            });
        }
        else
        {
            questions[newQuestion].question = MenuButtons.Instance.qQuestion.transform.GetComponent<TMP_InputField>().text;
            questions[newQuestion].toDelete = false;
            questions[newQuestion].options.Clear();
            questions[newQuestion].answers.Clear();

            for (int i = 0; i < MenuButtons.Instance.qAnswers.transform.childCount; i++)
            {
                if (MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text != null &&
                    MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text != "")
                {
                    questions[newQuestion].options.Add(MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetChild(1).GetComponent<TMP_InputField>().text);

                    if (MenuButtons.Instance.qAnswers.transform.GetChild(i).GetChild(0).GetComponent<Toggle>().isOn)
                    {
                        questions[newQuestion].answers.Add(1);
                    }
                    else
                    {
                        questions[newQuestion].answers.Add(0);
                    }
                }
            }
        }
    }

    public void DeleteQuestion(int index)
    {
        for (int i = index + 1; i < MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).childCount; i++)
        {
            MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (i - 1), 0);
        }

        MenuButtons.Instance.cpQuiz.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(index).gameObject.SetActive(false);
        questions[index].toDelete = true;
    }
}
