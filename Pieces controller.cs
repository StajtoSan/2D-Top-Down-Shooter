using System.Threading;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Piecescontroller : MonoBehaviour
{
    public float moveSpeed = 3f;
    private Vector3 moveDirection;

    public float deceleration = 5f;

    public float lifeTime = 3f;

    public SpriteRenderer theSR;
    public float fadeSpeed = 2.5f;
    private Quaternion rotation; 
    private float pick = 360f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // okreœlenie przypadkowych ruchów dla po³amanych elementów
        moveDirection.x = UnityEngine.Random.Range(-moveSpeed, moveSpeed);
        moveDirection.y = UnityEngine.Random.Range(-moveSpeed, moveSpeed);
        rotation.eulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-pick, pick));
    }

    // Update is called once per frame
    void Update()
    {

        transform.position += moveDirection * Time.deltaTime;
        // ruch elementów - zaczynaja z maksymaln¹ prêdkoœci¹ i zwalniaj¹ z okreœlon¹ prêdkoœci¹
        moveDirection = Vector3.Lerp(moveDirection, Vector3.zero, deceleration*Time.deltaTime);
        transform.rotation = Quaternion.Lerp(transform.rotation, rotation, deceleration * Time.deltaTime);
        lifeTime -= Time.deltaTime;
        if (lifeTime < 0)
        {
            // znikniêcie po³amanych elementów po jakimœ czasie
            theSR.color = new Color(theSR.color.r, theSR.color.g, theSR.color.b, Mathf.MoveTowards(theSR.color.a,0,fadeSpeed*Time.deltaTime));
            if (theSR.color.a == 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}
