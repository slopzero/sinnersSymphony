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
    class HarbingerEncounters
    {
		public static void Add()
		{
			BrutalAPI.EnemyEncounter harbingermed = new BrutalAPI.EnemyEncounter();
			harbingermed.encounterName = "HarbingerMed";
			harbingermed.area = 2;
			harbingermed.randomPlacement = true;
			harbingermed.hardmodeEncounter = true;
			harbingermed.difficulty = EncounterDifficulty.Medium;
			harbingermed.rarity = 10;
			harbingermed.variations = new FieldEnemy[3][];
			harbingermed.signType = (SignType)29362;
			harbingermed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_SkinningHomunculus_Medium_EnemyBundle")._musicEventReference;
			harbingermed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("Zone02_Revola_Hard_EnemyBundle")._roarReference.roarEvent;
			harbingermed.variations[0] = new FieldEnemy[3];
			harbingermed.variations[0][0] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 1
			};
			harbingermed.variations[0][1] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 2
			};
			harbingermed.variations[0][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			harbingermed.variations[1] = new FieldEnemy[4];
			harbingermed.variations[1][0] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 1
			};
			harbingermed.variations[1][1] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 2
			};
			harbingermed.variations[1][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			harbingermed.variations[1][3] = new FieldEnemy
			{
				enemyName = "ShiveringHomunculus_EN",
				enemySlot = 3
			};
			harbingermed.variations[2] = new FieldEnemy[3];
			harbingermed.variations[2][0] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 1
			};
			harbingermed.variations[2][1] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 2
			};
			harbingermed.variations[2][2] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(harbingermed.signType, ResourceLoader.LoadSprite("HarbingerOverworld", 32, null));
			harbingermed.AddEncounter();

			BrutalAPI.EnemyEncounter harbingerhard = new BrutalAPI.EnemyEncounter();
			harbingerhard.encounterName = "HarbingerHard";
			harbingerhard.area = 2;
			harbingerhard.randomPlacement = true;
			harbingerhard.hardmodeEncounter = true;
			harbingerhard.difficulty = EncounterDifficulty.Hard;
			harbingerhard.rarity = 8;
			harbingerhard.variations = new FieldEnemy[3][];
			harbingerhard.signType = (SignType)29363;
			harbingerhard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_SkinningHomunculus_Medium_EnemyBundle")._musicEventReference;
			harbingerhard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("Zone02_Revola_Hard_EnemyBundle")._roarReference.roarEvent;
			harbingerhard.variations[0] = new FieldEnemy[4];
			Debug.Log("YOU JUST GOT DEBUGGED");
			harbingerhard.variations[0][0] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 1
			};
			harbingerhard.variations[0][1] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 2
			};
			harbingerhard.variations[0][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 3
			};
			harbingerhard.variations[0][3] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			harbingerhard.variations[1] = new FieldEnemy[4];
			Debug.Log("YOU JUST GOT DEBUGGED");
			harbingerhard.variations[1][0] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 1
			};
			harbingerhard.variations[1][1] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 2
			};
			harbingerhard.variations[1][2] = new FieldEnemy
			{
				enemyName = "ShiveringHomunculus_EN",
				enemySlot = 4
			};
			harbingerhard.variations[1][3] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 3
			};
			harbingerhard.variations[2] = new FieldEnemy[4];
			Debug.Log("YOU JUST GOT DEBUGGED");
			harbingerhard.variations[2][0] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 1
			};
			harbingerhard.variations[2][1] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 2
			};
			harbingerhard.variations[2][2] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 3
			};
			harbingerhard.variations[2][3] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 4
			};
			Debug.Log("YOU JUST GOT DEBUGGED");
			BrutalAPI.BrutalAPI.AddSignType(harbingerhard.signType, ResourceLoader.LoadSprite("HarbingerOverworld", 32, null));
			harbingerhard.AddEncounter();
		}
	}
}
