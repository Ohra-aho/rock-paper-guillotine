using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartWeapons : MonoBehaviour
{
	public GameObject death_barks;
	void Awake()
	{
		GameObject event_system = GameObject.Find("EventSystem");
		if(!event_system.GetComponent<StoryController>().museum_active)
		{
			MainController MC = GameObject.Find("EventSystem").GetComponent<MainController>();
			List<GameObject> starting_weapons = MC.GetComponent<StartingWeapons>().GiveStartingWeapons();
			
			if(starting_weapons.Count > 0)
			{
				GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().ClearInventory();
				for (int i = 0; i < starting_weapons.Count; i++)
				{
					GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(starting_weapons[i]);
				}
			}

			MC.GetComponent<RLController>().GetMartyrWeapon();
			MC.GetComponent<RLController>().RemoveMartyrWeapons();

			Instantiate(death_barks, event_system.transform);
			GetComponent<StoryEvent>().over = true;	
		} else
		{
			GetComponent<StoryEvent>().over = true;	
		}
	}
}
