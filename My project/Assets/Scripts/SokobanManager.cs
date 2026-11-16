using System.Numerics;
using UnityEngine;

public class SokobanManager : MonoBehaviour
{
    [Header("Prefabs")]
    //set prefabs
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject goalPrefab;
    public GameObject boxPrefab;
    public GameObject playerPrefab;

    [Header("Level")]
    //  #   wall
    //  @   player start
    //  +   box start
    //  .   target
    //  (space) empty floor
    public string[] map = {
        "#######",
        "#     #",
        "#@+  .#",
        "#     #",
        "#######"
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //reads the map and spawns tiles based on map
    //remembers player, box and target locations
    void BuildBoard(){
        for(int row = 0; row<map.Length; row++){
            for(int x = 0; x<map[row].Length; x++){
                //to get y coordinate, flips the row
                Vector2Int cell = new Vector2Int(x, map.Length - 1 - row);
                //obtain world coordinates
                Vector3 world = ToWorld(cell);
                //obtain the tile type from the map
                char tile = map[row][x];
                
                if (tile == "#"){
                    Instantiate(wallPrefab, world, Quaternion.identity);
                }
            }
        }
    }

    Vector3 ToWorld(Vector2Int cell){
        return new Vector3(cell.x,cell.y,0);
    }
}
