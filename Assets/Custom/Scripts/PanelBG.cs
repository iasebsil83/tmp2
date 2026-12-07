using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Generic;

public class PanelBG : MonoBehaviour, HandEventsCallbacks {

    //cfg: hover coloration
    private Color32 COLOR__HOVER_ONLY         = new Color32(  0, 255,   0, 100);
    private Color32 COLOR__HOVER_AND_SELECT   = new Color32(  0, 255, 255, 100);
    private Color32 COLOR__HOVER_AND_ACTIVATE = new Color32(255,   0,   0, 100);

    //attr: acs
    private Image                   bg;
    private MqttClientBidirectional boardLnk;

    //attr: ini state
    private Color32 iniColor;

    //attr: color publishing
    private Color32 lastRecordedColor = new Color(0,0,0);

    //attr: hand interactions
    private List<HandStatus> hands = new List<HandStatus>();



    //ini
    public void Start() {
        bg       = GetComponent<Image>();
        boardLnk = GameObject.Find("event-system").GetComponent<MqttClientBidirectional>();

        //ini state
        iniColor = bg.color;
    }



    //run
    private void Update() {
    }



    //hover
    public void OnHoverEnter(int handID){
        considerHand(hands, handID);

        //at least one hand is hovering => hover bg
        bg.color = COLOR__HOVER_ONLY;

        //publish color change (if any)
        publishColorChange();
    }

    public void OnHoverExit(int handID){
        deconsiderHand(hands, handID);

        //no hand hovering anymore => ask for resetting bg
        bool reset = true;
        foreach(HandStatus hs in hands){
            if(hs.hover_on){ reset = false; break; }
        }

        //resetting bg
        if(reset){ bg.color = iniColor; }

        //publish color change (if any)
        publishColorChange();
    }



    //select
    public void OnSelectEnter(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set select button indicator
        hand.select_on = true;

        //at least one hand activates => set activate BG
        bg.color = COLOR__HOVER_AND_SELECT;

        //publish color change (if any)
        publishColorChange();
    }

    public void OnSelectExit(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set select button indicator
        hand.select_on = false;

        //no hand selecting anymore => ask for resetting bg (hover or ini color)
        bool  reset      = true;
        Color resetColor = iniColor;
        foreach(HandStatus hs in hands){
            if(hs.select_on){ reset      = false;             }
            if(hs.hover_on){  resetColor = COLOR__HOVER_ONLY; }
        }

        //resetting bg
        if(reset){ bg.color = resetColor; }

        //publish color change (if any)
        publishColorChange();
    }



    //activate
    public void OnActivateEnter(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set activate button indicator
        hand.activate_on = true;

        //at least one hand activates => set activate BG
        bg.color = COLOR__HOVER_AND_ACTIVATE;

        //push panel targeted
        string path = GameObject_getPath(gameObject);
        if(path == "world/player_push-panel/canvas/content/bg" || path == "world/dbg-panel/canvas/push-distant/bg"){

            //push ball
            GameObject player    = GameObject.Find("player");
            GameObject pushPanel = GameObject.Find("player_push-panel");
            Vector3 moveDir      = (player.transform.position - pushPanel.transform.position).normalized;
            player.GetComponent<Rigidbody>().AddForce(moveDir * 10f, ForceMode.Impulse);
            player.transform.Translate(moveDir * 0.001f);
        }

        //publish color change (if any)
        publishColorChange();
    }

    public void OnActivateExit(int handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //set activate button indicator
        hand.activate_on = false;

        //no hand selecting anymore => ask for resetting bg (hover or ini color)
        bool  reset      = true;
        Color resetColor = iniColor;
        foreach(HandStatus hs in hands){
            if(hs.activate_on){ reset      = false;             }
            if(hs.hover_on){    resetColor = COLOR__HOVER_ONLY; }
        }

        //resetting bg
        if(reset){ bg.color = resetColor; }

        //publish color change (if any)
        publishColorChange();
    }



    //MQTT publish
    private void publishColorChange() {

        //only publish if a changed occured
        Color curColor = bg.color;
        if(curColor == lastRecordedColor) { return; }
        lastRecordedColor = curColor;

        //publish new color
        if(curColor == COLOR__HOVER_AND_ACTIVATE) {
            boardLnk.PublishTopicValue("R1");
            boardLnk.PublishTopicValue("G0");
            Debug.Log("PUBLISHING NEW COLOR: RED");
        }else if(curColor == COLOR__HOVER_ONLY) {
            boardLnk.PublishTopicValue("R0");
            boardLnk.PublishTopicValue("G1");
            Debug.Log("PUBLISHING NEW COLOR: GREEN");
        }else{
            boardLnk.PublishTopicValue("R0");
            boardLnk.PublishTopicValue("G0");
            Debug.Log("PUBLISHING NEW COLOR: BLACK");
        }
    }
}
