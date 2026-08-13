using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlayerControler : MonoBehaviour
{
    public static PlayerControler instance;
    public float moveSpeed;
    private Vector2 moveInput;
    public Rigidbody2D theRB;
    public bool isMoving;

    public SpriteRenderer[] body;
    public GameObject deathSplash;
    public GameObject damageSplash;
    private bool stricken;
    private float hitTimer;

    private Camera mainCam;
    private bool Dead;
    public bool levelCleared;
    public bool levelJustStarted;


    private float activeMoveSpeed;
    public float dashSpeed = 30f, dashLenght = 2f, dashCooldown = 3f, dashInvincibility = 2.5f;
    private float dashCounter, dashCoolCounter;
    [SerializeField] public bool Dash;
    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        levelCleared = false;
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        hitTimer = 0;
        activeMoveSpeed = moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        levelJustStarted = LevelManager.instance.levelJustStarted;
        // zbieram wartoœci w osiach, w ktorych chce sie poruszac
        // bez nazwy osi nie bedzie dzialac, bo przypisuje ruch do konkretnej osi
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        stricken = DamagePlayer.instance.stricken;
        Dead = DamagePlayer.instance.Dead;
        /*
         * Postaæ nie mo¿e siê poruszaæ gdy:
         * - zosta³a trafiona (ma knockback)
         * - jest martwa
         * - po ukoñczeniu poziomnu (wejœcie w teleport - levelCleared)
         * - na pocz¹tku poziomu, przed rozpoczêciem rozgrywki
         */
        if (stricken == false && Dead == false && levelCleared == false && levelJustStarted == false)
        {
            //ruch postaci¹ 
            theRB.MovePosition(new Vector2((transform.position.x + moveInput.x * activeMoveSpeed * Time.deltaTime),
                (transform.position.y + moveInput.y * activeMoveSpeed * Time.deltaTime)));
        }
        if (moveInput.x != 0 || moveInput.y != 0)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
        // Blokada ruchu po œmierci lub zakoñczeniu albo na pocz¹tku poziomu
        if (Dead == true || levelCleared == true || levelJustStarted == true)
        {
            theRB.MovePosition(new Vector2((transform.position.x), (transform.position.y)));
        }
        // pêtla odliczaj¹ca kiedy gracz mo¿e znów otrzymaæ obra¿enia ( gdy timer jest mniejszy, równy zero
        hitTimer = hitTimer - Time.deltaTime;
        if (hitTimer < -1)
        {
            hitTimer = 0;
        }
        // pêtla odliczaj¹ca kirdy po otrzymaniu obra¿eñ postaæ ma mieæ znów normalny kolor (teraz bêdzie przeŸroczysta). Informacja dla gracza kiedy mo¿e otrzymaæ obra¿enia
        if (hitTimer <= 0)
        {
            for (int i = 0; i < (body.Length); i++)
            {
                body[i].color = new Color(body[i].color.r, body[i].color.g, body[i].color.b, 1f);
            }
        }
        //dashing
        if (Input.GetKeyDown(KeyCode.Space) && dashCoolCounter<=0 && levelCleared == false && levelJustStarted == false)
        {
            Dash = true;
            activeMoveSpeed = dashSpeed;
            dashCounter = dashLenght;
            AudioManager.instance.PlayDashing();

        }
        if (dashCounter > 0)
        {
            dashCounter -= Time.deltaTime;
            if (dashCounter <= 0)
            {
                activeMoveSpeed = moveSpeed;
                dashCoolCounter = dashCooldown;
                Dash = false;
                AudioManager.instance.PlaLanding();
            }
        }
        if (dashCoolCounter>0)
        {
            dashCoolCounter -= Time.deltaTime;
        }
        if (dashInvincibility == 2.5f && Dash == true)
        {
            dashInvincibility = 0;
        }
        if (dashInvincibility < 2.5f)
        {
            dashInvincibility += Time.deltaTime;
            if (dashInvincibility >= 2.5f)
            {
                dashInvincibility = 2.5f;
            }
        }


    }

    public void Demage(Vector3 hitDirection, float knockback)
    {
        if (stricken == false && hitTimer<0 && levelCleared == false && levelJustStarted == false)
        {
            DamagePlayer.instance.PlayerDamage(hitDirection, knockback);
            hitTimer = 0.5f;
        }
    }

    // Wywo³ywane przez StorkDissableController na zakoñczenie poziomu
    public void EtapCleared()
    {
        levelCleared = true;
    }



}
