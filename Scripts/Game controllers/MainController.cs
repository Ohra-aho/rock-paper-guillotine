using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainController : MonoBehaviour
{
    [HideInInspector] public bool first;

    [HideInInspector] public bool? won;
    [HideInInspector] public bool victory = false;
    [HideInInspector] public bool endTriggered;
	[HideInInspector] public bool collector;
	[HideInInspector] public bool winner;

    public TableController TC;

    public Weapon playerChoise;
    public Weapon enemyChoise;

    public GameObject player;
    public GameObject enemy;

    public GameObject enemyHolder;

    public GameObject startButton;
    public GameObject rewardmenuHolder;
    public GameObject rewardMenu;
    public GameObject rewardMenu2;
    public GameObject rewardMenu3;
    public GameObject rewardMenu4;


    public GameObject quilliotine;
    public GameObject story_event_holder;

    BarkController BC;

    [HideInInspector] public bool firstRewardMenu = false;

    public List<GameObject> playthroughts;

    public int reward_tier = 1;
    public bool rewards_disabled = false;

    public List<string> victory_barks;
    public GameObject victory_message;

    GameObject RI;

    private string[] executioner_loss = {
		"Well that's embarasing.",
		"End of the line, I suppose",
		"And that's the game."
    };


    //Achievement aids
    [HideInInspector] public bool first_turn = true;

    public enum Choise
    {
        kivi,
        paperi,
        sakset,
        voittamaton,
        useless
    }

	[Serializable]
    public enum State
    {
        any,
        in_battle,
        re_arming,
        transition,
        reward,
        idle,
        dialog,
        dead,
        stalling,
        pause,
		favourite_pick,
		all_pick

    }

    public State game_state = State.idle;

    private void Start()
    {
        BC = GameObject.Find("BarkHolder").GetComponent<BarkController>();
        RI = GameObject.FindGameObjectWithTag("RI");

		GetComponent<SaveHub>().LoadAll();

        GetComponent<StoryController>().Inisiate();
        if (GetComponent<StoryCheckList>().executioner_dead) ResetImportantGameObjects();
    }

    private void Update()
    {
        GetComponent<StoryController>().InvokeNextEvent();
    }

    public void ResetImportantGameObjects()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        enemy = GameObject.Find("EnemyHolder");

        enemyHolder = GameObject.Find("EnemyHolder");

        startButton = GameObject.Find("StartButton");
        rewardmenuHolder = GameObject.Find("RopeHolder");

        quilliotine = GameObject.Find("The Q");
    }

    public void SetNewState(State new_state)
    {
        if(game_state != State.dead)
        {
            game_state = new_state;
        }
    }

    public bool CompareState(State state)
    {
        return game_state == state;
    }

    public void CompareChoises()
    {
        SetWeaponOpponents();
        switch(playerChoise.GiveEffectiveType())
        {
            case Choise.kivi:
                switch(enemyChoise.GiveEffectiveType())
                {
                    case Choise.kivi: won = ChechDrawWinners(playerChoise, enemyChoise); break;
                    case Choise.paperi: won = false; break;
                    case Choise.sakset: won = true; break;
                    case Choise.useless: won = true; break;
                    case Choise.voittamaton: won = false; break;
                }
                break;
            case Choise.paperi:
                switch (enemyChoise.GiveEffectiveType())
                {
                    case Choise.kivi: won = true; break;
                    case Choise.paperi: won = ChechDrawWinners(playerChoise, enemyChoise); break;
                    case Choise.sakset: won = false; break;
                    case Choise.useless: won = true; break;
                    case Choise.voittamaton: won = false; break;
                }
                break;
            case Choise.sakset:
                switch (enemyChoise.GiveEffectiveType())
                {
                    case Choise.kivi: won = false; break;
                    case Choise.paperi: won = true; break;
                    case Choise.sakset: won = ChechDrawWinners(playerChoise, enemyChoise); break;
                    case Choise.useless: won = true; break;
                    case Choise.voittamaton: won = false; break;
                }
                break;
            case Choise.voittamaton:
                if(enemyChoise.GiveEffectiveType() != Choise.voittamaton)
                {
                    won = true;
                } else
                {
                    won = ChechDrawWinners(playerChoise, enemyChoise);
                }
                break;
            case Choise.useless:
                if (enemyChoise.GiveEffectiveType() != Choise.useless)
                {
					if(enemyChoise.GiveEffectiveType() == Choise.voittamaton && playerChoise.name == "Promise")
					{
						won = true;
					} else
					{
                    	won = false;
					}	
                }
                else
                {
                    won = ChechDrawWinners(playerChoise, enemyChoise);
                }
                break;
        }
    }

    private void SetWeaponOpponents()
    {
        enemyChoise.opponent = playerChoise;
        playerChoise.opponent = enemyChoise;
    }

    public void Resolve()
    {
        TC = GameObject.FindGameObjectWithTag("Table").GetComponent<TableController>();
        CompareChoises();
        TC.ClearDisplay();
        TC.CallDisplay(won);
    }

    private bool? ChechDrawWinners(Weapon player, Weapon enemy)
    {
        if((player.draw_winner && enemy.draw_winner) || (!player.draw_winner && !enemy.draw_winner))
        {
            return null;
        }
        else if(player.draw_winner)
        {
            return true;
        }
        else if(enemy.draw_winner)
        {
            return false;
        }
        return null;
    }


    public void DisableObject(GameObject it)
    {
        it.SetActive(false);
    }

    public void EnableObject(GameObject it)
    {
        it.SetActive(true);
    }

    public void ResetPlayer()
    {
        player.GetComponent<PlayerContoller>().RecoverAllHealth();
    }

    public void EndGame()
    {
        SetNewState(State.dead);
        GetComponent<StoryController>().playthroughts++;
        if(GetComponent<StoryController>().executioner)
        {
            GameObject.Find("BarkHolder").GetComponent<BarkController>().ActivateExecutionerBark(executioner_loss[reward_tier-1]);
        }
        EndRound();
    }

    public void EndRound()
    {
		Debug.Log("End round");
        first_turn = true;
        EnableObject(startButton);
        startButton.GetComponent<StartButton>().EndRound();

        if (game_state != State.dead)
        {
            GameObject.Find("Story Event Holder").transform.GetChild(0).GetComponent<StoryEvent>().Procceed();
			SetNewState(State.reward);
			player.GetComponent<PlayerContoller>().HideBuffing();
			player.GetComponent<PlayerContoller>().HB.RemoveTemporaryHealth(0);
        }

		List<Weapon> equipped = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerContoller>().GetWeapons();
		List<GameObject> enemy_weapons = GameObject.Find("EnemyHolder").GetComponent<EnemyController>().weapons;

		if(game_state != State.dead && playerChoise != null) playerChoise.victory.Invoke();

		for(int i = 0; i < equipped.Count; i++)
		{
			equipped[i].GetComponent<Weapon>().end_of_fight.Invoke();
		}

		for(int i = 0; i < enemy_weapons.Count; i++)
		{
			enemy_weapons[i].GetComponent<Weapon>().end_of_fight.Invoke();
		}

        for(int i = 0; i < RI.transform.childCount; i++)
        {
            GameObject weapon = RI.transform.GetChild(i).gameObject;
			if(weapon.GetComponent<Weapon>())
			{
				for (int j = weapon.transform.childCount-1; j >= 0; j--)
				{
					if(weapon.transform.GetChild(j).GetComponent<Buff>().temporary || weapon.transform.GetChild(j).GetComponent<Buff>().timer > 0)
					{
						weapon.transform.GetChild(j).GetComponent<Buff>().RemoveBuff();
						Destroy(weapon.transform.GetChild(j).gameObject);
					}
				}	
			}
        }

		for(int i = 0; i < GetComponent<RLController>().chosen_buffs.Count; i++)
		{
			if(GetComponent<RLController>().chosen_buffs[i].GetComponent<Madman>())
			{
				GetComponent<RLController>().chosen_buffs[i].GetComponent<Madman>().RemoveBuff();
			}
		}
    }

    public void GiveUp()
    {
        TC = GameObject.FindGameObjectWithTag("Table").GetComponent<TableController>();
        TC.ClearDisplay();
        EndGame();
    }

    public void Loose()
    {
        TC = GameObject.FindGameObjectWithTag("Table").GetComponent<TableController>();
        TC.ClearDisplay();
        EndGame();
    }

    public void Win(bool boss)
    {
		GetComponent<RLController>().martyr_counter++;
        victory = true;
        if (!GetComponent<StoryCheckList>().first_victory) GetComponent<StoryCheckList>().first_victory = true;
        //Achievement victory effects
        GetComponent<RLController>().ActivateWinEffects();

        TC = GameObject.FindGameObjectWithTag("Table").GetComponent<TableController>();
        TC.ClearDisplay();
        EndRound();
		GameObject death_bark = GameObject.Find("Death Barks(Clone)");
        if(death_bark != null) death_bark.GetComponent<DeathBark>().IncreaseRounds();

		if(boss)
		{
			MusicController music = GameObject.Find("Music").GetComponent<MusicController>();
			music.region++;
			music.BossVictory();
		} else
		{
			MusicController music = GameObject.Find("Music").GetComponent<MusicController>();
			music.FirstRegionVictory();
		}

        //Achievement checks
        GetComponent<RLController>().CheckForMadman();		
        GetComponent<RLController>().CheckForRiskTaker();
        GetComponent<RLController>().CheckForPlotter();
        GetComponent<RLController>().CheckForSurvivor();
		GetComponent<RLController>().CheckForHoarder();
        GetComponent<RLController>().unyielding_counter = 0;
        GameObject.Find("Reward reroll").GetComponent<RewardReroll>().used = false;

        if(
            !story_event_holder.transform.GetChild(0).GetComponent<Encounter>().last && 
            !player.GetComponent<PlayerContoller>().HB.dead && 
            !rewards_disabled
            )
		{
			SpawnRewardMenu(boss);
		} 

        //Barks
        DisplayVictoryBark();
    }

    

    public void DisplayConsequenses(bool? result)
    {
        switch (result)
        {
            case true:
                enemyChoise.lose.Invoke();
                playerChoise.win.Invoke();
                playerChoise.DealDamage(enemyChoise);
                break;
            case false:
                enemyChoise.win.Invoke();
                playerChoise.lose.Invoke();
                enemyChoise.DealDamage(playerChoise);
                break;
            case null:
                enemyChoise.HandleDraw();
                playerChoise.HandleDraw();
                break;
        }
    }

    public void SpawnRewardMenu(bool boss)
    {
		if(!boss)
		{
			if(!collector && !winner)
			{
				Instantiate(rewardMenu, rewardmenuHolder.transform);
			} else if(collector && winner)
			{
				Instantiate(rewardMenu3, rewardmenuHolder.transform);
			} else if(collector || winner)
			{
				Instantiate(rewardMenu2, rewardmenuHolder.transform);
			}	
		} else
		{
			Instantiate(rewardMenu4, rewardmenuHolder.transform);
		}
    }


    //Barking

    public string GiveRandomBark(List<string> barks)
    {
        int index = UnityEngine.Random.Range(0, barks.Count);
        return barks[index];
    }

    public void DisplayVictoryBark()
    {
        if(victory_message != null)
        {
            Instantiate(victory_message, story_event_holder.transform);
        }
        else if(victory_barks.Count > 0)
        {
            int chance = UnityEngine.Random.Range(1, 5); //1, 4
            if (chance == 1)
            {
                BC.ActivateInstantBark(GiveRandomBark(victory_barks));
            }
        }
    }
}
