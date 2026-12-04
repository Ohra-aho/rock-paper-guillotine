using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShellR : MonoBehaviour
{
	void Awake()
	{
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
		GetComponent<BuffController>().damage_modifier = true;
		GetComponent<BuffController>().special = SetDamageToOne;
	}

    public void Equip()
    {
        HealthBar HB = GameObject.FindGameObjectWithTag("PlayerHealth").GetComponent<HealthBar>();
        HB.HP_gap = 3;
        HB.DecreaseHealthBar(0, false);
    }

	public void SetDamageToOne(Weapon w)
	{
		TableController TC = GameObject.Find("Table").GetComponent<TableController>();
		if(TC.GiveEffectivePlayerDamage() > 1)
		{
			TC.player_damage = 0;
			TC.player_direct_damage = 1;
		} 
	}
}
