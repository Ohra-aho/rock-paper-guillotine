using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImmuneSystem : MonoBehaviour
{
    public void RemoveDebuff()
	{
		GameObject RI = GameObject.FindGameObjectWithTag("RI");
		List<Weapon> weapons = GetComponent<Weapon>().player_owner.GetComponent<PlayerContoller>().GetWeapons();
		for(int i = 0; i < RI.transform.childCount; i++)
		{
			if(!weapons.Contains(RI.transform.GetChild(i).GetComponent<Weapon>()))
			{
				if(
					RI.transform.GetChild(i).GetComponent<Weapon>().name == "Poison" || 
					RI.transform.GetChild(i).GetComponent<Weapon>().name == "Weakness" ||
					RI.transform.GetChild(i).GetComponent<Weapon>().name == "Bleed"
				)
				{
					Destroy(RI.transform.GetChild(i).gameObject);
					break;
				}
			}
		}
	}
}
