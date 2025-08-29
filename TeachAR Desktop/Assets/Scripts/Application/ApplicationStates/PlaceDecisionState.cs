public class PlaceDecisionState : State,
    IListener<BehaviorPanelLeftClickEvent>
{
    private static PlaceDecisionState instance = null;

    public static PlaceDecisionState Instance { get { if (instance == null) { instance = new PlaceDecisionState(); } return instance; } }

    private PlaceDecisionState()
    {
        stateName = "Place Decision";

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
        new BehaviorNode(ApplicationManager.Instance.behaviorRoleCurr, BehaviorNodeType.DECISION_NODE, iEvent.position);
    }
}