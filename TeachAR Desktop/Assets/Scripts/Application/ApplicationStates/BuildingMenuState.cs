using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class BuildingMenuState : State,
    IListener<ApplyLoadButtonClickEvent>,
    IListener<ApplyCancelButtonClickEvent>,
    IListener<AddNewBuildingClickEvent>
{
    private static BuildingMenuState instance = null;

    public static BuildingMenuState Instance { get { if (instance == null) { instance = new BuildingMenuState(); } return instance; } }

    private BuildingMenuState()
    {
        stateName = "Buildings Menu";

        AddPublisher(Publisher<ApplyLoadButtonClickEvent>.Instance);
        AddPublisher(Publisher<ApplyCancelButtonClickEvent>.Instance);
        AddPublisher(Publisher<AddNewBuildingClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.saveLoadPanel.SetActive(true);
        ApplicationManager.Instance.saveLoadTitle.text = "Buildings";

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

        //if (http.Instance.reopenedMenu == false)
        {
            ApplicationManager.Instance.NewConfiguration();
            //ApplicationManager.Instance.LoadConfiguration(iEvent.buildingName);
            // TODO la select
            ApplicationManager.Instance.LoadBuilding(iEvent.id);
        }
        //else
        //{
        //    http.Instance.reopenedMenu = false;
        //}

        //ApplicationState.Instance.ChangeChildState(BuildingModeState.Instance);
    }

    public void OnEvent(ApplyCancelButtonClickEvent iEvent)
    {
        ApplicationState.Instance.ChangeChildState(BuildingModeState.Instance);
    }

    public void OnEvent(AddNewBuildingClickEvent iEvent)
    {
        //ApplicationState.Instance.ChangeChildState(BuildingModeState.Instance);
        ApplicationManager.Instance.SaveNewBuilding(iEvent.name);
    }
}