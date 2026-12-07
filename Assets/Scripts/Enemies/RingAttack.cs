using UnityEngine;

// General single-bullet attack for enemies to use
public class RingAttack : EnemyAttack
{
	[SerializeField] GameObject bulletPrefab;
	[SerializeField] private float bulletSpeed;
	[SerializeField] private int numBullets = 6;

	private GameObject thisObject;

	protected override void PerformAttack(Transform target)
	{
		float startAngle = Random.Range(0f, 360f);
		SpawnRing(startAngle, numBullets);
	}

	// shoots out ring of bullets!
	private void SpawnRing(float startAngle, int numBullets)
	{
		for (int i = 0; i < numBullets; i++)
		{
			// iterates around circle to space bullets equally
			float spawnAngle = startAngle + 360 / numBullets * i;
			
			GameObject spawnedBullet =
				Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, spawnAngle));

			spawnedBullet.GetComponent<Rigidbody2D>().linearVelocity = spawnedBullet.transform.right * bulletSpeed;
		}
	}
}
