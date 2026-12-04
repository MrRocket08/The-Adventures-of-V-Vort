using UnityEngine;

// General single-bullet attack for enemies to use
public class RingAttack : EnemyAttack
{
	[SerializeField] GameObject bulletPrefab;
	[SerializeField] private float bulletSpeed;

	private GameObject thisObject;

	protected override void PerformAttack(Transform target)
	{
		float startAngle = Random.Range(0f, 360f);
		for (int i = 0; i < 6; i++)
		{
			float spawnAngle = startAngle + 60 * i;
			GameObject spawnedBullet =
				Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, spawnAngle));

			spawnedBullet.GetComponent<Rigidbody2D>().linearVelocity = spawnedBullet.transform.right * bulletSpeed;
		}
	}
}
