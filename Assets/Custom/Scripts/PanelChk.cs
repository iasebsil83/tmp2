using UnityEngine;
using UnityEngine.UI;
using static Generic;

public class PanelChk : MonoBehaviour
{
    //cfg: hover
    private Color32 hoverColor = new Color32(0, 255, 0, 10);

    //attr: acs
    private Image bg;

    //attr: hover
    private Color32 iniColor;
    private bool    hovered = false;



    //ini
    public void Start() {
        bg = GetComponent<Image>();
        iniColor = bg.color;
    }



    //hover events
    public void OnHoverEnter() {
        Debug.Log("PANEL CHK HOVER ENTER EVENT!");
        bg.color = hoverColor;
        hovered = true;
    }

    public void OnHoverExit() {
        Debug.Log("PANEL CHK HOVER EXIT EVENT!");
        bg.color = iniColor;
        hovered = false;
    }
}
