using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour {

    //cfg: movements
    private const float ENEMY_SPEED = 25.0f;
    private const float MIN_Y       = -50.0f;

    //cfg: explosion
    private const int   BEFORE_EXPLOSION_TIMER_MIN = 1000;
    private const int   BEFORE_EXPLOSION_TIMER_MAX = 2000;
    private const int   DURING_EXPLOSION_TIMER_MAX = 130;
    private const float EXPLOSION_GROWING_RATIO    = 1.01f;

    //cfg: sound
    private const float EXPLOSION_SOUND_DELAY   = 0.5f; //in s
    private const float SOUND_EXPLOSION_VOLUME  = 0.6f;
    private const float SOUND_INFLATE_VOLUME    = 1.0f;
    private const float MAX_DISTANCE_SOUND_PLAY = 80.0f;

    //attr: acs
    private HandEvents rightHand;
    private HandEvents leftHand;
    private Rigidbody      rb;
    private GameObject     player;
    public  ParticleSystem explosionParticlePrefab;
    private AudioSource    audioPlayer;
    public  AudioClip      explosionSound;
    public  AudioClip      inflateSound;

    //attr: ini state
    private EntityId curID;
    private Vector3  iniPos;

    //attr: game
    private int beforeExplosion_timer;
    private int duringExplosion_timer;



    //tools: sound
    void playAudio(AudioClip audio, float volume) {
        if(Vector3.Distance(transform.position, player.transform.position) < MAX_DISTANCE_SOUND_PLAY){
            audioPlayer.PlayOneShot(audio, volume);
        }
    }



    //ini
    void Awake() {
        rightHand   = GameObject.Find("hand-events_right").GetComponent<HandEvents>();
        leftHand    = GameObject.Find("hand-events_left").GetComponent<HandEvents>();
        rb          = GetComponent<Rigidbody>();
        player      = GameObject.Find("player");
        audioPlayer = GetComponent<AudioSource>();

        //ini state
        curID  = GetEntityId();
        iniPos = transform.position;

        //ini timer for explosion
        //beforeExplosion_timer = Random.Range(BEFORE_EXPLOSION_TIMER_MIN, BEFORE_EXPLOSION_TIMER_MAX);
        //duringExplosion_timer = 0;
    }



    //run
    void Update() {

        //fall into the void => reset pos
        if(transform.position.y <= MIN_Y){ transform.position = iniPos; }

        //move towards player
        /*Vector3 toPlayer = player.transform.position - transform.position;
        rb.AddForce(toPlayer.normalized * ENEMY_SPEED * Time.deltaTime);

        //state: waiting for explosion
        if(duringExplosion_timer == 0) {

            //time to start exploding
            if(beforeExplosion_timer == 0) {
                audioPlayer.PlayOneShot(inflateSound, SOUND_INFLATE_VOLUME);
                duringExplosion_timer = DURING_EXPLOSION_TIMER_MAX;
            }

            //dcr timer
            beforeExplosion_timer--;
        }

        //state: exploding
        else {

            //reached end-of-explosion => die
            if(duringExplosion_timer == 1){
                audioPlayer.PlayOneShot(explosionSound, SOUND_EXPLOSION_VOLUME);

                //turn invisible to get the sound playing, but make invisible
                GetComponent<MeshRenderer>().enabled  = false;
                Instantiate<ParticleSystem>(explosionParticlePrefab, transform.position, transform.rotation).Play();
                StartCoroutine(DestroyATinyBitLater());
            }

            //grow bigger
            transform.localScale *= EXPLOSION_GROWING_RATIO;

            //dcr timer
            duringExplosion_timer--;
        }*/

        //fall into the void => die
        if(transform.position.y < MIN_Y) { Destroy(gameObject); }
    }

    IEnumerator DestroyATinyBitLater() {
        yield return new WaitForSeconds(EXPLOSION_SOUND_DELAY);
        Destroy(gameObject);
    }
}
