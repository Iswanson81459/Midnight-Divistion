using UnityEngine;
using UnityEngine.AI;

public class Pawn : MonoBehaviour
{
    private Vector3 target;
    public NavMeshAgent agent;

    void Awake()
    {
        // set to false so that agent is not rotated by the NavMeshAgent and remains upright
        agent.updateRotation = false;
        agent.updateUpAxis = false;

    }

    public void SetDestination()
    {
        // Convert mouse position to world position and sets the target for the NPC agent to move towards
        target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Debug.Log("Target set to: " + target);        
    }

    public void SetAgentDestination()
    {
        // Set the agent's destination to the target position, keeping the current z-coordinate
        agent.SetDestination(new Vector3(target.x, target.y, transform.position.z));

    }
}
