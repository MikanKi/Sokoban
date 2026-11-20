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

    private Vector2Int playerStart;
    private Vector2Int boxStart;
    private Vector2Int targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BuildBoard();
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
                
                if (tile == '#'){
                    Instantiate(wallPrefab, world, Quaternion.identity);
                }

                //if not wall, it has a floor
                Instantiate(floorPrefab, world, Quaternion.identity);

                if (tile == '@')
                {
                    playerStart = cell;
                } else if (tile == '+')
                {
                    boxStart = cell;
                } else if (tile == '.')
                {
                    targetPosition = cell;
                }
            }
        }
    }

    Vector3 ToWorld(Vector2Int cell){
        return new Vector3(cell.x,cell.y,0);
    }
}
