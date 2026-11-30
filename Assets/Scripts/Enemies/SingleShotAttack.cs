using UnityEngine;

// General single-bullet attack for enemies to use
public class SingleShotAttack : EnemyAttack
{
	[SerializeField] GameObject bulletPrefab;
	[SerializeField] private float bulletSpeed;

	private GameObject thisObject;

	protected override void PerformAttack(Transform target)
	{
		Vector2 shootDirection = (target.transform.position - transform.position).normalized;

		float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
		GameObject spawnedBullet = Object.Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
		spawnedBullet.GetComponent<Rigidbody2D>().linearVelocity = shootDirection * bulletSpeed;
	}
}
