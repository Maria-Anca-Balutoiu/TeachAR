using System.Diagnostics;

public class BuildingModeState : State,
    IListener<SelectBuildingButtonClickEvent>,
    IListener<PlaceWallsButtonClickEvent>,
    IListener<PlaceDoorsButtonClickEvent>,
    IListener<PlaceWindowsButtonClickEvent>,
    IListener<PlaceItemsButtonClickEvent>,
    IListener<ItemLeftClickReselectEvent>,
    IListener<PlaceEdgesButtonClickEvent>,
    IListener<WindowLeftClickEvent>,
    IListener<DoorLeftClickEvent>,
    IListener<DoorLeftClickReselectEvent>
{
    private static BuildingModeState instance = null;

    public static BuildingModeState Instance { get { if (instance == null) { instance = new BuildingModeState(); } return instance; } }

    private BuildingModeState()
    {
        stateName = "Building Mode";

        AddState(SelectBuildingState.Instance);
        AddState(PlaceWallsState.Instance);
        AddState(PlaceDoorsState.Instance);
        AddState(PlaceWindowsState.Instance);
        AddState(PlaceItemsState.Instance);
        AddState(PlaceEdgesState.Instance);

        AddPublisher(Publisher<SelectBuildingButtonClickEvent>.Instance);
        AddPublisher(Publisher<PlaceWallsButtonClickEvent>.Instance);
        AddPublisher(Publisher<PlaceDoorsButtonClickEvent>.Instance);
        AddPublisher(Publisher<PlaceWindowsButtonClickEvent>.Instance);
        AddPublisher(Publisher<PlaceItemsButtonClickEvent>.Instance);
        AddPublisher(Publisher<ItemLeftClickReselectEvent>.Instance);
        AddPublisher(Publisher<PlaceEdgesButtonClickEvent>.Instance);
        AddPublisher(Publisher<WindowLeftClickEvent>.Instance);
        AddPublisher(Publisher<DoorLeftClickEvent>.Instance);
        AddPublisher(Publisher<DoorLeftClickReselectEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.buildingModeBar.SetActive(true);
        ApplicationManager.Instance.placeObjectsPanel.SetActive(true);

        ApplicationManager.Instance.buildingModeButton.interactable = false;

        ChangeChildState(SelectBuildingState.Instance);
    }

    protected override void OnExit()
    {
        ApplicationManager.Instance.buildingModeBar.SetActive(false);
        ApplicationManager.Instance.placeObjectsPanel.SetActive(false);

        ApplicationManager.Instance.buildingModeButton.interactable = true;
    }

    public void OnEvent(SelectBuildingButtonClickEvent iEvent)
    {
        ChangeChildState(SelectBuildingState.Instance);
    }

    public void OnEvent(PlaceWallsButtonClickEvent iEvent)
    {
        ChangeChildState(PlaceWallsState.Instance);
    }

    public void OnEvent(PlaceDoorsButtonClickEvent iEvent)
    {
        ChangeChildState(PlaceDoorsState.Instance);
    }

    public void OnEvent(PlaceWindowsButtonClickEvent iEvent)
    {
        ChangeChildState(PlaceWindowsState.Instance);
    }

    public void OnEvent(PlaceEdgesButtonClickEvent iEvent)
    {
        ChangeChildState(PlaceEdgesState.Instance);
    }

    public void OnEvent(PlaceItemsButtonClickEvent iEvent)
    {
        ApplicationManager.Instance.itemCategoryCurr = iEvent.itemCategory;

        ChangeChildState(PlaceItemsState.Instance);
    }

    public void OnEvent(WindowLeftClickEvent iEvent)
    {
        if (ApplicationManager.Instance.windowCurr != null)
        {
            ChangeChildState(PlaceWindowsState.Instance);
        }
    }

    public void OnEvent(DoorLeftClickEvent iEvent)
    {
        if (ApplicationManager.Instance.doorCurr != null)
        {
            ChangeChildState(PlaceDoorsState.Instance);
        }
    }

    public void OnEvent(ItemLeftClickReselectEvent iEvent)
    {
        if (ApplicationManager.Instance.itemCurr != null)
        {
            if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Interest Point")
            {
                FloorList.Instance.interestsMenu.SetActive(true);
                FloorList.Instance.stairsMenu.SetActive(false);
                FloorList.Instance.elevatorMenu.SetActive(false);
            }
            else
            {
                if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Stairs")
                {
                    FloorList.Instance.interestsMenu.SetActive(false);
                    FloorList.Instance.stairsMenu.SetActive(true);
                    FloorList.Instance.elevatorMenu.SetActive(false);
                }
                else
                {
                    if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Elevator")
                    {
                        FloorList.Instance.interestsMenu.SetActive(false);
                        FloorList.Instance.stairsMenu.SetActive(false);
                        FloorList.Instance.elevatorMenu.SetActive(true);
                    }
                }
            }

            ChangeChildState(PlaceItemsState.Instance);
        }
    }

    public void OnEvent(DoorLeftClickReselectEvent iEvent)
    {
        if (ApplicationManager.Instance.doorCurr != null)
        {
            ChangeChildState(PlaceDoorsState.Instance);
        }
    }
}