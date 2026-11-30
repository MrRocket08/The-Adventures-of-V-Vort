using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemies/EnemyData")]
public class EnemyData : ScriptableObject
{
    public float rating = 1f;
    public float maxHealth = 10f;
    public float defense = 1;
    public float moveSpeed = 5;
    public float detectionRange = 15f;
    public float avoidanceRange = 3f;
    public float knockbackResist = 0;
}
