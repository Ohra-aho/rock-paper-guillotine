using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ProgressionBulbs : MonoBehaviour
{
    int index = -1;

	public void Inisiate()
	{
		for(int i = 0; i < index; i++)
		{
			transform.GetChild(1).GetChild(i).GetComponent<Light2D>().intensity = 1.5f;
		}
	}

	public void Advance()
	{
		index++;
		transform.GetChild(1).GetChild(index).GetComponent<Light2D>().intensity = 1.5f;
	}
}
