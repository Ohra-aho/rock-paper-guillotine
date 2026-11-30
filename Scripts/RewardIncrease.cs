using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardIncrease : MonoBehaviour
{
    private void Awake()
    {
		MainController MC = GameObject.FindGameObjectWithTag("GameController").GetComponent<MainController>();
        MC.reward_tier++;
		GameObject combat = GameObject.Find("combat music");
		GameObject idle = GameObject.Find("idle music");
		combat.GetComponent<AudioPlayer>().clip = combat.GetComponent<AudioPlayer>().clips[MC.reward_tier-1];
		idle.GetComponent<AudioPlayer>().clip = idle.GetComponent<AudioPlayer>().clips[MC.reward_tier-1];
        GetComponent<StoryEvent>().over = true;
    }
}
