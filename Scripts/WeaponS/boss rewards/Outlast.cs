using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Outlast : MonoBehaviour
{
	int counter = 0;
    void Awake() {
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
		GetComponent<BuffController>().takeDamage = true;
		GetComponent<BuffController>().special = Last;
	}

	private void Last(Weapon w)
	{
		TableController TC = GameObject.Find("Table").GetComponent<TableController>();
		counter += TC.GiveEffectivePlayerDamage();
		if(counter >= 10)
		{
			GameObject.FindGameObjectWithTag("EnemyHolder").GetComponent<EnemyController>().HB.InstaKill();
		}
	}

	public void Reset()
	{
		counter = 0;
	}

}
