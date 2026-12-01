using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackScript : MonoBehaviour
{
    [SerializeField] private Transform attackTransform;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private LayerMask attackableLayer;
    private RaycastHit2D[] hits;

    // Player fighting stats
    [SerializeField] private float damageAmount = 20f;
    [SerializeField] private float timeBetweenAttacks = 0.15f;
    [SerializeField] private float maxAttackDuration = 0.5f; 

    public bool ShouldBeDamaging { get; private set; } = false;

    private List<IDamagable> damagedObjects = new List<IDamagable>();
    private Animator anim;
    private float attackTimeCounter;
    private Coroutine damageCoroutine;

    void Start()
    {
        anim = GetComponent<Animator>();
        attackTimeCounter = timeBetweenAttacks;
    }

    void Update()
    {
        if (UserInput.instance != null && UserInput.instance.controls.Player.Attack.WasPressedThisFrame() && attackTimeCounter >= timeBetweenAttacks)
        {
            anim.SetTrigger("Attack");
            attackTimeCounter = 0f;
        }

        attackTimeCounter += Time.deltaTime;
    }

    public IEnumerator DamageWhilePunchIsActive()
    {
        float elapsed = 0f;

        while (ShouldBeDamaging && elapsed < maxAttackDuration)
        {
            if (attackTransform != null)
            {
                hits = Physics2D.CircleCastAll(attackTransform.position, attackRange, transform.right, 0f, attackableLayer);

                for (int i = 0; i < hits.Length; i++)
                {
                    IDamagable damagable = hits[i].collider.GetComponentInParent<IDamagable>();

                    if (damagable != null && !damagable.HasTakenDamage)
                    {
                        damagable.Damage(damageAmount);
                        damagedObjects.Add(damagable);
                    }
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Ensure cleanup runs even if the failsafe timer ended the attack
        ShouldBeDamaging = false;
        ReturnAttackablesToDamagables();
        damageCoroutine = null;
    }

    private void ReturnAttackablesToDamagables()
    {
        foreach (IDamagable damagedThing in damagedObjects)
        {
            if (damagedThing != null)
            {
                damagedThing.HasTakenDamage = false;
            }
        }
        damagedObjects.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        if (attackTransform == null) return;
        Gizmos.DrawWireCube(attackTransform.position, new Vector2(attackRange, attackRange + 0.2f));
    }

    // Animation Events
    public void ShouldBeDamagingToTrue()
    {
        if (damageCoroutine == null)
        {
            damagedObjects.Clear();
            ShouldBeDamaging = true;
            damageCoroutine = StartCoroutine(DamageWhilePunchIsActive());
        }
    }

    public void ShouldBeDamagingToFalse()
    {
        ShouldBeDamaging = false;

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        ReturnAttackablesToDamagables();
    }
}