public class DefineRoleState : State,
    IListener<SelectBehaviorButtonClickEvent>,
    IListener<PlaceActivityButtonClickEvent>,
    IListener<DrawTransitionButtonClickEvent>,
    IListener<PlaceDecisionButtonClickEvent>,
    IListener<DrawTransitionTrueButtonClickEvent>,
    IListener<DrawTransitionFalseButtonClickEvent>
{
    private static DefineRoleState instance = null;

    public static DefineRoleState Instance { get { if (instance == null) { instance = new DefineRoleState(); } return instance; } }

    private DefineRoleState()
    {
        stateName = "Define Role";

        AddState(SelectBehaviorState.Instance);
        AddState(DragBehaviorNodeState.Instance);
        AddState(PlaceActivityState.Instance);
        AddState(DrawTransitionState.Instance);
        AddState(PlaceDecisionState.Instance);
        AddState(DrawTransitionTrueState.Instance);
        AddState(DrawTransitionFalseState.Instance);

        AddPublisher(Publisher<SelectBehaviorButtonClickEvent>.Instance);
        AddPublisher(Publisher<PlaceActivityButtonClickEvent>.Instance);
        AddPublisher(Publisher<DrawTransitionButtonClickEvent>.Instance);
        AddPublisher(Publisher<PlaceDecisionButtonClickEvent>.Instance);
        AddPublisher(Publisher<DrawTransitionTrueButtonClickEvent>.Instance);
        AddPublisher(Publisher<DrawTransitionFalseButtonClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.defineBehaviorPanel.SetActive(true);
        ApplicationManager.Instance.behaviorsModeBar.SetActive(true);
        ApplicationManager.Instance.defineAgentsPanel.SetActive(true);

        ApplicationManager.Instance.drawTransitionButton.interactable = false;
        ApplicationManager.Instance.drawTransitionTrueButton.interactable = false;
        ApplicationManager.Instance.drawTransitionFalseButton.interactable = false;

        if (ApplicationManager.Instance.behaviorRolePrev != null)
        {
            foreach (BehaviorNode node in ApplicationManager.Instance.behaviorRolePrev.behaviorNodes)
            {
                node.gameObject.SetActive(false);
            }

            foreach (BehaviorTransition transition in ApplicationManager.Instance.behaviorRolePrev.behaviorTransitions)
            {
                transition.gameObject.SetActive(false);
            }

            foreach (Agent agent in ApplicationManager.Instance.behaviorRolePrev.agents)
            {
                agent.buttonsGameObject.SetActive(false);
            }
        }

        foreach (BehaviorNode behaviorNode in ApplicationManager.Instance.behaviorRoleCurr.behaviorNodes)
        {
            behaviorNode.gameObject.SetActive(true);
        }

        foreach (BehaviorTransition transition in ApplicationManager.Instance.behaviorRoleCurr.behaviorTransitions)
        {
            transition.gameObject.SetActive(true);
        }

        foreach (Agent agent in ApplicationManager.Instance.behaviorRoleCurr.agents)
        {
            agent.buttonsGameObject.SetActive(true);
        }

        ApplicationManager.Instance.UpdateAgentListButtons(ApplicationManager.Instance.behaviorRoleCurr);

        ChangeChildState(SelectBehaviorState.Instance);
    }

    protected override void OnExit()
    {
        ApplicationManager.Instance.defineBehaviorPanel.SetActive(false);
        ApplicationManager.Instance.behaviorsModeBar.SetActive(false);
        ApplicationManager.Instance.defineAgentsPanel.SetActive(false);
        ApplicationManager.Instance.selectedNodeAttributesPanel.SetActive(false);

        if (ApplicationManager.Instance.behaviorNodeCurr != null && ApplicationManager.Instance.behaviorNodeCurr.gameObject != null) ApplicationManager.Instance.behaviorNodeCurr.gameObject.transform.GetChild(1).gameObject.SetActive(false);
    }

    public void OnEvent(SelectBehaviorButtonClickEvent iEvent)
    {
        ChangeChildState(SelectBehaviorState.Instance);
    }

    public void OnEvent(PlaceActivityButtonClickEvent iEvent)
    {
        ChangeChildState(PlaceActivityState.Instance);
    }

    public void OnEvent(DrawTransitionButtonClickEvent iEvent)
    {
        ChangeChildState(DrawTransitionState.Instance);
    }

    public void OnEvent(PlaceDecisionButtonClickEvent iEvent)
    {
        ChangeChildState(PlaceDecisionState.Instance);
    }

    public void OnEvent(DrawTransitionTrueButtonClickEvent iEvent)
    {
        ChangeChildState(DrawTransitionTrueState.Instance);
    }

    public void OnEvent(DrawTransitionFalseButtonClickEvent iEvent)
    {
        ChangeChildState(DrawTransitionFalseState.Instance);
    }
}