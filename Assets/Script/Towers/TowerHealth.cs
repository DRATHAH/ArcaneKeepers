using System.Runtime.CompilerServices;
using UnityEngine;

public class TowerHealth : HealthBase
{
    [Tooltip("How much health the tower can have.")]
    [SerializeField] public float maxHealth = 200;
    public float currentHealth;

    [Tooltip("Damage resistance modifier.")]
    public float damageResist = 1;

    [HideInInspector] public bool isAttacked = false;
    [HideInInspector]public float attackedTimer = 0f;
    private float maxAttackedTimer = 0.2f;

    private ColorFlash damageFlash;
    [SerializeField] private float flashTime = 0.1f;
    private float maxflashDelay = 0.6f;
    public float flashDelay = 0;

    [HideInInspector] public TowerButton parentButton;
    private TowerRelocate towerRelocate;

    [SerializeField] private float deathCooldown;

    Animator anim;

    private void Start()
    {
        damageFlash = GetComponent<ColorFlash>();
        towerRelocate = GetComponent<TowerRelocate>();
        anim = GetComponentInChildren<Animator>();

        TowerBase towerBase = GetComponent<TowerBase>();
        maxHealth = maxHealth * Mathf.Clamp(1 + towerBase.tower.tower.levelScaling * towerBase.tower.tower.levelScaling * (towerBase.tower.level - 1), 1, float.MaxValue);
    }

    private void OnEnable()
    {
        currentHealth = maxHealth;
        attackedTimer = 0;
        if(parentButton != null)
        {
            parentButton.UpdateHealthBar(currentHealth / maxHealth);
        }
    }

    private void Update()
    {
        if (anim != null)
        {
            anim.SetFloat("Health", currentHealth / maxHealth);
        }

        if(attackedTimer > 0)
        {
            attackedTimer -= Time.deltaTime;

            if(flashDelay <= 0)
            {
                flashDelay -= Time.deltaTime;
                if (damageFlash != null)
                {
                    damageFlash.CallFlash(Color.white, flashTime);
                    SoundManager.Instance.PlaySound("TowerDamage");
                }
                flashDelay = maxflashDelay;
            }
            else
            {
                flashDelay -= Time.deltaTime;
            }
        }
        else
        {
            if(isAttacked != false)
            {
                isAttacked = false;
            }
            flashDelay = 0; 
        }
      
    }

    public override void TakeDamage(float damageAmount)
    {
        //Debug.Log("Took " + damageAmount + " with " + currentHealth + " health");
        currentHealth -= damageAmount;
        isAttacked = true;
        attackedTimer = maxAttackedTimer;
        parentButton.UpdateHealthBar(currentHealth/maxHealth);
        if (currentHealth <= 0)
        {
            //Debug.Log(currentHealth + " health");
            Die();
        }
    }

    public override void RecoverHealth(float recoveryAmount)
    {
        if(currentHealth + recoveryAmount < maxHealth)
        {
            currentHealth += recoveryAmount;
            parentButton.UpdateHealthBar(currentHealth / maxHealth);
        }
        else
        {
            currentHealth = maxHealth;
            parentButton.UpdateHealthBar(1f);
        }
    }
    public override void Die()
    {
        towerRelocate.DeathReset();
        gameObject.transform.position = transform.position;
        isAttacked = false;
        parentButton.KillTower(deathCooldown);
        this.transform.parent = null;
        currentHealth = maxHealth;
        parentButton.UpdateHealthBar(1f);
        GameObject currentGameObject = this.gameObject;
        ObjectPool.pool.Destroy(currentGameObject);
    }
}
