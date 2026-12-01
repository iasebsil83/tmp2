using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using static Generic;



//trigger callbacks and values for all hand events
public class HandEvents : MonoBehaviour {

    //attr: acs
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor hoverInteractor;
    public InputActionReference selectButton;
    public InputActionReference activateButton;
    private TMP_Text dbgText;

    //attr: public accessors
    public EntityId hover_on              = EntityId.None;
    public EntityId hover_onThisFrame     = EntityId.None;
    public EntityId hover_offThisFrame    = EntityId.None;
    public bool     select_on             = false;
    public bool     select_onThisFrame    = false;
    public bool     select_offThisFrame   = false;
    public bool     activate_on           = false;
    public bool     activate_onThisFrame  = false;
    public bool     activate_offThisFrame = false;

    //attr: hover 1-frame event catch
    private ulong hover_onThisFrame_toTrigger  = ulong.MaxValue;
    private ulong hover_offThisFrame_toTrigger = ulong.MaxValue;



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
        GameObject obj   = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;
        EntityId   objID = obj.GetEntityId();

        //set hover elm + ask for triggering hover_onThisFrame
        hover_on                    = objID;
        hover_onThisFrame_toTrigger = EntityId.ToULong(objID);
    }

    private void OnHoverExited(HoverExitEventArgs args) {
        GameObject obj   = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;
        EntityId   objID = obj.GetEntityId();

        //set hover elm + ask for triggering hover_offThisFrame
        //hover_on                     = EntityId.None;
        hover_offThisFrame_toTrigger = EntityId.ToULong(objID);
    }



    //select & activate events
    private void Update() {

        //select button: press
        if(selectButton.action.WasPressedThisFrame()){
            select_onThisFrame = true;
            select_on           = true;
        }else if(select_onThisFrame){ select_onThisFrame = false; }

        //select button: release
        if(selectButton.action.WasReleasedThisFrame()){
            select_offThisFrame = true;
            select_on            = false;
        }else if(select_offThisFrame){ select_offThisFrame = false; }

        //activate button: press
        if(activateButton.action.WasPressedThisFrame()){
            activate_onThisFrame = true;
            activate_on           = true;
        }else if(activate_onThisFrame){ activate_onThisFrame = false; }

        //activate button: release
        if(activateButton.action.WasReleasedThisFrame()){
            activate_offThisFrame = true;
            activate_on            = false;
        }else if(activate_offThisFrame){ activate_offThisFrame = false; }

        //trigger hover_onThisFrame if asked
        if(hover_onThisFrame_toTrigger != ulong.MaxValue){
            //hover_onThisFrame           = EntityId.FromULong(hover_onThisFrame_toTrigger);
            hover_onThisFrame_toTrigger = ulong.MaxValue;
        }//else if(hover_onThisFrame.IsValid()){ hover_onThisFrame = EntityId.None; }

        //trigger hover_offThisFrame if asked
        /*if(hover_offThisFrame_toTrigger != ulong.MaxValue){
            hover_offThisFrame           = EntityId.FromULong(hover_offThisFrame_toTrigger);
            hover_offThisFrame_toTrigger = ulong.MaxValue;
        }else if(hover_offThisFrame.IsValid()){ hover_offThisFrame = EntityId.None; }*/

        dbgText.text =
            "hover_on:"           + hover_on.ToString() + ",\n" +
            "hover_onThisFrame:"  + hover_onThisFrame.ToString() + ",\n" +
            "hover_offThisFrame:" + hover_offThisFrame.ToString() + "."
        ;
    }
}
