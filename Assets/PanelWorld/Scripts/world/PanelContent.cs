using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelContent : MonoBehaviour {

    //attr: elms
    public string embeddedScene_path = "";



    //ini
    public void Start() {

		//requires embedded scene loading
        if(embeddedScene_path.Length != 0){
			SceneManager.LoadSceneAsync(embeddedScene_path, LoadSceneMode.Additive);
		}
    }
}
