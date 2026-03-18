using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;
using BrutalAPI;

namespace sinnersSymphony
{
	public static class SergeantEncounter
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter sergeantencounter = new BrutalAPI.EnemyEncounter();
			sergeantencounter.encounterName = "Sergeant";
			sergeantencounter.area = 0;
			sergeantencounter.randomPlacement = false;
			sergeantencounter.hardmodeEncounter = true;
			sergeantencounter.difficulty = EncounterDifficulty.Boss;
			sergeantencounter.rarity = 10;
			sergeantencounter.variations = new FieldEnemy[1][];
			sergeantencounter.signType = (SignType)461941998;
			sergeantencounter.musicEvent = "event:/PrivateProperty";
			sergeantencounter.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_InHisImage_Medium_EnemyBundle")._roarReference.roarEvent;
			///sergeantencounter.customEnvironment = LoadedAssetsHandler.GetEnemyBundle("BOSS_Zone03_OsmanSinnoks_EnemyBundle")._specialCombatEnvironment;
			sergeantencounter.customEnvironment = "SergeantEnvo";
			sergeantencounter.variations[0] = new FieldEnemy[3];
			sergeantencounter.variations[0][0] = new FieldEnemy
			{
				enemyName = "AmmunitionsCrate_EN",
				enemySlot = 0
			};
			sergeantencounter.variations[0][1] = new FieldEnemy
			{
				enemyName = "Sergeant_EN",
				enemySlot = 1
			};
			sergeantencounter.variations[0][2] = new FieldEnemy
			{
				enemyName = "AmmunitionsCrate_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(sergeantencounter.signType, ResourceLoader.LoadSprite("SergeantIcon", 32, null));
			sergeantencounter.AddEncounter();
			LoadedAssetsHandler.GetEnemyBundle("Sergeant")._bossType = (BossType)8364638;
		}
	}
}
