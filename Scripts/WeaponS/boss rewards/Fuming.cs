using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fuming : MonoBehaviour
{
	bool triggered = false;
    void Awake()
	{
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
		GetComponent<BuffController>().personal_dm = true;
		GetComponent<BuffController>().special = (Weapon w) => { DealDamage(); };
	}

	private void DealDamage() {
		TableController TC = GameObject.Find("Table").GetComponent<TableController>();
		int damage = TC.GiveEffectivePlayerDamage();
		if(damage < 0) damage = 0; 
		if(damage + TC.player_direct_damage >= 2)
		{
			GetComponent<EffectDamage>().ForcedDamage(); 
		}
	}
}
