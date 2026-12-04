using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Buff : MonoBehaviour
{
    public Weapon weapon;
    public string id;

	public bool visible_buff;
	public bool visible_debuff;

    public int damage_buff;
    public int armor_buff;
    public int effect_damage_buff;
    public int toughness_buff;
    public bool used = true;

    public BuffController.Special special;
    public BuffController.Special special_removal;

    //To where put special
    public bool choisePhase;
    public bool resultPhase;
    public bool endPhase;
	public bool each_turn;
	public bool damage_modifier;
	public bool heal_modifier;
	public bool personal_dm;
	public bool personal_hm;
    public bool victory;

    public bool takeDamage;
    public bool takeNoDamage;
    public bool dealDamage;
    public bool deal_effect_damage;
    public bool draw;
    public bool win;
    public bool lose;
    public bool heal;
    public bool gain_points;

    public bool equip;
    public bool unEquip;

    public bool constant;

    public bool awake;
    public bool onDestruction;
    public bool on_death;

    //Other
    public bool temporary;
    public int timer;

    public bool penetrating;
    public bool draw_winner;

    private bool og_pen;
    private bool og_draw_winner;
    private bool og_destructive;

    public int health_buff;

    public bool until_used;

	public string reminder;

    //Debuffs
    public bool destructive;
    public bool heal_disabler;
    public bool desruction_buffer;

    public MainController.Choise og_type;
    public MainController.Choise? type_change = null;

    private bool healing_disabled = false;

	[HideInInspector] public bool disabled = false;

    private void Awake()
    {
        weapon = transform.parent.GetComponent<Weapon>();
        if(awake) special(weapon);
    }

    public void AddBuff()
    {
		GetOGs();
		if(choisePhase)
			transform.parent.GetComponent<Weapon>().choisePhase.AddListener(() => special(weapon));
		if (resultPhase)
			transform.parent.GetComponent<Weapon>().resultPhase.AddListener(() => special(weapon));
		if (endPhase)
			transform.parent.GetComponent<Weapon>().endPhase.AddListener(() => special(weapon));
		if (damage_modifier)
			transform.parent.GetComponent<Weapon>().damage_modifier.AddListener(() => special(weapon));
		if (heal_modifier)
			transform.parent.GetComponent<Weapon>().heal_modifier.AddListener(() => special(weapon));
		if (victory)
			transform.parent.GetComponent<Weapon>().victory.AddListener(() => special(weapon));
		if (takeDamage)
			transform.parent.GetComponent<Weapon>().takeDamage.AddListener(() => special(weapon));
		if (takeNoDamage)
			transform.parent.GetComponent<Weapon>().takeNoDamage.AddListener(() => special(weapon));
		if (dealDamage)
			transform.parent.GetComponent<Weapon>().dealDamage.AddListener(() => special(weapon));
		if (deal_effect_damage)
			transform.parent.GetComponent<Weapon>().deal_effect_damage.AddListener(() => special(weapon));
		if (draw)
			transform.parent.GetComponent<Weapon>().draw.AddListener(() => special(weapon));
		if (heal)
			transform.parent.GetComponent<Weapon>().heal.AddListener(() => special(weapon));
		if (constant)
			transform.parent.GetComponent<Weapon>().constant.AddListener(() => special(weapon));
		if (onDestruction)
			transform.parent.GetComponent<Weapon>().onDestruction.AddListener(() => special(weapon));
		if (awake)
			special(weapon);
		if(win)
			transform.parent.GetComponent<Weapon>().win.AddListener(() => special(weapon));
		if (lose)
			transform.parent.GetComponent<Weapon>().lose.AddListener(() => special(weapon));
		if (gain_points) 
			transform.parent.GetComponent<Weapon>().gain_points.AddListener(() => special(weapon));
		if (on_death)
			transform.parent.GetComponent<Weapon>().on_death.AddListener(() => special(weapon));
		if (each_turn)
			transform.parent.GetComponent<Weapon>().eachTurn.AddListener(() => special(weapon));
		if (penetrating)
			transform.parent.GetComponent<Weapon>().penetrating = true;
		if (draw_winner)
			transform.parent.GetComponent<Weapon>().draw_winner = true;
		if (destructive)
		{
			transform.parent.gameObject.AddComponent<SelfDestruct>();
			transform.parent.GetComponent<Weapon>().endPhase.AddListener(transform.parent.GetComponent<SelfDestruct>().Destruct);
		}
		if(health_buff > 0)
		{
			transform.parent.gameObject.AddComponent<HealthIncrease>();
			transform.parent.GetComponent<HealthIncrease>().amount = health_buff;
			transform.parent.GetComponent<Weapon>().equip.AddListener(transform.parent.GetComponent<HealthIncrease>().Increase);
			transform.parent.GetComponent<Weapon>().unEquip.AddListener(transform.parent.GetComponent<HealthIncrease>().Decrease);
		}
		if(heal_disabler)
		{
			if(transform.parent.GetComponent<Healing>())
			{
				if(!transform.parent.GetComponent<Healing>().disabled)
				{
					transform.parent.GetComponent<Healing>().disabled = true;
				} else
				{
					healing_disabled = true;
				}
			}
		}
		if(until_used)
		{
			transform.parent.GetComponent<Weapon>().endPhase.AddListener(() => {
				if(used)
				{
					RemoveBuff();
					Destroy(this.gameObject);
				} else
				{
					used = true;
				}
			});
		}	
		if (personal_dm)
			transform.parent.GetComponent<Weapon>().personal_dm.AddListener(() => special(weapon));
		if (personal_hm)
			transform.parent.GetComponent<Weapon>().personal_hm.AddListener(() => special(weapon));
    }

    public void RemoveBuff()
    {
        if (choisePhase)
            transform.parent.GetComponent<Weapon>().choisePhase.RemoveListener(() => special(weapon));
        if (resultPhase)
            transform.parent.GetComponent<Weapon>().resultPhase.RemoveListener(() => special(weapon));
        if (endPhase)
            transform.parent.GetComponent<Weapon>().endPhase.RemoveListener(() => special(weapon));
		if (damage_modifier)
			transform.parent.GetComponent<Weapon>().damage_modifier.RemoveListener(() => special(weapon));
		if (heal_modifier)
			transform.parent.GetComponent<Weapon>().heal_modifier.RemoveListener(() => special(weapon));
        if (victory)
            transform.parent.GetComponent<Weapon>().victory.RemoveListener(() => special(weapon));
        if (takeDamage)
            transform.parent.GetComponent<Weapon>().takeDamage.RemoveListener(() => special(weapon));
        if (takeNoDamage)
            transform.parent.GetComponent<Weapon>().takeNoDamage.RemoveListener(() => special(weapon));
        if (dealDamage)
            transform.parent.GetComponent<Weapon>().dealDamage.RemoveListener(() => special(weapon));
        if (deal_effect_damage)
            transform.parent.GetComponent<Weapon>().deal_effect_damage.RemoveListener(() => special(weapon));
        if (draw)
            transform.parent.GetComponent<Weapon>().draw.RemoveListener(() => special(weapon));
        if (heal)
            transform.parent.GetComponent<Weapon>().heal.RemoveListener(() => special(weapon));
        if (constant)
            transform.parent.GetComponent<Weapon>().constant.RemoveListener(() => special(weapon));
        if (onDestruction)
            transform.parent.GetComponent<Weapon>().onDestruction.RemoveListener(() => special(weapon));
        if (win)
            transform.parent.GetComponent<Weapon>().win.RemoveListener(() => special(weapon));
        if (lose)
            transform.parent.GetComponent<Weapon>().lose.RemoveListener(() => special(weapon));
        if (gain_points)
            transform.parent.GetComponent<Weapon>().gain_points.RemoveListener(() => special(weapon));
        if (on_death)
            transform.parent.GetComponent<Weapon>().on_death.RemoveListener(() => special(weapon));
		if (each_turn)
            transform.parent.GetComponent<Weapon>().eachTurn.RemoveListener(() => special(weapon));
        if (penetrating)
            transform.parent.GetComponent<Weapon>().penetrating = og_pen;
        if (draw_winner)
            transform.parent.GetComponent<Weapon>().draw_winner = og_draw_winner;
        if (destructive && !og_destructive)
        {
            transform.parent.GetComponent<Weapon>().endPhase.RemoveListener(transform.parent.GetComponent<SelfDestruct>().Destruct);
            Destroy(transform.parent.gameObject.GetComponent<SelfDestruct>());
        }
        if (health_buff > 0)
        {
            transform.parent.GetComponent<Weapon>().equip.RemoveListener(transform.parent.GetComponent<HealthIncrease>().Increase);
            transform.parent.GetComponent<Weapon>().unEquip.RemoveListener(transform.parent.GetComponent<HealthIncrease>().Decrease);
            Destroy(transform.parent.gameObject.GetComponent<HealthIncrease>());
        }
        if (heal_disabler && !healing_disabled)
            if (transform.parent.GetComponent<Healing>())
                transform.parent.GetComponent<Healing>().disabled = false;
        if (until_used)
        {
            transform.parent.GetComponent<Weapon>().endPhase.RemoveListener(() => {
                if (used)
                {
                    RemoveBuff();
                    Destroy(this.gameObject);
                }
                else
                {
                    used = true;
                }
            });
        }
		if (personal_dm)
			transform.parent.GetComponent<Weapon>().personal_dm.RemoveListener(() => special(weapon));
		if (personal_hm)
			transform.parent.GetComponent<Weapon>().personal_hm.RemoveListener(() => special(weapon));


        if (special_removal != null) special_removal(weapon);

		disabled = true;
    }

    public void TickDown()
    {
		timer--;
		if (timer <= 0)
		{
			RemoveBuff();
			DestroyImmediate(this.gameObject);
		}
    }

    private void GetOGs()
    {
        og_type = transform.parent.GetComponent<Weapon>().type;
        og_draw_winner = transform.parent.GetComponent<Weapon>().draw_winner;
        og_pen = transform.parent.GetComponent<Weapon>().penetrating;
        if (transform.parent.GetComponent<SelfDestruct>()) og_destructive = true;
    }
}
