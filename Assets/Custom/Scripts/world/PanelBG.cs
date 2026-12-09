using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Generic;

public class PanelBG : MonoBehaviour, HandEventsCallbacks {

    //cfg: coloration & spacing
    private Color32[] COLOR__HANDS = {
        new Color32(255,   0,   0, 100), //red
        new Color32(  0, 255,   0, 100), //green
        new Color32(  0,   0, 225, 100), //blue
        new Color32(255, 255,   0, 100), //yellow
        new Color32(  0, 255, 255, 100), //cyan
        new Color32(255,   0, 255, 100)  //magenta
    };
    private Vector3 SIDE_NAME__SHF = new Vector3(0, -0.5f, 0);

    //attr: acs
    private Image        bg;
    private PanelContent content;
    //private MqttClientBidirectional boardLnk;

    //attr: hand interactions
    private List<HandStatus> hands = new List<HandStatus>();

    //attr: side names
    private Transform  sideNames_transform;
    public  GameObject sideName_prefab;



    //ini
    public void Start() {
        bg      = GetComponent<Image>();
        content = transform.parent.GetComponentInChildren<PanelContent>();
        //boardLnk = GameObject.Find("event-system").GetComponent<MqttClientBidirectional>();

        //side names
        sideNames_transform = transform.Find("side-names");
    }



    //event: hover
    public void OnHoverEnter(short handID){

        //new hand
        if(considerHand(hands, handID)) { SideNames_add(handID, hands[hands.Count-1]); }
    }

    public void OnHoverExit(short handID){

        //hand removed
        if(deconsiderHand(hands, handID)){ SideNames_rm(handID); }
    }



    //event: select btn
    public void OnSelectEnter(short handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //toggle SELECT status on hand
        hand.select = !(hand.select);
    }

    public void OnSelectExit(short handID){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //no action
    }



    //event: scroll
    public void OnScroll(short handID, byte delta){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //add scroll delta
        hand.scrollAxis += delta;
    }



    //event: flexion
    public void OnFlexionUpdate(short handID, byte amount){
        HandStatus hand = getHandAmongConsidered(hands, handID);
        if(hand is null){ return; }

        //update flexion amount
        hand.flexAmount = amount;
    }



    //side names
    private void SideNames_updateAllPos() {
        Vector3 pos = sideNames_transform.position;
        foreach(Transform sideName_transform in sideNames_transform){
            sideName_transform.position = pos;
            pos += SIDE_NAME__SHF;
        }
    }

    private void SideNames_add(short handID, HandStatus hand) {
        GameObject sideName_new = Instantiate<GameObject>(sideName_prefab, sideNames_transform.gameObject.transform);

        //set new hand name in obj + in displayed text
        string handName = "hand-" + handID.ToString();
        sideName_new.name                                    = handName;
        sideName_new.GetComponentInChildren<TMP_Text>().text = handName;

        //get & set least used color
        int customIdx = getLeastOccurringCustomIdxAmongIdxsUntil(hands, COLOR__HANDS.Length);
        hands[hands.Count-1].customIdx = customIdx;
        sideName_new.GetComponent<Image>().color = COLOR__HANDS[customIdx];

        //also update pos
        SideNames_updateAllPos();
    }

    private void SideNames_rm(short handID) {
        string     tgtSideName_name = "hand-" + handID.ToString();
        GameObject tgtSideName_go   = sideNames_transform.Find(tgtSideName_name).gameObject;
        if(!(tgtSideName_go is null)) { Destroy(tgtSideName_go); }
    }



    //MQTT publish
    /*private void publishColorChange() {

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
    }*/
}
