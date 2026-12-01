using UnityEngine;
using UnityEngine.UI;
using static Generic;

public class PanelBG : MonoBehaviour {

    //cfg: hover coloration
    private Color32 COLOR__RIGHT_HAND__HOVER_ONLY         = new Color32(  0, 255,   0, 100);
    private Color32 COLOR__RIGHT_HAND__HOVER_AND_SELECT   = new Color32(  0, 255, 255, 100);
    private Color32 COLOR__RIGHT_HAND__HOVER_AND_ACTIVATE = new Color32(255,   0,   0, 100);
    private Color32 COLOR__RIGHT_HAND__HOVER_AND_BOTH     = new Color32(  0,   0, 255, 100);
    private Color32 COLOR__LEFT_HAND__HOVER_ONLY          = new Color32(  0, 127,   0, 100);
    private Color32 COLOR__LEFT_HAND__HOVER_AND_SELECT    = new Color32(  0, 127, 127, 100);
    private Color32 COLOR__LEFT_HAND__HOVER_AND_ACTIVATE  = new Color32(127,   0,   0, 100);
    private Color32 COLOR__LEFT_HAND__HOVER_AND_BOTH      = new Color32(  0,   0, 127, 100);

    //attr: acs
    private HandEvents rightHand;
    private HandEvents leftHand;
    private Image      bg;

    //attr: ini state
    private EntityId curID;
    private Color32  iniColor;



    //ini
    public void Start() {
        rightHand = GameObject.Find("hand-events_right").GetComponent<HandEvents>();
        leftHand  = GameObject.Find("hand-events_left").GetComponent<HandEvents>();
        bg = GetComponent<Image>();

        //ini state
        curID    = GetEntityId();
        iniColor = bg.color;
    }



    //run
    private void Update() {

        //right hand: hovering
        if(rightHand.hover_on == curID){

            //both selecting & activating
            if(rightHand.select_on){
                if(rightHand.activate_on){ bg.color = COLOR__RIGHT_HAND__HOVER_AND_BOTH; }

                //selecting only
                else{ bg.color = COLOR__RIGHT_HAND__HOVER_AND_SELECT; }
            }

            //activating only
            else if(rightHand.activate_on){ bg.color = COLOR__RIGHT_HAND__HOVER_AND_ACTIVATE; }
        }

        //right hand: no longer hovering
        else if(rightHand.hover_offThisFrame == curID){ bg.color = iniColor; }



        //left hand: hovering
        if(leftHand.hover_on == curID){

            //both selecting & activating
            if(leftHand.select_on){
                if(leftHand.activate_on){ bg.color = COLOR__LEFT_HAND__HOVER_AND_BOTH; }

                //selecting only
                else{ bg.color = COLOR__LEFT_HAND__HOVER_AND_SELECT; }
            }

            //activating only
            else if(leftHand.activate_on){ bg.color = COLOR__LEFT_HAND__HOVER_AND_ACTIVATE; }
        }

        //left hand: no longer hovering
        else if(rightHand.hover_offThisFrame == curID){ bg.color = iniColor; }
    }
}
