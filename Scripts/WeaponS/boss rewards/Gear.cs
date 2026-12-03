using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gear : MonoBehaviour
{
	public void UpdateGear()
	{
		GameObject player = GameObject.FindGameObjectWithTag("Player");
		player.GetComponent<PlayerContoller>().unlocked_wheel++;
		if(player.GetComponent<PlayerContoller>().unlocked_wheel > 3) player.GetComponent<PlayerContoller>().unlocked_wheel = 3;	
	}
}
