using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Generic {

    //output
    public static string GameObjectList_toStr(List<GameObject> objList){
        string res = "";
        foreach(GameObject obj in objList) { res += GameObject_getPath(obj) + ","; }
        return res;
    }



    //path
    public static string GameObject_getPath(GameObject obj) {
        string    res = obj.name;
        Transform cur = obj.transform;
        while(cur.parent != null){
            cur = cur.parent;
            res = cur.name + '/' + res;
        }
        return res;
    }



    //hand tools
    public static void considerHand(List<HandStatus> hands, int tgtHandID) {

        //skip if hand has already been considered
        foreach(HandStatus hs in hands){
            if(hs.handID == tgtHandID){ return; }
        }

        //consider new hand
        hands.Add(new HandStatus(tgtHandID));
    }

    public static void deconsiderHand(List<HandStatus> hands, int tgtHandID){
        for(int idx=0; idx < hands.Count; idx++){
            if(hands[idx].handID == tgtHandID){
                hands.RemoveAt(idx);
                return;
            }
        }
    }

    public static HandStatus getHandAmongConsidered(List<HandStatus> hands, int tgtHandID){
        foreach(HandStatus hs in hands){
            if(hs.handID == tgtHandID){ return hs; }
        }
        return null;
    }
}
