using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{
	[Header("Shared attack settings")] 
	[SerializeField] protected float range = 10f; 
	[SerializeField] protected float cooldown = 3f; 
	[SerializeField] protected float damage = 1f;
	
	private float nextReadyTime;
	
	public float Range => range; 
	public bool IsReady => Time.time >= nextReadyTime;
	
	public bool InRange(Transform target)
	{
		return Vector2.Distance(target.position, transform.position) <= range;
	}

	public bool TryAttack(Transform target)
	{
		if (!IsReady || !InRange(target))
			return false;
		
		nextReadyTime = Time.time + cooldown;
		PerformAttack(target);
		return true;
	}

	protected abstract void PerformAttack(Transform target);
}
