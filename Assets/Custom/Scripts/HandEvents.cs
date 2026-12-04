using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using static Generic;



//events callbacks
public interface HandEventsCallbacks {

    //hover
    public void OnHoverEnter(int handID);
    public void OnHoverExit(int handID);

    //select
    public void OnSelectEnter(int handID);
    public void OnSelectExit(int handID);

    //activate
    public void OnActivateEnter(int handID);
    public void OnActivateExit(int handID);
}



//single hand status
public class HandStatus {
    public int  handID;
    public bool hover_on    = false;
    public bool select_on   = false;
    public bool activate_on = false;

    //ini
    public HandStatus(int givenHandID) {
        handID = givenHandID;
    }
}



//hand events
public class HandEvents : MonoBehaviour {

    //attr: acs
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor hoverInteractor;
    public InputActionReference selectButton;
    public InputActionReference activateButton;
    private TMP_Text dbgText;

    //attr: hand
    public  int                 handID      = 0;
    private HandEventsCallbacks lastHovering = null;
    private HandEventsCallbacks curHovering  = null;



    //ini
    private void Start() {
        dbgText = GameObject.Find("event-debuger-text").GetComponent<TMP_Text>();
    }

    private void OnEnable() {
        hoverInteractor.hoverEntered.AddListener(OnHoverEntered);
        hoverInteractor.hoverExited.AddListener(OnHoverExited);
    }

    private void OnDisable() {
        hoverInteractor.hoverEntered.RemoveListener(OnHoverEntered);
        hoverInteractor.hoverExited.RemoveListener(OnHoverExited);
    }



    //hover events
    private void OnHoverEntered(HoverEnterEventArgs args) {
        GameObject obj = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;

        //run callback from obj script (if obj has one)
        HandEventsCallbacks h = obj.GetComponent<HandEventsCallbacks>();
        if(!(h is null)){
            lastHovering = curHovering; //update cur & last hovering obj
            curHovering  = h;
            h.OnHoverEnter(handID); //perform callback
        }
    }

    private void OnHoverExited(HoverExitEventArgs args) {
        GameObject obj = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;

        //run callback from obj script (if obj has one)
        curHovering = obj.GetComponent<HandEventsCallbacks>();
        if(!(curHovering is null)){ curHovering.OnHoverExit(handID); } //perform callback

        //no longer considering this obj hovered
        curHovering = null;
    }



    //select & activate events
    private void Update() {

        //hovering something => run callbacks on it
        if(!(curHovering is null)){

            //run callback: activate press
            if(activateButton.action.WasPressedThisFrame()){ curHovering.OnActivateEnter(handID); }

            //run callback: activate release
            if(activateButton.action.WasReleasedThisFrame()){ curHovering.OnActivateExit(handID); }
        }

        //lastly hovering something => run callbacks on it
        if(!(lastHovering is null)){

            //run callback: select press
            if(selectButton.action.WasPressedThisFrame()){ lastHovering.OnSelectEnter(handID); }

            //run callback: select release
            if(selectButton.action.WasReleasedThisFrame()){ lastHovering.OnSelectExit(handID); }
        }

        /*dbgText.text =
            "hover_on:"           + hover_on.ToString() + ",\n" +
            "hover_onThisFrame:"  + hover_onThisFrame.ToString() + ",\n" +
            "hover_offThisFrame:" + hover_offThisFrame.ToString() + "."
        ;*/
    }
}
