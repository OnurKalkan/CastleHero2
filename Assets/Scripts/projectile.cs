using UnityEngine;

public class projectile : MonoBehaviour
{
    public bool isHit = false, isRight = true;

    void Update()
    {
        if(isHit == false)
        {
            if(isRight == true)
                transform.Translate(Vector2.right * 7 * Time.deltaTime);
            else
                transform.Translate(Vector2.left * 7 * Time.deltaTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isHit = true;
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
            Invoke(nameof(DestroyFireball), 1);
        }
    }
    void DestroyFireball()
    {
        Destroy(gameObject);
    }
}
