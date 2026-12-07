using System.Collections;
using UnityEngine;

public class SeekAttack : EnemyAttack
{
	[SerializeField] GameObject bulletPrefab;
	[SerializeField] private float bulletSpeed;
	[SerializeField] private int numBullets = 3;

	private GameObject thisObject;

	protected override void PerformAttack(Transform target)
	{
		StartCoroutine(SummonBullets(target));
	}

	// shoots out seeking bullets!
	private IEnumerator SummonBullets(Transform target)
	{
		for (int i = 0; i < numBullets; i++)
		{
			// spawns bullets at a slightly random position and with a velocity in a random direction
			GameObject spawnedBullet =
				Instantiate(bulletPrefab, transform.position + (Vector3) new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)), Quaternion.identity);
			spawnedBullet.GetComponent<Rigidbody2D>().linearVelocity = Random.insideUnitCircle.normalized * bulletSpeed;
			
			// sets bullets to seek player
			spawnedBullet.GetComponent<SeekingBullet>().SetTarget(target);
			
			yield return new WaitForSeconds(0.25f);
		}
	}
}
