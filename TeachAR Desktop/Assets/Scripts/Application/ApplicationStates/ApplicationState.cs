using UnityEngine;

public class ApplicationState : State,
    IListener<BuildingModeButtonClickEvent>,
    IListener<BehaviorsModeButtonClickEvent>,
    IListener<GenerationModeButtonClickEvent>,
    IListener<SimulationModeButtonClickEvent>,
    IListener<NewConfigurationButtonClickEvent>,
    IListener<SaveConfigurationButtonClickEvent>,
    IListener<LoadConfigurationButtonClickEvent>,
    IListener<QuitApplicationButtonClickEvent>,
    IListener<BuildingMenuButtonClickEvent>
{
    private static ApplicationState instance = null;

    public static ApplicationState Instance { get { if (instance == null) { instance = new ApplicationState(); } return instance; } }

    private ApplicationState()
    {
        stateName = "Application Root";

        AddState(GenerationModeState.Instance);
        AddState(BuildingModeState.Instance);
        AddState(BehaviorsModeState.Instance);
        AddState(SimulationModeState.Instance);
        AddState(SaveConfigurationState.Instance);
        AddState(LoadConfigurationState.Instance);
        AddState(BuildingMenuState.Instance);

        AddPublisher(Publisher<BuildingModeButtonClickEvent>.Instance);
        AddPublisher(Publisher<BehaviorsModeButtonClickEvent>.Instance);
        AddPublisher(Publisher<GenerationModeButtonClickEvent>.Instance);
        AddPublisher(Publisher<SimulationModeButtonClickEvent>.Instance);
        AddPublisher(Publisher<NewConfigurationButtonClickEvent>.Instance);
        AddPublisher(Publisher<SaveConfigurationButtonClickEvent>.Instance);
        AddPublisher(Publisher<LoadConfigurationButtonClickEvent>.Instance);
        AddPublisher(Publisher<QuitApplicationButtonClickEvent>.Instance);
        AddPublisher(Publisher<BuildingMenuButtonClickEvent>.Instance);

        OnEntryAndLog();
    }

    protected override void OnEntry()
    {
        ChangeChildState(BuildingModeState.Instance);
    }

    protected override void OnExit()
    {

    }

    public void OnEvent(BuildingModeButtonClickEvent iEvent)
    {
        ChangeChildState(BuildingModeState.Instance);
    }

    public void OnEvent(BehaviorsModeButtonClickEvent iEvent)
    {
        ChangeChildState(BehaviorsModeState.Instance);
    }

    public void OnEvent(GenerationModeButtonClickEvent iEvent)
    {
        ChangeChildState(GenerationModeState.Instance);
    }

    public void OnEvent(SimulationModeButtonClickEvent iEvent)
    {
        ChangeChildState(SimulationModeState.Instance);
    }

    public void OnEvent(NewConfigurationButtonClickEvent iEvent)
    {
        ApplicationManager.Instance.NewConfiguration();

        ChangeChildState(BuildingModeState.Instance);
    }

    public void OnEvent(SaveConfigurationButtonClickEvent iEvent)
    {
        ChangeChildState(SaveConfigurationState.Instance);
    }

    public void OnEvent(LoadConfigurationButtonClickEvent iEvent)
    {
        ChangeChildState(LoadConfigurationState.Instance);
    }

    public void OnEvent(QuitApplicationButtonClickEvent iEvent)
    {
        Application.Quit();
    }

    public void OnEvent(BuildingMenuButtonClickEvent iEvent)
    {
        ChangeChildState(BuildingMenuState.Instance);
    }
}