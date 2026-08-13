using UnityEngine;
public class PlayerAimingUP : MonoBehaviour
{

    private bool Dead;

    public Transform gun; // st¹d te¿ strzelam

    public Transform gunArm;

    public Transform gunForeArm;

    public Transform playerScale;

    public Transform armScale;

    public Transform player;

    public GameObject bulletToFire;

    public float shootCooldown;
    private float shootTime;
    private Camera mainCam;

    public bool levelCleared;
    public bool levelJustStarted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        shootTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        levelJustStarted = LevelManager.instance.levelJustStarted;
        levelCleared = LevelExit.instance.levelCleared;

        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 rotation = mousePos - gunArm.transform.position;
        //Wektory pomocnicze kierunku
        Vector2 bronNaCel = mousePos - gun.position;

        //K¹t od koœci do myszy
        float rot = (Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg);
        // rotacja ramienia
        Vector3 rotationFA = mousePos - gunForeArm.transform.position;
        // Obrót postaci
        Vector3 scale = player.localScale;
        //Vector3 transfer = player.position;
        Dead = DamagePlayer.instance.Dead;
        if (Dead == false && levelCleared == false && levelJustStarted == false)
        {
            float rotFAZ = (Mathf.Atan2(rotationFA.y, rotationFA.x) * Mathf.Rad2Deg) - 30;
            gunForeArm.transform.rotation = Quaternion.Euler(0, 0, rotFAZ);
            //Rotacja rêki
            gunArm.rotation = Quaternion.Euler(0, 0, rot);

            //Strzelanie ci¹g³e i pojedyñcze
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
            {
                if (shootTime <= 0)
                {
                    Instantiate(bulletToFire, gun.position, gun.rotation);
                    shootTime = shootCooldown;
                    AudioManager.instance.PlayShoot();
                }
            }

        }
        //cooldown strzelania - póŸniej zrobiæ globalny i zale¿ny od typu broni
        if (shootTime > 0)
        {
            shootTime -= Time.deltaTime;
            if (shootTime < 0)
            {
                shootTime = 0;
            }
        }
    }
}
