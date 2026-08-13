using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class StorkDissableController : MonoBehaviour
{
    public static StorkDissableController instance;
    public bool levelCleared;

    public GameObject PlayerUP;
    public GameObject PlayerSide;
    public GameObject PlayerFront;
    public GameObject PlayerSideUp;
    public GameObject PlayerSideDown;

    private GameObject currentActiveView;
    //public Collider2D[] sideColliders;
    //public Collider2D[] frontColliders;
    private Vector2 moveInput;

    private Camera mainCam;

    private bool moving;
    public bool levelJustStarted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelCleared = false;
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        moving = false;
        PlayerSide.SetActive(true);
        PlayerUP.SetActive(false);
        PlayerFront.SetActive(false);
        PlayerSideUp.SetActive(false);
        PlayerSideDown.SetActive(false);
        currentActiveView = PlayerSide;
    }
    private void OnEnable()
    {
        levelCleared = false;
    }

    // Update is called once per frame
    void Update()
    {
        levelJustStarted = LevelManager.instance.levelJustStarted;
        levelCleared = LevelExit.instance.levelCleared;
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        PlayerSide.transform.position = transform.position;
        PlayerUP.transform.position = transform.position;
        PlayerFront.transform.position = transform.position;
        PlayerSideUp.transform.position = transform.position;
        PlayerSideDown.transform.position = transform.position;
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
       if (moving == false)
        {
            PlayerSide.SetActive(true);
            PlayerUP.SetActive(false);
            PlayerFront.SetActive(false);
            PlayerSideUp.SetActive(false);
            PlayerSideDown.SetActive(false);
        }

       if((moveInput.x!=0 || moveInput.y != 0) && !levelJustStarted)
        {
            moving = true;
        }

        if (moveInput.x == 0f && moveInput.y != 0f && mousePos.y > transform.position.y && !levelJustStarted)
        {
            PlayerUP.SetActive(true);
            PlayerSide.SetActive(false);
            PlayerFront.SetActive(false);
            PlayerSideUp.SetActive(false);
            PlayerSideDown.SetActive(false);
        }
        if (moveInput.x != 0f && moveInput.y == 0f && !levelJustStarted)
        {
            PlayerSide.SetActive(true);
            PlayerUP.SetActive(false);
            PlayerFront.SetActive(false);
            PlayerSideUp.SetActive(false);
            PlayerSideDown.SetActive(false);
        }
        if (moveInput.x == 0f && moveInput.y != 0f && mousePos.y < transform.position.y && !levelJustStarted)
        {
            PlayerSide.SetActive(false);
            PlayerUP.SetActive(false);
            PlayerFront.SetActive(true);
            PlayerSideUp.SetActive(false);
            PlayerSideDown.SetActive(false);
        }
        if (((moveInput.x < 0f && moveInput.y > 0f && mousePos.x>transform.position.x) ||
            (moveInput.x > 0f && moveInput.y > 0f && mousePos.x < transform.position.x) ||
            (moveInput.x < 0f && moveInput.y < 0f && mousePos.x < transform.position.x) ||
            (moveInput.x > 0f && moveInput.y < 0f && mousePos.x > transform.position.x)) && !levelJustStarted)
        {
            PlayerSide.SetActive(false);
            PlayerUP.SetActive(false);
            PlayerFront.SetActive(false);
            PlayerSideUp.SetActive(false);
            PlayerSideDown.SetActive(true);
        }
        if (((moveInput.x < 0f && moveInput.y > 0f && mousePos.x < transform.position.x) ||
            (moveInput.x > 0f && moveInput.y > 0f && mousePos.x > transform.position.x) ||
            (moveInput.x < 0f && moveInput.y < 0f && mousePos.x > transform.position.x) ||
            (moveInput.x > 0f && moveInput.y < 0f && mousePos.x < transform.position.x)) && !levelJustStarted)
        {
            PlayerSide.SetActive(false);
            PlayerUP.SetActive(false);
            PlayerFront.SetActive(false);
            PlayerSideUp.SetActive(true);
            PlayerSideDown.SetActive(false);
        }

        if (levelCleared)
        {
            PlayerControler.instance.EtapCleared();
            DamagePlayer.instance.ImmuneToDamage();
        }
        
    }
}
