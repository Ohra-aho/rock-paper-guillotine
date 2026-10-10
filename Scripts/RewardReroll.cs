using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RewardReroll : MonoBehaviour
{
    MainController MC;
    public bool reward_open = true;
    public bool unlocked = false;
    public bool used = false;

    private void Awake()
    {
        MC = GameObject.Find("EventSystem").GetComponent<MainController>();
    }

	private void Update() {
		if(!unlocked || used)
		{
			GetComponent<NonUIButton>().interactable = false;
		} else
		{
			GetComponent<NonUIButton>().interactable = true;
		}
	}

    public void Reroll()
    {
        GameObject[] reward_menus = GameObject.FindGameObjectsWithTag("Rewards");
        for(int i = 0; i < reward_menus.Length; i++)
        {
            reward_menus[i].GetComponent<Test>().UnPauseAnimation();
        }
        MC.SpawnRewardMenu(false);
        used = true;
    }
}
