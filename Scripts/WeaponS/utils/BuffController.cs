using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BuffController : MonoBehaviour
{

    public MainController.Choise? type_change = null;

    private bool buff_on = false;
    [SerializeField] public GameObject buff;
    GameObject real_inventory;
    GameObject other_inventory;
    [HideInInspector] public int damage_bonus = 0;
    [HideInInspector] public int armor_bonus = 0;
    [HideInInspector] public int effect_damage_bonus = 0;
    [HideInInspector] public int toughness_buff = 0;
    [HideInInspector] public bool set_a_to_zero = false;
    [HideInInspector] public bool set_d_to_zero = false;
    //public bool always_on = true;

    public delegate void Special(Weapon weapon);
    public Special special;
    public Special special_removal;
    public delegate bool Requirement(Weapon weapon);
    public Requirement buff_requirement;

    //To where put special
    [HideInInspector] public bool choisePhase;
    [HideInInspector] public bool resultPhase;
    [HideInInspector] public bool endPhase;
    [HideInInspector] public bool each_turn;
	[HideInInspector] public bool damage_modifier;
	[HideInInspector] public bool heal_modifier;
    [HideInInspector] public bool victory;
    public bool special_apply;

    [HideInInspector] public bool takeDamage;
    [HideInInspector] public bool takeNoDamage;
    [HideInInspector] public bool dealDamage;
    [HideInInspector] public bool deal_effect_damage;
    [HideInInspector] public bool draw;
    [HideInInspector] public bool win;
    [HideInInspector] public bool lose;
    [HideInInspector] public bool heal;
    [HideInInspector] public bool gain_points;

    [HideInInspector] public bool equip;
    [HideInInspector] public bool unEquip;

    [HideInInspector] public bool constant;
    [HideInInspector] public bool onDestruction;
    [HideInInspector] public bool awake;
    [HideInInspector] public bool on_death;

    //Other
    [HideInInspector] public bool temporary;
    [HideInInspector] public int timer;

    [HideInInspector] public bool penetrating;
    [HideInInspector] public bool draw_winner;

    [HideInInspector] public int health_buff;

    [HideInInspector] public bool until_used;

	[HideInInspector] public string reminder;

    //Debuffs
    [HideInInspector] public bool destructive;
    [HideInInspector] public bool heal_disabler;

	[HideInInspector] public bool stackable;
	[HideInInspector] public bool visible_buff;
	[HideInInspector] public bool visible_debuff;

	[HideInInspector] public bool personal_dm;
	[HideInInspector] public bool personal_hm;

    private void Awake()
    {
        Inisiate();
        if(buff == null)
        {
            buff = Resources.Load<GameObject>("buff/buff");
        }
    }

    public void Inisiate() 
    {
        if (GetComponent<Weapon>().player)
        {
			real_inventory = GameObject.FindGameObjectWithTag("RI");
            other_inventory = GameObject.FindGameObjectWithTag("RIE");
            if (!special_apply)
            {

                GetComponent<Weapon>().equip.AddListener(Equip);
                GetComponent<Weapon>().unEquip.AddListener(Unequip);
            }
        }
        else
        {
            real_inventory = GameObject.FindGameObjectWithTag("RIE");
            other_inventory = GameObject.FindGameObjectWithTag("RI");
        }
    }

    public void Equip()
    {
        if (!temporary)
        {
            buff_on = true;
            AddBuffs();
        } else if (!GameObject.FindGameObjectWithTag("EnemyHolder").GetComponent<EnemyController>().dead)
        {

            buff_on = true;
            AddBuffs();
        }
    }

    public void Unequip()
    {
        buff_on = false;
        AddBuffs();
    }

    public void AddBuffs()
    {
		if(real_inventory != null)
		{
			if (buff_on)
			{
				for (int i = 0; i < real_inventory.transform.childCount; i++)
				{
					Transform weapon = real_inventory.transform.GetChild(i);
					if (buff_requirement(weapon.GetComponent<Weapon>()))
					{
						AddBuff(weapon);
					}
				}
			}
			else
			{
				RemoveBuffs();
			}
		}
    }

    public void AddBuff(Transform weapon)
    {
        if (!IfOwnBuffExists(weapon))
        {
            if (set_a_to_zero) armor_bonus = -weapon.GetComponent<Weapon>().armor;
            if (set_d_to_zero) damage_bonus = -weapon.GetComponent<Weapon>().damage;

            Buff new_buff = Instantiate(buff, weapon).GetComponent<Buff>();
            new_buff.id = GetComponent<Weapon>().name;
            new_buff.damage_buff = damage_bonus;
            new_buff.armor_buff = armor_bonus;
            new_buff.effect_damage_buff = effect_damage_bonus;
            new_buff.toughness_buff = toughness_buff;
            new_buff.choisePhase = choisePhase;
            new_buff.resultPhase = resultPhase;
            new_buff.endPhase = endPhase;
            new_buff.damage_modifier = damage_modifier;
            new_buff.heal_modifier = heal_modifier;
            new_buff.victory = victory;
            new_buff.takeDamage = takeDamage;
            new_buff.takeNoDamage = takeNoDamage;
            new_buff.dealDamage = dealDamage;
            new_buff.draw = draw;
            new_buff.heal = heal;
            new_buff.constant = constant;
            new_buff.onDestruction = onDestruction;
            new_buff.awake = awake;
            new_buff.win = win;
            new_buff.lose = lose;
            new_buff.timer = timer;
            new_buff.temporary = temporary;
            new_buff.type_change = type_change;
            new_buff.draw_winner = draw_winner;
            new_buff.penetrating = penetrating;
            new_buff.destructive = destructive;
            new_buff.health_buff = health_buff;
            new_buff.deal_effect_damage = deal_effect_damage;
            new_buff.heal_disabler = heal_disabler;
            new_buff.gain_points = gain_points;
            new_buff.until_used = until_used;
            new_buff.on_death = on_death;
			new_buff.each_turn = each_turn;
			new_buff.reminder = reminder;
			new_buff.visible_buff = visible_buff;
			new_buff.visible_debuff = visible_debuff;
			new_buff.personal_dm = personal_dm;
			new_buff.personal_hm = personal_hm;
            if (special != null) new_buff.GetComponent<Buff>().special = special;
            if (special_removal != null) new_buff.GetComponent<Buff>().special_removal = special_removal;
            new_buff.GetComponent<Buff>().AddBuff();
        } else if(IfOwnBuffExists(weapon))
        {
            Buff buff = FindBuffByName(GetComponent<Weapon>().name, weapon);
            if(timer != 0) buff.timer = timer;
        }
    }

    public void RemoveBuffs()
    {
		if(real_inventory == null) real_inventory = GameObject.FindGameObjectWithTag("RI");
        if (!buff_on)
        {
            for (int i = 0; i < real_inventory.transform.childCount; i++)
            {
                Transform weapon = real_inventory.transform.GetChild(i);
                List<GameObject> own_buffs = FindOwnBuff(weapon);
                for(int j = own_buffs.Count-1; j >= 0; j--)
                {
                    own_buffs[j].GetComponent<Buff>().RemoveBuff();
                    Destroy(own_buffs[j]);
                }
            }
        }
        for (int i = 0; i < other_inventory.transform.childCount; i++)
        {
            Transform weapon = other_inventory.transform.GetChild(i);
            List<GameObject> own_buffs = FindOwnBuff(weapon);
            for (int j = own_buffs.Count - 1; j >= 0; j--)
            {
                own_buffs[j].GetComponent<Buff>().RemoveBuff();
                Destroy(own_buffs[j]);
            }
        }
    }

    public void AddBuffToOneWeapon(Transform weapon)
    {
        if (buff_requirement(weapon.GetComponent<Weapon>()))
        {
            AddBuff(weapon);
        }
    }

    private bool IfOwnBuffExists(Transform weapon)
    {
        bool found = false;
        for (int i = 0; i < weapon.childCount; i++)
        {
            if (weapon.GetChild(i).GetComponent<Buff>().id == GetComponent<Weapon>().name)
            {
                found = true;
            }
        }
        return found;
    }

    private Buff? FindBuffByName(string name, Transform weapon)
    {
        for (int i = 0; i < weapon.childCount; i++)
        {
            if (weapon.GetChild(i).GetComponent<Buff>().id == name)
            {
                return weapon.GetChild(i).GetComponent<Buff>();
            }
        }
        return null;
    }

    public List<GameObject> FindOwnBuff(Transform weapon)
    {
        List<GameObject> temp = new List<GameObject>();
        for (int i = 0; i < weapon.childCount; i++)
        {
            if (weapon.GetChild(i).GetComponent<Buff>().id == GetComponent<Weapon>().name)
            {
                temp.Add(weapon.GetChild(i).gameObject);
            }
        }
        return temp;
        //return null;
    }

    private void OnDestroy()
    {
        RemoveBuffs();
    }


	public void PointsToLowest(int amount)
	{
		List<Weapon> weapons = GetComponent<Weapon>().player_owner.GetWeapons();
		List<Weapon> possible_weapons = new List<Weapon>();
		for(int i = 0; i < weapons.Count; i++)
		{
			if(weapons[i].GetComponent<Stacking>())
			{
				possible_weapons.Add(weapons[i]);
			}
		}

		if(possible_weapons.Count > 0)
		{
			Weapon lowest = possible_weapons[Random.Range(0, possible_weapons.Count)];
			for(int i = 0; i < possible_weapons.Count; i++)
			{
				if(possible_weapons[i].GetComponent<Stacking>().stacks < lowest.GetComponent<Stacking>().stacks)
				{
					lowest = possible_weapons[i];
				}
				if(possible_weapons[i].GetComponent<Stacking>().stacks == lowest.GetComponent<Stacking>().stacks)
				{
					int chance = Random.Range(0, 2);
					if (chance == 1)
					{
						lowest = possible_weapons[i];
					}
				}
			}
			lowest.GetComponent<Stacking>().IncreaseStacks(amount);
		}
	}
}
