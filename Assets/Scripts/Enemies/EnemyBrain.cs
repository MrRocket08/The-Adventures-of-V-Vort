using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
	[SerializeField] private EnemyData data;
	private EnemyMotor motor;
	private Transform player;

	private void Start()
	{
		motor = GetComponent<EnemyMotor>();
		player = GameObject.FindGameObjectWithTag("Player").transform;
	}

	private void Update()
	{
		float distance = Vector2.Distance(transform.position, player.position);
		
		// if the enemy is within max range and beyond min range from the player
		if (distance <= data.detectionRange && distance >= data.detectionRange)
			motor.MoveTo(player.position);
		else // if the enemy is too close/too far from the player
			motor.Stop();
	}
}