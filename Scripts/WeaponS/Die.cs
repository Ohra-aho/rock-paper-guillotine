using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Die : MonoBehaviour
{
    public int max = 4;
    int previous_damage = 0;

	private void Awake() {
		GetComponent<BuffController>().special_apply = true;
		GetComponent<BuffController>().damage_bonus = 0;
		GetComponent<BuffController>().temporary = true;
		GetComponent<BuffController>().timer = 1000;
		GetComponent<BuffController>().until_used = true;
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
	}

    public void RandomiceDamage()
    {
        //int damage = Random.Range(0, max);
		//Debug.Log(damage);
        //GetComponent<BuffController>().damage_bonus = damage;
    }

	public void ReapplyDamage()
	{
		GameObject RI = GameObject.FindGameObjectWithTag("RI");
		int damage = Random.Range(0, max);
		GetComponent<BuffController>().damage_bonus = damage;

		for(int i = 0; i < RI.transform.childCount; i++)
		{
			GameObject buff = RI.transform.GetChild(i).GetComponent<Weapon>().GetCertainBuff(GetComponent<Weapon>().name);
			if(buff != null)
			{
				/*buff.GetComponent<Buff>().damage_buff = damage;
				buff.GetComponent<Buff>().timer = 1000;
				if(buff.GetComponent<Buff>().damage_buff > 0) {
					buff.GetComponent<Buff>().reminder = "+"+buff.GetComponent<Buff>().damage_buff+" damage until used.";
					buff.GetComponent<Buff>().visible_buff = true;
				}*/
			} else
			{
				if(GetComponent<BuffController>().damage_bonus > 0) {
					GetComponent<BuffController>().reminder = "+"+GetComponent<BuffController>().damage_bonus+" damage until used.";
					GetComponent<BuffController>().visible_buff = true;
					GetComponent<BuffController>().AddBuff(RI.transform.GetChild(i));
				}
			}
		}
	}
}
