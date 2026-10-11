using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rituaali : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<BuffController>().special = GivePoints;
        GetComponent<BuffController>().gain_points = true;
        GetComponent<BuffController>().buff_requirement = (Weapon weapon) => { return weapon.GetComponent<Stacking>(); };
    }

    public void GivePoints(Weapon weapon)
    {
        weapon.GetComponent<Stacking>().stacks++;
    }
}
