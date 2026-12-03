using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthCare : MonoBehaviour
{
	void Awake()
	{
		GetComponent<BuffController>().buff_requirement = (Weapon w) => {return w.GiveEffectiveType() == MainController.Choise.kivi; };
		GetComponent<BuffController>().win = true;
		GetComponent<BuffController>().special = (Weapon w) => {w.GetComponent<TypeEffects>().ActivateRock();};
	}
}
