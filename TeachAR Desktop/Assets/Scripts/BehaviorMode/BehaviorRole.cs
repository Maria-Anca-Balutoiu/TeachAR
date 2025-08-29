using System.Collections.Generic;
using UnityEngine;

public class BehaviorRole
{
    public string behaviorRoleName;
    public List<BehaviorNode> behaviorNodes;
    public List<BehaviorTransition> behaviorTransitions;
    public List<Agent> agents;
    public GameObject buttonsGameObject;
    public BehaviorNode startNode;
    public BehaviorNode stopNode;

    public BehaviorRole(string behaviorRoleName)
    {
        this.behaviorRoleName = behaviorRoleName;
        behaviorNodes = new List<BehaviorNode>();
        behaviorTransitions = new List<BehaviorTransition>();
        agents = new List<Agent>();

        buttonsGameObject = GameObject.Instantiate(ApplicationManager.Instance.roleListButtons, ApplicationManager.Instance.behaviorRolesContainer.transform);
        buttonsGameObject.GetComponent<BehaviorRoleButtonsReference>().behaviorRole = this;
        buttonsGameObject.GetComponent<BehaviorRoleButtonsReference>().buttonName.text = behaviorRoleName;

        startNode = new BehaviorNode(this, BehaviorNodeType.START_NODE, new Vector2(200, 400));
        stopNode = new BehaviorNode(this, BehaviorNodeType.STOP_NODE, new Vector2(200, 300));

        startNode.gameObject.SetActive(false);
        stopNode.gameObject.SetActive(false);

        ApplicationManager.Instance.behaviorRoles.Add(this);
    }

    public void DeleteBehaviorRole()
    {
        foreach (BehaviorNode behaviorNode in behaviorNodes)
        {
            GameObject.Destroy(behaviorNode.gameObject);
        }

        foreach (BehaviorTransition behaviorTransition in behaviorTransitions)
        {
            GameObject.Destroy(behaviorTransition.gameObject);
        }

        foreach (Agent agent in agents)
        {
            GameObject.Destroy(agent.buttonsGameObject);
            GameObject.Destroy(agent.gameObject);
        }

        GameObject.Destroy(buttonsGameObject);
        ApplicationManager.Instance.behaviorRoles.Remove(this);
    }
}
