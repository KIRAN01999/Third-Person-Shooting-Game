// Enemy.cs
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    public NavMeshAgent enemyAgent;
    public Transform pointA;
    public Transform pointB;
    public Transform player;
    public LayerMask playerLayer;

    [Header("Enemy Movement")]
    public float enemySpeed = 3.5f;
    public float detectionRadius = 5f;
    public float shootingRadius = 3f;
    private Transform currentTarget;
    private bool isFollowingPlayer = false;
    private bool isDead = false;

    [Header("Enemy Health")]
    public float enemyHealth = 120f;
    public float presentHealth;
    public float giveDamageOf = 5f;

    [Header("Shooting Settings")]
    public float fireRate = 1.5f;
    private float nextTimeToFire = 0f;

    public Animator anim;
    public ParticleSystem fireParticle;
    public AudioSource gunSound;

    private void Awake()
    {
        presentHealth = enemyHealth;
        enemyAgent = GetComponent<NavMeshAgent>();
        currentTarget = pointA;
        enemyAgent.speed = enemySpeed;
    }

    private void Update()
    {
        if (isDead) return;
        DetectPlayer();
        if (isFollowingPlayer)
        {
            if (Vector3.Distance(transform.position, player.position) <= shootingRadius)
            {
                ShootPlayer(); // Enemy shoots when player is close
            }
            else
            {
                StopShooting();
                FollowPlayer();
            }
        }
        else
        {
            StopShooting();
            PatrolBetweenPoints();
        }
    }

    private void DetectPlayer()
    {
        Collider[] playersInRange = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer);
        isFollowingPlayer = playersInRange.Length > 0;
    }

    private void PatrolBetweenPoints()
    {
        enemyAgent.SetDestination(currentTarget.position);
        anim.SetBool("walk", true);
        anim.SetBool("aimRun", false);
        anim.SetBool("shoot", false);

        if (Vector3.Distance(transform.position, currentTarget.position) < 1f)
        {
            currentTarget = currentTarget == pointA ? pointB : pointA;
        }
    }

    private void FollowPlayer()
    {
        if (player != null)
        {
            enemyAgent.SetDestination(player.position);
            anim.SetBool("walk", false);
            anim.SetBool("aimRun", true);
            anim.SetBool("shoot", false);
            anim.SetBool("aimDie", false);
            anim.SetBool("die", false);

        }
        else
        {
            anim.SetBool("walk", false);
            anim.SetBool("aimRun", true);
            anim.SetBool("shoot", false);
            anim.SetBool("aimDie", true);
            anim.SetBool("die", true);
        }
    }
    private void ShootPlayer()
    {
        enemyAgent.SetDestination(transform.position); // Stop moving
        transform.LookAt(player);

        anim.SetBool("walk", false);
        anim.SetBool("aimRun", false);
        anim.SetBool("shoot", true);

        if (Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Debug.Log("Enemy Shooting at Player!");

            PlayerScript playerScript = player.GetComponent<PlayerScript>();
            if (playerScript != null)
            {
                playerScript.TakeDamage(giveDamageOf);
                Debug.Log($"Dealt {giveDamageOf} damage to player");
            }
            if (!fireParticle.isPlaying)
            {
                fireParticle.Play();
            }

            if (!gunSound.isPlaying)
            {
                gunSound.Play();
            }


        }
       
    }
    private void StopShooting()
    {
        if (fireParticle.isPlaying)
        {
            fireParticle.Stop();
        }

        if (gunSound.isPlaying)
        {
            gunSound.Stop();
        }

        anim.SetBool("shoot", false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        presentHealth -= damage;
        Debug.Log($"Enemy hit! Damage: {damage}, Current Health: {presentHealth}");

        if (presentHealth <= 0)
        {
            Die();
          
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Enemy died!");

        // Stop all movement
        enemyAgent.isStopped = true;
        enemyAgent.enabled = false;

        StopShooting();

        // Reset all animation states
        anim.SetBool("walk", false);
        anim.SetBool("aimRun", false);
        anim.SetBool("shoot", false);

        // Play death animation
        anim.SetBool("aimDie", true);
      

    }
}