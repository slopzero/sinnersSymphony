using System;
using BepInEx;
using BrutalAPI;
using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;

namespace sinnersSymphony
{
    class LostChild
    {
        public static void Add()
        {
			Enemy lostchild = new Enemy();
			lostchild.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/scrundreigon/lostchild.prefab").AddComponent<EnemyInFieldLayout>();
			lostchild.prefab.SetDefaultParams();
			lostchild.combatSprite = ResourceLoader.LoadSprite("LostChildOverworld", 32, null);
			lostchild.overworldAliveSprite = ResourceLoader.LoadSprite("LostChildOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			lostchild.overworldDeadSprite = ResourceLoader.LoadSprite("LostChildOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0f)));
			lostchild.hurtSound = LoadedAssetsHandler.GetEnemy("ManicHips_EN").damageSound;
			lostchild.deathSound = LoadedAssetsHandler.GetEnemy("ManicHips_EN").deathSound;
			lostchild.name = "Lost Child";
			lostchild.healthColor = Pigments.Red;
			lostchild.size = 1;
			lostchild.entityID = (EntityIDs)274899;
			lostchild.health = 6;
			Debug.Log("YOU JUST GOT DEBUGGED");
			lostchild.passives = new BasePassiveAbilitySO[]
			{
				Passives.Enfeebled
			};
			lostchild.exitEffects = new Effect[]
			{
			};

			SpawnEnemyAnywhereEffect callScrundreigon = ScriptableObject.CreateInstance<SpawnEnemyAnywhereEffect>();
			callScrundreigon.enemy = LoadedAssetsHandler.GetEnemy("Scrundreigon_EN");

			Ability birdfeed = new Ability();
			birdfeed.name = "Birdfeed";
			birdfeed.description = "The predator arrives upon his prey...";
			birdfeed.effects = new Effect[2];
            birdfeed.effects[0] = new Effect(ScriptableObject.CreateInstance<DirectDeathEffect>(), 1, IntentType.Damage_Death, Slots.Self, null);
			birdfeed.effects[1] = new Effect(callScrundreigon, 1, IntentType.Other_Spawn, Slots.Self, null);
			birdfeed.animationTarget = Slots.Self;
			birdfeed.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[1].ability.visuals;
			birdfeed.rarity = 5;
			lostchild.abilities = new Ability[]
			{
				birdfeed
			};
			lostchild.AddEnemy();
		}
	}
}
