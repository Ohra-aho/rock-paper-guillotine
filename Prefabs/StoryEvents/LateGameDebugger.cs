using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LateGameDebugger : MonoBehaviour
{
	void Awake()
	{
		GiveWeapons();
	}
    public void GiveWeapons()
	{
		StartingWeapons SW = GameObject.Find("EventSystem").GetComponent<StartingWeapons>();
		PlayerInventory PI = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>();

		List<int> indexes = new List<int>();

		for(int i = 0; i < 20; i++)
		{
			int x = Random.Range(0, SW.all_weapons.Count); 
			while(indexes.Contains(x))
			{
				x = Random.Range(0, SW.all_weapons.Count);
			}
			indexes.Add(x);
		}

		for(int i = 0; i < indexes.Count; i++)
		{
			PI.AddItem(SW.all_weapons[indexes[i]]);
		}

		GetComponent<StoryEvent>().over = true;
	}
}
