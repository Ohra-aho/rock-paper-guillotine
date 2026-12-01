using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StateDisplayer : MonoBehaviour
{
	MainController MC;
	void Start()
	{
		MC = GameObject.Find("EventSystem").GetComponent<MainController>();
	}
    // Update is called once per frame
    void Update()
    {
        GetComponent<TextMeshProUGUI>().text = MC.game_state.ToString();
    }
}
