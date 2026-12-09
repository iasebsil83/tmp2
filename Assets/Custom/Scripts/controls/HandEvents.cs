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
    public void OnHoverEnter(short handID);
    public void OnHoverExit(short handID);

    //select
    public void OnSelectEnter(short handID);
    public void OnSelectExit(short handID);

    //activate
    public void OnScroll(short handID, byte delta);
    public void OnFlexionUpdate(short handID, byte amount);
}



//single hand events
public class HandEvents : MonoBehaviour {

    //attr: acs
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor hoverInteractor;

    //attr: hand
    public  short               handID       = 0;
    private HandEventsCallbacks lastHovering = null;
    private HandEventsCallbacks curHovering  = null;



    //ini
    private void Start() {
    }

    private void OnEnable() {
        hoverInteractor.hoverEntered.AddListener(HoverEntered);
        hoverInteractor.hoverExited.AddListener(HoverExited);
    }

    private void OnDisable() {
        hoverInteractor.hoverEntered.RemoveListener(HoverEntered);
        hoverInteractor.hoverExited.RemoveListener(HoverExited);
    }



    //event: hover
    private void HoverEntered(HoverEnterEventArgs args) {
        GameObject obj = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;

        //run callback from obj script (if obj has one)
        HandEventsCallbacks h = obj.GetComponent<HandEventsCallbacks>();
        if(!(h is null)){
            lastHovering = curHovering; //update cur & last hovering obj
            curHovering  = h;
            h.OnHoverEnter(handID); //perform callback
        }
    }

    private void HoverExited(HoverExitEventArgs args) {
        GameObject obj = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;

        //run callback from obj script (if obj has one)
        curHovering = obj.GetComponent<HandEventsCallbacks>();
        if(!(curHovering is null)){ curHovering.OnHoverExit(handID); } //perform callback

        //no longer considering this obj hovered
        curHovering = null;
    }



    //event: select
    public void SelectEntered() {
        if(!(curHovering is null)){ curHovering.OnSelectEnter(handID); }
    }

    public void SelectExited() {
        if(!(curHovering is null)){ curHovering.OnSelectExit(handID); }
    }



    //event: scroll
    public void Scrolled(byte delta) {
        if(!(curHovering is null)){ curHovering.OnScroll(handID, delta); }
    }



    //event: flexion update
    public void FlexionUpdated(byte amount) {
        if(!(curHovering is null)){ curHovering.OnFlexionUpdate(handID, amount); }
    }
}
