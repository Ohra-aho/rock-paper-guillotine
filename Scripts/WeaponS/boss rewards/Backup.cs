using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Backup : MonoBehaviour
{
    void Awake() {
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
		GetComponent<BuffController>().onDestruction = true;
		GetComponent<BuffController>().special = ReturnWeapon;
    }

	public void ReturnWeapon(Weapon w)
	{
		GetComponent<WeaponSpawner>().weapons.Add(w.gameObject);
		GetComponent<WeaponSpawner>().SpawnOnlyWeapon();
	}
}
