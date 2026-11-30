using UnityEngine;
using UnityEngine.InputSystem;

public class HeroPlayer : MonoBehaviour
{
    public Animator heroAnim;
    public int health = 100;
    public bool onGround = true;
    public GameObject fireball;

    // Update is called once per frame
    void Update()
    {        
        if (Keyboard.current.qKey.isPressed)
        {
            Attack();
        }
        if (Keyboard.current.wKey.wasPressedThisFrame && onGround == true)
        {
            Jump();
            GetComponent<Rigidbody2D>().AddForce(Vector2.up * 7, ForceMode2D.Impulse);
        }

        if (Keyboard.current.aKey.isPressed)
        {
            heroAnim.SetBool("Run", true);
            transform.Translate(Vector2.left * 5 * Time.deltaTime);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            heroAnim.SetBool("Run", true);
            transform.Translate(Vector2.right * 5 * Time.deltaTime);
        }
        else if (!Keyboard.current.anyKey.wasPressedThisFrame)
        {
            heroAnim.SetBool("Run", false);
        }

        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            Hurt();
        }
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            Death();
        } 
        if(Keyboard.current.fKey.isPressed)
        {
            BlockIdle();
        }
        else if (!Keyboard.current.anyKey.wasPressedThisFrame)
        {
            heroAnim.SetBool("BlockIdle", false);
        }                     
    }
    public void Attack()
    {
        heroAnim.SetTrigger("Attack");
        GameObject newFireball = Instantiate(fireball, transform.position + new Vector3(2,2,0), Quaternion.identity);
    }
    public void BlockIdle()
    {
        heroAnim.SetBool("BlockIdle", true);
    }
    public void Block()
    {
        heroAnim.SetTrigger("Block");
    }
    public void Jump()
    {
        heroAnim.SetTrigger("Jump");
    }
    public void Run()
    {
        heroAnim.SetBool("Run", true);
    }
    public void Hurt()
    {
        heroAnim.SetTrigger("Hurt");
    }
    public void Death()
    {
        heroAnim.SetBool("Death", true);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = false;
        }
    }

}
