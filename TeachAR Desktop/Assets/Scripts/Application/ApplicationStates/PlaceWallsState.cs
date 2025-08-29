public class PlaceWallsState : State,
    IListener<GroundHoverEvent>,
    IListener<GroundLeftClickEvent>,
    IListener<JunctionHoverEvent>,
    IListener<JunctionLeftClickEvent>,
    IListener<WallHoverEvent>,
    IListener<WallLeftClickEvent>,
    IListener<RightClickEvent>
{
    private static PlaceWallsState instance = null;

    public static PlaceWallsState Instance { get { if (instance == null) { instance = new PlaceWallsState(); } return instance; } }

    private PlaceWallsState()
    {
        stateName = "Place Walls";

        AddPublisher(Publisher<GroundHoverEvent>.Instance);
        AddPublisher(Publisher<GroundLeftClickEvent>.Instance);
        AddPublisher(Publisher<JunctionHoverEvent>.Instance);
        AddPublisher(Publisher<JunctionLeftClickEvent>.Instance);
        AddPublisher(Publisher<WallHoverEvent>.Instance);
        AddPublisher(Publisher<WallLeftClickEvent>.Instance);
        AddPublisher(Publisher<RightClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.junctionPrev = null;
        ApplicationManager.Instance.junctionCurr = new Junction(ApplicationManager.Instance.mousePositionWorld, 0, "", false, false);
        ApplicationManager.Instance.wallCurr = null;

        foreach(Line line in ApplicationManager.Instance.lines)
        {
            line.gameObject.transform.GetChild(0).GetComponent<UnityEngine.MeshRenderer>().enabled = true;
        }
    }

    protected override void OnExit()
    {
        BuildingEntity.DeleteBuildingIfGhost(ApplicationManager.Instance.junctionPrev);
        BuildingEntity.DeleteBuildingIfGhost(ApplicationManager.Instance.junctionCurr);
        BuildingEntity.DeleteBuildingIfGhost(ApplicationManager.Instance.wallCurr);

        ApplicationManager.Instance.junctionPrev = null;
        ApplicationManager.Instance.junctionCurr = null;
        ApplicationManager.Instance.wallCurr = null;

        foreach (Line line in ApplicationManager.Instance.lines)
        {
            line.gameObject.transform.GetChild(0).GetComponent<UnityEngine.MeshRenderer>().enabled = false;
        }
    }

    public void OnEvent(GroundHoverEvent iEvent)
    {
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.junctionCurr, iEvent.position);
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.wallCurr, iEvent.position);
    }

    public void OnEvent(GroundLeftClickEvent iEvent)
    {
        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.junctionPrev);
        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.junctionCurr);
        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.wallCurr);

        ApplicationManager.Instance.junctionPrev = ApplicationManager.Instance.junctionCurr;
        ApplicationManager.Instance.junctionCurr = new Junction(iEvent.position, 0, "", false, false);
        ApplicationManager.Instance.wallCurr = new Wall(ApplicationManager.Instance.junctionPrev, ApplicationManager.Instance.junctionCurr, "", false);

        foreach (Line line in ApplicationManager.Instance.lines)
        {
            line.gameObject.transform.GetChild(0).GetComponent<UnityEngine.MeshRenderer>().enabled = true;
        }
    }

    public void OnEvent(JunctionHoverEvent iEvent)
    {
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.junctionCurr, iEvent.junction.position);
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.wallCurr, iEvent.junction.position);
    }

    public void OnEvent(JunctionLeftClickEvent iEvent)
    {
        ApplicationManager.Instance.junctionCurr.DeleteBuilding();
        ApplicationManager.Instance.junctionCurr = iEvent.junction;

        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.junctionPrev);
        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.junctionCurr);
        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.wallCurr);

        foreach (Line line in ApplicationManager.Instance.lines)
        {
            line.gameObject.transform.GetChild(0).GetComponent<UnityEngine.MeshRenderer>().enabled = true;
        }

        if (ApplicationManager.Instance.junctionPrev == null)
        {
            ApplicationManager.Instance.junctionPrev = ApplicationManager.Instance.junctionCurr;
            ApplicationManager.Instance.junctionCurr = new Junction(iEvent.junction.position, 0, "", false, false);
            ApplicationManager.Instance.wallCurr = new Wall(ApplicationManager.Instance.junctionPrev, ApplicationManager.Instance.junctionCurr, "", false);
        }
        else
        {
            RestartState();
        }
    }

    public void OnEvent(WallHoverEvent iEvent)
    {
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.junctionCurr, iEvent.position);
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.wallCurr, iEvent.position);
    }

    public void OnEvent(WallLeftClickEvent iEvent)
    {
        new Wall(iEvent.wall.junctionOne, ApplicationManager.Instance.junctionCurr, "", true);
        new Wall(iEvent.wall.junctionTwo, ApplicationManager.Instance.junctionCurr, "", true);
        iEvent.wall.DeleteBuilding();

        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.junctionPrev);
        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.junctionCurr);
        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.wallCurr);

        foreach (Line line in ApplicationManager.Instance.lines)
        {
            line.gameObject.transform.GetChild(0).GetComponent<UnityEngine.MeshRenderer>().enabled = true;
        }

        if (ApplicationManager.Instance.junctionPrev == null)
        {
            ApplicationManager.Instance.junctionPrev = ApplicationManager.Instance.junctionCurr;
            ApplicationManager.Instance.junctionCurr = new Junction(iEvent.position, 0, "", false, false);
            ApplicationManager.Instance.wallCurr = new Wall(ApplicationManager.Instance.junctionPrev, ApplicationManager.Instance.junctionCurr, "", false);
        }
        else
        {
            RestartState();
        }
    }

    public void OnEvent(RightClickEvent iEvent)
    {
        if (ApplicationManager.Instance.junctionPrev == null)
        {
            BuildingModeState.Instance.ChangeChildState(SelectBuildingState.Instance);
        }
        else
        {
            RestartState();
        }
    }
}