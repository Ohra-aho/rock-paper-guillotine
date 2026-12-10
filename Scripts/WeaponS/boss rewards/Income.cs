using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Income : MonoBehaviour
{
    public void GeneratePoint()
	{
		List<Weapon> weapons =  GetComponent<Weapon>().player_owner.GetWeapons();
		List<Weapon> possible_weapons = new List<Weapon>();
		if(possible_weapons.Count > 0)
		{
			for(int i = 0; i < weapons.Count; i++)
			{
				if(weapons[i].GetComponent<Stacking>())
				{
					possible_weapons.Add(weapons[i]);
				}
			}
			int index = Random.Range(0, possible_weapons.Count);
			possible_weapons[index].GetComponent<Stacking>().IncreaseStacks(1);	
		}
	}
}
