using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RLController : MonoBehaviour
{
    public List<string> achievements = new List<string>();
	[HideInInspector] public Dictionary<string, int> ascended_weapons = new Dictionary<string, int>();
    public int picks = 0;

    GameObject background;

    public List<GameObject> chosen_buffs = new List<GameObject>();

    PlayerContoller player;
    GameObject RI;
    GameObject wheel_holder;
    MainController MC;

    [HideInInspector] public bool activated = false;

    //Counters
    int slow_counter = 0;
    int survivor_counter = 0;
    public int unyielding_counter = 0;
	public int martyr_counter = 0;
	int plotter_counter = 0;
    [HideInInspector] public int previous_health = 0;
    [HideInInspector] public int bosses_killed = 0;
    public int hoard_counter = 0;
	public int tough_counter = 0;

    public GameObject bark;

	public bool slaughterer = false;

	private bool achievement_unlocked = false;

	[HideInInspector] public bool achievements_active = false;
	[HideInInspector] public bool game_started = false;

	public GameObject achivementemt_counter;

    public void Insiate(StoryData data)
    {
        if (data != null)
        {
            achievements.AddRange(data.achievements);
            picks = data.picks;
			for(int i = 0; i < data.ascended_1.Length; i++)
			{
				ascended_weapons.Add(data.ascended_1[i], data.ascended_2[i]);
			}
        } else
		{
			achievements = new List<string>();
		}

        background = GameObject.Find("main screen background");

		player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerContoller>();
        RI = GameObject.FindGameObjectWithTag("RI");
        wheel_holder = GameObject.Find("PlayerWheelHolder");
        MC = GameObject.FindGameObjectWithTag("GameController").GetComponent<MainController>();
		
		if(picks > 0 && GetComponent<StoryController>().picked_achievements.Count == 0 && achievements.Count > 0)
		{
			achivementemt_counter.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = new Color(1,1,1,1);
			achivementemt_counter.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Chosen memories: 0/"+picks;
		} else
		{
			achivementemt_counter.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = new Color(1,1,1,0);
		}

        ActivateAchievements();
		//RemoveMartyrWeapons();
		ActivateLoadedBuffs();
    }

	public void DisplayChosenMemories()
	{
		achivementemt_counter.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Chosen memories: "+ chosen_buffs.Count +"/"+picks;
	}

	public void HideAchievementCounter()
	{
		achivementemt_counter.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = new Color(1,1,1,0);
	}

    public void ApplyBuffs()
    {
        for(int i = 0; i < chosen_buffs.Count; i++)
        {
            if(chosen_buffs[i].GetComponent<RLReward>().buffing != null)
            {
                chosen_buffs[i].GetComponent<RLReward>().buffing.Invoke();
            }
        }
    }

	public void ActivateLoadedBuffs()
	{
		for(int i = 0; i < GetComponent<StoryController>().picked_achievements.Count; i++)
        {
            switch(GetComponent<StoryController>().picked_achievements[i])
            {
                case "Tough": LoadBuff(background.transform.GetChild(0).GetComponent<RLReward>()); break;
                case "Collector": LoadBuff(background.transform.GetChild(1).GetComponent<RLReward>()); break;
                case "Slaughterer": LoadBuff(background.transform.GetChild(2).GetComponent<RLReward>()); break;
                case "Slow": LoadBuff(background.transform.GetChild(3).GetComponent<RLReward>()); break;
                case "Experimentor": LoadBuff(background.transform.GetChild(4).GetComponent<RLReward>()); break;
                case "Madman": LoadBuff(background.transform.GetChild(5).GetComponent<RLReward>()); break;
                case "Martyr": LoadBuff(background.transform.GetChild(6).GetComponent<RLReward>());  break;
                case "Risk taker": LoadBuff(background.transform.GetChild(7).GetComponent<RLReward>());  break;
                case "Neurotic": LoadBuff(background.transform.GetChild(8).GetComponent<RLReward>());  break;
                case "Plotter": LoadBuff(background.transform.GetChild(9).GetComponent<RLReward>());  break;
                case "Survivor": LoadBuff(background.transform.GetChild(10).GetComponent<RLReward>());  break;
                case "Relentless": LoadBuff(background.transform.GetChild(11).GetComponent<RLReward>());  break;
                case "Unyielding": LoadBuff(background.transform.GetChild(12).GetComponent<RLReward>());  break;
                case "Picky": LoadBuff(background.transform.GetChild(13).GetComponent<RLReward>());  break;
                case "Hoarder": LoadBuff(background.transform.GetChild(14).GetComponent<RLReward>());  break;
				case "Winner": LoadBuff(background.transform.GetChild(15).GetComponent<RLReward>());  break;
			}
		}
	}

	private void LoadBuff(RLReward rlr)
	{
		rlr.Load();
	}

    public void ActivateAchievements()
    {
		achievements_active = !GetComponent<StoryController>().achievements_picked;
        for(int i = 0; i < achievements.Count; i++)
        {
            switch(achievements[i])
            {
                case "Tough": background.transform.GetChild(0).gameObject.SetActive(true); break;
                case "Collector": background.transform.GetChild(1).gameObject.SetActive(true); break;
                case "Slaughterer": background.transform.GetChild(2).gameObject.SetActive(true); break;
                case "Slow": background.transform.GetChild(3).gameObject.SetActive(true); break;
                case "Experimentor": background.transform.GetChild(4).gameObject.SetActive(true); break;
                case "Madman": background.transform.GetChild(5).gameObject.SetActive(true); break;
                case "Martyr": background.transform.GetChild(6).gameObject.SetActive(true); break;
                case "Risk taker": background.transform.GetChild(7).gameObject.SetActive(true); break;
                case "Neurotic": background.transform.GetChild(8).gameObject.SetActive(true); break;
                case "Plotter": background.transform.GetChild(9).gameObject.SetActive(true); break;
                case "Survivor": background.transform.GetChild(10).gameObject.SetActive(true); break;
                case "Relentless": background.transform.GetChild(11).gameObject.SetActive(true); break;
                case "Unyielding": background.transform.GetChild(12).gameObject.SetActive(true); break;
                case "Picky": background.transform.GetChild(13).gameObject.SetActive(true); break;
                case "Hoarder": background.transform.GetChild(14).gameObject.SetActive(true); break;
				case "Winner": background.transform.GetChild(15).gameObject.SetActive(true); break;
				default:
					/*char type = achievements[i][0];
					string path = "weapons/";
					switch(type)
					{
						case 'k': path += "Kivi";  break;
						case 'p': path += "paperi";  break;
						case 's': path += "sakset";  break;
						case 'v': path += "voittamaton";  break;
						case 'h': path += "hyödytön";  break;
					}
					Debug.Log(path + "/" + achievements[i].Substring(1, achievements[i].Length-1));
					GameObject weapon = Resources.Load<GameObject>(path + "/" + achievements[i].Substring(1, achievements[i].Length-1));
					if(weapon != null)
					{
						GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().items.Add(weapon);	
					}*/
					break;
            }
        }
    }

	public void GetMartyrWeapon()
	{
		for(int i = 0; i < achievements.Count; i++)
        {
            switch(achievements[i])
            {
                case "Tough": break;
                case "Collector": break;
                case "Slaughterer": break;
                case "Slow": break;
                case "Experimentor": break;
                case "Madman": break;
                case "Martyr": break;
                case "Risk taker": break;
                case "Neurotic": break;
                case "Plotter": break;
                case "Survivor": break;
                case "Relentless": break;
                case "Unyielding": break;
                case "Picky": break;
                case "Hoarder": break;
				case "Winner": break;
				default:
					char type = achievements[i][0];
					string path = "weapons/";
					switch(type)
					{
						case 'k': path += "Kivi";  break;
						case 'p': path += "paperi";  break;
						case 's': path += "sakset";  break;
						case 'v': path += "voittamaton";  break;
						case 'h': path += "hyödytön";  break;
					}
					//Debug.Log(path + "/" + achievements[i].Substring(1, achievements[i].Length-1));
					GameObject weapon = Resources.Load<GameObject>(path + "/" + achievements[i].Substring(1, achievements[i].Length-1));
					if(weapon != null)
					{
						GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>().items.Add(weapon);	
					}
					break;
            }
        }
	}

	public void RemoveMartyrWeapons()
	{
		bool found = false;
		for (int i = 0; i < achievements.Count; i++)
		{
			switch(achievements[i])
            {
                case "Tough": break;
                case "Collector": break;
                case "Slaughterer": break;
                case "Slow": break;
                case "Experimentor": break;
                case "Madman": break;
                case "Martyr": break;
                case "Risk taker": break;
                case "Neurotic": break;
                case "Plotter": break;
                case "Survivor": break;
                case "Relentless": break;
                case "Unyielding": break;
                case "Picky": break;
                case "Hoarder": break;
				default:
					achievements.RemoveAt(i);
					found = true;
					break;
            }
			if(found) break;
		}
	}

    public void ActivateWinEffects()
    {
        for(int i = 0; i < chosen_buffs.Count; i++)
        {
            if(chosen_buffs[i].GetComponent<RLReward>().victory_effect != null)
            {
                chosen_buffs[i].GetComponent<RLReward>().victory_effect.Invoke();
            }
        }   
    }

    public void Bark(string script)
    {
		if(GetComponent<MainController>().game_state != MainController.State.dead)
		{
			GameObject bark_holder = GameObject.Find("BarkHolder");
        	bark_holder.GetComponent<BarkController>().ActivateInstantBark(script);	
		}
    }


    //Take damage 10 times during a single game.
    //+2 HP
    public void CHeckForTough()
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Tough"))
			{
				tough_counter++;
				if (tough_counter >= 10)
				{
					AddAchievement("Tough");
					Bark("You have taken a ton of damage during the game, but you are still standing. You are a tough one.");
					achievement_unlocked = true;
				}
			}	
		}
    }

    //If you have 15 weapons
    //Have an additional reward to choose from after each fight.
    public void CheckCollector()
    {
        if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Collector"))
			{
				if (RI.transform.childCount >= 12)
				{
					AddAchievement("Collector");
					Bark("You have amassed a sizable collection of weapons. How many you plan to use? 7");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Deal 5 or more damage during a single round
    //+1 damage to all weapons but -2 to HP
    public void CheckForSlautherer()
    {
        if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Slaughterer"))
			{
				AddAchievement("Slaughterer");
				Bark("That was a lot of damage. But can you pull that off again? 5");
				achievement_unlocked = true;
			}
		}
    }

    //Take damage on the first turn 4 times during a single game.
    //All weapons gain +2 to armor during the first round
    public void CheckForSlow()
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Slow"))
			{
				slow_counter++;
				Debug.Log(slow_counter);
				if (slow_counter >= 4)
				{
					AddAchievement("Slow");
					Bark("That's the fourth time you have taken hit right away. Unlucky I guess. 17");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Use 13 different weapons during a single game
    //Your starting weapons are selected at random from small selection
    public void CheckForExperimentor()
    {
        if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Experimentor"))
			{
				if (wheel_holder.GetComponent<PlayerWheelHolder>().used_weapons.Count >= 13)
				{
					AddAchievement("Experimentor");
					Bark("You have been using a lot of different weapons. I like your style. 16");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Win a fight with at least 2 "useless" weapons equipped
    //+1 HP for each "useless" equipped
    public void CheckForMadman()
    {
        if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Madman"))
			{
				int amount = 0;
				for(int i = 0; i < wheel_holder.transform.GetChild(0).transform.childCount-1; i++)
				{
					if(wheel_holder.transform.GetChild(0).GetChild(i).GetChild(0).GetComponent<WeaponSprite>().weapon != null)
					{
						if (wheel_holder.transform.GetChild(0).GetChild(i).GetChild(0).GetComponent<WeaponSprite>().weapon.GetComponent<Weapon>().type == MainController.Choise.useless)
						{
							amount++;
						}
					}
				}
				if(amount >= 2)
				{
					AddAchievement("Madman");
					Bark("You are one of the few who actually makes use of those \"useless\" weapons. Or maybe you just like losing. 17");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Give up after defeating at least 5 enemies.
    //If you give up, the next person gets one of your equipped weapons.
    public void CheckForMartyr()
    {
        if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Martyr"))
			{
				if(martyr_counter >= 5)
				{
					AddAchievement("Martyr");
					achievement_unlocked = true;
				}
			}
		}
		for(int i = 0; i < chosen_buffs.Count; i++)
		{
			if(chosen_buffs[i].GetComponent<Traditionalist>())
			{
				chosen_buffs[i].GetComponent<Traditionalist>().Chosen();
				break;
			}
		}
    }

    //Win a fight with no weapons left equipped
    //Self destructing weapons can be used twice
    public void CheckForRiskTaker()
    {
        if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Risk taker"))
			{
				int amount = 0;
				GameObject wheel = wheel_holder.transform.GetChild(0).gameObject;
				for (int i = 0; i < wheel.transform.childCount - 1; i++)
				{
					GameObject weapon = wheel.transform.GetChild(i).GetChild(0).GetComponent<WeaponSprite>().weapon;
					if (weapon != null)
					{
						if(weapon.GetComponent<SelfDestruct>())
						{
							if(!weapon.GetComponent<SelfDestruct>().destroyed)
							{
								amount++;
								break;
							}
						} else {
							amount++;
							break;
						}
					}
				}
				if(amount == 0)
				{
					AddAchievement("Risk taker");
					Bark("Well that's beautiful. One more turn and it would have been over. Just beautiful. 15");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Own 3 rocks, 3 sicssors and 3 papers
    //You get always 1 scissors, 1 paper and 1 rock as a reward
    public void CheckForNeurotic()
    {
        int rocks = 0;
        int papers = 0;
        int scissors = 0;
        if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Neurotic"))
			{
				for(int i = 0; i < RI.transform.childCount; i++)
				{
					switch(RI.transform.GetChild(i).GetComponent<Weapon>().type)
					{
						case MainController.Choise.kivi: rocks++; break;
						case MainController.Choise.paperi: papers++; break;
						case MainController.Choise.sakset: scissors++; break;
					}
				}

				if(rocks == 3 && papers == 3 && scissors == 3)
				{
					AddAchievement("Neurotic");
					Bark("Perfectly balanced selection I guess. But can you select the correct combination? 5");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Win 4 fights with only effect damage dealing weapons equipped in a single game.
    //Effect damage pierces armor
    public void CheckForPlotter()
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Plotter"))
			{
				GameObject wheel = wheel_holder.transform.GetChild(0).gameObject;
				bool found = false;
				for(int i = 0; i < wheel.transform.childCount-1; i++)
				{
					if(wheel.transform.GetChild(i).GetChild(0).GetComponent<WeaponSprite>().weapon != null)
					{
						if (!wheel.transform.GetChild(i).GetChild(0).GetComponent<WeaponSprite>().weapon.GetComponent<EffectDamage>())
						{
							found = true;
							break;
						}
					}
				}
				if(!found) plotter_counter++;
				if(plotter_counter >= 4)
				{
					AddAchievement("Plotter");
					Bark("It seems you are prepared to deal damage no matter what. Seems to be working. 1");
					achievement_unlocked = true;
				}
			}	
		}
    }

    //Win 3 fights with 1 HP during a single game
    //Heal 1 after each win
    public void CheckForSurvivor()
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Survivor"))
			{
				if(player.HB.GiveCurrentHealth() == 1)
				{
					survivor_counter++;
				}
				if(survivor_counter == 3)
				{
					AddAchievement("Survivor");
					Bark("I have tought for few times, that this is the time you die, but no. Maybe fear sharpens your wit.");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Deal damage 5 times in a row.
    //At the start of each fight, deal 1 damage.
	int relentless_count = 0;
    public void CheckForRelentless(bool damage_taken)
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(damage_taken) relentless_count++;
			else relentless_count = 0;
			if(!achievements.Contains("Relentless"))
			{
				if (relentless_count >= 5)
				{
					AddAchievement("Relentless");
					Bark("You just keep on beating them up. 15");
					achievement_unlocked = true;
				}
			}
		}
    }

    //Heal 3 times during a single fight
    //Whenever you heal, all of your weapons gain +1 armor for one turn.
    public void CheckForUnyielding()
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Unyielding"))
			{
				unyielding_counter++;
				if(unyielding_counter == 3)
				{
					AddAchievement("Unyielding");
					Bark("You just go up and down like a yo-yo. Quit taking damage and you maybe don't need to heal so much. 16");
					achievement_unlocked = true;
				}
			}	
		}
    }

    //After the first boss, own 7 weapons you have never brought to a fight
    //You can reroll rewards ones per encounter
    public void CheckForPicky()
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Picky"))
			{
				int amount = 0;
				for(int i = 0; i < RI.transform.childCount; i++)
				{
					if(!RI.transform.GetChild(i).GetComponent<Weapon>().used_this_game)
					{
						amount++;
					}
				}
				if(amount >= 7)
				{
					AddAchievement("Picky");
					Bark("Maybe I shold disable the reward mechanism. You are not using the weapons you pick anyway. 16");
					achievement_unlocked = true;
				}
			}	
		}
    }

    //Win a fight with at least 10 points on your equipped weapons.
    //All weapons gain 2 points when you pick them.
    public void CheckForHoarder()
    {
		if(!achievement_unlocked && !GetComponent<StoryController>().museum_active)
		{
			if(!achievements.Contains("Hoarder"))
			{
				List<Weapon> weapons = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerContoller>().GetWeapons();
				for(int i = 0; i < weapons.Count; i++)
				{
					if(weapons[i].GetComponent<Stacking>())
					{
						hoard_counter += weapons[i].GetComponent<Stacking>().stacks;
					}
				}
				if(hoard_counter >= 10)
				{
					AddAchievement("Hoarder");
					Bark("You have collected quite a lot of points for your weapons. You just like seeing a number to go up don't you.");
					achievement_unlocked = true;
				}
				hoard_counter = 0;
			}	
		}
    }

    public void ActivateChosen()
    {
        if(!activated && !game_started)
        {
            for (int i = 0; i < chosen_buffs.Count; i++)
            {
				MC.GetComponent<StoryController>().picked_achievements.Add(chosen_buffs[i].GetComponent<RLReward>().name);
                chosen_buffs[i].GetComponent<RLReward>().activate.Invoke();
            }
            activated = true;
        }
    }

    public void AddAchievement(string name)
    {
        if(!achievements.Contains(name))
        {
            achievements.Add(name);
        }
    }
}
