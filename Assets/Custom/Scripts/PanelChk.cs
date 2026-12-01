using UnityEngine;
using UnityEngine.UI;
using static Generic;

public class PanelChk : MonoBehaviour, HoverEvents {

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

    //attr: hover
    private Color32 iniColor;
    private bool    hovered = false;



    //ini
    public void Start() {
        rightHand = GameObject.Find("hand-events_right").GetComponent<HandEvents>();
        leftHand  = GameObject.Find("hand-events_left").GetComponent<HandEvents>();
        bg = GetComponent<Image>();

        //ini state
        iniColor = bg.color;
    }



    //run
    private void Update() {

        //hovered
        if(hovered){

            //right hand
            if(rightHand.select_active){
                if(rightHand.activate_active){
                    bg.color = COLOR__RIGHT_HAND__HOVER_AND_BOTH;
                }else{
                    bg.color = COLOR__RIGHT_HAND__HOVER_AND_SELECT;
                }
            }
            else if(rightHand.activate_active){
                bg.color = COLOR__RIGHT_HAND__HOVER_AND_ACTIVATE;
            }

            //left hand
            if(leftHand.select_active){
                if(leftHand.activate_active){
                    bg.color = COLOR__LEFT_HAND__HOVER_AND_BOTH;
                }else{
                    bg.color = COLOR__LEFT_HAND__HOVER_AND_SELECT;
                }
            }
            else if(leftHand.activate_active){
                bg.color = COLOR__LEFT_HAND__HOVER_AND_ACTIVATE;
            }
        }

        //not hovered anymore
        else{
            //bg.color = iniColor;
        }
    }



    //hover events
    public void OnHoverEnter() {
        Debug.Log("PANEL CHK HOVER ENTER EVENT!");
        bg.color = COLOR__LEFT_HAND__HOVER_ONLY;
        hovered = true;
    }

    public void OnHoverExit() {
        Debug.Log("PANEL CHK HOVER EXIT EVENT!");
        bg.color = iniColor;
        hovered = false;
    }
}
