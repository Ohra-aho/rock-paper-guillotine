using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NonUIButton : MonoBehaviour
{
    public UnityEvent press;
    public UnityEvent over;
    public UnityEvent exit;
    public float hoverTint = 0.5f;
    public bool interactable = true;
    public bool individual_interactable = true;
    private MainController MC;
	public bool manual = false;
	public Color OG_color;

	public List<MainController.State> usable_states;

    private void Start()
    {
		if(!manual)
		{
			gameObject.AddComponent<BoxCollider2D>();
			individual_interactable = true;
			MC = GameObject.Find("EventSystem").GetComponent<MainController>();	
		}
		OG_color = GetComponent<SpriteRenderer>().color;
    }

	public void Inisiate()
	{
		gameObject.AddComponent<BoxCollider2D>();
        individual_interactable = true;
        MC = GameObject.Find("EventSystem").GetComponent<MainController>();
	}

    private void OnMouseDown()
    {
        if(usable_states.Contains(MC.game_state) || usable_states.Contains(MainController.State.any))
		{
			if (press != null && interactable && individual_interactable)
			{
				press.Invoke();
			}
			else if (!individual_interactable)
			{
				Debug.Log("Uninteractable");
			}	
		}
        
    }

    private void OnMouseOver()
    {
		if(usable_states.Contains(MC.game_state) || usable_states.Contains(MainController.State.any))
		{
			if (over != null && interactable && individual_interactable)
			{
				over.Invoke();
				GetComponent<SpriteRenderer>().color = new Color(hoverTint, hoverTint, hoverTint);
			}
			else
			{
				GetComponent<SpriteRenderer>().color = OG_color;
			}
		} else
		{
			GetComponent<SpriteRenderer>().color = OG_color;
		}
    }

    private void OnMouseExit()
    {
		if(usable_states.Contains(MC.game_state) || usable_states.Contains(MainController.State.any))
		{
			if (exit != null && interactable && individual_interactable)
			{
				exit.Invoke();
				GetComponent<SpriteRenderer>().color = new Color(1, 1, 1);
			}
			else
			{
				GetComponent<SpriteRenderer>().color = OG_color;
			}
		} 
		else
		{
			GetComponent<SpriteRenderer>().color = OG_color;
		}
    }
}
