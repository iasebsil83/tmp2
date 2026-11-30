using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using static Generic;

public class EventDebuger : MonoBehaviour
{
    //attr: acs
    private HoverController right_hoverController;
    private HoverController left_hoverController;
    private TMP_Text        debugerText;

    //attr: input
    public InputActionReference left_select;
    public InputActionReference right_select;
    public InputActionReference left_activate;
    public InputActionReference right_activate;

    //attr: refresh timer
    private const int REFRESH_TIMER_MAX = 10; //nbr of frame to wait for refreshing dbg info
    private       int refreshTimer      = 0;



    //ini
    void Start() {
        right_hoverController = GameObject.Find("hover-controller_right").GetComponent<HoverController>();
        left_hoverController  = GameObject.Find("hover-controller_left").GetComponent<HoverController>();
        debugerText           = GameObject.Find("event-debuger-text").GetComponent<TMP_Text>();
    }



    //run
    void Update(){

        //only when refresh timer allows
        /*if(refreshTimer >= REFRESH_TIMER_MAX){
            refreshTimer = 0;

            //get hover info
            string dbgTxt = 
                "RIGHT HOVER:[" + GameObjectList_toStr(right_hoverController.currentlyHovered) + "]\n" +
                "LEFT  HOVER:[" + GameObjectList_toStr(left_hoverController.currentlyHovered) + "]\n"
            ;

            //get select info
            if(left_select.action.IsPressed()   ) { dbgTxt += "LEFT  SELECTING\n"; }
            if(right_select.action.IsPressed()  ) { dbgTxt += "RIGHT SELECTING\n"; }
            if(left_activate.action.IsPressed() ) { dbgTxt += "LEFT  ACTIVATING\n"; }
            if(right_activate.action.IsPressed()) { dbgTxt += "RIGHT ACTIVATING\n"; }

            //set output
            debugerText.text = dbgTxt;
            Debug.Log(dbgTxt);
        }

        //icr
        refreshTimer++;*/
    }
}
