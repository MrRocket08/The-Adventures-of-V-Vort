using UnityEngine;
using UnityEngine.AI;

public class EnemyMotor : MonoBehaviour
{
	[SerializeField] private EnemyData data;
	private NavMeshAgent agent;

 	private void Awake()
 	{
		agent = GetComponent<NavMeshAgent>();

		agent.speed = data.moveSpeed;
		
		// locks rotation so the sprite stays proper
		agent.updateRotation = false;
		agent.updateUpAxis = false;
    }

 	// assigns new positional target; agent works out resulting path
 	public void MoveTo(Vector2 position)
 	{
 		agent.isStopped = false;
	    agent.SetDestination(position);
 	}

    // instantly stops enemy
    public void Stop()
    {
	    agent.isStopped = true;
	    agent.velocity = Vector3.zero;
    }

    // The following function was written under the guidance of Claude Code
    // finds the nearest walkable point within maxDistance of target (false if there isn't one)
    public bool TryGetNavMeshPoint(Vector2 target, float maxDistance, out Vector2 result)
    {
	    if (NavMesh.SamplePosition(target, out NavMeshHit hit, maxDistance, NavMesh.AllAreas))
	    {
		    result = hit.position;
		    return true;
	    }
	    result = transform.position;
	    return false;
    }
}