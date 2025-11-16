using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SC_NPCEnemy : MonoBehaviour, IEntity
{
    public float attackDistance = 3f;
    public float movementSpeed = 4f;
    public float npcHP = 100;
    public float npcDamage = 5;
    public float attackRate = 0.5f;
    public GameObject npcDeadPrefab;

    [HideInInspector]
    public Transform playerTransform;
    [HideInInspector]
    public SC_EnemySpawner es;

    NavMeshAgent agent;
    float nextAttackTime = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = 0.5f; // enemy gets very close
        agent.speed = movementSpeed;

        if (GetComponent<Rigidbody>())
            GetComponent<Rigidbody>().isKinematic = true;
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Stop attacking if player is dead
        SC_DamageReceiver playerDR = playerTransform.GetComponent<SC_DamageReceiver>();
        if (playerDR != null && playerDR.isDead) return;

        // Move toward player
        agent.destination = playerTransform.position;
        transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));

        // Periodic damage if in range
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        if (distanceToPlayer <= attackDistance)
        {
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackRate;

                if (playerDR != null)
                {
                    playerDR.ApplyDamage(npcDamage);
                    Debug.Log("Enemy attacked player! Damage: " + npcDamage);
                }
            }
        }
    }

    public void ApplyDamage(float points)
    {
        npcHP -= points;
        if (npcHP <= 0)
        {
            GameObject npcDead = Instantiate(npcDeadPrefab, transform.position, transform.rotation);
            if (npcDead.GetComponent<Rigidbody>())
            {
                npcDead.GetComponent<Rigidbody>().linearVelocity = (-(playerTransform.position - transform.position).normalized * 8) + new Vector3(0, 5, 0);
            }
            Destroy(npcDead, 10);

            if (es != null)
                es.EnemyEliminated(this);

            Destroy(gameObject);
        }
    }
}
