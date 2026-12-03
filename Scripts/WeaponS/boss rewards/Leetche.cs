using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leetche : MonoBehaviour
{
    void Awake()
	{
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return w.type == MainController.Choise.sakset; };
		GetComponent<BuffController>().victory = true;
		GetComponent<BuffController>().special = (Weapon w) =>
		{
			GetComponent<Healing>().TrueHeal();
		};
	}
}
