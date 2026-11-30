using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using static Generic;


//handle callback
public interface OnHover {
    public void OnHoverEnter();
    public void OnHoverExit();
}



//trigger callbacks
public class HoverTrigger : MonoBehaviour
{
    //attr: acs
    //[SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable m_Interactable;
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor hoverInteractor;

    //attr: hover
    public List<GameObject> currentlyHovered = new List<GameObject>();



    //ini
    private void OnEnable() {
        //if (m_Interactor != null)
        //{
        hoverInteractor.hoverEntered.AddListener(OnHoverEntered);
        hoverInteractor.hoverExited.AddListener(OnHoverExited);
        //    m_Interactor.selectEntered.AddListener(OnSelectEntered);
        //    m_Interactor.selectExited.AddListener(OnSelectExited);
        //    m_Interactor.selectEntered.AddListener(OnSelectEntered);
        //    m_Interactor.selectExited.AddListener(OnSelectExited);
        //}

        //if (m_Interactable != null)
        //{
        //    m_Interactable.hoverEntered.AddListener(OnInteractableHoverEntered);
        //    m_Interactable.selectEntered.AddListener(OnInteractableSelectEntered);
        //    m_Interactable.activated.AddListener(OnInteractableActivated);
        //}
    }

    private void OnDisable() {
        //if (m_Interactor != null)
        //{
            hoverInteractor.hoverEntered.RemoveListener(OnHoverEntered);
            hoverInteractor.hoverExited.RemoveListener(OnHoverExited);
        //    m_Interactor.selectEntered.RemoveListener(OnSelectEntered);
        //    m_Interactor.selectExited.RemoveListener(OnSelectExited);
        //}

        //if (m_Interactable != null)
        //{
        //    m_Interactable.hoverEntered.RemoveListener(OnInteractableHoverEntered);
        //    m_Interactable.selectEntered.RemoveListener(OnInteractableSelectEntered);
        //    m_Interactable.activated.RemoveListener(OnInteractableActivated);
        //}
    }



    //events
    private void OnHoverEntered(HoverEnterEventArgs args) {
        //var interactor = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor;
        //var interactable = args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable;
        //Debug.Log($"{interactor.transform.name} began hovering {interactable.transform.name}");

        //store tgt gameobject, if not already in
        GameObject obj = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;
        if(currentlyHovered_getIdx( GameObject_getPath(obj) ) == -1) {
            currentlyHovered.Add(obj);

            //spc callbacks: panel
            PanelChk s1 = obj.GetComponent<PanelChk>();
            if(!(s1 is null)){ s1.OnHoverEnter(); }

            //spc callbacks: player
            else{
                Player s2 = obj.GetComponent<Player>();
                if(!(s2 is null)){ s2.OnHoverEnter(); }

                //spc callbacks: enemy
                else{
                    Enemy s3 = obj.GetComponent<Enemy>();
                    if(!(s3 is null)){ s3.OnHoverEnter(); }
                }
            }
        }
    }

    private void OnHoverExited(HoverExitEventArgs args) {

        //clear tgt gameobject, if inside list
        GameObject obj    = (args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable).gameObject;
        int        objIdx = currentlyHovered_getIdx( GameObject_getPath(obj) );
        if(objIdx != -1) {
            currentlyHovered.RemoveAt(objIdx);

            //spc callbacks: panel
            PanelChk s1 = obj.GetComponent<PanelChk>();
            if(!(s1 is null)){ s1.OnHoverExit(); }

            //spc callbacks: player
            else{
                Player s2 = obj.GetComponent<Player>();
                if(!(s2 is null)){ s2.OnHoverExit(); }

                //spc callbacks: enemy
                else{
                    Enemy s3 = obj.GetComponent<Enemy>();
                    if(!(s3 is null)){ s3.OnHoverExit(); }
                }
            }
        }
    }



    //user acs
    public int currentlyHovered_getIdx(string tgtObj_path) {
        for(int idx=0; idx < currentlyHovered.Count; idx++) {
            if(GameObject_getPath(currentlyHovered[idx]) == tgtObj_path) { return idx; }
        }
        return -1;
    }



    //unused
    /*private void OnSelectEntered(SelectEnterEventArgs args)
    {
        var interactor = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor;
        var interactable = args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable;
        Debug.Log("RIGHT HAND SELECT: " + interactor.gameObject.name);
    }

    private void OnInteractableActivated(ActivateEventArgs args)
    {
        Debug.Log("RIGHT HAND ACTIVATE: " + args.gameObject.name);
    }

    // Implement other callbacks similarly
    private void OnSelectExited(SelectExitEventArgs args) { }
    private void OnInteractableHoverEntered(HoverEnterEventArgs args) { }
    private void OnInteractableSelectEntered(SelectEnterEventArgs args) { }*/
}
