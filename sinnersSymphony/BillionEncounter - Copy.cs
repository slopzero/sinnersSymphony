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
	public static class BillionEncounter
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter billionencounter = new BrutalAPI.EnemyEncounter();
			billionencounter.encounterName = "Billion";
			billionencounter.area = 1;
			billionencounter.randomPlacement = false;
			billionencounter.hardmodeEncounter = true;
			billionencounter.difficulty = EncounterDifficulty.Boss;
			billionencounter.rarity = 100;
			billionencounter.variations = new FieldEnemy[1][];
			billionencounter.signType = (SignType)368749;
			billionencounter.musicEvent = "event:/WhoWouldWin";
			billionencounter.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_Conductor_Hard_EnemyBundle")._roarReference.roarEvent;
			///billionencounter.customEnvironment = LoadedAssetsHandler.GetEnemyBundle("BOSS_Zone02_Smoothskin_EnemyBundle")._specialCombatEnvironment;
			billionencounter.customEnvironment = "BillionEnvo";
			billionencounter.variations[0] = new FieldEnemy[1];
			billionencounter.variations[0][0] = new FieldEnemy
			{
				enemyName = "Billion_EN",
				enemySlot = 1
			};
			BrutalAPI.BrutalAPI.AddSignType(billionencounter.signType, ResourceLoader.LoadSprite("BillionIcon", 32, null));
			billionencounter.AddEncounter();
			LoadedAssetsHandler.GetEnemyBundle("Billion")._bossType = (BossType)413411;
		}
	}
}
