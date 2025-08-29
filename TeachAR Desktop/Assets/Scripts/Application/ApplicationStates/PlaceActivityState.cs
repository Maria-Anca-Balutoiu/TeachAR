public class PlaceActivityState : State,
    IListener<BehaviorPanelLeftClickEvent>
{
    private static PlaceActivityState instance = null;

    public static PlaceActivityState Instance { get { if (instance == null) { instance = new PlaceActivityState(); } return instance; } }

    private PlaceActivityState()
    {
        stateName = "Place Activity";

        AddPublisher(Publisher<BehaviorPanelLeftClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.drawTransitionButton.interactable = false;
        ApplicationManager.Instance.drawTransitionTrueButton.interactable = false;
        ApplicationManager.Instance.drawTransitionFalseButton.interactable = false;
    }

    protected override void OnExit()
    {

    }

    public void OnEvent(BehaviorPanelLeftClickEvent iEvent)
    {
        new BehaviorNode(ApplicationManager.Instance.behaviorRoleCurr, BehaviorNodeType.ACTIVITY_NODE, iEvent.position);
    }
}