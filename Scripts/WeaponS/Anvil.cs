using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anvil : MonoBehaviour
{
	public Buff buff;

	public void ApplyBuff()
	{
		GameObject RI = GameObject.FindGameObjectWithTag("RI");
		for(int i = 0; i < RI.transform.childCount; i++)
		{
			Buff new_buff = Instantiate(buff, RI.transform.GetChild(i)).GetComponent<Buff>();
			new_buff.temporary = true;
			new_buff.timer = 2;
			new_buff.endPhase = true;
			new_buff.special = (Weapon w) =>
			{
				if(w.FindCertainBuff("Anvil_2"))
				{
					Buff old_buff = w.GetCertainBuff("Anvil_2").GetComponent<Buff>();
					old_buff.damage_buff++;
					old_buff.visible_buff = false;
					old_buff.reminder = "";
					old_buff.AddBuff();
				} else
				{
					Buff buff_two = Instantiate(new_buff.gameObject, w.transform).GetComponent<Buff>();
					buff_two.temporary = false;
					buff_two.timer = 0;
					buff_two.damage_buff = 1;
					buff_two.id = "Anvil_2";
					buff_two.visible_buff = false;
					buff_two.endPhase = false;
					buff_two.reminder = "";
					buff_two.AddBuff();
				}
			};
			new_buff.id = GetComponent<Weapon>().name;
			new_buff.visible_buff = true;
			new_buff.reminder = "After use, +1 damage permanently.";
			new_buff.AddBuff();
		}
	}
}
