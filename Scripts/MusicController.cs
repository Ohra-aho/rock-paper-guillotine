using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicController : MonoBehaviour
{
    MainController MC;
	public bool battle = false;

	public int region = 1;

	public bool stopped = false;

	AudioPlayer combat_1;
	AudioPlayer combat_2;
	AudioPlayer combat_3;
	AudioPlayer combat_4;
	AudioPlayer idle_1;
	AudioPlayer idle_2;
	AudioPlayer idle_3;
	AudioPlayer idle_4;
	AudioPlayer boss_1;
	AudioPlayer boss_2;
	AudioPlayer boss_3;
	AudioPlayer boss_4;



	void Awake()
	{
		MC = GameObject.Find("EventSystem").GetComponent<MainController>();
		combat_1 = transform.GetChild(0).GetComponent<AudioPlayer>();
		combat_2 = transform.GetChild(1).GetComponent<AudioPlayer>();
		combat_3 = transform.GetChild(2).GetComponent<AudioPlayer>();
		combat_4 = transform.GetChild(3).GetComponent<AudioPlayer>();
		
		boss_1 = transform.GetChild(4).GetComponent<AudioPlayer>();
		boss_2 = transform.GetChild(5).GetComponent<AudioPlayer>();
		boss_3 = transform.GetChild(6).GetComponent<AudioPlayer>();
		boss_4 = transform.GetChild(7).GetComponent<AudioPlayer>();

		idle_1 = transform.GetChild(8).GetComponent<AudioPlayer>();
		idle_2 = transform.GetChild(9).GetComponent<AudioPlayer>();
		idle_3 = transform.GetChild(10).GetComponent<AudioPlayer>();
		idle_4 = transform.GetChild(11).GetComponent<AudioPlayer>();

		ControlMusic();
		//SelectClip();
	}

    // Update is called once per frame
    void Update()
    {
        if(!stopped) ControlMusic();
    }

	private void ControlMusic()
	{
		switch(MC.game_state)
		{
			case MainController.State.in_battle:
				switch(region)
				{
					case 1:
						combat_1.volume_modifier = 1;
						boss_1.volume_modifier = 1;
						idle_1.volume_modifier = 0;
						break;
					case 2:
						combat_2.volume_modifier = 1;
						boss_2.volume_modifier = 1;
						idle_2.volume_modifier = 0;
						break;
					case 3:
						combat_3.volume_modifier = 1;
						boss_3.volume_modifier = 1;
						idle_3.volume_modifier = 0;
						break;
					case 4:
						combat_4.volume_modifier = 1;
						boss_4.volume_modifier = 1;
						idle_4.volume_modifier = 0;
						break;
				}
				break;
			default:
				switch(region)
				{
					case 1:
						combat_1.volume_modifier = 0;
						boss_1.volume_modifier = 0;
						idle_1.volume_modifier = 1;
						break;
					case 2:
						combat_2.volume_modifier = 0;
						boss_2.volume_modifier = 0;
						idle_2.volume_modifier = 1;
						break;
					case 3:
						combat_3.volume_modifier = 0;
						boss_3.volume_modifier = 0;
						idle_3.volume_modifier = 1;
						break;
					case 4:
						combat_4.volume_modifier = 0;
						boss_4.volume_modifier = 0;
						idle_4.volume_modifier = 1;
						break;
				}
				break;
		}
	}

	public void BossVictory()
	{
		SelectClip();
		stopped = true;
	}

	public void StartNextRegion()
	{
		stopped = false;
	}

	public void SelectClip()
	{
		for(int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).GetComponent<AudioPlayer>().StopClip();
			transform.GetChild(i).GetComponent<AudioPlayer>().ongoing = false;
		}

		ControlMusic();

		switch(region)
		{
			case 1:
				combat_1.ongoing = true;
				idle_1.ongoing = true;
				combat_1.PlayClip();
				idle_1.PlayClip();
				break;
			case 2:
				combat_2.ongoing = true;
				idle_2.ongoing = true;
				combat_2.PlayClip();
				idle_2.PlayClip();
				break;
			case 3:
				combat_3.ongoing = true;
				idle_3.ongoing = true;
				combat_3.PlayClip();
				idle_3.PlayClip();
				break;
			case 4:
				combat_4.ongoing = true;
				idle_4.ongoing = true;
				combat_4.PlayClip();
				idle_4.PlayClip();
				break;
		}
		
	}

	public void SetToBossBattle()
	{
		for(int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).GetComponent<AudioPlayer>().StopClip();
			transform.GetChild(i).GetComponent<AudioPlayer>().ongoing = false;
		}

		ControlMusic();

		switch(region)
		{
			case 1:
				boss_1.ongoing = true;
				boss_1.PlayClip();
				break;
			case 2:
				boss_2.ongoing = true;
				boss_2.PlayClip();
				break;
			case 3:
				boss_3.ongoing = true;
				boss_3.PlayClip();
				break;
			case 4:
				boss_4.ongoing = true;
				boss_4.PlayClip();
				break;
		}
	}
}
