using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
   
    [SerializeField] Rigidbody2D rb;
    [SerializeField] private Animator animator;
  
    public float moveSpeed = 5;
    public float horizontalInput;
    public float verticalInput;
    public float climbSpeed;
    public float mouseGravity;

    public bool mouseIsAlive = true;
    public bool movingRight = true;
    public bool isClimbing = false;
    public bool canClimb = false;

    public int cheeseCount;
    public CheeseScript cheese;

    void Start()
    {
    
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        Vector3 playerInput = new Vector3(horizontalInput, 0, 0);

        //handles walking
        if (mouseIsAlive && !isClimbing)
        {
            if (horizontalInput != 0)
            {
                animator.SetBool("isWalking", true);
            }
            else
            {
                animator.SetBool("isWalking", false);
            }

                transform.position = transform.position + playerInput.normalized * moveSpeed * Time.deltaTime;
        }

        //handles flipping
        if (horizontalInput > 0 && !movingRight) 
        {
            flip();
        }
        else if (horizontalInput < 0 && movingRight) 
        {
            flip();
        }

        //handles climbing
        if (Input.GetKey(KeyCode.LeftShift) && canClimb)
        {
            isClimbing = true;
            animator.SetBool("isClimbing", true);
            climb();
        }
        else
        {
            moveSpeed = 5;
            rb.gravityScale = mouseGravity;
            isClimbing = false;
            animator.SetBool("isClimbing", false);
        }

    }

    private void flip()
    {
        movingRight = !movingRight;

        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }

    private void climb()
    {
        if (isClimbing && mouseIsAlive) 
        {
            verticalInput = Input.GetAxisRaw("Vertical");
            Vector3 playerClimb = new Vector3(horizontalInput, verticalInput, 0);

            moveSpeed = climbSpeed;
            rb.gravityScale = 0; 
            transform.position = transform.position + playerClimb.normalized * climbSpeed * Time.deltaTime;
        }
        else
        {
            rb.gravityScale = mouseGravity;
        }
    }

    private void OnTriggerEnter2D (Collider2D trigger)
    {
        if (trigger.gameObject.CompareTag("climbable"))
        {
            canClimb = true;
        }
        else if (trigger.gameObject.CompareTag("cheese"))
        {
            cheeseCount += 1;
            cheese = GameObject.FindGameObjectWithTag("cheese").GetComponent<CheeseScript>();
            cheese.getCollected();

        }
        else
        {
            return;
        }
    }

    private void OnTriggerExit2D (Collider2D trigger)
    {
        if (trigger.gameObject.CompareTag("climbable"))
        {
            canClimb = false;
        }
        else
        {
            return;
        }
    }



    }
    


   
