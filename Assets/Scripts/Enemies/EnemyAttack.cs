using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{
	[Header("Shared attack settings")] 
	[SerializeField] protected float range = 10f; 
	[SerializeField] protected float cooldown = 3f; 
	[SerializeField] protected float damage = 1f;
	
	private float nextReadyTime;
	
	public bool IsReady => Time.time >= nextReadyTime;
	
	public bool InRange(Transform target)
	{
		return Vector2.Distance(target.position, transform.position) <= range;
	}

	// The following function was written under the guidance of Claude Code
	// attack if in range of player
	public bool TryAttack(Transform target)
	{
		if (!IsReady || !InRange(target))
			return false;
		
		nextReadyTime = Time.time + cooldown; // set earliest time for next attack
		PerformAttack(target);
		return true;
	}

	// derived attacks inherit so they can execute their unique code
	protected abstract void PerformAttack(Transform target);
}
