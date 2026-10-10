using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccessCode : MonoBehaviour
{
	void Awake()
	{
		GetComponent<BuffController>().timer = 2;
		GetComponent<BuffController>().temporary = true;
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return w.GiveEffectiveType() != MainController.Choise.voittamaton; };
		GetComponent<BuffController>().special_apply = true;
		GetComponent<BuffController>().type_change = MainController.Choise.voittamaton;
		GetComponent<BuffController>().endPhase = true;
		GetComponent<BuffController>().visible_buff = true;
		GetComponent<BuffController>().special = (Weapon w) =>
		{
			Buff old_buff = w.GetCertainBuff(GetComponent<Weapon>().name).GetComponent<Buff>();
			Buff old_buff_own = GetComponent<Weapon>().GetCertainBuff(GetComponent<Weapon>().name).GetComponent<Buff>();

			old_buff.RemoveBuff();
			old_buff.type_change = MainController.Choise.useless;
			old_buff.timer = 1000;
			old_buff.reminder = "Made useless until the end of the fight.";
			old_buff.visible_debuff = true;
			old_buff.visible_buff = false;
			old_buff.AddBuff();

			old_buff_own.RemoveBuff();
			old_buff_own.type_change = MainController.Choise.useless;
			old_buff_own.timer = 1000;
			old_buff_own.reminder = "Made useless until the end of the fight.";
			old_buff_own.visible_debuff = true;
			old_buff_own.visible_buff = false;
			old_buff_own.AddBuff();
		};
		GetComponent<BuffController>().reminder = "After use, become \"useless\" for the rest of the fight.";
 	}
}
