using UnityEngine;
using UnityEngine.AI;

public class Agent
{
    public string agentName;
    public Vector2 position;
    public BehaviorRole behaviorRole;
    public GameObject gameObject;
    public GameObject buttonsGameObject;
    public BehaviorNode currentNode;
    public Vector2 targetPosition;

    private bool targetReached;
    private int waitTimeRemaining;

    public Agent(BehaviorRole behaviorRole, string agentName)
    {
        currentNode = behaviorRole.startNode;
        this.behaviorRole = behaviorRole;
        this.agentName = agentName;
        gameObject = GameObject.Instantiate(ApplicationManager.Instance.agentPrefab, ApplicationManager.Instance.buildingsContainer.transform);
        gameObject.GetComponent<AgentReference>().agent = this;
        gameObject.SetActive(false);

        buttonsGameObject = GameObject.Instantiate(ApplicationManager.Instance.agentListButtons, ApplicationManager.Instance.agentListContainer.transform);
        buttonsGameObject.GetComponent<AgentButtonsReference>().agent = this;
        buttonsGameObject.GetComponent<AgentButtonsReference>().textName.text = agentName;

        behaviorRole.agents.Add(this);
    }

    public void DeleteAgent()
    {
        behaviorRole.agents.Remove(this);

        GameObject.Destroy(buttonsGameObject);
        GameObject.Destroy(gameObject);
    }

    public void StartAgent()
    {
        position = new Vector2(0, 0);
        gameObject.transform.position = new Vector3(position.x, 0.5f, position.y);
        gameObject.SetActive(true);

        currentNode = currentNode.transitionOut.toNode;

        while (currentNode.type == BehaviorNodeType.DECISION_NODE)
        {
            int i = Random.Range(0, 2);

            if (i == 0) currentNode = currentNode.transitionTrueOut.toNode;
            else currentNode = currentNode.transitionFalseOut.toNode;
        }

        targetPosition = ChooseRandomItem(currentNode.itemTarget).position;

        targetReached = false;

        gameObject.GetComponent<NavMeshAgent>().SetDestination(new Vector3(targetPosition.x, 0.5f, targetPosition.y));
    }

    public void StopAgent()
    {
        gameObject.SetActive(false);
    }

    public void UpdateAgent()
    {
        if(ApplicationManager.Instance.timestamp % Constant.GENERATION_INTERVAL == 0)
        {
            int timestamp = ApplicationManager.Instance.timestamp;
            int agentRoleId = ApplicationManager.Instance.behaviorRoles.IndexOf(behaviorRole);
            int agentId = behaviorRole.agents.IndexOf(this);

            ApplicationManager.Instance.streamWriter.Write(timestamp + "," + agentRoleId + "," + agentId + "," + position.x + "," + position.y + "\n");
        }

        position = new Vector2(gameObject.transform.position.x, gameObject.transform.position.z);

        float distance = Vector2.Distance(position, targetPosition);

        if(!targetReached && distance < 1.5f)
        {
            targetReached = true;

            waitTimeRemaining = currentNode.activityDuration;
        }

        if (targetReached)
        {
            waitTimeRemaining--;

            if(waitTimeRemaining == 0)
            {
                currentNode = currentNode.transitionOut.toNode;

                while(currentNode.type == BehaviorNodeType.DECISION_NODE)
                {
                    int i = Random.Range(0, 2);

                    if(i == 0) currentNode = currentNode.transitionTrueOut.toNode;
                    else currentNode = currentNode.transitionFalseOut.toNode;
                }

                targetPosition = ChooseRandomItem(currentNode.itemTarget).position;

                gameObject.GetComponent<NavMeshAgent>().SetDestination(new Vector3(targetPosition.x, 0.5f, targetPosition.y));

                targetReached = false;
            }
        }
    }

    public Item ChooseRandomItem(ItemCategory itemTarget)
    {
        int i = Random.Range(0, itemTarget.items.Count);

        return itemTarget.items[i];
    }
}
