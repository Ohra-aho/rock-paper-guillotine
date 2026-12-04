using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FromBeyond : MonoBehaviour
{
    public void SpawnWeapons()
	{
		List<int> indexes = new List<int>();
		for(int i = 0; i < 2; i++)
		{
			int x = Random.Range(0, 3);
			while(indexes.Contains(x))
			{
				x = Random.Range(0, 3);
			}
			indexes.Add(x);
		}
		for(int i = 0; i < indexes.Count; i++)
		{
			GetComponent<WeaponSpawner>().SpawnSpecificWeapon(indexes[i]);
		}
	}
}
