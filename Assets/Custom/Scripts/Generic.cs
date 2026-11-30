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

    /*public static GameObject panel_isTriggered(GameObject obj) {
        for(){
        }
    }*/
}
