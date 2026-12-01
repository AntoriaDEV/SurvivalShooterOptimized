using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] EnemyData data;

    public EnemyData Data => data;
    public int currentHealth;
    public EnemyPool OwnerPool { get; set; }

    Animator anim;
    AudioSource enemyAudio;
    ParticleSystem hitParticles;
    CapsuleCollider capsuleCollider;
    NavMeshAgent agent;
    Rigidbody rb;

    AudioClip originalAudioClip;
    bool originalIsTrigger;
    bool originalIsKinematic;
    Vector3 originalParticlePosition;
    Quaternion originalParticleRotation;

    bool isDead;
    bool isSinking;

    void Awake()
    {
        anim = GetComponent<Animator>();
        enemyAudio = GetComponent<AudioSource>();
        hitParticles = GetComponentInChildren<ParticleSystem>(true);
        capsuleCollider = GetComponent<CapsuleCollider>();
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();

        originalAudioClip = enemyAudio.clip;
        originalIsTrigger = capsuleCollider.isTrigger;
        originalIsKinematic = rb.isKinematic;
        originalParticlePosition = hitParticles.transform.localPosition;
        originalParticleRotation = hitParticles.transform.localRotation;
    }

    void OnEnable()
    {
        CancelInvoke();

        currentHealth = data.StartingHealth;
        isDead = false;
        isSinking = false;

        capsuleCollider.isTrigger = originalIsTrigger;

        rb.isKinematic = false;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = originalIsKinematic;

        enemyAudio.Stop();
        enemyAudio.clip = originalAudioClip;

        hitParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
        hitParticles.transform.localPosition = originalParticlePosition;
        hitParticles.transform.localRotation = originalParticleRotation;

        anim.Rebind();
        anim.Update(0f);

        agent.enabled = true;

        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = false;
        }
    }

    void OnDisable()
    {
        CancelInvoke();
        agent.enabled = false;
        enemyAudio.Stop();

        hitParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }

    void Update()
    {
        if (isSinking)
        {
            transform.Translate(
                Vector3.down * data.SinkSpeed * Time.deltaTime,
                Space.World
            );
        }
    }

    public void TakeDamage(int amount, Vector3 hitPoint)
    {
        if (isDead)
            return;

        enemyAudio.Play();
        currentHealth -= amount;

        hitParticles.transform.position = hitPoint;
        hitParticles.Play();

        if (currentHealth <= 0)
            Death();
    }

    void Death()
    {
        isDead = true;
        agent.enabled = false;
        capsuleCollider.isTrigger = true;

        anim.SetTrigger("Dead");

        enemyAudio.clip = data.DeathClip;
        enemyAudio.Play();
    }

    public void StartSinking()
    {
        if (!isDead || isSinking)
            return;

        agent.enabled = false;
        rb.isKinematic = true;
        isSinking = true;

        ScoreManager.score += data.ScoreValue;

        Invoke(nameof(ReturnToPool), 2f);
    }

    void ReturnToPool()
    {
        OwnerPool.Return(this);
    }
}