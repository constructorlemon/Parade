using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
public class Gun : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private float range;
    [SerializeField] private float aimAssistRange;
    [SerializeField] private float aimAssistHeight;
    [SerializeField] private float damage;
    [SerializeField] private AnimationCurve damageFallOffCurve;
    [SerializeField] private float knockback;
    [SerializeField] private float fireCooldown;
    [SerializeField] private float gunshotAlertRadius = 10;

    // for the gun animation
    [SerializeField] private Animator gunAnim;

    // for the gun sound
    [SerializeField] private AudioSource fireSound;

    // for the out of ammo sound
    [SerializeField] private AudioSource outOfAmmoSound;
    [SerializeField] private CanvasManager PlayerUI;

    private BoxCollider trigger;
    private float lastFireTime = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        trigger = GetComponent<BoxCollider>();
        trigger.transform.localScale = new Vector3(aimAssistRange, aimAssistHeight,range);
        trigger.transform.position += new Vector3(0, aimAssistHeight / 2, range/2);
        lastFireTime = Time.time;
        ammo = maxAmmo;
        PlayerUI.UpdateAmmo(ammo);
    }

    // Update is called once per frame
    void Update()
    {
    }



    private int ammo;
    [SerializeField] private int maxAmmo;
    public bool IsMaxAmmo{get{return ammo == maxAmmo;}}
    public int Ammo { get { return ammo; } }
    public void AddAmmo(int amount) {
        Debug.Log("Gave " + gameObject.name + " " + amount + " ammo");
        ammo += amount;
        if (ammo > maxAmmo) { ammo = maxAmmo; }
        PlayerUI.UpdateAmmo(ammo);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("enemy") && other.gameObject.GetComponent<Enemy>()) {
            enemyManager.AddEnemy(other.gameObject.GetComponent<Enemy>());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("enemy") && other.gameObject.GetComponent<Enemy>()) {
            enemyManager.RemoveEnemy(other.gameObject.GetComponent<Enemy>());
        }
    }


    [SerializeField] private LayerMask enemyLayerMask;
    private void alertEnemiesInRange() {
        Collider[] enemiesAlerted = Physics.OverlapSphere(transform.position, gunshotAlertRadius, enemyLayerMask);
        foreach (Collider enemy in enemiesAlerted) {
            EnemyFollow alertedEnemy = enemy.GetComponent<EnemyFollow>();
            if (alertedEnemy) {
                alertedEnemy.isAggro = true;
            }
        }
    }

    [SerializeField] private LayerMask gunLayerMask;
    public void Fire() {
        if (ammo > 0 && Time.time - lastFireTime >= fireCooldown)
        {
            print("Eat lead foul demons!");
            alertEnemiesInRange();
            // sort enemies by distance to the player
            if (enemyManager.enemiesInTrigger.Count <= 0)
            {
                print("No enemies in range");
            }
            else
            {
                enemyManager.enemiesInTrigger.Sort((e1, e2) =>
                {
                    float e1_distance = (e1.transform.position - Camera.main.transform.position).magnitude;
                    float e2_distance = (e2.transform.position - Camera.main.transform.position).magnitude;
                    return e1_distance.CompareTo(e2_distance);
                });
            }

            // loop through each enemy and check if we have a shot
            foreach (var enemy in enemyManager.enemiesInTrigger)
            {
                Vector3 toEnemy = enemy.transform.position - Camera.main.transform.position;
                RaycastHit hit;
                Physics.Raycast(Camera.main.transform.position, toEnemy, out hit, range, gunLayerMask);
                //Debug.DrawRay(Camera.main.transform.position, toEnemy);
                //Debug.Break();
                if (hit.transform)
                {
                    print("Fired at " + hit.transform.name);
                    if (!(hit.transform == enemy.transform))
                    {
                        continue;
                    }
                }
                else
                {
                    print("Fired at nothing...");
                    break;
                }
                // enemies further away take less damage
                Enemy hitEnemy = hit.transform.GetComponent<Enemy>();
                if (!hitEnemy)
                {
                    print("Did not hit an enemy hit " + hit.collider.name);
                    break;
                }
                hitEnemy.TakeDamage(damage * damageFallOffCurve.Evaluate(toEnemy.magnitude / range));
                hitEnemy.Knockback(knockback * toEnemy.normalized);
                break; // hit only the first enemy
            }
            fireSound.Stop();
            outOfAmmoSound.Stop();
            fireSound.Play();
            lastFireTime = Time.time;
            ammo -= 1;
            PlayerUI.UpdateAmmo(ammo);
            gunAnim.SetTrigger("isFiring");
            Debug.Log("Gun fired, ammo remaining: " + ammo);
        }
        else if (ammo == 0)
        {
            outOfAmmoSound.Stop();
            outOfAmmoSound.Play();
            lastFireTime = Time.time - fireCooldown / 2;
            Debug.Log("Out of ammo!");
        }
        else {
            Debug.Log("Gun on cooldown.");
        }
    }
} 