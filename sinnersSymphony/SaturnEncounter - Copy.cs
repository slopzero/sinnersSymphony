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
	public static class SaturnEncounter
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter saturnencounter = new BrutalAPI.EnemyEncounter();
			saturnencounter.encounterName = "Saturn";
			saturnencounter.area = 2;
			saturnencounter.randomPlacement = false;
			saturnencounter.hardmodeEncounter = true;
			saturnencounter.difficulty = EncounterDifficulty.Boss;
			saturnencounter.rarity = 100;
			saturnencounter.variations = new FieldEnemy[1][];
			saturnencounter.signType = (SignType)834647;
			saturnencounter.musicEvent = "event:/MawsOfHell";
			saturnencounter.roarEvent = LoadedAssetsHandler.GetEnemyBundle("BOSS_Zone03_OsmanSinnoks_EnemyBundle")._roarReference.roarEvent;
			///saturnencounter.customEnvironment = LoadedAssetsHandler.GetEnemyBundle("BOSS_Zone03_OsmanSinnoks_EnemyBundle")._specialCombatEnvironment;
			saturnencounter.customEnvironment = "SaturnEnvo";
			saturnencounter.variations[0] = new FieldEnemy[3];
			saturnencounter.variations[0][0] = new FieldEnemy
			{
				enemyName = "Offspring_EN",
				enemySlot = 0
			};
			saturnencounter.variations[0][1] = new FieldEnemy
			{
				enemyName = "Saturn_EN",
				enemySlot = 1
			};
			saturnencounter.variations[0][2] = new FieldEnemy
			{
				enemyName = "Offspring_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(saturnencounter.signType, ResourceLoader.LoadSprite("SaturnIcon", 32, null));
			saturnencounter.AddEncounter();
			LoadedAssetsHandler.GetEnemyBundle("Saturn")._bossType = (BossType)55983;
		}
	}
}
