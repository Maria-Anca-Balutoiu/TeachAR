public class DrawTransitionFalseState : State,
    IListener<BehaviorNodeLeftClickDownEvent>
{
    private static DrawTransitionFalseState instance = null;

    public static DrawTransitionFalseState Instance { get { if (instance == null) { instance = new DrawTransitionFalseState(); } return instance; } }

    private DrawTransitionFalseState()
    {
        stateName = "Draw Transition False";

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
        if (ApplicationManager.Instance.behaviorNodeCurr.transitionFalseOut != null) ApplicationManager.Instance.behaviorNodeCurr.transitionFalseOut.DeleteTransition();
        new BehaviorTransition(ApplicationManager.Instance.behaviorRoleCurr, BehaviorTransitionType.DECISION_TRANSITION_FALSE, ApplicationManager.Instance.behaviorNodeCurr, iEvent.behaviorNode);

        DefineRoleState.Instance.ChangeChildState(SelectBehaviorState.Instance);
    }
}