using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    private float speed = 7.5f;
    public Rigidbody2D theRB;
    public Transform bullet;
    public GameObject colisionEffect;
    private int damageToGive = 50;
    private float knockback = 1.75f;
    public int soundNumber;
    private float velocity;
    public bool gamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        gamePaused = LevelManager.instance.gamePause;
        if (gamePaused)
        {
            velocity = 0f;
        }
        else
        {
            velocity = speed;
        }
        theRB.linearVelocity = transform.right * velocity;
    }
    //dzia³a tylko jak wykryje, ¿e ten obiekt jest z czymœ w kolizji
    
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        //wywo³ujê efekt kolizji w pozycji i kierunku pocisku
        Instantiate(colisionEffect, bullet.position, bullet.rotation);
        Destroy(gameObject);

        // jeœli kolizja jest z obiektem, króty ma tag Enemy
        if (other.tag == "Enemy")
        {   //wchodzê w skrypt tego obiektu (enemyController) i wywo³ujê funkcjê DemageEnemy dajac jej wartoœæ damageToGive
            other.GetComponent<DamageRecognition>().Demage(damageToGive, transform.position, knockback);
        }
        if (other.tag == "Enemy-Main")
        {   //wchodzê w skrypt tego obiektu (enemyController) i wywo³ujê funkcjê DemageEnemy dajac jej wartoœæ damageToGive
            other.GetComponent<DamageRecognition>().Demage(damageToGive, transform.position, knockback);
        }
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
        AudioManager.instance.PlayBulletImpact(soundNumber);
    }
}
