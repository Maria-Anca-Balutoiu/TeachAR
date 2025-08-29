public class SelectRoleState : State
{
    private static SelectRoleState instance = null;

    public static SelectRoleState Instance { get { if (instance == null) { instance = new SelectRoleState(); } return instance; } }

    private SelectRoleState()
    {
        stateName = "Select Role";
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.behaviorRolePrev = null;
        ApplicationManager.Instance.behaviorRoleCurr = null;
    }

    protected override void OnExit()
    {

    }
}