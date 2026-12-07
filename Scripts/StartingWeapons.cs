using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartingWeapons : MonoBehaviour
{
    [HideInInspector] public List<GameObject> all_weapons = new List<GameObject>();

	[HideInInspector] public List<GameObject> all_scissors = new List<GameObject>();
	[HideInInspector] public List<GameObject> all_rocks = new List<GameObject>();
	[HideInInspector] public List<GameObject> all_papers = new List<GameObject>();
	[HideInInspector] public List<GameObject> all_useless = new List<GameObject>();
	[HideInInspector] public List<GameObject> all_unbeatables = new List<GameObject>();


    private void Awake()
    {
        all_scissors.AddRange(Resources.LoadAll<GameObject>("weapons/sakset"));
        all_useless.AddRange(Resources.LoadAll<GameObject>("weapons/hyödytön"));
        all_papers.AddRange(Resources.LoadAll<GameObject>("weapons/paperi"));
        all_rocks.AddRange(Resources.LoadAll<GameObject>("weapons/kivi"));
        all_unbeatables.AddRange(Resources.LoadAll<GameObject>("weapons/voittamaton"));

		all_weapons.AddRange(all_papers);
		all_weapons.AddRange(all_scissors);
		all_weapons.AddRange(all_rocks);
		all_weapons.AddRange(all_useless);
		all_weapons.AddRange(all_unbeatables);
    }

    public List<GameObject> GiveStartingWeapons()
    {
        List<GameObject> temp = new List<GameObject>();
        int index = GetComponent<StoryCheckList>().greeting_index;
		if(GetComponent<StoryController>().executioner) index = weapon_collections.Length-1; 

        if(index >= weapon_collections.Length)
        {
            index = weapon_collections.Length - 1;
        }
        string[] weapon_names = weapon_collections[index];

        if(weapon_names.Length > 0)
        {
            for (int i = 0; i < all_weapons.Count; i++)
            {
                for (int j = 0; j < weapon_names.Length; j++)
                {
                    if (all_weapons[i].GetComponent<Weapon>().name == weapon_names[j])
                    {
                        temp.Add(all_weapons[i]);
                    }
                }
            }
        }
        return temp;
    }

    string[][] weapon_collections =
    {
        //new string[] { "Scissors", "Paper", "Rock" },
        new string[] { "Scissors", "Cardboard", "Rock" },
        new string[] { "Sword", "Paper", "Rock" },
        new string[] { "Scissors", "Hat", "Wall" },

        //Story 1
        new string[] { "Crystal Scissors", "Access code", "Brass Knuckles" },

        new string[] { "Adrenaline", "Voodoo doll", "Scissors" },
        new string[] { "Altar", "Shotgun", "Paper" },
        new string[] { "Scissors", "Rock", "Newspaper" },
        new string[] { "Adrenaline", "Voodoo doll", "Scissors" },
        new string[] { "Beer", "Bottle", "Paper" },
        //new string[] { "Gun", "Ammunition", "Wallet" },

        //Story 2
        new string[] { "Blowtorch", "Throwing knife", "Smoke" },

        new string[] { "Double edged sword", "Bone", "Bandaid" },
        new string[] { "Spike ball", "Pickaxe", "Paper" },
        //new string[] { "Drill", "Medicine", "Rot" },
        new string[] { "Middle finger" },
        new string[] { "Catapult", "Rock", "Rock", "Rock", "Rock", "Rock", "Rock"},

        //Story 3
        new string[] { "Flag", "Victory sign", "Rock" },

        new string[] { "Law Book", "Scissors", "Rock" },
        //new string[] { "Paper", "Scissors", "Time Bomb" },
        new string[] { "Manual", "Rock", "Scissors" },
        new string[] { "Four Jokers", "Sithe" },
        new string[] { "Altar", "Mirror", "Holy symbol"},

        //Story 4
        new string[] { "Flag", "Cape", "Peace treaty" },

        new string[] { "Dynamo", "Hit list", "Scalpel" },
        new string[] { "Sin eater", "Bleed", "Bleed", "Bleed" },
        new string[] { "Gun", "Shotgun", "Granade" },
        new string[] { "Blood blade", "Victory sign", "Paper" },
        new string[] { "Silver", "Cardboard", "Scalpel" },

        //Story 5
        new string[] { "Scissors", "Paper", "Star" },

        //new string[] { "Scissors", "Paper armor", "Beer" },
        new string[] { "Crystal Scissors", "Paper armor", "Ice cube" },
        new string[] { "Scissors", "Paper", "Rock" },
        //new string[] { "Chip", "Deck", "Die" },
        new string[] { "Deck", "Singularity" },

        //Story 6
        new string[] { "Newspaper", "Flamethrower", "Victory streak" },

        new string[] { "Adrenaline", "Sidearm", "Smoke", "Poison" },
        new string[] { "Teeth", "Mallet", "Hat" },
        new string[] { "Airbag", "Rock", "Throwing knife" },
        new string[] { "Scissors", "Paper", "Mountain" },

        //Story 7
        new string[] { "Gun", "Archnode", "Paper" },

        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Bladestorm", "Paper" },
        new string[] { "Pickaxe", "Smoke", "Medical supplies" },
        new string[] { "Middle finger", "Hit list", "Handkerchief" },

        //Story 8
        new string[] { "Arm band", "Brass Knuckles", "Pencil" },

        new string[] { "Wall", "Ice cube", "Rock" },
        new string[] { "Access code", "Knife belt", "Buckshot" },
        new string[] { "Diamond", "Paper", "Scissors" },
        new string[] { "Boulder", "Shield", "Sword" },
        new string[] { "Giant Scissors", "Handle", "Whetstone", "Anvil" },

        //Story 9
        new string[] { "Medical supplies", "Smoke", "Ruin" },

        new string[] { "Beer", "Granade", "Disinfectant" },
        new string[] { "Sidearm", "Cape", "Monument" },
        new string[] { "Armor", "Defence manifest", "Scissors" },

        //Story 10
        new string[] { "Bone", "Teeth", "Prosthesis" },

        new string[] { "Recycler", "Paper", "Rock" },
        new string[] { "Chainsaw", "Paper", "Rock" },
        new string[] { "Teeth", "Reinforced glass", "Barricade" },
        new string[] { "Law Book", "Monument", "Ruin" },

        //Story 11
        new string[] { "Archnode", "Recipe", "Battery" },

        new string[] { "Flesh render", "Origami" },
        new string[] { "Pencil", "Whetstone", "Sandpaper" },
        //new string[] { "Deck", "Teeth", "Clay" },

        //Story 12
        new string[] { "Beer", "Chip", "Buckshot" },

        new string[] { "Ender", "Ender", "Ender" },
        new string[] { "Barricade", "Bubble", "Avalance" },
        //new string[] { "Joker", "Middle finger", "Painkiller" },
        new string[] { "Time bomb", "Joker", "Rage" },
        new string[] { "Barricade", "Sidearm", "Rage" },

        //Story 13
        new string[] { "Lava", "Paper armor", "Crystal Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Nothing" },
        //Kill
        new string[] { "Nothing" },
        new string[] { "Nothing" },
        new string[] { "Nothing" },
        new string[] { "Nothing" },
        new string[] { "Nothing" },
        new string[] { "Nothing" },
        new string[] { "Nothing" },
        //Continue
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Rock", "Paper", "Scissors" },
        new string[] { "Barricade", "Bunker", "Reality Smasher" },

        new string[] { "Singularity", "Ammunition", "Double edged sword" },
        new string[] { "Mountain", "Mountain", "Mountain" },
        new string[] { "Resonator", "Origami", "Boomerang" },
        new string[] { "Medicine", "Medicine", "Medicine", "Shotgun" },

        //Story 14
        new string[] { "Law Book", "Law Book", "Blood blade", "Victory streak" },

        new string[] { "Fireball", "Reinforced glass", "Glacial erratic" },
        new string[] { "Victory streak", "Shredder" },
        new string[] { "Needle", "Paper", "Scissors" },

        //Story 15
        new string[] { "Ender", "Handkerchief", "Drill" },

        new string[] { "Lava", "Bunker", "Cardboard" },
        new string[] { "Battery", "Time bomb", "Wire" },
        new string[] { "Bone", "Paper plane", "Gaint scissors", "Handle" },

        //Story 16
        new string[] { "Thumb", "Middle finger", "Victory sign" },
        new string[] { "Diamond", "Sithe", "Sponge" },
        new string[] { "Airbag", "Scalpel" },

        new string[] { "Pact" },
        //Executioner
        new string[] { "Rock", "Paper", "Guillotine" },
    };
}
