using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject fireball;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ThrowFireball());
    }

    IEnumerator ThrowFireball()
    {
        int x = Random.Range(1, 4);
        yield return new WaitForSeconds(x);
        GameObject newFireball = Instantiate(fireball, transform.position, Quaternion.identity);
        newFireball.GetComponent<projectile>().isRight = false;
        StartCoroutine(ThrowFireball());
    }
}
