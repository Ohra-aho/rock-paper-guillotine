using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSpawner : MonoBehaviour
{
	public int spawn_limit = 0;
	int spawns = 0;
    public List<GameObject> weapons;

	int previous_index = -1;

    public void SpawnRandomWeapon()
    {
		if(spawns < spawn_limit && spawn_limit != 0)
		{
			int index = Random.Range(0, weapons.Count);
			while(index == previous_index)
			{
				index = Random.Range(0, weapons.Count);
			}
			previous_index = index;
        	GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(weapons[index]);	
		} else if(spawn_limit == 0)
		{
			int index = Random.Range(0, weapons.Count);
			while(index == previous_index)
			{
				index = Random.Range(0, weapons.Count);
			}
			previous_index = index;
        	GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(weapons[index]);	
		}
		spawns++;
    }

    public void SpawnSpecificWeapon(int i)
    {
		if(spawns < spawn_limit && spawn_limit != 0)
		{
        	GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(weapons[i]);
		} else if(spawn_limit == 0)
		{
        	GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(weapons[i]);
		}
		spawns++;
    }

    public void SpawnOnlyWeapon()
    {
		if(spawns < spawn_limit && spawn_limit != 0)
		{
        	GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(weapons[0]);
		} else if(spawn_limit == 0)
		{
        	GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(weapons[0]);
		}
		spawns++;
    }

    public void SpawnMultipleWeapons(int amount)
    {
        for(int i = 0; i < amount; i++)
        {
			SpawnOnlyWeapon();
        }
    }

    public void SpawnMultipleRandomWeapons(int amount)
    {
        for(int i = 0; i < amount; i++)
        {
			if(spawns < spawn_limit && spawn_limit != 0)
			{
            	SpawnSpecificWeapon(Random.Range(0, weapons.Count));
			} else if(spawn_limit == 0)
			{
				SpawnSpecificWeapon(Random.Range(0, weapons.Count));
			}
			spawns++;
        }
    }

	public void SendBackToInventory(GameObject weapon)
	{
		GameObject RI = GameObject.FindGameObjectWithTag("RI");
		GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(weapon);
		GameObject new_weapon = null;
		for(int i = 0; i < RI.transform.childCount; i++)
		{
			if(
				RI.transform.GetChild(i).GetComponent<Weapon>().name == weapon.GetComponent<Weapon>().name && 
				RI.transform.GetChild(i).gameObject != weapon
			)
			{
				new_weapon = RI.transform.GetChild(i).gameObject;
				new_weapon.name = new_weapon.name.Replace("(Clone)", "");
			}
		}

		for(int i = 0; i < weapon.transform.childCount; i++)
		{
			if(!weapon.transform.GetChild(i).GetComponent<Buff>().temporary)
			{
				if(!new_weapon.GetComponent<Weapon>().FindCertainBuff(weapon.transform.GetChild(i).GetComponent<Buff>().id))
				{
					Buff new_buff = Instantiate(weapon.transform.GetChild(i).gameObject, new_weapon.transform).GetComponent<Buff>();
					new_buff.name = new_buff.name.Replace("(Clone)", "");
					new_buff.AddBuff();
				}
			}
		}
	}

	public void SendSelfBack()
	{
		GameObject RI = GameObject.FindGameObjectWithTag("RI");
		GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().AddItem(gameObject);
		GameObject new_weapon = null;

		for(int i = 0; i < RI.transform.childCount; i++)
		{
			if(
				RI.transform.GetChild(i).GetComponent<Weapon>().name == GetComponent<Weapon>().name && 
				RI.transform.GetChild(i).gameObject != gameObject
			)
			{
				new_weapon = RI.transform.GetChild(i).gameObject;
				new_weapon.name = new_weapon.name.Replace("(Clone)", "");
			}
		}
		for(int i = 0; i < transform.childCount; i++)
		{
			if(!transform.GetChild(i).GetComponent<Buff>().temporary)
			{
				if(!new_weapon.GetComponent<Weapon>().FindCertainBuff(transform.GetChild(i).GetComponent<Buff>().id))
				{
					Buff new_buff = Instantiate(transform.GetChild(i).gameObject, new_weapon.transform).GetComponent<Buff>();
					new_buff.name = new_buff.name.Replace("(Clone)", "");
					new_buff.AddBuff();
				}
			}
		}
	}
}
