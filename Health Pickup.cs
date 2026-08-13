using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 1 ;
    private int maxHealth;
    private int health;
    public float waitToBeCollected;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        health = DamagePlayer.instance.health;
        maxHealth = DamagePlayer.instance.maxHealth;
        if (waitToBeCollected < 0)
        {
            waitToBeCollected -= Time.deltaTime;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (health<maxHealth)
        {
            if(other.tag == "Player" && waitToBeCollected <= 0)
            {
                DamagePlayer.instance.Healing(healAmount);
                AudioManager.instance.PlayHealthPick();
                Destroy(gameObject);
            }
        }
    }
}
