using UnityEngine;
using UnityEngine.InputSystem;


public class Player : MonoBehaviour, HoverEvents {

    //cfg: move
    private const float MOVE_SPEED_ONLAND = 70f;
    private const float MOVE_SPEED_FLYING = 25f;
    private const float MOVE_TORQUE       = 0.08f;
    private const float MIN_Y             = -50.0f;

    //cfg: physics
    private const float JMP_FORCE         = 90.0f;
    private const int   JMP_COOLDOWN_MAX  = 200;
    private const float GRAVITY_BASE      = -9.81f;
    private const float GRAVITY_MODIFIER  = 8.5f;

    //cfg: powerups
    private const float POWERUP_STRENGTH     = 50.0f;
    private const int   POWERUP_COOLDOWN_MAX = 200;
    private const float POWERUP_ROT_SPEED    = 93.0f;

    //cfg: sounds
    private const float SOUND_JMP_VOLUME = 0.3f;

    //attr: input
    public InputActionReference jumpActionRef;
    public InputActionReference moveActionRef;
    public Vector2              moveInput;

    //attr: acs
    private HandEvents     rightHand;
    private HandEvents     leftHand;
    private Rigidbody      rb;
    public  GameObject     powerupIndicator;
    private AudioSource    audioPlayer;
    public  AudioClip      jumpSound;
    public  GameObject     gameOverGUI;
    private GameObject     pushPanel;
    public  ParticleSystem jmpParticlePrefab;

    //attr: game
    private Vector3 iniPos;
    private bool    gameOver        = false;
    private int     powerupCooldown = 0;
    private int     jmpCoolDown     = 0;



    //ini
    void Start() {
        rightHand   = GameObject.Find("hand-events_right").GetComponent<HandEvents>();
        leftHand    = GameObject.Find("hand-events_left").GetComponent<HandEvents>();
        rb          = GetComponent<Rigidbody>();
        audioPlayer = GetComponent<AudioSource>();
        pushPanel   = GameObject.Find("player_push-panel");
        iniPos      = transform.position;

        //gravity
        Physics.gravity = new Vector3(0, GRAVITY_BASE * GRAVITY_MODIFIER, 0);
    }



    //run
    void Update() {

        //game over
        if(gameOver) {
            transform.position = new Vector3(transform.position.x, MIN_Y, transform.position.z); //hold player altitude
        }

        //game playing
        else {

            //fall into the void => reset pos
            if(transform.position.y <= MIN_Y){
                //gameOver = true;
                //gameOverGUI.SetActive(true);
                //Cursor.lockState = CursorLockMode.None;
                //Cursor.visible   = true;
                transform.position = iniPos;
            }

            //push panel
            pushPanel.transform.LookAt(transform, Vector3.up);
            pushPanel.transform.eulerAngles = new Vector3(0, pushPanel.transform.eulerAngles.y, 0);

            //move
            moveInput = moveActionRef.action.ReadValue<Vector2>();
            if(moveInput.x != 0 || moveInput.y != 0){
                Vector3 moveDir_front = pushPanel.transform.forward.normalized * moveInput.y;
                Vector3 moveDir_side  = pushPanel.transform.right.normalized   * moveInput.x;
                Vector3 moveDir       = moveDir_front + moveDir_side;
                moveDir = new Vector3(moveDir.x, 0, moveDir.z);

                //moving on the ground
                if(jmpCoolDown == 0) {
                    rb.AddForce(moveDir * MOVE_SPEED_ONLAND);
                }

                //moving in the air
                else{
                    rb.AddForce(moveDir * MOVE_SPEED_FLYING);
                    rb.AddTorque(moveDir * MOVE_TORQUE, ForceMode.Impulse);
                }
            }

            //jmp
            if(jmpCoolDown == 0 && jumpActionRef.action.triggered) {
                jmpCoolDown = JMP_COOLDOWN_MAX;
                rb.AddForce(Vector3.up * JMP_FORCE, ForceMode.Impulse);
                Instantiate<ParticleSystem>(jmpParticlePrefab, transform.position, transform.rotation).Play();
                audioPlayer.PlayOneShot(jumpSound, SOUND_JMP_VOLUME);
            }

            //powerup always rotating
            powerupIndicator.transform.Rotate(Vector3.up * POWERUP_ROT_SPEED);

            //cooldowns
            if(powerupCooldown != 0) {
                powerupCooldown--;
                if(powerupCooldown == 0) { powerupIndicator.SetActive(false); }
            }
            if(jmpCoolDown  != 0) { jmpCoolDown--;  }
        }
    }



    //collisions
    void OnTriggerEnter(Collider c) {
        GameObject other = c.gameObject;

        //catch powerup
        if(other.CompareTag("Powerup")){
            Debug.Log("POWERUP!");
            powerupCooldown = POWERUP_COOLDOWN_MAX;
            powerupIndicator.SetActive(true);
            Destroy(other);
        }
    }

    void OnCollisionEnter(Collision c) {
        GameObject other = c.gameObject;

        //ground
        if(other.CompareTag("Island")) { jmpCoolDown = 0; }

        //enemy: bump
        else if(other.CompareTag("Enemy") && powerupCooldown != 0){
            Rigidbody enemyRb = other.GetComponent<Rigidbody>();
            Vector3   toEnemy = other.transform.position - transform.position;

            //strong repulsive bump
            enemyRb.AddForce(toEnemy * POWERUP_STRENGTH, ForceMode.Impulse);
        }
    }



    //hover events
    public void OnHoverEnter() {
        Debug.Log("PLAYER HOVER ENTER EVENT!");
    }

    public void OnHoverExit() {
        Debug.Log("PLAYER HOVER EXIT EVENT!");
    }
}
