using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Generator : MonoBehaviour {

	public int roomCount = 0;
	public int roomCountMax = 3;

    public int maxRoomDistance = 12;
    
	public int hallCount = 0;
	public int hallCountMax = 12;

	public List<GameObject> Tiles = new List<GameObject>();
	public List<GameObject> Rooms = new List<GameObject>();
	public List<GameObject> BasicTiles;// = new List<GameObject>();

    public GameObject BasicCube;

    public Vector2 dungeonDimensions = new Vector2(24,24);
    public Vector2 origin = new Vector2(0, 0);
    public float scale = 10.0f;

    public float threshHold = .5f;
	// Use this for initialization
	void Start () {

        //Mathf.r
	//	Tiles.Add(BasicTiles[0]);
    //    Tiles.Add(BasicTiles[0]);
		//for now use the tiles as rooms. Change them to a robust set of rooms later.
		Rooms = Tiles;
        for (double y = 0.0; y < dungeonDimensions.y; y++)
        {
            for (double x = 0.0; x < dungeonDimensions.x; x++)
            {
                // Get a sample from the corresponding position in the noise plane
                // and create a greyscale pixel from it.
                var xCoord = (origin.x + x / dungeonDimensions.x * scale);
                var yCoord = (origin.y + y / dungeonDimensions.y * scale);
                var sample = (Mathf.PerlinNoise((float)xCoord, (float)yCoord));
                if (sample < threshHold) GameObject.Instantiate(BasicCube, new Vector3((float)x, 0, (float)y), Quaternion.identity);
                //pix[(int)(y * noiseTex.width + x)] = new Color(sample, sample, sample);
            }
        }

	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
