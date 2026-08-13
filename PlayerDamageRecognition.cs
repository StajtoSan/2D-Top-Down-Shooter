using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlayerDamageRecognition : MonoBehaviour
{
    // opcja private z jakiegoœ powodu nie dzia³a³a
    public PlayerControler playerControler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        playerControler.GetComponentInParent<PlayerControler>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //przekazanie informacji o otrzymaniu obra¿eñ
    public void Demage(Vector3 hitDirection, float knockback)
    {
        playerControler.Demage(hitDirection, knockback);
    }
}
