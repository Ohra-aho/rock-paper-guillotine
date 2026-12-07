using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LostAndFound : MonoBehaviour
{
	void Awake()
	{
		if(GetComponent<BuffController>())
		{
			GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
			GetComponent<BuffController>().onDestruction = true;
			GetComponent<BuffController>().special = (Weapon w) =>
			{ 
				if(!w.debuff) GiveRandomWeapon(); 
			};
		}
	}

    public void GiveRandomWeapon()
	{
		GetComponent<WeaponSpawner>().weapons.Clear();

		StartingWeapons SW =  GameObject.Find("EventSystem").GetComponent<StartingWeapons>();
		GameObject weapon = SW.all_weapons[Random.Range(0, SW.all_weapons.Count)];
		while(weapon.GetComponent<Weapon>().name == "Chainsaw" || weapon.GetComponent<Weapon>().debuff || weapon.GetComponent<Weapon>().name == "Nothing")
		{
			weapon = SW.all_weapons[Random.Range(0, SW.all_weapons.Count)];
		}

		GetComponent<WeaponSpawner>().weapons.Add(weapon);
		GetComponent<WeaponSpawner>().SpawnOnlyWeapon();
	}
}
