public class SelectBehaviorState : State,
    IListener<BehaviorNodeLeftClickDownEvent>
{
    private static SelectBehaviorState instance = null;

    public static SelectBehaviorState Instance { get { if (instance == null) { instance = new SelectBehaviorState(); } return instance; } }

    private SelectBehaviorState()
    {
        stateName = "Select Behavior";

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
        DefineRoleState.Instance.ChangeChildState(DragBehaviorNodeState.Instance);

        if (ApplicationManager.Instance.behaviorNodeCurr != null) ApplicationManager.Instance.behaviorNodeCurr.gameObject.transform.GetChild(1).gameObject.SetActive(false);

        ApplicationManager.Instance.behaviorNodeCurr = iEvent.behaviorNode;

        ApplicationManager.Instance.selectedNodeAttributesPanel.SetActive(true);

        ApplicationManager.Instance.activityDurationField.text = "" + ApplicationManager.Instance.behaviorNodeCurr.activityDuration;

        if (ApplicationManager.Instance.behaviorNodeCurr.itemTarget != null)
        {
            ApplicationManager.Instance.targetItemDropdown.value = ApplicationManager.Instance.targetItemDropdown.options.IndexOf(ApplicationManager.Instance.behaviorNodeCurr.itemTarget.dropdownOption);
        }
        else
        {
            ApplicationManager.Instance.targetItemDropdown.value = 0;
        }

        if (ApplicationManager.Instance.behaviorNodeCurr.type == BehaviorNodeType.START_NODE)
        {
            ApplicationManager.Instance.drawTransitionButton.interactable = true;
            ApplicationManager.Instance.drawTransitionTrueButton.interactable = false;
            ApplicationManager.Instance.drawTransitionFalseButton.interactable = false;
        }
        else if (ApplicationManager.Instance.behaviorNodeCurr.type == BehaviorNodeType.STOP_NODE)
        {
            ApplicationManager.Instance.drawTransitionButton.interactable = false;
            ApplicationManager.Instance.drawTransitionTrueButton.interactable = false;
            ApplicationManager.Instance.drawTransitionFalseButton.interactable = false;
        }
        else if (ApplicationManager.Instance.behaviorNodeCurr.type == BehaviorNodeType.ACTIVITY_NODE)
        {
            ApplicationManager.Instance.drawTransitionButton.interactable = true;
            ApplicationManager.Instance.drawTransitionTrueButton.interactable = false;
            ApplicationManager.Instance.drawTransitionFalseButton.interactable = false;
        }
        else if (ApplicationManager.Instance.behaviorNodeCurr.type == BehaviorNodeType.DECISION_NODE)
        {
            ApplicationManager.Instance.drawTransitionButton.interactable = false;
            ApplicationManager.Instance.drawTransitionTrueButton.interactable = true;
            ApplicationManager.Instance.drawTransitionFalseButton.interactable = true;
        }

        ApplicationManager.Instance.behaviorNodeCurr.gameObject.transform.GetChild(1).gameObject.SetActive(true);
    }
}