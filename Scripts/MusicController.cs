using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicController : MonoBehaviour
{
    MainController MC;
	public bool battle = false;

	void Start()
	{
		MC = GameObject.Find("EventSystem").GetComponent<MainController>();
	}

    // Update is called once per frame
    void Update()
    {
        ControlMusic();
    }

	private void ControlMusic()
	{
		switch(MC.game_state)
		{
			case MainController.State.in_battle:
				//GetComponent<AudioPlayer>().clip = GetComponent<AudioPlayer>().clips[MC.reward_tier-1];
				if(battle)
					GetComponent<AudioPlayer>().volume_modifier = 1;
				else
					GetComponent<AudioPlayer>().volume_modifier = 0;
				break;
			default:
				if(!battle)
					GetComponent<AudioPlayer>().volume_modifier = 1;
				else
					GetComponent<AudioPlayer>().volume_modifier = 0;
				//GetComponent<AudioPlayer>().clip = GetComponent<AudioPlayer>().clips[MC.reward_tier-1];
				break;
		}
	}
}
