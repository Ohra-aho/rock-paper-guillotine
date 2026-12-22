using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Machine : MonoBehaviour
{
    public GameObject rightSide;
    public GameObject leftSide;

    public GameObject startButton;
    public GameObject playerWheelHolder;
    public GameObject enemyWheelHolder;
    public GameObject StoryEventHolder;
    public GameObject Guilliotine;
    public GameObject MC;

    public GameObject player;

	public GameObject weapon_rack;

    public bool choise_panel_active = true;

    public List<GameObject> sparks;

    public bool round_started = false;

    //Look some time if there is better way
    bool reverse = false;

	public MusicController music_controller;

    public void FirstTurn()
    {
        if(round_started)
        {
            round_started = false;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            GameObject enemy = GameObject.FindGameObjectWithTag("EnemyHolder");
            player.GetComponent<PlayerContoller>().ActivateFirstTurnEffects();
            enemy.GetComponent<EnemyController>().ActivateFirstTurnEffects();
			player.GetComponent<PlayerContoller>().DisplayBuffs();

            RLController RLC = GameObject.Find("EventSystem").GetComponent<RLController>();
            for(int i = 0; i < RLC.chosen_buffs.Count; i++)
            {
                if(RLC.chosen_buffs[i].GetComponent<Slow>())
                {
                    RLC.chosen_buffs[i].GetComponent<Slow>().ApplyBuff();
                }
				if(RLC.chosen_buffs[i].GetComponent<Plotter>())
				{
					RLC.chosen_buffs[i].GetComponent<Plotter>().ApplyBuff();
				}
				if(RLC.chosen_buffs[i].GetComponent<Madman>())
				{
					RLC.chosen_buffs[i].GetComponent<Madman>().ApplyBuff();
				}
				if(RLC.chosen_buffs[i].GetComponent<Slaughterer>())
				{
					RLC.chosen_buffs[i].GetComponent<Slaughterer>().ApplyBuff();
				}
            }

			TableController TC = GameObject.Find("Table").GetComponent<TableController>();
			TC.HandleDamage();
			TC.HandleHealing();
			TC.HandleHealthDecrease();
			TC.HandleHealthIncrease();

            if(player.GetComponent<PlayerContoller>().GetWeapons().Count > 0) player.GetComponent<PlayerContoller>().GetWeapons()[0].GetComponent<Weapon>().CheckUp();
            enemy.GetComponent<EnemyController>().currentEnemy.GetComponent<BasicEnemy>().weapons[0].GetComponent<Weapon>().CheckUp();
        }
    }

    public void ChangeGear()
    {
        player.GetComponent<PlayerContoller>().ChangeWheel(false);
    }

    public void CheckAnimation()
    {
        AnimatorStateInfo stateInfo = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("MachineClose"))
        {
            GetComponent<Test>().reverse = false;
        }
        else if (stateInfo.IsName("MachineOpen"))
        {
            GetComponent<Test>().reverse = true;
        }
    }

    public void AnimationStart()
    {
		GameObject.Find("PlayerHealth").GetComponent<HealthBar>().UpdateHealthBar(false);
        InvokeBossGearChange();
        rightSide.transform.GetChild(3).GetComponent<EnemyController>().HandleEnemy();
        ToggleIdle();
        EndTheGame();
    }

    public void ToggleInBattle()
    {
        if(!MC.GetComponent<MainController>().CompareState(MainController.State.in_battle) && !MC.GetComponent<MainController>().CompareState(MainController.State.reward))
        {
            MC.GetComponent<MainController>().SetNewState(MainController.State.in_battle);
        } else if(!MC.GetComponent<MainController>().CompareState(MainController.State.reward))
        {
            MC.GetComponent<MainController>().SetNewState(MainController.State.transition);
        }
		//music_controller.ControlMusic();
    }

    public void ToggleIdle()
    {
        if(!MC.GetComponent<MainController>().CompareState(MainController.State.idle) && !MC.GetComponent<MainController>().CompareState(MainController.State.reward))
        {
            MC.GetComponent<MainController>().SetNewState(MainController.State.idle);
        } else if(!MC.GetComponent<MainController>().CompareState(MainController.State.reward))
        {
            MC.GetComponent<MainController>().SetNewState(MainController.State.transition);
        }
		//music_controller.ControlMusic();
    }

	public void SetIdle()
	{
		MC.GetComponent<MainController>().game_state = MainController.State.idle;
	}

    public void EndTheGame()
    {
        if(MC.GetComponent<MainController>().game_state == MainController.State.dead)
        {
            Guilliotine.GetComponent<CameraNQuilliotine>().PlayDeathAnimation();
        }
    }

    public void ActivateParticle(int index)
    {
        if (index == 2) 
        { 
            if(!reverse)
            {
                transform.GetChild(0).GetChild(4).GetComponent<Test>().PlayAnimation("Reveal bulbs");
            } else
            {
                transform.GetChild(0).GetChild(4).GetComponent<Test>().PlayAnimation("Hide bulbs");
            }
            reverse = !reverse;
        }
        
        sparks[index].GetComponent<ParticleSystem>().Play();
    }

    bool smoke3 = true;
    public void ActivateSmoke3()
    {
        if(smoke3) sparks[4].GetComponent<ParticleSystem>().Play();
        smoke3 = !smoke3;
    }
    bool smoke4 = true;

	public void ActivateSmoke4()
    {
        if(smoke4) sparks[5].GetComponent<ParticleSystem>().Play();
        smoke4 = !smoke4;
    }

    public void InvokeBossGearChange()
    {
        if (StoryEventHolder.transform.GetChild(0).GetComponent<BossBattle>())
        {
            StoryEventHolder.transform.GetChild(0).GetComponent<BossBattle>().UpdateGear();
        } else if(enemyWheelHolder.transform.GetChild(0).name != "Enemy Wheel")
        {
            GameObject active_gear = enemyWheelHolder.transform.GetChild(0).gameObject;
            enemyWheelHolder.transform.GetChild(1).SetAsFirstSibling();
            enemyWheelHolder.transform.GetChild(0).gameObject.SetActive(true);

            switch (active_gear.name)
            {
                case "Wheel 4": active_gear.transform.SetSiblingIndex(1); break;
                case "Wheel 5": active_gear.transform.SetSiblingIndex(2); break;
                case "Wheel 6": active_gear.transform.SetSiblingIndex(3); break;
            }
            active_gear.SetActive(false);
        }
    }

    public void PlayEnemyChangeAudio()
    {
        if(MC.GetComponent<MainController>().game_state != MainController.State.dead) GetComponent<Test>().PlayAudioIfReverse(4);
    }

    public void PlayExecutionerComment()
    {
        BasicEnemy enemy = GameObject.Find("EnemyHolder").GetComponent<EnemyController>().currentEnemy.GetComponent<BasicEnemy>();
        enemy.ExecutionerComment();
    }

	public void RevealWeaponRack()
	{
		BasicEnemy enemy = GameObject.Find("EnemyHolder").GetComponent<EnemyController>().currentEnemy.GetComponent<BasicEnemy>();
		int weapon_count = enemy.weapons.Count;

		switch(weapon_count)
		{
			case 3: 
				if(!weapon_rack.GetComponent<WeaponInfoRack>().open) weapon_rack.GetComponent<Test>().PlayAnimation("Rack1");
				else weapon_rack.GetComponent<Test>().PlayAnimation("Rack1Close");
				break;
			case 4: 
				if(!weapon_rack.GetComponent<WeaponInfoRack>().open) weapon_rack.GetComponent<Test>().PlayAnimation("Rack2");
				else weapon_rack.GetComponent<Test>().PlayAnimation("Rack2Close");
				break;
			case 5: 
				if(!weapon_rack.GetComponent<WeaponInfoRack>().open) weapon_rack.GetComponent<Test>().PlayAnimation("Rack3");
				else weapon_rack.GetComponent<Test>().PlayAnimation("Rack3Close");
				break;
			case 6: 
				if(!weapon_rack.GetComponent<WeaponInfoRack>().open) weapon_rack.GetComponent<Test>().PlayAnimation("Rack4");
				else weapon_rack.GetComponent<Test>().PlayAnimation("Rack4Close");
				break;
		}

		
		
	}
}
