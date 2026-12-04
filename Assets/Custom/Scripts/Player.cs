using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using static Generic;

public class Player : MonoBehaviour, HandEventsCallbacks {

    //cfg: move
    /*private const float MOVE_SPEED_ONLAND = 70f;
    private const float MOVE_SPEED_FLYING = 25f;
    private const float MOVE_TORQUE       = 0.08f;*/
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
    //public InputActionReference jumpActionRef;
    //public InputActionReference moveActionRef;
    //public Vector2              moveInput;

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
    private Renderer       renderer;
    private GameObject     XRRig;

    //cfg: materials
    public Material MAT__HOVER_ONLY;
    public Material MAT__HOVER_AND_SELECT;
    public Material MAT__HOVER_AND_ACTIVATE;

    //attr: ini state
    private Vector3  iniPos;
    private Material iniMat;

    //attr: hand interactions
    private List<HandStatus> hands = new List<HandStatus>();

    //attr: game
    //private bool gameOver        = false;
    //private int  powerupCooldown = 0;
    //private int  jmpCoolDown     = 0;

    //attr: move
    private const float MOVE_SPEED = 2.0f;
    //private UnityEngine.XR.InputDevice leftController;
    private UnityEngine.XR.InputDevice rightController;

    //ini
    void OnEnable() {

        //get left joystick
        //var devicesLeft = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();
        //InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, devicesLeft);
        //if (devicesLeft.Count > 0) leftController = devicesLeft[0];

        //get right joystick
        var devicesRight = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, devicesRight);
        if (devicesRight.Count > 0) rightController = devicesRight[0];
    }

    void Start() {
        rb          = GetComponent<Rigidbody>();
        audioPlayer = GetComponent<AudioSource>();
        pushPanel   = GameObject.Find("player_push-panel");
        renderer    = GetComponent<Renderer>();
        XRRig       = GameObject.Find("XRRig");

        //ini state
        iniMat = renderer.material;
        iniPos = transform.position;

        //gravity
        Physics.gravity = new Vector3(0, GRAVITY_BASE * GRAVITY_MODIFIER, 0);
    }



    //run
    void Update() {

        //fall into the void => reset pos
        if(transform.position.y <= MIN_Y){ transform.position = iniPos; }

        //move XRRig
        /*if( !(leftController == null) && leftController.isValid) {
            Vector2 stick;
            if (leftController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out stick)) {
                //Vector3 dir = (transform.forward * stick.y + transform.right * stick.x).normalized;
                //XRRig.transform.position += dir * 2.0f * Time.deltaTime;
            }
        }*/

        //rotate push panel around player
        if( !(rightController == null) && rightController.isValid) {
            Vector2 stick;
            if (rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out stick)) {
                pushPanel.transform.RotateAround(transform.position, Vector3.up, stick.x * 1.1f * Time.deltaTime);
            }
        }

        //push panel
        pushPanel.transform.LookAt(transform, Vector3.up);
        pushPanel.transform.eulerAngles = new Vector3(0, pushPanel.transform.eulerAngles.y, 0);



        /*//game over
        if(gameOver) {
            transform.position = new Vector3(transform.position.x, MIN_Y, transform.position.z); //hold player altitude
        }

        //game playing
        else {

            //fall into the void => game over
            if(transform.position.y <= MIN_Y){
                gameOver = true;
                gameOverGUI.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible   = true;
            }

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
        }*/
    }



    /*//collisions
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
    }*/



    //hover
    public void OnHoverEnter(int handID){
        considerHand(hands, handID);

        //at least one hand is hovering => hover mat
        renderer.material = MAT__HOVER_ONLY;
    }

    public void OnHoverExit(int handID){
        deconsiderHand(hands, handID);

        //no hand hovering anymore => ask for resetting mat
        bool reset = true;
        foreach(HandStatus hs in hands){
            if(hs.hover_on){ reset = false; break; }
        }

        //resetting mat
        if(reset){ renderer.material = iniMat; }
    }



    //select
    public void OnSelectEnter(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set select button indicator
        hand.select_on = true;

        //at least one hand activates => set activate mat
        renderer.material = MAT__HOVER_AND_SELECT;
    }

    public void OnSelectExit(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set select button indicator
        hand.select_on = false;

        //no hand selecting anymore => ask for resetting mat (hover or ini mat)
        bool     reset    = true;
        Material resetMat = iniMat;
        foreach(HandStatus hs in hands){
            if(hs.select_on){ reset    = false;           }
            if(hs.hover_on){  resetMat = MAT__HOVER_ONLY; }
        }

        //resetting mat
        if(reset){ renderer.material = resetMat; }
    }



    //activate
    public void OnActivateEnter(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set activate button indicator
        hand.activate_on = true;

        //at least one hand activates => set activate mat
        renderer.material = MAT__HOVER_AND_ACTIVATE;
    }

    public void OnActivateExit(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set activate button indicator
        hand.activate_on = false;

        //no hand selecting anymore => ask for resetting mat (hover or ini mat)
        bool     reset    = true;
        Material resetMat = iniMat;
        foreach(HandStatus hs in hands){
            if(hs.activate_on){ reset    = false;           }
            if(hs.hover_on){    resetMat = MAT__HOVER_ONLY; }
        }

        //resetting mat
        if(reset){ renderer.material = resetMat; }
    }
}
