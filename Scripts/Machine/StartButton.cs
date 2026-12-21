using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    [SerializeField] Sprite active;
    [SerializeField] Sprite inactive;

    public GameObject machine;
    public GameObject player;

    public GameObject story_event_holder;

    public bool isActive;

    public bool deactivated; //If start button needs to be deactivated individually

	public Sprite museum_1;
	public Sprite museum_2;
	private bool museum = false;

    MainController MC;
    PlayerWheelHolder PWH;

    BarkController BC;

	public bool end;

    private string[] forfeit_barks =
    {
        "Suit yourself.",
        "Oh... Sorry about that.",
        "Pathetic",
        "What's the rush? 5",
        "If you insist.",
        "Won't even go down fighting?",
        "Pity. 4",
        "Have peace. 1",
        "Why give up? 5",
        "Going already?",
        "Can't even have fun with you people."
    };
    private string executioner_forfeit = "See you soon.";

    bool empty_regard = false; //To prevent constant barking
    int emtpy_regard_counter = 3; //Amount of fights man waits to bark at empty wheel again
    private string[] lacking_gear_barks =
    {
        "Are you seeking a challenge or are you just dumb?",
        "I think this will be interesting",
        "I don't get what you are going for, but surprise me.",
        "You still have empty bolts. You have a plan?",
        "Is this too easy for you? You have to handicap yourself?"
    };

    bool loadout_commented = false;
    List<string> previous_loadout = new List<string>();


    private void Awake()
    {
        MC = GameObject.Find("EventSystem").GetComponent<MainController>();
        PWH = GameObject.Find("PlayerWheelHolder").GetComponent<PlayerWheelHolder>();
        BC = GameObject.Find("BarkHolder").GetComponent<BarkController>();
    }

    private void Update()
    {
        FindEncounter();
    }

	public void ChangeToMuseum()
	{
		museum = true;
		GetComponent<SpriteRenderer>().sprite = museum_1;	
	}

    public void FindEncounter()
    {
        if(MC.CompareState(MainController.State.idle))
        {
            bool found = false;
            for (int i = 0; i < story_event_holder.transform.childCount; i++)
            {
                if (!story_event_holder.transform.GetChild(i).GetComponent<Encounter>())
                {
                    found = false;
                }
                else
                {
                    found = true;
                    break;
                }
            }
            GetComponent<NonUIButton>().interactable = found;

        } else if(MC.CompareState(MainController.State.in_battle))
        {
            GetComponent<NonUIButton>().interactable = true;
        } else
        {
            GetComponent<NonUIButton>().interactable = false;
        }
		if(end)
		{
            GetComponent<NonUIButton>().interactable = true;
		}

    }

    public void Activate()
    {
		if(end)
		{
			MC.game_state = MainController.State.dead;
	        MC.GetComponent<StoryController>().playthroughts++;
			PlayAudio();
            
			if(!museum) GetComponent<SpriteRenderer>().sprite = active;
			else GetComponent<SpriteRenderer>().sprite = museum_2;

			GameObject.Find("The Q").GetComponent<Test>().PlayAnimation("Lose");
		}
        else if(GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerContoller>().HB.GiveCurrentHealth() > 0 && GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerContoller>().GetWeapons().Count > 0)
        {
			PlayAudio();
            MC.victory = false;
            GameObject.Find("ChoisePanel").GetComponent<PlayerContoller>().defeat = false;
            GameObject ec = GameObject.Find("EnemyHolder");
            ec.GetComponent<EnemyController>().victory = false;


            if(!museum) GetComponent<SpriteRenderer>().sprite = active;
			else GetComponent<SpriteRenderer>().sprite = museum_2;

            machine.GetComponent<Test>().PlayAnimation("CloseMachine");
            isActive = true;
			
            DisableAchievements();
            //MC.GetComponent<RLController>().ActivateChosen();

			GameObject.Find("ChoisePanel").GetComponent<PlayerContoller>().HB.TrueReconstructTwo();
            GameObject.Find("ChoisePanel").GetComponent<PlayerContoller>().HB.PowerHealthBarUp();
            machine.GetComponent<Machine>().round_started = true;

            //Achievement aids
            SetHPForSlow();
            PWH.AdvanceExperimentor();
            MC.GetComponent<RLController>().CheckForExperimentor();

            DisplayEmptyGearBark();

			MC.GetComponent<StoryController>().achievements_picked = true;

			//Control music
			GameObject.Find("Music").GetComponent<MusicController>().StartNextRegion();
			/*MusicController battle_music = GameObject.Find("combat music").GetComponent<MusicController>();
			MusicController idle_music = GameObject.Find("idle music").GetComponent<MusicController>();
			battle_music.SelectClip();
			idle_music.SelectClip();*/

        } 
    }

    public void Deactivate()
    {
		if(!GameObject.Find("EnemyHolder").GetComponent<EnemyController>().transform.GetChild(0).gameObject.name.Contains("the dummy"))
		{
			MC.GetComponent<RLController>().CheckForMartyr();
			DisplayForfeitBark(!MC.GetComponent<StoryCheckList>().first_forfeit);
			if(!museum) GetComponent<SpriteRenderer>().sprite = inactive;
			else GetComponent<SpriteRenderer>().sprite = museum_1;
			
			machine.GetComponent<Test>().PlayAnimation("OpenMachine");
			GameObject.Find("ChoisePanel").GetComponent<PlayerContoller>().HB.PowerHealthBarDown();
			GameObject.Find("EnemyHolder").GetComponent<EnemyController>().HB.PowerHealthBarDown();
			GameObject.Find("EventSystem").GetComponent<MainController>().GiveUp();
			isActive = false;	
		}
    }

    private void DisableAchievements()
    {
		MC.GetComponent<RLController>().game_started = true;
    }

    public void EndRound()
    {
        if(!museum) GetComponent<SpriteRenderer>().sprite = inactive;
		else GetComponent<SpriteRenderer>().sprite = museum_1;
        machine.GetComponent<Test>().PlayAnimation("OpenMachine");
        GameObject.Find("ChoisePanel").GetComponent<PlayerContoller>().HB.PowerHealthBarDown();
        GameObject.Find("EnemyHolder").GetComponent<EnemyController>().HB.PowerHealthBarDown();
        GameObject.Find("PlayerWheelHolder").GetComponent<NonUIButton>().individual_interactable = true;
        isActive = false;
    }

    public void press() 
    { 
        if(!isActive)
        {
            CheckPlayerStatus();
        } else
        {
            Deactivate();
        }
    }

    public void CheckPlayerStatus()
    {
        MainController MC = GameObject.FindGameObjectWithTag("GameController").GetComponent<MainController>();
        bool dead = player.transform.GetChild(2).GetComponent<HealthBar>().CheckIfDead();
        if (dead)
        {
            MC.SetNewState(MainController.State.dead);
            GameObject.Find("The Q").GetComponent<CameraNQuilliotine>().PlayDeathAnimation();
        }
        else
        {
            Activate();
        }
    }

    private int LastIndex()
    {
        int index = transform.childCount - 1;
        if (index < 0) index = 0;
        return index;
    }

    public void PlayAudio()
    {
        if (isActive) transform.GetChild(LastIndex()).GetChild(1).GetComponent<AudioPlayer>().PlayClip();
        else transform.GetChild(LastIndex()).GetChild(0).GetComponent<AudioPlayer>().PlayClip();
    }

    //Barking

    private void DisplayForfeitBark(bool first)
    {
        GameObject bark_holder = GameObject.Find("BarkHolder");

        if (first)
        {
            MC.GetComponent<StoryCheckList>().first_forfeit = true;
            bark_holder.GetComponent<BarkController>().ActivateInstantBark("Oh... I propably should have warned you. 3");
        } else if(!MC.GetComponent<StoryController>().executioner)
        {
            int index = Random.Range(0, forfeit_barks.Length);
            string bark = forfeit_barks[index];

            bark_holder.GetComponent<BarkController>().ActivateInstantBark(bark);
        } else
        {
            bark_holder.GetComponent<BarkController>().ActivateExecutionerBark(executioner_forfeit);
        }
    }

    private void DisplayEmptyGearBark()
    {
        List<Weapon> weapons = player.transform.GetChild(1).GetComponent<PlayerContoller>().GetWeapons();
        int weapon_slots = player.transform.GetChild(1).GetComponent<PlayerContoller>().WheelHolder.transform.GetChild(0).childCount - 1;

        if (weapons.Count < weapon_slots && GameObject.FindGameObjectWithTag("RI").transform.childCount >= weapon_slots)
        {
            if (!empty_regard)
            {
                GameObject bark_holder = GameObject.Find("BarkHolder");
                int index = Random.Range(0, lacking_gear_barks.Length);
                string bark = lacking_gear_barks[index];

                bark_holder.GetComponent<BarkController>().ActivateInstantBark(bark);
                empty_regard = true;
            }
            else
            {
                emtpy_regard_counter--;
                if (emtpy_regard_counter <= 0)
                {
                    empty_regard = false;
                    emtpy_regard_counter = 3;
                }
            }
        }
    }

    private bool HasWeapon(string name)
    {
        List<Weapon> weapons = player.transform.GetChild(1).GetComponent<PlayerContoller>().GetWeapons();
        bool found = false;

        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i].name == name)
            {
                found = true;
            }
        }
        return found;
    }

    private bool FullWheel()
    {
        int amount = player.transform.GetChild(1).GetComponent<PlayerContoller>().GetWeapons().Count;
        int weapon_slots = player.transform.GetChild(1).GetComponent<PlayerContoller>().WheelHolder.transform.GetChild(0).childCount - 1;
        return amount == weapon_slots;
    }

    private bool LoadoutCommentChance()
    {
        List<Weapon> weapons = player.transform.GetChild(1).GetComponent<PlayerContoller>().GetWeapons();
        bool new_loadout = false;

        //Check if new loadout
        if(previous_loadout.Count > 0)
        {
            for(int i = 0; i < weapons.Count; i++)
            {
                int counter = 0;
                for(int j = 0; j < previous_loadout.Count; j++)
                {
                    if(previous_loadout[j] == weapons[i].name)
                    {
                        break;
                    } else
                    {
                        counter++;
                    }
                }
                if (counter == previous_loadout.Count) new_loadout = true;
                if (new_loadout) break;
            }
        } else
        {
            //Add first loadout
            for(int i = 0; i < weapons.Count; i++)
            {
                previous_loadout.Add(weapons[i].name);
            }
        }

        //Add new previous loadout
        if(new_loadout)
        {
            previous_loadout.Clear();
            for (int i = 0; i < weapons.Count; i++)
            {
                previous_loadout.Add(weapons[i].name);
            }
            loadout_commented = false;
        }

        if(!loadout_commented)
        {
            int chance = Random.Range(1, 2); //1, 3
            if(chance == 1)
            {
                loadout_commented = true;
                return true;
            }
        }
        return false;
    }

    private string GiveRandomComment(string[] array)
    {
        return array[Random.Range(0, array.Length)];
    }

    //Achievement aids

    private void SetHPForSlow()
    {
        GameObject.Find("EventSystem").GetComponent<RLController>().previous_health = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerContoller>().HB.GiveCurrentHealth();
    }

}
