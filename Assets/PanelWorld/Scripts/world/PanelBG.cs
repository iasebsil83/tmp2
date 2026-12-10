using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Generic;

public class PanelBG : MonoBehaviour, HandEventsCallbacks {

    //attr: acs
    private Panel panel;
    private Image bg;



    //ini
    public void Start() {
        bg    = GetComponent<Image>();
        panel = getPanel(transform);
    }



    //event: hover
    public void OnHoverEnter(short handID){

        //new hand
        if(considerHand(panel.hands, handID)) { panel.SideNames_add(handID); }
    }

    public void OnHoverExit(short handID){

        //hand removed
        if(deconsiderHand(panel.hands, handID)){ panel.SideNames_rm(handID); }
    }



    //event: select btn
    public void OnSelectEnter(short handID){
        HandStatus hand = getHandAmongConsidered(panel.hands, handID);
        if(hand is null){ return; }

        //toggle SELECT status on hand
        hand.select = !(hand.select);
    }

    public void OnSelectExit(short handID){
        HandStatus hand = getHandAmongConsidered(panel.hands, handID);
        if(hand is null){ return; }

        //no action
    }



    //event: scroll
    public void OnScroll(short handID, byte delta){
        HandStatus hand = getHandAmongConsidered(panel.hands, handID);
        if(hand is null){ return; }

        //add scroll delta
        hand.scrollAxis += delta;
    }



    //event: flexion
    public void OnFlexionUpdate(short handID, byte amount){
        HandStatus hand = getHandAmongConsidered(panel.hands, handID);
        if(hand is null){ return; }

        //update flexion amount
        hand.flexAmount = amount;
    }
}
