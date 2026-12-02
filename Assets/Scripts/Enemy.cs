using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject fireball;
    public HeroPlayer heroPlayer;
    public float randomSecond;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ThrowFireball());
    }

    IEnumerator ThrowFireball()
    {
        randomSecond = Random.Range(1f, 3f);
        yield return new WaitForSeconds(randomSecond);
        GameObject newFireball = Instantiate(fireball, transform.position, Quaternion.identity);
        newFireball.GetComponent<Projectile>().isRight = false;
        if (heroPlayer.isAlive == true)
        {
            StartCoroutine(ThrowFireball());
        }
        else
        {
            yield return new WaitForSeconds(randomSecond);
            transform.GetChild(0).GetComponent<ParticleSystem>().Stop();
        }
    }
}
