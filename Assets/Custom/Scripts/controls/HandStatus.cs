using UnityEngine;



//single hand status
public class HandStatus {

    //attr: hand
    public short handID;

    //attr: cur state
    public bool hover      = false;
    public bool select     = false;
    public int  scrollAxis = 0;
    public byte flexAmount = 0;

    //additional identifier: custom indexing
    public int customIdx = 0;

    //ini
    public HandStatus(short givenHandID) { handID = givenHandID; }
}
