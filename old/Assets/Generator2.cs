using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Generator2 : MonoBehaviour {

	public int maxRoomCount = 6;
	public int maxRoomSize = 6;
    public GameObject basicRoom;
    public GameObject basicHall;
    public List<GameObject> createdRooms = new List<GameObject>();

	// Use this for initialization
	void Start () {
	//make a starting room
		//determine random number of exits
			//for each exit, let hallways extend forth
				//for each hallway, let the hallway extend for a random distance, then allow:
					//branches for more hallways
					//for each hallway, repeat the hallway process
					//doors for more rooms
						//for each room, repeat the room process
				//continue making halls and rooms until an arbitrary, preset number of rooms is made


	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void MakeRoom(int x, int y, int w, int h)
	{

        GameObject curRoom = (GameObject)Instantiate(basicRoom, new Vector3(x, 0, y), Quaternion.identity);
	    createdRooms.Add(curRoom);
        
	}
    public void MakeHalls(GameObject room)
    {

    }
}
