using System.IO;
using UnityEngine.AI;

public class GenerationModeState : State,
    IListener<StartGenerationButtonClickEvent>,
    IListener<StopGenerationButtonClickEvent>
{
    private static GenerationModeState instance = null;

    public static GenerationModeState Instance { get { if (instance == null) { instance = new GenerationModeState(); } return instance; } }

    private GenerationModeState()
    {
        stateName = "Generation Mode";

        AddPublisher(Publisher<StartGenerationButtonClickEvent>.Instance);
        AddPublisher(Publisher<StopGenerationButtonClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.generationModeBar.SetActive(true);

        ApplicationManager.Instance.generationModeButton.interactable = false;
    }

    protected override void OnExit()
    {
        ApplicationManager.Instance.generationModeBar.SetActive(false);

        ApplicationManager.Instance.generationModeButton.interactable = true;
    }

    public void OnEvent(StartGenerationButtonClickEvent iEvent)
    {
        string time = System.DateTime.UtcNow.ToString("HH:mm:ss").Replace(':', '_');

        ApplicationManager.Instance.timestamp = 0;

        ApplicationManager.Instance.timeText.text = "Time:";

        ApplicationManager.Instance.SaveConfiguration("Generated_Data_" + time + ".txt");

        ApplicationManager.Instance.streamWriter = new StreamWriter(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "\\TeachAR\\Generated_Data_" + time + ".txt", true);

        ApplicationManager.Instance.streamWriter.Write("timestamp,agent_role_id,agent_id,position_x,position_y\n");

        ApplicationManager.Instance.groundFloor.GetComponent<NavMeshSurface>().BuildNavMesh();

        ApplicationManager.Instance.startGeneration = true;

        foreach (BehaviorRole role in ApplicationManager.Instance.behaviorRoles)
        {
            foreach (Agent agent in role.agents)
            {
                agent.StartAgent();
            }
        }
    }

    public void OnEvent(StopGenerationButtonClickEvent iEvent)
    {
        ApplicationManager.Instance.startGeneration = false;

        ApplicationManager.Instance.timeText.text = "Time:";

        ApplicationManager.Instance.streamWriter.Close();

        foreach (BehaviorRole role in ApplicationManager.Instance.behaviorRoles)
        {
            foreach (Agent agent in role.agents)
            {
                agent.StopAgent();
            }
        }
    }
}