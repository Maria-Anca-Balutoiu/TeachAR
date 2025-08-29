public class DrawTransitionState : State,
    IListener<BehaviorNodeLeftClickDownEvent>
{
    private static DrawTransitionState instance = null;

    public static DrawTransitionState Instance { get { if (instance == null) { instance = new DrawTransitionState(); } return instance; } }

    private DrawTransitionState()
    {
        stateName = "Draw Transition";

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
        if (ApplicationManager.Instance.behaviorNodeCurr.transitionOut != null) ApplicationManager.Instance.behaviorNodeCurr.transitionOut.DeleteTransition();
        new BehaviorTransition(ApplicationManager.Instance.behaviorRoleCurr, BehaviorTransitionType.ACTIVITY_TRANSITION, ApplicationManager.Instance.behaviorNodeCurr, iEvent.behaviorNode);

        DefineRoleState.Instance.ChangeChildState(SelectBehaviorState.Instance);
    }
}