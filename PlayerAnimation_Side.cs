using System.Collections;
using System.Timers;
using UnityEditor;
using UnityEngine;

public class PlayerAnimationSide : MonoBehaviour
{
    [SerializeField] Animator _animator;
    public Transform scale;

    private float crossfade = 0f;//0.2f;

    public bool Dead;

    public bool Dash;

    public bool isMoving;

    public bool movingBack;
    public bool levelStarted;
    public bool levelCleared;

    private float dashTransform;

    private float dashFinish;

    public bool dashing;

    private string currentAnimatoin = "";

    private int currentIdle;

    private Vector2 moveInput;

    private float idleTimer;

    public GameObject father;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        _animator.Rebind(); // Resetuje i synchronizuje animatora
        _animator.Update(0f); // Wymusza natychmiastowe przeliczenie logiki
        currentIdle = 0;
        dashTransform = 0.3f;
        dashFinish = 0.4f;
        dashing = false;
        isMoving = false;
        if (Dash == false && dashing == false)
        {
            currentAnimatoin = "IDLE1";
            _animator.Play("IDLE1", 0, crossfade);
        }
    }

    void Update()
    {
        levelCleared = LevelExit.instance.levelCleared;
        levelStarted = LevelManager.instance.levelJustStarted;
        if (father.activeInHierarchy == false)
        {
            Debug.Log("ju¿");
        }
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        Dead = DamagePlayer.instance.Dead;
        Dash = PlayerControler.instance.Dash;

        if (levelStarted)
        {
            AnimationStop();
        }
        if (_animator.speed == 0f && !levelStarted)
        {
            AnimationStart();
        }

        //isMoving = PlayerControler.instance.isMoving;
        if ((moveInput.x !=0 || moveInput.y != 0))
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }

        movingBack = ((scale.localScale.x < 0) && moveInput.x > 0) || ((scale.localScale.x > 0) && moveInput.x < 0);
        if (Dash == true)
        {
            dashTransform -= Time.deltaTime;
            if (dashTransform <= 0)
            {
                dashing = true;
                dashTransform = 0.3f;

            }
        }
        if (currentAnimatoin == "Dash End")
        {
            dashFinish -= Time.deltaTime;
            if (dashFinish <= 0)
            {
                dashing = false;
                dashFinish = 0.4f;
            }

        }
        if ((currentAnimatoin == "IDLE1" || currentAnimatoin == "IDLE2" || currentAnimatoin == "IDLE3"))
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= 2f)
            {
                idleTimer = 0f;
                ++currentIdle;
            }
            if (currentIdle >= 3)
            {
                currentIdle = 0;
            }
        }
        else
        {
            idleTimer = 0f;
        }

        if (levelCleared == false & levelStarted == false)
        {
            if (isMoving == true &&
            movingBack == false &&
            Dash == false &&
            dashing == false && Dead == false)
            {
                ChangeAnimation("Walk_R", crossfade);
            }
            else if (isMoving == true &&
                movingBack == true &&
                Dash == false &&
                dashing == false && Dead == false)
            {
                ChangeAnimation("Walk_Back", crossfade);
            }
            else if (isMoving && Dash == true && dashing == false && Dead == false)
            {
                ChangeAnimation("Dash Start", crossfade);
            }
            else if (Dash && dashing == true && Dead == false)
            {


                ChangeAnimation("Dashing", crossfade);
            }
            else if (dashing == true && Dash == false && Dead == false)
            {

                ChangeAnimation("Dash End", 0f);
            }
            else if (Dead == true)
            {
                ChangeAnimation("Death", crossfade);
            }
            else
            {
                checkIdle();
            }
        }
        else
        {
            checkIdle();
        }

        

    }


    private void checkIdle()
    {
        switch (currentIdle)
        {
            case 0:
                ChangeAnimation("IDLE1", crossfade);
                break;
            case 1:
                ChangeAnimation("IDLE2", crossfade);
                break;
            case 2:
                ChangeAnimation("IDLE3", crossfade);
                break;
        }
    }

    private void ChangeAnimation(string animation, float crossfade)
    {
        if(currentAnimatoin != animation)
        {
            Debug.Log(animation);
            currentAnimatoin = animation;
            _animator.CrossFade(animation, crossfade);
        }
    }
    public void AnimationStep()
    {
        AudioManager.instance.PlayWalk();
    }

    private void AnimationStop()
    {
        _animator.speed = 0f;
    }
    private void AnimationStart()
    {
        _animator.speed = 1f;
    }

}
