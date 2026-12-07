using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public enum VisualState
    {
        idle, walk, jump
    }
    private VisualState currentVisualState = VisualState.idle;

    private bool isDashing = false;
    private bool dashTriggered = false;

    public UnityEvent<VisualState> onVisualStateChange;
    public Rigidbody2D playerRB;

    public float accelerationTime;
    public float decelerationTime;
    public float maxSpeed;

    public float groundCheckDistance;

    public LayerMask groundMask;

    public float dashSpeed;
    public float dashDuration;


    public float apexHeight;
    public float apexTime;

    public float terminalSpeed;

    public float coyoteTime;


    private float timeDashing = 0f;


    private float gravity;
    private float initialJumpSpeed;

    private bool jumpWasTriggered = false;
    private bool isJumping = false;
    private Coroutine coyoteCoroutine;


    private float acceleration;
    private float deceleration;
    private bool isGrounded = false;

    //This is storing the last direction that the character has been facing
    private FacingDirection lastFacingDirection = FacingDirection.right;
    private Vector2 playerInput;

    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
        gravity = -2 * apexHeight / (Mathf.Pow(apexTime, 2));
        initialJumpSpeed = 2 * apexHeight / apexTime;
    }

    void FixedUpdate()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        playerInput = new Vector2();
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }



        MovementUpdate(playerInput);
    }


    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.upArrowKey.wasPressedThisFrame &&
            (isGrounded || coyoteCoroutine != null)) //if grounded or coyote time has not been exceeded
        {
            jumpWasTriggered = true;
            if (coyoteCoroutine != null)
            {
                StopCoroutine(coyoteCoroutine);
                coyoteCoroutine = null;
            }
            isJumping = true;
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            dashTriggered = true;
            isDashing = true;
        }

        StateUpdate();

    }

    private void StateUpdate()
    {
        bool isWalking = IsWalking();

        switch (currentVisualState)
        {
            case VisualState.idle:

                if(isWalking)
                {
                    currentVisualState = VisualState.walk;
                    onVisualStateChange.Invoke(currentVisualState);
                }

                if(!isGrounded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }

                break;
            case VisualState.walk:

                if (!isWalking)
                {
                    currentVisualState = VisualState.idle;
                    onVisualStateChange.Invoke(currentVisualState);
                }

                if (!isGrounded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }

                break;
            case VisualState.jump:
                
                if(isGrounded)
                {
                    if(isWalking)
                    {
                        currentVisualState = VisualState.walk;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                    else
                    {
                        currentVisualState = VisualState.idle;
                        onVisualStateChange.Invoke(currentVisualState);
                    }

                }

                break;

        }

    }




    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 currentVelocity = playerRB.linearVelocity;

        currentVelocity.y += gravity * Time.deltaTime;
        if (jumpWasTriggered)
        {
            currentVelocity.y = initialJumpSpeed;
            jumpWasTriggered = false;
        }

        //We are capping the speed at which the player can fall
        //so that it can't go faster than terminal speed
        if (currentVelocity.y < -terminalSpeed)
        {
            currentVelocity.y = -terminalSpeed;
        }


        //If we are not dashing, then apply input related stuff as normal (for horizontal motion)
        if (!isDashing)
        {
            currentVelocity = WalkUpdate(playerInput, currentVelocity);
        }
        else
        {
            if (dashTriggered)
            {
                if (lastFacingDirection == FacingDirection.left)
                {
                    currentVelocity.x = -dashSpeed;
                }
                else
                {
                    currentVelocity.x = dashSpeed;
                }

                dashTriggered = false;
            }

            timeDashing += Time.deltaTime;
            if (timeDashing > dashDuration)
            {
                isDashing = false;
                timeDashing = 0f;
            }
        }
        //Run the dash logic for this otherwise

        playerRB.linearVelocity = currentVelocity;
    }

    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 currentVelocity)
    {
        if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else
        {
            //Player is not pressing keys, so we are decelerating
            float changeInXVelocity = Mathf.Sign(currentVelocity.x) * deceleration * Time.deltaTime;

            //If the change would make the velocity switch directions, then stop
            if (Mathf.Abs(changeInXVelocity) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0f;
            }
            //Else, decelerate as normal
            else
            {
                currentVelocity.x -= changeInXVelocity;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);

            //Mathf.Clamp(-maxSpeed, maxSpeed, );
        }

        return currentVelocity;
    }

    public bool IsWalking()
    {
        return playerRB.linearVelocity.x != 0;
    }
    public bool IsGrounded()
    {
        
        //THE ORDER OF THE PARAMETERS MATTERS!!!
        bool areWeGroundedNow = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundMask);
        Debug.Log("Are we grounded now? " + areWeGroundedNow);
        //This will run when we were grounded last frame and are not grounded this frame
        //AND we did not leave the ground because of a jump
        //IE: we just just just now left the ground (on this frame)
        if (isGrounded && !areWeGroundedNow && !isJumping)
        {
            Debug.Log("Start the coyote time");
            coyoteCoroutine = StartCoroutine(CoyoteTimeUpdate());
        }

        if (!isGrounded && areWeGroundedNow)
        {
            isJumping = false;
        }

        isGrounded = areWeGroundedNow;

        //Debug.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance, Color.red);
        return isGrounded;
    }

    //This coroutine will run for coyote time seconds
    IEnumerator CoyoteTimeUpdate()
    {
        yield return new WaitForSeconds(coyoteTime);


        Debug.Log("The coyote time is done");
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerRB.linearVelocityX > 0)
        {
            lastFacingDirection = FacingDirection.right;
        }
        else if (playerRB.linearVelocityX < 0)
        {
            lastFacingDirection = FacingDirection.left;
        }

        return lastFacingDirection;
    }
}
