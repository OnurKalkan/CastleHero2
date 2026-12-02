using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class HeroPlayer : MonoBehaviour
{
    public Animator heroAnim;
    public int health = 100;
    public float runSpeed = 5f, jumpForce = 7f, damageValue = 25f, blockDamageValue = 10f;
    public bool onGround = true, dragonFire = false, blocking = false, isAlive = true;
    public GameObject fireball;//fireball prefab instance
    public TextMeshProUGUI healthText;
    public UIManager uimanager;

    private void Start()
    {
        healthText.text = "Health: " + health.ToString();//starting health value and text
    }

    // Update is called once per frame
    void Update()
    {
        if (isAlive == true)
        {
            //Attacking
            if (dragonFire == true)
            {
                if (Keyboard.current.qKey.isPressed)//Dragon breath
                {
                    Attack();
                }
            }
            else
            {
                if (Keyboard.current.qKey.wasPressedThisFrame)//Single fireball
                {
                    Attack();
                }
            }
            //Jumping
            if (Keyboard.current.wKey.wasPressedThisFrame && onGround == true)
            {
                Jump();
            }
            //Run Left
            if (Keyboard.current.aKey.isPressed)
            {
                RunLeft();
            }
            //Run Right
            else if (Keyboard.current.dKey.isPressed)
            {
                RunRight();
            }
            else if (!Keyboard.current.anyKey.wasPressedThisFrame)
            {
                heroAnim.SetBool("Run", false);
            }
            //Blocking
            if (Keyboard.current.fKey.isPressed)
            {
                Block();
            }
            else if (!Keyboard.current.anyKey.wasPressedThisFrame)
            {
                heroAnim.SetBool("Block", false);
                blocking = false;
            }
        }
        else if (isAlive == false)
        {
            heroAnim.SetBool("Run", false);
            heroAnim.SetBool("Block", false);
            blocking = false;
        }
    }

    #region Functions
    public void Attack()
    {
        heroAnim.SetTrigger("Attack");
        GameObject newFireball = Instantiate(fireball, transform.position + new Vector3(2,2,0), Quaternion.identity);
    }
    public void Block()
    {
        heroAnim.SetBool("Block", true);
        blocking = true;
    }
    public void Jump()
    {
        heroAnim.SetTrigger("Jump");
        GetComponent<Rigidbody2D>().AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    public void RunRight()
    {
        heroAnim.SetBool("Run", true);
        transform.GetComponent<SpriteRenderer>().flipX = false;
        transform.Translate(Vector2.right * runSpeed * Time.deltaTime);
    }
    public void RunLeft()
    {
        heroAnim.SetBool("Run", true);
        transform.GetComponent<SpriteRenderer>().flipX = true;
        transform.Translate(Vector2.left * runSpeed * Time.deltaTime);
    }
    public void Hurt()
    {
        if(blocking == false)
        {
            health = Mathf.Clamp(health - 25, 0, 100);
            healthText.text = "Health: " + health.ToString();//health text
            if (health <= 0)
            {
                Death();
            }
            else
            {
                heroAnim.SetTrigger("Hurt");
            }
        }
        else if (blocking == true)
        {
            health = Mathf.Clamp(health - 10, 0, 100);
            healthText.text = "Health: " + health.ToString();//health text            
            if (health <= 0)
            {
                Death();
            }
            else
            {
                heroAnim.SetBool("Block", false);
                heroAnim.SetTrigger("BlockHit");
            }
        }
    }
    public void Death()
    {
        isAlive = false;
        heroAnim.SetBool("Death", true);  
        GetComponent<BoxCollider2D>().offset = new Vector2(0, 0.139f);
        GetComponent<BoxCollider2D>().size = new Vector2(1, 0.2f);
        uimanager.endGamePanel.SetActive(true);
    }
    #endregion

    #region Collision Detections
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            if(isAlive == false)
            {
                GetComponent<Rigidbody2D>().simulated = false;
            }
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = false;
        }
    }
    #endregion
}