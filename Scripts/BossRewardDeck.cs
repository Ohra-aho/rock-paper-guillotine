using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossRewardDeck : MonoBehaviour
{
	public GameObject player_inventory;
	public List<Sprite> sprites;
    // Start is called before the first frame update

    public void CheckRewards()
	{
		int amount = 0;
        for(int i = 0; i < player_inventory.transform.childCount; i++)
		{
			if(player_inventory.transform.GetChild(i).GetComponent<Weapon>().boss_reward)
			{
				amount++;
			}
		}
		if(amount > 0)
		{
			GetComponent<SpriteRenderer>().sprite = sprites[amount-1];
			GetComponent<SpriteRenderer>().color = new Color(1,1,1,1);
			GetComponent<NonUIButton>().OG_color = new Color(1,1,1,1);
			GetComponent<NonUIButton>().individual_interactable = true;
		} else
		{
			GetComponent<SpriteRenderer>().color = new Color(1,1,1,0);
			GetComponent<NonUIButton>().OG_color = new Color(1,1,1,0);
			GetComponent<NonUIButton>().individual_interactable = false;
		}
	}
}
