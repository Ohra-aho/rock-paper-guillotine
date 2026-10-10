using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disinfectant : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<BuffController>().special = ExtraHeal;
        GetComponent<BuffController>().heal_modifier = true;
        GetComponent<BuffController>().buff_requirement = (Weapon weapon) => { return weapon.name == GetComponent<Weapon>().name; };
		GetComponent<BuffController>().special_apply = true;
		GetComponent<BuffController>().visible_buff = true;
		GetComponent<BuffController>().reminder = "Next heal with any weapon heals an additional damage.";
    }

    public void ExtraHeal(Weapon weapon)
    {
		TableController TC = GameObject.Find("Table").GetComponent<TableController>();
		if(TC.player_healing > 0)
		{
			GameObject.Find("Table").GetComponent<TableController>().player_healing++;
			GetComponent<BuffController>().Unequip();
		}
    }
}
