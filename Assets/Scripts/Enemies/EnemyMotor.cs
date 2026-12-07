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

    public void Stop()
    {
	    agent.isStopped = true;
	    agent.velocity = Vector3.zero; // instantly stop
    }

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

    public bool ReachedEndOfPath() => !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;

 	// for animation/sprite flipping
 	public Vector2 Velocity => agent.velocity;
}