using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Overkill : MonoBehaviour
{
	void Awake()
	{
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
		GetComponent<BuffController>().win = true;
		GetComponent<BuffController>().special = DealExtraDamage;
		GetComponent<BuffController>().reminder = "If wins, deals 2 additional damage and self-destructs. This destruction can't be prevented.";
	}

	private void DealExtraDamage(Weapon w)
	{
		TableController TC = GameObject.Find("Table").GetComponent<TableController>();
		TC.enemy_damage += 2;
		w.AddComponent<SelfDestruct>();
		w.onDestruction.Invoke();
		GameObject.Find("Destruction hand").GetComponent<Hand>().weapon_to_destroy = w.gameObject;
		GameObject.Find("Destruction hand").GetComponent<Test>().PlayAnimation("grab");
		w.GetComponent<SelfDestruct>().destroyed = true;
		
	}
}
