public class BehaviorsModeState : State,
    IListener<SelectRoleButtonClickEvent>
{
    private static BehaviorsModeState instance = null;

    public static BehaviorsModeState Instance { get { if (instance == null) { instance = new BehaviorsModeState(); } return instance; } }

    private BehaviorsModeState()
    {
        stateName = "Behaviors Mode";

        AddState(SelectRoleState.Instance);
        AddState(DefineRoleState.Instance);

        AddPublisher(Publisher<SelectRoleButtonClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.defineRolesPanel.SetActive(true);

        ApplicationManager.Instance.behaviorModeButton.interactable = false;

        ChangeChildState(SelectRoleState.Instance);
    }

    protected override void OnExit()
    {
        ApplicationManager.Instance.defineRolesPanel.SetActive(false);

        ApplicationManager.Instance.behaviorModeButton.interactable = true;
    }

    public void OnEvent(SelectRoleButtonClickEvent iEvent)
    {
        ApplicationManager.Instance.behaviorsModeBar.SetActive(true);
        ApplicationManager.Instance.defineBehaviorPanel.SetActive(true);
        ApplicationManager.Instance.behaviorRolePrev = ApplicationManager.Instance.behaviorRoleCurr;
        ApplicationManager.Instance.behaviorRoleCurr = iEvent.behaviorRole;

        ChangeChildState(DefineRoleState.Instance);
    }
}