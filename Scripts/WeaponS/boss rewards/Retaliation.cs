using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Retaliation : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
        GetComponent<BuffController>().takeDamage = true;
		GetComponent<BuffController>().special = (Weapon w) =>
		{
			Buff new_buff = Instantiate(GetComponent<BuffController>().buff, w.transform).GetComponent<Buff>();
			new_buff.id = GetComponent<Weapon>().name + "_2";
			new_buff.until_used = true;
			new_buff.damage_buff = 1;
			new_buff.armor_buff = 1;
			new_buff.temporary = true;
			new_buff.timer = 1000;
			new_buff.reminder = "+1 armor and damage until used.";
			new_buff.visible_buff = true;
			new_buff.AddBuff();
		};
    }
}
