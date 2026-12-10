using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Matrix : MonoBehaviour {

    //cfg: block IDs
    public const int BLOCK_ID__AIR    = 0;
    public const int BLOCK_ID__GRASS  = 1;
    public const int BLOCK_ID__STONE  = 2;
    public const int BLOCK_ID__LOG    = 3;
    public const int BLOCK_ID__LEAVES = 4;

    //cfg: terrain gen
    private const int TERRAIN__MIN_X       = -5;
    private const int TERRAIN__MIN_Z       = -5;
    private const int TERRAIN__MAX_X       =  5;
    private const int TERRAIN__MAX_Z       =  5;
    private const int TERRAIN__STONE_Y     =   0;
    private const int TERRAIN__GRASS_MIN_Y =   1;
    private const int TERRAIN__GRASS_MAX_Y =   2;

    //attr: blocks
    public List<GameObject> block_prefabs;



    //ini
    void Start() {

        //generate terrain
        GenerateNewTerrain();
    }



    //block access tools
    public Transform getBlockAt(Vector3 pos) {
        return transform.Find(pos.x.ToString() + "-" + pos.y.ToString() + "-" + pos.z.ToString());
    }

    public int getBlockIDAt(Vector3 pos) {
        Transform block = getBlockAt(pos);
        if (block is null) { return BLOCK_ID__AIR; }
        return block.GetComponent<Block>().id;
    }

    public void setBlock(int blockID, Vector3 pos, bool onlyOnAir=true) {
        Transform curBlock = getBlockAt(pos);

        //already have a block there
        if (!(curBlock is null)) {
            if(onlyOnAir){
                Debug.Log("Unable to place block at pos (" + pos.x + "," + pos.y + "," + pos.z + "), already have something here.");
                return;
            }
            Destroy(curBlock.gameObject); //rm old one
        }

        //new block
        GameObject newBlock         = Instantiate<GameObject>(block_prefabs[blockID], transform);
        newBlock.name               = pos.x.ToString() + "-" + pos.y.ToString() + "-" + pos.z.ToString();
        newBlock.transform.position = pos;
    }

    public void rmBlock(Vector3 pos) {
        Transform block = getBlockAt(pos);
        if(!(block is null)) { Destroy(block.gameObject); }
    }



    //terrain gen
    public void ClearTerrain() {
        foreach(Transform block_t in transform) {
            Destroy(block_t.gameObject);
        }
    }

    public void GenerateNewTerrain() {
        ClearTerrain();

        //stone ground
        for(int x=TERRAIN__MIN_X; x <= TERRAIN__MAX_X; x++){
            for(int z=TERRAIN__MIN_Z; z <= TERRAIN__MAX_Z; z++){

                //stone bed
                //setBlock(BLOCK_ID__STONE, new Vector3(x, TERRAIN__STONE_Y, z), false);

                //grass layer
                for(int y=TERRAIN__GRASS_MIN_Y; y <= TERRAIN__GRASS_MAX_Y; y++){
                    setBlock(BLOCK_ID__GRASS, new Vector3(x, y, z), false);
                }
            }
        }
    }
}
