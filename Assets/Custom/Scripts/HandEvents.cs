using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using static Generic;



//handle callbacks
public interface HoverEvents {
    public void OnHoverEnter();
    public void OnHoverExit();
}



//trigger callbacks and values for all hand events
public class HandEvents : MonoBehaviour {

    //attr: acs
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor hoverInteractor;
    public InputActionReference selectButton;
    public InputActionReference activateButton;

    //attr: public accessors
    //public GameObject hover_active               = null; //<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<< This is for next step
    //public GameObject hover_enteredThisFrame     = null;
    //public GameObject hover_exitedThisFrame      = null;
    public bool       select_active              = false;
    public bool       select_pressedThisFrame    = false;
    public bool       select_releasedThisFrame   = false;
    public bool       activate_active            = false;
    public bool       activate_pressedThisFrame  = false;
    public bool       activate_releasedThisFrame = false;



    //ini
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

        //trigger callback
        HoverEvents hc = obj.GetComponent<HoverEvents>();
        if(!(hc is null)){ hc.OnHoverEnter(); }
    }

    private void OnHoverExited(HoverExitEventArgs args) {
        GameObject obj = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;

        //trigger callback
        HoverEvents hc = obj.GetComponent<HoverEvents>();
        if(!(hc is null)){ hc.OnHoverExit(); }
    }



    //select & activate events
    private void Update() {

        //select button: press
        if(selectButton.action.WasPressedThisFrame()){
            select_pressedThisFrame = true;
            select_active           = true;
        }else if(select_pressedThisFrame){ select_pressedThisFrame = false; }

        //select button: release
        if(selectButton.action.WasReleasedThisFrame()){
            select_releasedThisFrame = true;
            select_active            = false;
        }else if(select_releasedThisFrame){ select_releasedThisFrame = false; }

        //activate button: press
        if(activateButton.action.WasPressedThisFrame()){
            activate_pressedThisFrame = true;
            activate_active           = true;
        }else if(activate_pressedThisFrame){ activate_pressedThisFrame = false; }

        //activate button: release
        if(activateButton.action.WasReleasedThisFrame()){
            activate_releasedThisFrame = true;
            activate_active            = false;
        }else if(activate_releasedThisFrame){ activate_releasedThisFrame = false; }
    }
}
