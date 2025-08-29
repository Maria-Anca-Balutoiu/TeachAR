using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class SaveConfigurationState : State,
    IListener<ApplySaveButtonClickEvent>,
    IListener<ApplyCancelButtonClickEvent>
{
    private static SaveConfigurationState instance = null;

    public static SaveConfigurationState Instance { get { if (instance == null) { instance = new SaveConfigurationState(); } return instance; } }

    private SaveConfigurationState()
    {
        stateName = "Save Configuration";

        AddPublisher(Publisher<ApplySaveButtonClickEvent>.Instance);
        AddPublisher(Publisher<ApplyCancelButtonClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.saveLoadPanel.SetActive(true);
        ApplicationManager.Instance.saveLoadTitle.text = "Save Configuration";
        ApplicationManager.Instance.saveLoadButton.SetActive(true);
        ApplicationManager.Instance.saveLoadInputField.gameObject.SetActive(true);
        ApplicationManager.Instance.saveLoadLabel.SetActive(true);

        string directioryPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "\\TeachAR";

        if (!Directory.Exists(directioryPath))
        {
            Directory.CreateDirectory(directioryPath);
        }

        int i = 0;
        foreach (string file in System.IO.Directory.GetFiles(directioryPath))
        {
            GameObject fileButton = GameObject.Instantiate(ApplicationManager.Instance.fileButtonSavePrefab, new Vector3(0, 0, 0), Quaternion.identity, ApplicationManager.Instance.saveLoadContainer.transform);

            fileButton.transform.localPosition = new Vector3(0, -60 - i * 30, 0);
            fileButton.transform.GetChild(0).GetComponent<Text>().text = Path.GetFileName(file);

            i++;
        }
    }

    protected override void OnExit()
    {
        ApplicationManager.Instance.saveLoadPanel.SetActive(false);

        int count = ApplicationManager.Instance.saveLoadContainer.transform.childCount;

        for (int i = count - 1; i >= 0; i--)
        {
            GameObject.Destroy(ApplicationManager.Instance.saveLoadContainer.transform.GetChild(i).gameObject);
        }
    }

    public void OnEvent(ApplySaveButtonClickEvent iEvent)
    {
        ApplicationManager.Instance.SaveConfiguration(iEvent.fileName);

        ApplicationState.Instance.ChangeChildState(BuildingModeState.Instance);
    }

    public void OnEvent(ApplyCancelButtonClickEvent iEvent)
    {
        ApplicationState.Instance.ChangeChildState(BuildingModeState.Instance);
    }
}
