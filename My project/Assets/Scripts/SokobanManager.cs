using UnityEngine;

public class SokobanManager : MonoBehaviour
{
    [Header("Prefabs")]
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
}
