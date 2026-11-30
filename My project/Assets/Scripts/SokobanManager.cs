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
    //  .   goal
    //  (space) empty floor
    public string[] map = {
        "#######",
        "#     #",
        "#@+  .#",
        "#     #",
        "#######"
    };

    //starting positions of game objects
    private Vector2Int playerStart;
    private Vector2Int boxStart;
    private Vector2Int goalPosition;

    //current game state
    private Vector2Int playerPosition;
    private Vector2Int boxPosition;

    //movable game objects
    private GameObject playerObject;
    private GameObject boxObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BuildBoard();

        //initialize game objects
        playerObject = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        boxObject = Instantiate(boxPrefab, Vector3.zero, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //reads the map and spawns tiles based on map
    //remembers player, box and goal locations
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
                    goalPosition = cell;
                    Instantiate(goalPrefab, world, Quaternion.identity);
                }
            }
        }
    }

    //get tile
    //if outside map, count as wall
    char GetTile(Vector2Int cell)
    {
        //get current row
        int row = map.Length - 1 - cell.y;

        //if outside of map vertically
        if(row < 0 || row > map.Length)
        {
            return '#';
        }

        //if outside of map horizontally
        if(cell.x < 0 || cell.x > map[row].Length)
        {
            return '#';
        }

        return map[row][cell.x];
    }

    //check if cell is wall
    bool IsWall(Vector2Int cell)
    {
        return GetTile(cell) == '#';
    }
    
    // returns the wold position of cell
    Vector3 ToWorld(Vector2Int cell){
        return new Vector3(cell.x,cell.y,0);
    }

    //copy data onto objects
    void UpdateObjects()
    {
        playerObject.transform.position = ToWorld(playerPosition);
        boxObject.transform.position = ToWorld(boxPosition);
    }
}
