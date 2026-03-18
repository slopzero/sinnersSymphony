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
	public static class DrummerEncounters
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter drummermed = new BrutalAPI.EnemyEncounter();
			drummermed.encounterName = "DrummerMedium";
			drummermed.area = 2;
			drummermed.randomPlacement = true;
			drummermed.hardmodeEncounter = true;
			drummermed.difficulty = EncounterDifficulty.Medium;
			drummermed.rarity = 10;
			drummermed.variations = new FieldEnemy[3][];
			drummermed.signType = (SignType)7394747;
			drummermed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_Sepulchre_Hard_EnemyBundle")._musicEventReference;
			drummermed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_Xiphactinus_Hard_EnemyBundle")._roarReference.roarEvent;
			drummermed.variations[0] = new FieldEnemy[3];
			drummermed.variations[0][0] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 1
			};
			drummermed.variations[0][1] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 2
			};
			drummermed.variations[0][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			drummermed.variations[1] = new FieldEnemy[4];
			drummermed.variations[1][0] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 1
			};
			drummermed.variations[1][1] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 2
			};
			drummermed.variations[1][2] = new FieldEnemy
			{
				enemyName = "ShiveringHomunculus_EN",
				enemySlot = 4
			};
			drummermed.variations[1][3] = new FieldEnemy
			{
				enemyName = "ShiveringHomunculus_EN",
				enemySlot = 3
			};
			drummermed.variations[2] = new FieldEnemy[3];
			drummermed.variations[2][0] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 1
			};
			drummermed.variations[2][1] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 2
			};
			drummermed.variations[2][2] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(drummermed.signType, ResourceLoader.LoadSprite("DrummerOverworld", 32, null));
			drummermed.AddEncounter();

			BrutalAPI.EnemyEncounter drummerhard = new BrutalAPI.EnemyEncounter();
			drummerhard.encounterName = "DrummerHard";
			drummerhard.area = 2;
			drummerhard.randomPlacement = true;
			drummerhard.hardmodeEncounter = true;
			drummerhard.difficulty = EncounterDifficulty.Hard;
			drummerhard.rarity = 8;
			drummerhard.variations = new FieldEnemy[3][];
			drummerhard.signType = (SignType)739473;
			drummerhard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_Sepulchre_Hard_EnemyBundle")._musicEventReference;
			drummerhard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_Xiphactinus_Hard_EnemyBundle")._roarReference.roarEvent;
			drummerhard.variations[0] = new FieldEnemy[3];
			drummerhard.variations[0][0] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 1
			};
			drummerhard.variations[0][1] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 2
			};
			drummerhard.variations[0][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			drummerhard.variations[1] = new FieldEnemy[4];
			drummerhard.variations[1][0] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 1
			};
			drummerhard.variations[1][1] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 2
			};
			drummerhard.variations[1][2] = new FieldEnemy
			{
				enemyName = "ShiveringHomunculus_EN",
				enemySlot = 4
			};
			drummerhard.variations[1][3] = new FieldEnemy
			{
				enemyName = "ShiveringHomunculus_EN",
				enemySlot = 3
			};
			drummerhard.variations[2] = new FieldEnemy[3];
			drummerhard.variations[2][0] = new FieldEnemy
			{ 
				enemyName = "ChoirBoy_EN",
				enemySlot = 1
			};
			drummerhard.variations[2][1] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 2
			};
			drummerhard.variations[2][2] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(drummerhard.signType, ResourceLoader.LoadSprite("DrummerOverworld", 32, null));
			drummerhard.AddEncounter();
		}
	}
}
