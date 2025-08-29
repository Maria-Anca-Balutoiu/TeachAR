public class DragBehaviorNodeState : State,
    IListener<LeftClickUpEvent>,
    IListener<LeftClickHoldEvent>
{
    private static DragBehaviorNodeState instance = null;

    public static DragBehaviorNodeState Instance { get { if (instance == null) { instance = new DragBehaviorNodeState(); } return instance; } }

    private DragBehaviorNodeState()
    {
        stateName = "Drag Behavior Node";

        AddPublisher(Publisher<LeftClickUpEvent>.Instance);
        AddPublisher(Publisher<LeftClickHoldEvent>.Instance);
    }

    protected override void OnEntry()
    {

    }

    protected override void OnExit()
    {

    }

    public void OnEvent(LeftClickUpEvent iEvent)
    {
        DefineRoleState.Instance.ChangeChildState(SelectBehaviorState.Instance);
    }

    public void OnEvent(LeftClickHoldEvent iEvent)
    {
        ApplicationManager.Instance.behaviorNodeCurr.UpdateGameObject(iEvent.position);
    }
}