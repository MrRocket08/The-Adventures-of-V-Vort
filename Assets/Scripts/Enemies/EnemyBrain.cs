// using UnityEngine;

// public class EnemyBrain : MonoBehaviour
// {
// 	[SerializeField] private EnemyData data;
// 	private enum State { Idle, Chase, Attack, Dead }

// 	private State state = State.Idle;
// 	private EnemyMotor motor;
// 	private EnemyAttack attack;
// 	private Transform player;

// 	private void Start()
// 	{
// 		motor = GetComponent<EnemyMotor>();
// 		attack = GetComponent<EnemyAttack>();
// 		player = GameObject.FindGameObjectWithTag("Player").transform;
		
// 		// debug message to let user know if no attack component has been added
// 		if (attack == null)
// 			Debug.LogError($"{name} has an EnemyBrain but no EnemyAttack component!", this);
// 	}

// 	private void Update()
// 	{
// 		switch (state)
// 		{
// 			case State.Idle: UpdateIdle(); break;
// 			case State.Chase: UpdateChase(); break;
// 			case State.Attack: UpdateAttack(); break;
// 			case State.Dead: break;
// 		}
// 	}

// 	private void UpdateIdle()
// 	{
// 		float dist = Vector2.Distance(transform.position, player.position);

// 		motor.Stop();
		
// 		if (dist <= data.detectionRange && dist > data.avoidanceRange)
// 		{
// 			state = State.Chase;
// 		}
// 	}

// 	private void UpdateChase()
// 	{
// 		float dist = Vector2.Distance(transform.position, player.position);

// 		if (dist > data.detectionRange)
// 		{
// 			state = State.Idle;
// 		}

// 		if (attack.InRange(player))
// 		{
// 			state = State.Attack;
// 			return;
// 		}
		
// 		motor.MoveTo(player.position);
// 	}

// 	private void UpdateAttack()
// 	{
// 		if (!attack.InRange(player))
// 		{
// 			state = State.Chase;
// 			return;
// 		}
		
// 		motor.Stop();
// 		attack.TryAttack(player);
// 	}
// }