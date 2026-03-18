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
	class ScuttleruntEncounters
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter runtmed = new BrutalAPI.EnemyEncounter();
			runtmed.encounterName = "ScuttleruntMed";
			runtmed.area = 2;
			runtmed.randomPlacement = true;
			runtmed.hardmodeEncounter = true;
			runtmed.difficulty = EncounterDifficulty.Medium;
			runtmed.rarity = 10;
			runtmed.variations = new FieldEnemy[3][];
			runtmed.signType = (SignType)63741;
			runtmed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_InnerChild_Hard_EnemyBundle")._musicEventReference;
			runtmed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Keko_Medium_EnemyBundle")._roarReference.roarEvent;
			runtmed.variations[0] = new FieldEnemy[3];
			runtmed.variations[0][0] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 1
			};
			runtmed.variations[0][1] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 2
			};
			runtmed.variations[0][2] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 4
			};
			runtmed.variations[1] = new FieldEnemy[4];
			runtmed.variations[1][0] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			runtmed.variations[1][1] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 2
			};
			runtmed.variations[1][2] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 4
			};
			runtmed.variations[1][3] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 3
			};
			runtmed.variations[2] = new FieldEnemy[4];
			runtmed.variations[2][0] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			runtmed.variations[2][1] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 2
			};
			runtmed.variations[2][2] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 4
			};
			runtmed.variations[2][3] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			BrutalAPI.BrutalAPI.AddSignType(runtmed.signType, ResourceLoader.LoadSprite("ScuttleruntOverworld", 32, null));
			runtmed.AddEncounter();

			BrutalAPI.EnemyEncounter runthard = new BrutalAPI.EnemyEncounter();
			runthard.encounterName = "RuntHard";
			runthard.area = 2;
			runthard.randomPlacement = true;
			runthard.hardmodeEncounter = true;
			runthard.difficulty = EncounterDifficulty.Hard;
			runthard.rarity = 8;
			runthard.variations = new FieldEnemy[3][];
			runthard.signType = (SignType)53741;
			runthard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_Sepulchre_Hard_EnemyBundle")._musicEventReference;
			runthard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone03_Xiphactinus_Hard_EnemyBundle")._roarReference.roarEvent;
			runthard.variations[0] = new FieldEnemy[4];
			runthard.variations[0][0] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 1
			};
			runthard.variations[0][1] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 2
			};
			runthard.variations[0][2] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 3
			};
			runthard.variations[0][3] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 4
			};
			runthard.variations[1] = new FieldEnemy[4];
			runthard.variations[1][0] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 1
			};
			runthard.variations[1][1] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 2
			};
			runthard.variations[1][2] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 4
			};
			runthard.variations[1][3] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 3
			};
			runthard.variations[2] = new FieldEnemy[4];
			runthard.variations[2][0] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 1
			};
			runthard.variations[2][1] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 2
			};
			runthard.variations[2][2] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 3
			};
			runthard.variations[2][3] = new FieldEnemy
			{
				enemyName = "Scuttlerunt_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(runthard.signType, ResourceLoader.LoadSprite("ScuttleruntOverworld", 32, null));
			runthard.AddEncounter();
		}
	}
}
