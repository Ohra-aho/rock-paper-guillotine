using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cape : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<BuffController>().special_apply = true;
        GetComponent<BuffController>().damage_bonus = 1;
        GetComponent<BuffController>().buff_requirement = (Weapon w) => { return w.name != this.GetComponent<Weapon>().name; };
        GetComponent<BuffController>().temporary = true;
        GetComponent<BuffController>().timer = 1000;
		GetComponent<BuffController>().visible_buff = true;
		GetComponent<BuffController>().reminder = "+1 damage until used.";
		GetComponent<BuffController>().stackable = false;
    }

    public void ApplyBuff()
    {
        GetComponent<BuffController>().Equip();
    }
}
