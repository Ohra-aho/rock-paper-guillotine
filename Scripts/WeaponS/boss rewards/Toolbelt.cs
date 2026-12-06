using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Toolbelt : MonoBehaviour
{
	int previous = 0;
	int previous_weapon = -1;
    void Awake() {
		GetComponent<BuffController>().buff_requirement = (Weapon w) => { return true; };
		GetComponent<BuffController>().endPhase = true;
		GetComponent<BuffController>().special = (Weapon w) => { GiveBuff(); };
	}

	public void GiveBuff()
	{
		List<Weapon> weapons = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerContoller>().GetWeapons();
		List<int> possibilities = new List<int>() {1,2,3};
		int index = Random.Range(0, weapons.Count);
		for(int i = 0; i < 3; i++)
		{
			if(index == previous) index = Random.Range(0, weapons.Count);
			else break;
		}
		previous_weapon = index;

		int x = AccountForMissingTypes(possibilities);

		if(x > 0)
		{
			GameObject existing_buff = weapons[index].GetCertainBuff(GetComponent<Weapon>().name+"_2");
			if(existing_buff != null)
			{
				switch(x)
				{
					case 1:
						existing_buff.GetComponent<Buff>().RemoveBuff();
						GivePoints();
						break;
					case 2:
						existing_buff.GetComponent<Buff>().timer = 2;
						DamageBuff(existing_buff.GetComponent<Buff>());
						break;
					case 3:
						existing_buff.GetComponent<Buff>().timer = 2;
						ArmorBuff(existing_buff.GetComponent<Buff>());
						break;
				}
			}
			else
			{
				Buff new_buff = Instantiate(GetComponent<BuffController>().buff, weapons[index].transform).GetComponent<Buff>();
				new_buff.id = GetComponent<Weapon>().name+"_2";
				new_buff.temporary = true;
				new_buff.timer = 2;
				switch(x)
				{
					case 1:
						GivePoints();
						break;
					case 2:
						DamageBuff(new_buff);
						break;
					case 3:
						ArmorBuff(new_buff);
						break;
				}
			}	
		}
	}

	private void DamageBuff(Buff new_buff)
	{
		Debug.Log("Damage buff");
		new_buff.damage_buff = AmountOf(MainController.Choise.sakset);
		new_buff.armor_buff = 0;
		new_buff.reminder = "+"+new_buff.damage_buff+" damage";
		new_buff.visible_buff = true;
		new_buff.AddBuff();	
	}

	private void ArmorBuff(Buff new_buff)
	{
		Debug.Log("Armor buff");
		new_buff.armor_buff = AmountOf(MainController.Choise.paperi);
		new_buff.damage_buff = 0;
		new_buff.reminder = "+"+new_buff.armor_buff+" armor";
		new_buff.visible_buff = true;
		new_buff.AddBuff();	
	}

	private void GivePoints()
	{
		List<Weapon> weapons =  GetComponent<Weapon>().player_owner.GetWeapons();
		List<Weapon> possible_weapons = new List<Weapon>();
		for(int i = 0; i < weapons.Count; i++)
		{
			if(weapons[i].GetComponent<Stacking>())
			{
				possible_weapons.Add(weapons[i]);
			}
		}
		int index = Random.Range(0, possible_weapons.Count);
		if(possible_weapons.Count > 0)
		{
			possible_weapons[index].GetComponent<Stacking>().IncreaseStacks(AmountOf(MainController.Choise.kivi));
		}
	}

	private int AmountOf(MainController.Choise type)
	{
		List<Weapon> weapons = GetComponent<Weapon>().player_owner.GetWeapons();
		int amount = 0;
		for(int i = 0; i < weapons.Count; i++)
			if(weapons[i].type == type)
				amount++;
			
		return amount;
	}

	private int AccountForMissingTypes(List<int> possibilites)
	{
		if(AmountOf(MainController.Choise.kivi) == 0 || !CheckForPointWeapons()) possibilites.Remove(1);
		if(AmountOf(MainController.Choise.sakset) == 0) possibilites.Remove(2);
		if(AmountOf(MainController.Choise.paperi) == 0) possibilites.Remove(3); 
		int x = 0;

		if(possibilites.Count > 1)
		{
			x = possibilites[Random.Range(0, possibilites.Count)];

			for(int i = 0; i < 2; i++)
			{
				if(x == previous) x = possibilites[Random.Range(0, possibilites.Count)];
				else break;
			}
			previous = x;			
		} else if(possibilites.Count == 1)
		{
			x = possibilites[0];
		}
		return x;
	}

	private bool CheckForPointWeapons()
	{
		List<Weapon> weapons =  GetComponent<Weapon>().player_owner.GetWeapons();
		for(int i = 0; i < weapons.Count; i++)
			if(weapons[i].GetComponent<Stacking>())
				return true;
			
		return false;
	}
}
