public class DrawTransitionTrueState : State,
    IListener<BehaviorNodeLeftClickDownEvent>
{
    private static DrawTransitionTrueState instance = null;

    public static DrawTransitionTrueState Instance { get { if (instance == null) { instance = new DrawTransitionTrueState(); } return instance; } }

    private DrawTransitionTrueState()
    {
        stateName = "Draw Transition True";

        AddPublisher(Publisher<BehaviorNodeLeftClickDownEvent>.Instance);
    }

    protected override void OnEntry()
    {

    }

    protected override void OnExit()
    {

    }

    public void OnEvent(BehaviorNodeLeftClickDownEvent iEvent)
    {
        if (ApplicationManager.Instance.behaviorNodeCurr.transitionTrueOut != null) ApplicationManager.Instance.behaviorNodeCurr.transitionTrueOut.DeleteTransition();
        new BehaviorTransition(ApplicationManager.Instance.behaviorRoleCurr, BehaviorTransitionType.DECISION_TRANSITION_TRUE, ApplicationManager.Instance.behaviorNodeCurr, iEvent.behaviorNode);

        DefineRoleState.Instance.ChangeChildState(SelectBehaviorState.Instance);
    }
}