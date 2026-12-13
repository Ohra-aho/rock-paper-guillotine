using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossRewardRack : MonoBehaviour
{
	public GameObject player_intentory;
	public GameObject deck;

    public void Reveal()
	{	
		gameObject.SetActive(true);

		List<Weapon> boss_rewards = new List<Weapon>();

		for(int i = 0; i < player_intentory.transform.childCount; i++)
		{
			if(player_intentory.transform.GetChild(i).GetComponent<Weapon>().boss_reward)
			{
				boss_rewards.Add(player_intentory.transform.GetChild(i).GetComponent<Weapon>());
			}
		}

		for(int i = 0; i < boss_rewards.Count; i++)
		{
			transform.GetChild(0).GetChild(i).gameObject.SetActive(true);
			DisplayInfo(transform.GetChild(0).GetChild(i), boss_rewards[i]);
		}	

		deck.SetActive(false);
	}

	public void Hide()
	{
		for(int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(0).GetChild(i).gameObject.SetActive(false);
		}
		deck.SetActive(true);
		deck.GetComponent<SpriteRenderer>().color = new Color(1,1,1,1);
		gameObject.SetActive(false);
	}

	public void DisplayInfo(Transform card, Weapon w)
	{
		card.GetChild(0).GetComponent<Image>().sprite = w.sprite;
		card.GetChild(0).GetChild(0).GetComponent<Image>().sprite = w.sprite;
		card.GetChild(1).GetComponent<TextMeshProUGUI>().text = w.name;
		card.GetChild(2).GetComponent<TextMeshProUGUI>().text = w.description;
	}
}
