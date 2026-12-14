using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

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
    private int moveCount;
    private bool isWon;

    //movable game objects
    private GameObject playerObject;
    private GameObject boxObject;

    //saves snapshot of each turn
    private struct TurnState
    {
        public Vector2Int player;
        public Vector2Int box;
        public int moves;

        public TurnState(Vector2Int p, Vector2Int b, int m)
        {
            player = p;
            box = b;
            moves = m;
        }
    }

    //creates stack of each turn
    private Stack<TurnState> history = new Stack<TurnState>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BuildBoard();

        //initialize game objects
        playerObject = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        boxObject = Instantiate(boxPrefab, Vector3.zero, Quaternion.identity);

        Restart();
    }

    // Update is called once per frame
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null)
        {
            return;
        }

        if (kb.rKey.wasPressedThisFrame)
        {
            Restart();
            return;
        }

        if (isWon)
        {
            return;
        }

        if (kb.zKey.wasPressedThisFrame)
        {
            Undo();
            return;
        }

        Vector2Int direction = Vector2Int.zero;

        if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)
        {
            direction = Vector2Int.up;
        } else if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
        {
            direction = Vector2Int.left;
        } else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)
        {
            direction = Vector2Int.down;
        } else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
        {
            direction = Vector2Int.right;
        }

        if(direction != Vector2Int.zero)
        {
            Move(direction);
        }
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

    //moves player and object positions
    void Move(Vector2Int direction)
    {
        //player's nect position
        Vector2Int nextPlayer = playerPosition + direction;

        //if player runs into wall, don't move
        if (IsWall(nextPlayer))
        {
            return;
        }

        //check if player is running into box
        bool pushingBox = (nextPlayer == boxPosition);

        //if box's next direction is a wall, don't move
        if(pushingBox && IsWall(boxPosition + direction))
        {
            return;
        }

        //if move is valid, save state
        history.Push(new TurnState(playerPosition, boxPosition, moveCount));

        //push box
        if (pushingBox)
        {
            boxPosition += direction;
        }

        //move player to next position
        playerPosition = nextPlayer;
        //update move count
        moveCount++;
        
        //update objects with new data and check if won
        UpdateObjects();
        CheckWin();
    }

    void CheckWin()
    {
        if(boxPosition == goalPosition)
        {
            isWon = true;
        }
    }

    //undoes previous move
    public void Undo()
    {
        //if no history or already won, don't undo
        if(history.Count==0 || isWon)
        {
            return;
        }

        TurnState previous = history.Pop();

        playerPosition = previous.player;
        boxPosition = previous.box;
        moveCount = previous.moves;

        UpdateObjects();
    }

    //initialize all variables
    public void Restart()
    {
        playerPosition = playerStart;
        boxPosition = boxStart;
        moveCount = 0;
        isWon = false;
        history.Clear();

        UpdateObjects();
    }

    //get tile
    //if outside map, count as wall
    char GetTile(Vector2Int cell)
    {
        //get current row
        int row = map.Length - 1 - cell.y;

        //if outside of map vertically
        if(row < 0 || row >= map.Length)
        {
            return '#';
        }

        //if outside of map horizontally
        if(cell.x < 0 || cell.x >= map[row].Length)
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
        //get width and height of board
        float boardWidth = map[0].Length;
        float boardHeight = map.Length;

        //calculate how much to move the board
        float offsetX = (boardWidth - 1f)/2f;
        float offsetY = (boardHeight - 1f)/2f;


        //calculate the new coordinates based on the offset
        return new Vector3(
            cell.x - offsetX,
            cell.y - offsetY,
            0f
        );
    }

    //copy data onto objects
    void UpdateObjects()
    {
        playerObject.transform.position = ToWorld(playerPosition);
        boxObject.transform.position = ToWorld(boxPosition);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10,10,300,25), "Moves: " + moveCount);

        if (isWon)
        {
            GUI.Label(new Rect(10,35,300,25), "You Win! Press R to Restart");
        }
    }
}
