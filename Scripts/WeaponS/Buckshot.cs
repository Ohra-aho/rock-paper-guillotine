using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buckshot : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<BuffController>().buff_requirement = (Weapon w) => { return w.GetComponent<EffectDamage>(); };
        GetComponent<BuffController>().special_apply = true;
        GetComponent<BuffController>().temporary = true;
        GetComponent<BuffController>().timer = 1000;
		GetComponent<BuffController>().until_used = true;
        GetComponent<BuffController>().effect_damage_bonus = 2;
		GetComponent<BuffController>().reminder = "+2 to effect damage until used.";
		GetComponent<BuffController>().visible_buff = true;
    }


}
