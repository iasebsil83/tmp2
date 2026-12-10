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



    //panel related
    public static Panel getPanel(Transform t) {
        Transform parent = t.parent;
        Panel     p;
        while (!(parent is null)) {
            Debug.Log("PARENT:" + parent);
            p = parent.GetComponent<Panel>();
            if (!(p is null)) { return p; }
            parent = parent.parent;
        }
        return null;
    }



    //hand related
    public static HandEvents getHandEventsFromID(short tgtHandID) {

        //get hand from event system
        Transform hand_t = GameObject.Find("/event-system").transform.Find("hand-" + tgtHandID);
        if (hand_t is null) { return null; }

        //ret HandEvents instance
        return hand_t.GetComponent<HandEvents>();
    }

    public static bool considerHand(List<HandStatus> hands, short tgtHandID) { //ret true if a new hand has been added

        //skip if hand has already been considered
        foreach(HandStatus hs in hands){
            if(hs.handID == tgtHandID){ return false; }
        }

        //consider new hand
        hands.Add(new HandStatus(tgtHandID));
        return true;
    }

    public static bool deconsiderHand(List<HandStatus> hands, short tgtHandID){ //ret true if hand to rm has been found
        for(int idx=0; idx < hands.Count; idx++){
            if(hands[idx].handID == tgtHandID){
                hands.RemoveAt(idx);
                return true;
            }
        }
        return false;
    }

    public static HandStatus getHandAmongConsidered(List<HandStatus> hands, short tgtHandID){
        foreach(HandStatus hs in hands){
            if(hs.handID == tgtHandID){ return hs; }
        }
        return null;
    }

    public static int getLeastOccurringCustomIdxAmongIdxsUntil(List<HandStatus> hands, int idxLimit) {

        //gather all customIdxs
        List<int> customIdxs = new List<int>();
        foreach(HandStatus hand in hands){ customIdxs.Add(hand.customIdx); }

        //prepare to get the min nbr of occurrence, along with its associated customIdx
        int minCnt      = int.MaxValue;
        int leastOccIdx = -1;

        //for each possible customIdx targetable
        for(int idx=0; idx < idxLimit; idx++) {

            //cnt how many occurrences we have of this customIdx 
            int cnt = 0;
            foreach(int customIdx in customIdxs){ if(customIdx == idx){ cnt++; } }

            //update min
            if(cnt < minCnt) { minCnt = cnt; leastOccIdx = idx; }
        }
        return leastOccIdx;
    }
}
