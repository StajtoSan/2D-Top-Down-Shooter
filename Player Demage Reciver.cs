using UnityEngine;

public class PlayerDemageReciver : MonoBehaviour
{
    public PlayerDamageRecognition PlayerDamageRecognition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        PlayerDamageRecognition = GetComponentInParent<PlayerDamageRecognition>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    //przekazanie informacji o otrzymaniu obra¿eñ
    public void Demage(Vector3 hitDirection, float knockback)
    {
        
        PlayerDamageRecognition.Demage(hitDirection, knockback);
    }
}
