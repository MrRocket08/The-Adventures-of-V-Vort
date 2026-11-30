// using UnityEngine;
// using Pathfinding;

// public class EnemyMotor : MonoBehaviour
// {
// 	[SerializeField] private EnemyData data;
// 	private IAstarAI ai;

// 	private void Awake()
// 	{
// 		ai = GetComponent<IAstarAI>();
// 		ai.maxSpeed = data.moveSpeed;
// 	}

// 	// assigns new positional target based on A* path
// 	public void MoveTo(Vector2 position)
// 	{
// 		ai.isStopped = false;
// 		ai.destination = position;
// 	}
	
// 	public void Stop() => ai.isStopped = true;
	
// 	public bool ReachedEndOfPath => ai.reachedEndOfPath;

// 	// for animation/sprite flipping
// 	public Vector2 Velocity => ai.velocity;
// }