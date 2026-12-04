using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Generic;

public class Enemy : MonoBehaviour, HandEventsCallbacks {

    //cfg: movements
    private const float ENEMY_SPEED = 25.0f;
    private const float MIN_Y       = -50.0f;

    //cfg: explosion
    private const int   BEFORE_EXPLOSION_TIMER_MIN = 1000;
    private const int   BEFORE_EXPLOSION_TIMER_MAX = 1500;
    private const int   DURING_EXPLOSION_TIMER_MAX = 130;
    private const float EXPLOSION_GROWING_RATIO    = 1.01f;

    //cfg: sound
    private const float EXPLOSION_SOUND_DELAY   = 0.5f; //in s
    private const float SOUND_EXPLOSION_VOLUME  = 0.6f;
    private const float SOUND_INFLATE_VOLUME    = 1.0f;
    private const float MAX_DISTANCE_SOUND_PLAY = 80.0f;

    //cfg: materials
    public Material MAT__HOVER_ONLY;
    public Material MAT__HOVER_AND_SELECT;
    public Material MAT__HOVER_AND_ACTIVATE;

    //attr: acs
    private Rigidbody      rb;
    private GameObject     player;
    public  ParticleSystem explosionParticlePrefab;
    private AudioSource    audioPlayer;
    public  AudioClip      explosionSound;
    public  AudioClip      inflateSound;
    private Renderer       renderer;

    //attr: ini state
    private Vector3  iniPos;
    private Material iniMat;

    //attr: hand interactions
    private List<HandStatus> hands = new List<HandStatus>();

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
        rb          = GetComponent<Rigidbody>();
        player      = GameObject.Find("player");
        audioPlayer = GetComponent<AudioSource>();
        renderer    = GetComponent<Renderer>();

        //ini state
        iniPos = transform.position;
        iniMat = renderer.material;

        //ini timer for explosion
        beforeExplosion_timer = Random.Range(BEFORE_EXPLOSION_TIMER_MIN, BEFORE_EXPLOSION_TIMER_MAX);
        duringExplosion_timer = 0;
    }



    //run
    void Update() {

        //fall into the void => reset pos
        //if(transform.position.y <= MIN_Y){ transform.position = iniPos; }

        //move towards player
        Vector3 toPlayer = player.transform.position - transform.position;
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
        }

        //fall into the void => die
        if(transform.position.y < MIN_Y) { Destroy(gameObject); }
    }

    IEnumerator DestroyATinyBitLater() {
        yield return new WaitForSeconds(EXPLOSION_SOUND_DELAY);
        Destroy(gameObject);
    }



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
