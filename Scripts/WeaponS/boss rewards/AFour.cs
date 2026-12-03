using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AFour : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<BuffController>().buff_requirement = (Weapon weapon) => { return weapon.GiveEffectiveType() == MainController.Choise.paperi; };
		GetComponent<BuffController>().endPhase = true;
		GetComponent<BuffController>().special = Restrict;
    }

	public void Restrict(Weapon w)
	{
		MainController MC = GameObject.Find("EventSystem").GetComponent<MainController>();
		if(MC.won != null) w.GetComponent<TypeEffects>().ActivatePaper();
		
		GameObject RI = GameObject.FindGameObjectWithTag("RI");
        for (int i = 0; i < RI.transform.childCount; i++)
        {
			if(RI.transform.GetChild(i).GetComponent<Weapon>().GiveEffectiveType() ==  MainController.Choise.paperi)
			{
				GameObject buff = RI.transform.GetChild(i).GetComponent<Weapon>().GetCertainBuff(w.name + "_base");
            	buff.GetComponent<Buff>().RemoveBuff();
				Destroy(buff);
			}
        }
	}
}
