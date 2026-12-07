using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
	[SerializeField] private EnemyData data;
	public EnemyData Data => data;
	private enum State { Idle, Chase, Attack, Retreat, Dead }

	[Header("Retreat")]
	[SerializeField] private float retreatBuffer = 1.5f;   // must get this far past avoidanceRange before fighting again
	[SerializeField] private float retreatStepDistance = 3f; // how far ahead each retreat destination is

	private State state = State.Idle;
	private EnemyMotor motor;
	private EnemyAttack attack;
	private Transform player;

	private void Start()
	{
		motor = GetComponent<EnemyMotor>();
		attack = GetComponent<EnemyAttack>();
		player = GameObject.FindGameObjectWithTag("Player").transform;
		
		// debug message to let user know if no attack component has been added
		if (attack == null)
			Debug.LogError($"{name} has an EnemyBrain but no EnemyAttack component!", this);
	}

	private void Update()
	{
		if (player == null) return;
		
		switch (state)
		{
			case State.Idle: UpdateIdle(); break;
			case State.Chase: UpdateChase(); break;
			case State.Attack: UpdateAttack(); break;
			case State.Retreat: UpdateRetreat(); break;
			case State.Dead: break;
		}
	}

	private float DistToPlayer => Vector2.Distance(transform.position, player.position);

	// player is inside our personal space
	private bool TooClose => DistToPlayer < data.avoidanceRange;

	private void UpdateIdle()
	{
		motor.Stop();

		if (DistToPlayer <= data.detectionRange)
		{
			state = State.Chase;
		}
	}

	private void UpdateChase()
	{
		float dist = DistToPlayer;

		if (TooClose)
		{
			state = State.Retreat;
			return;
		}

		if (dist > data.detectionRange)
		{
			state = State.Idle;
		}

		if (attack.InRange(player))
		{
			state = State.Attack;
			return;
		}
		
		motor.MoveTo(player.position);
	}

	private void UpdateAttack()
	{
		if (TooClose)
		{
			state = State.Retreat;
			return;
		}

		if (!attack.InRange(player))
		{
			state = State.Chase;
			return;
		}

		motor.Stop();
		attack.TryAttack(player);
	}

	// back away from the player without attacking until we're at a safe distance again
	private void UpdateRetreat()
	{
		// safe again (with a buffer so we don't flicker between Retreat and Attack at the edge)
		if (DistToPlayer >= data.avoidanceRange + retreatBuffer)
		{
			state = State.Chase; // Chase hands off to Attack if we're in range
			return;
		}

		Vector2 away = ((Vector2)(transform.position - player.position)).normalized;

		// straight away first; if a wall is in the way, try angling off to the sides
		float[] angleOffsets = { 0f, 45f, -45f, 90f, -90f };
		foreach (float offset in angleOffsets)
		{
			Vector2 dir = Quaternion.Euler(0, 0, offset) * away;
			Vector2 target = (Vector2)transform.position + dir * retreatStepDistance;

			// only accept points that are roughly where we asked (not snapped back toward the player)
			if (motor.TryGetNavMeshPoint(target, 0.5f, out Vector2 valid))
			{
				motor.MoveTo(valid);
				return;
			}
		}

		// cornered: no open direction, so stand and fight
		motor.Stop();
		attack.TryAttack(player);
	}
}