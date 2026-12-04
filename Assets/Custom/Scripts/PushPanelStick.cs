using UnityEngine;

public class PushPanelStick : MonoBehaviour {
    private const float MARGIN = 0.01f;
    private float iniDistFromPlayer;
    private GameObject player;
    private const float speedRatio = 0.5f;

    //ini
    void Start(){
        player = GameObject.Find("player");
        iniDistFromPlayer = Vector3.Distance(transform.position, player.transform.position);
    }

    //run
    void Update() {
        float distanceFromPlayer = Vector3.Distance(transform.position, player.transform.position);
        if(distanceFromPlayer > iniDistFromPlayer + MARGIN){
            Vector3 delta = player.transform.position - transform.position;
            transform.Translate(delta * speedRatio);
        }
    }
}
