using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackRot : MonoBehaviour
{
    void Awake()
	{
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
		GetComponent<BuffController>().endPhase = true;
		GetComponent<BuffController>().special = (Weapon w) => { 
			GetComponent<EffectDamage>().SelfDamage(GetComponent<Weapon>());
		};
	}
}
