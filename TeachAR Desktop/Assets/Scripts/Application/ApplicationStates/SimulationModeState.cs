public class SimulationModeState : State
{
    private static SimulationModeState instance = null;

    public static SimulationModeState Instance { get { if (instance == null) { instance = new SimulationModeState(); } return instance; } }

    private SimulationModeState()
    {
        stateName = "Simulation Mode";
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.simulationModeBar.SetActive(true);

        ApplicationManager.Instance.simulationModeButton.interactable = false;
    }

    protected override void OnExit()
    {
        ApplicationManager.Instance.simulationModeBar.SetActive(false);

        ApplicationManager.Instance.simulationModeButton.interactable = true;
    }
}