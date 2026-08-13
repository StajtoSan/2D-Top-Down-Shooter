using System.Collections;
using System.Timers;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class PlayerAnimationUP : MonoBehaviour
{
    [SerializeField] Animator _animator;
    public AnimationEvent step;
    public Transform scale;

    private float crossfade = 0.2f;

    public bool Dead;

    public bool Dash;

    public bool isMoving;
    public bool levelStarted;
    public bool levelCleared;


    private float dashTransform;
    private float dashFinish;
    private float idleTimer;

    public bool dashing;

    private string currentAnimatoin = "";

    public int currentIdle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        currentIdle = 0;
        dashTransform = 1.5f;
        dashFinish = 0.4f;
        idleTimer = 0f;
        if (Dash == false && dashing == false)
        {
            currentAnimatoin = "IDLE1";
            _animator.Play("IDLE1", 0, crossfade);
        }
    }

    // Update is called once per frame
    void Update()
    {
        levelCleared = LevelExit.instance.levelCleared;
        levelStarted = LevelManager.instance.levelJustStarted;
        Dead = DamagePlayer.instance.Dead;
        Dash = PlayerControler.instance.Dash;
        isMoving = PlayerControler.instance.isMoving;
        if (levelStarted)
        {
            AnimationStop();
        }
        if (_animator.speed == 0f && !levelStarted)
        {
            AnimationStart();
        }
        if (Dash == true)
        {
            dashTransform -= Time.deltaTime;
            if (dashTransform <= 0)
            {
                dashing = true;
                dashTransform = 1.5f;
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

        if (levelStarted == false & levelCleared == false)
        {
            if (isMoving == true &&
                 Dash == false &&
                 dashing == false)
            {
                ChangeAnimation("Walking", crossfade);
            }
            else if (isMoving && Dash == true && dashing == false)
            {
                ChangeAnimation("Dash Start", crossfade);
            }
            else if (Dash && dashing == true)
            {
                ChangeAnimation("Dashing", crossfade);
            }
            else if (dashing == true && Dash == false)
            {
                ChangeAnimation("Dash End", 0f);
            }
            else if (Dead == true)
            {
                ChangeAnimation("Death", crossfade);
            }
            else if (isMoving == false)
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
        if (currentAnimatoin != animation)
        {
            currentAnimatoin = animation;
            _animator.CrossFade(animation, crossfade);
        }
    }

    public void AnimationStep(){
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
