using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicController : MonoBehaviour
{
    MainController MC;
	public bool battle = false;

	public int region = 1;

	public bool stopped = true;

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
	AudioPlayer radio_1;
	AudioPlayer radio_2;

	AudioPlayer combat_1_loop;
	AudioPlayer combat_2_loop;
	AudioPlayer combat_3_loop;
	AudioPlayer combat_4_loop;
	AudioPlayer boss_1_loop;
	AudioPlayer boss_2_loop;
	AudioPlayer boss_3_loop;
	AudioPlayer boss_4_loop;

	MainController.State prev_state;

	bool new_region = true;
	bool boss_opening = false;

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

		radio_1 = transform.GetChild(12).GetComponent<AudioPlayer>();
		radio_2 = transform.GetChild(13).GetComponent<AudioPlayer>();

		combat_1_loop = transform.GetChild(14).GetComponent<AudioPlayer>();
		combat_2_loop = transform.GetChild(15).GetComponent<AudioPlayer>();
		combat_3_loop = transform.GetChild(16).GetComponent<AudioPlayer>();
		combat_4_loop = transform.GetChild(17).GetComponent<AudioPlayer>();

		boss_1_loop = transform.GetChild(18).GetComponent<AudioPlayer>();
		boss_2_loop = transform.GetChild(19).GetComponent<AudioPlayer>();
		boss_3_loop = transform.GetChild(20).GetComponent<AudioPlayer>();
		boss_4_loop = transform.GetChild(21).GetComponent<AudioPlayer>();

		ControlMusic();
		//SelectClip();
	}

    // Update is called once per frame
    void Update()
    {
        if(!stopped) ControlMusic();
    }

	public void ControlMusic()
	{
		//if(!stopped)
		//{
			if(MC.game_state == MainController.State.in_battle) 
			{
				switch(region)
				{
					case 1:
						DeactivateAudioPlayer(idle_1);
						break;
					case 2:
						DeactivateAudioPlayer(idle_2);
						break;
					case 3:
						DeactivateAudioPlayer(idle_3);
						break;
					case 4:
						DeactivateAudioPlayer(idle_4);
						break;
				}	
				if(prev_state != MainController.State.in_battle)
				{
					radio_1.PlayClip();
					prev_state = MC.game_state;
				} 
				if(!radio_1.GetComponent<AudioSource>().isPlaying)
				{
					switch(region)
					{
						case 1:
							if(new_region) {
								ActivateAudioPlayer(combat_1);
								new_region = false;
							}
							if(!combat_1.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(combat_1_loop);
							if(boss_opening)
							{
								ActivateAudioPlayer(boss_1);
								boss_opening = false;
							}
							if(!boss_1.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(boss_1_loop);
							DeactivateAudioPlayer(idle_1);
							break;
						case 2:
							if(new_region) {
								ActivateAudioPlayer(combat_2);
								new_region = false;
							}
							if(!combat_2.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(combat_2_loop);
							if(boss_opening)
							{
								ActivateAudioPlayer(boss_2);
								boss_opening = false;
							}
							if(!boss_2.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(boss_2_loop);
							DeactivateAudioPlayer(idle_2);
							break;
						case 3:
							if(new_region) {
								ActivateAudioPlayer(combat_3);
								new_region = false;
							}
							if(!combat_3.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(combat_3_loop);
							if(boss_opening)
							{
								ActivateAudioPlayer(boss_3);
								boss_opening = false;
							}
							if(!boss_3.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(boss_3_loop);
							DeactivateAudioPlayer(idle_3);
							break;
						case 4:
							if(new_region) {
								ActivateAudioPlayer(combat_4);
								new_region = false;
							}
							if(!combat_4.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(combat_4_loop);
							if(boss_opening)
							{
								ActivateAudioPlayer(boss_4);
								boss_opening = false;
							}
							if(!boss_4.GetComponent<AudioSource>().isPlaying) ActivateAudioPlayer(boss_4_loop);
							DeactivateAudioPlayer(idle_4);
							break;
					}	
				}
			}
			else
			{
				switch(region)
				{
					case 1:
						DeactivateAudioPlayer(combat_1);
						DeactivateAudioPlayer(combat_1_loop);
						DeactivateAudioPlayer(boss_1);
						DeactivateAudioPlayer(boss_1_loop);
						break;
					case 2:
						DeactivateAudioPlayer(combat_2);
						DeactivateAudioPlayer(combat_2_loop);
						DeactivateAudioPlayer(boss_2);
						DeactivateAudioPlayer(boss_2_loop);
						break;
					case 3:
						DeactivateAudioPlayer(combat_3);
						DeactivateAudioPlayer(combat_3_loop);
						DeactivateAudioPlayer(boss_3);
						DeactivateAudioPlayer(boss_3_loop);
						break;
					case 4:
						DeactivateAudioPlayer(combat_4);
						DeactivateAudioPlayer(combat_4_loop);
						DeactivateAudioPlayer(boss_4);
						DeactivateAudioPlayer(boss_4_loop);
						break;
				}
				if(prev_state == MainController.State.in_battle)
				{
					radio_2.PlayClip();
					prev_state = MC.game_state;
				} 
				if(!radio_2.GetComponent<AudioSource>().isPlaying)
				{
					switch(region)
					{
						case 1:
							if(!new_region && !boss_opening) ActivateAudioPlayer(idle_1);
							break;
						case 2:
							if(!new_region && !boss_opening) ActivateAudioPlayer(idle_2);
							break;
						case 3:
							if(!new_region && !boss_opening) ActivateAudioPlayer(idle_3);
							break;
						case 4:
							if(!new_region && !boss_opening) ActivateAudioPlayer(idle_4);
							break;
					}
				}
			}
		//}
	}

	public void BossVictory()
	{
		
		SelectClip();
		radio_2.volume_modifier = 1f;
		radio_2.PlayClip();
		stopped = true;
		new_region = true;
		boss_opening = false;
	}

	public void FirstRegionVictory()
	{
		switch(region)
		{
			case 1:
				DeactivateAudioPlayer(combat_1);
				combat_1.StopClip();
				break;
			case 2:
				DeactivateAudioPlayer(combat_2);
				combat_2.StopClip();
				break;
			case 3:
				DeactivateAudioPlayer(combat_3);
				combat_3.StopClip();
				break;
			case 4:
				DeactivateAudioPlayer(combat_4);
				combat_4.StopClip();
				break;
		}
	}

	public void StartNextRegion()
	{
		stopped = false;
	}

	public void SelectClip()
	{
		StopAllMusic();

		ControlMusic();

		switch(region)
		{
			case 1:
				combat_1_loop.ongoing = true;
				idle_1.ongoing = true;
				if(new_region) {
					combat_1.ongoing = true; 
				}
				break;
			case 2:
				combat_2_loop.ongoing = true;
				idle_2.ongoing = true;
				if(new_region) {
					combat_2.ongoing = true; 
				}
				break;
			case 3:
				combat_3_loop.ongoing = true;
				idle_3.ongoing = true;
				if(new_region) {
					combat_3.ongoing = true; 
				}
				break;
			case 4:
				combat_4_loop.ongoing = true;
				idle_4.ongoing = true;
				if(new_region) {
					combat_4.ongoing = true; 
				}
				break;
		}
		
	}

	public void StartBasicMusic()
	{
		switch(region)
		{
			case 1:
				combat_1.PlayClip();
				idle_1.PlayClip();
				break;
			case 2:
				combat_2.PlayClip();
				idle_2.PlayClip();
				break;
			case 3:
				combat_3.PlayClip();
				idle_3.PlayClip();
				break;
			case 4:
				combat_4.PlayClip();
				idle_4.PlayClip();
				break;
		}
	}

	public void StartBossMusic()
	{
		switch(region)
		{
			case 1:
				boss_1.PlayClip();
				break;
			case 2:
				boss_2.PlayClip();
				break;
			case 3:
				boss_3.PlayClip();
				break;
			case 4:
				boss_4.PlayClip();
				break;
		}
	}

	public void SetToBossBattle()
	{
		radio_2.PlayClip();
		boss_opening = true;
		StopAllMusic();

		ControlMusic();

		switch(region)
		{
			case 1:
				boss_1.ongoing = true;
				boss_1_loop.ongoing = true;
				break;
			case 2:
				boss_2.ongoing = true;
				boss_2_loop.ongoing = true;
				break;
			case 3:
				boss_3.ongoing = true;
				boss_3_loop.ongoing = true;
				break;
			case 4:
				boss_4.ongoing = true;
				boss_4_loop.ongoing = true;
				break;
		}
	}

	private void StopAllMusic()
	{
		for(int i = 0; i < transform.childCount; i++)
		{
			if(!transform.GetChild(i).gameObject.name.Contains("Radio"))
			{
				transform.GetChild(i).GetComponent<AudioPlayer>().StopClip();
				transform.GetChild(i).GetComponent<AudioPlayer>().ongoing = false;	
			}
		}
	}

	private void ActivateAudioPlayer(AudioPlayer AP)
	{
		if(AP.ongoing)
		{
			AP.volume_modifier = 1;
			//AP.FadeIn(1f);
			if(!AP.GetComponent<AudioSource>().isPlaying)
			{
				AP.PlayClip();
			}
		}
	}

	private void DeactivateAudioPlayer(AudioPlayer AP)
	{
		if(AP.ongoing)
		{
			AP.volume_modifier = 0;
			//AP.FadeOut();
			if(AP.GetComponent<AudioSource>().isPlaying)
			{
				//AP.StopClip();
			}
		}
	}
}
