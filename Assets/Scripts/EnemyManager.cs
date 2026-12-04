using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public List<Enemy> enemiesInTrigger = new List<Enemy>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void AddEnemy(Enemy enemy) {
        enemiesInTrigger.Add(enemy);
    }

    public void RemoveEnemy(Enemy enemy) {
        enemiesInTrigger.RemoveAll((e)=>e.transform == enemy.transform);
    }
    IEnumerator DestroyAfterTime(GameObject toDestroy, float time) {
        yield return new WaitForSeconds(time);
        Destroy(toDestroy);
    }

    public void RemoveEffectAfterTime(GameObject effect, float time) {
        StartCoroutine(DestroyAfterTime(effect, time));
    }


}
