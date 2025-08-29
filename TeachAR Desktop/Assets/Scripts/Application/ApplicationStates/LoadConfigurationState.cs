using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class LoadConfigurationState : State,
    IListener<ApplyLoadButtonClickEvent>,
    IListener<ApplyCancelButtonClickEvent>
{
    private static LoadConfigurationState instance = null;

    public static LoadConfigurationState Instance { get { if (instance == null) { instance = new LoadConfigurationState(); } return instance; } }

    private LoadConfigurationState()
    {
        stateName = "Load Configuration";

        AddPublisher(Publisher<ApplyLoadButtonClickEvent>.Instance);
        AddPublisher(Publisher<ApplyCancelButtonClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.saveLoadPanel.SetActive(true);
        ApplicationManager.Instance.saveLoadTitle.text = "Load Configuration";
        ApplicationManager.Instance.saveLoadButton.SetActive(false);
        ApplicationManager.Instance.saveLoadInputField.gameObject.SetActive(false);
        ApplicationManager.Instance.saveLoadLabel.SetActive(false);
        ApplicationManager.Instance.saveLoadConfirm.SetActive(true);
        ApplicationManager.Instance.saveLoadCancel.SetActive(false);

        ApplicationManager.Instance.LoadMenu();

        //string directioryPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "\\TeachAR";

        //if (!Directory.Exists(directioryPath))
        //{
        //    Directory.CreateDirectory(directioryPath);
        //}

        //int i = 0;
        //foreach (string file in System.IO.Directory.GetFiles(directioryPath))
        //{
        //    GameObject fileButton = GameObject.Instantiate(ApplicationManager.Instance.fileButtonLoadPrefab, new Vector3(0, 0, 0), Quaternion.identity, ApplicationManager.Instance.saveLoadContainer.transform);

        //    fileButton.transform.localPosition = new Vector3(0, -60 - i * 30, 0);
        //    fileButton.transform.GetChild(0).GetComponent<Text>().text = Path.GetFileName(file);

        //    i++;
        //}
    }

    protected override void OnExit()
    {
        ApplicationManager.Instance.saveLoadPanel.SetActive(false);
        ApplicationManager.Instance.saveLoadConfirm.SetActive(false);
        ApplicationManager.Instance.saveLoadCancel.SetActive(true);

        int count = ApplicationManager.Instance.saveLoadContainer.transform.childCount;

        for (int i = count - 1; i >= 0; i--)
        {
            GameObject.Destroy(ApplicationManager.Instance.saveLoadContainer.transform.GetChild(i).gameObject);
        }
    }

    public void OnEvent(ApplyLoadButtonClickEvent iEvent)
    {
        foreach (Transform button in ApplicationManager.Instance.saveLoadContainer.transform)
        {
            button.GetChild(0).gameObject.SetActive(true);
            button.GetChild(2).gameObject.SetActive(false);
        }

        iEvent.viewName.gameObject.SetActive(false);
        iEvent.editName.gameObject.SetActive(true);

        ApplicationManager.Instance.NewConfiguration();
        ApplicationManager.Instance.LoadConfiguration(iEvent.buildingName);

        //ApplicationState.Instance.ChangeChildState(BuildingModeState.Instance);
    }

    public void OnEvent(ApplyCancelButtonClickEvent iEvent)
    {
        ApplicationState.Instance.ChangeChildState(BuildingModeState.Instance);
    }
}