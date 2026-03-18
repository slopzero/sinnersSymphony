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
	class HowlingAvianEncounters
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter avianmed = new BrutalAPI.EnemyEncounter();
			avianmed.encounterName = "AvianMed";
			avianmed.area = 2;
			avianmed.randomPlacement = true;
			avianmed.hardmodeEncounter = true;
			avianmed.difficulty = EncounterDifficulty.Medium;
			avianmed.rarity = 10;
			avianmed.variations = new FieldEnemy[3][];
			avianmed.signType = (SignType)64874;
			avianmed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_Scrungie_Medium_EnemyBundle")._musicEventReference;
			avianmed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_Scrungie_Medium_EnemyBundle")._roarReference.roarEvent;
			avianmed.variations[0] = new FieldEnemy[3];
			avianmed.variations[0][0] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			avianmed.variations[0][1] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 2
			};
			avianmed.variations[0][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			avianmed.variations[1] = new FieldEnemy[4];
			avianmed.variations[1][0] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			avianmed.variations[1][1] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 2
			};
			avianmed.variations[1][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			avianmed.variations[1][3] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 3
			};
			avianmed.variations[2] = new FieldEnemy[3];
			avianmed.variations[2][0] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			avianmed.variations[2][1] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 2
			};
			avianmed.variations[2][2] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(avianmed.signType, ResourceLoader.LoadSprite("HowlingAvianOverworld", 32, null));
			avianmed.AddEncounter();

			BrutalAPI.EnemyEncounter avianhard = new BrutalAPI.EnemyEncounter();
			avianhard.encounterName = "AvianHard";
			avianhard.area = 2;
			avianhard.randomPlacement = true;
			avianhard.hardmodeEncounter = true;
			avianhard.difficulty = EncounterDifficulty.Hard;
			avianhard.rarity = 8;
			avianhard.variations = new FieldEnemy[3][];
			avianhard.signType = (SignType)64875;
			avianhard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_Scrungie_Medium_EnemyBundle")._musicEventReference;
			avianhard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_Scrungie_Medium_EnemyBundle")._roarReference.roarEvent;
			avianhard.variations[0] = new FieldEnemy[4];
			Debug.Log("DEBUG MOMENT");
			avianhard.variations[0][0] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			avianhard.variations[0][1] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 2
			};
			avianhard.variations[0][2] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 3
			};
			avianhard.variations[0][3] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 4
			};
			avianhard.variations[1] = new FieldEnemy[4];
			Debug.Log("DEBUG MOMENT");
			avianhard.variations[1][0] = new FieldEnemy
			{
				enemyName = "SkinningHomunculus_EN",
				enemySlot = 1
			};
			avianhard.variations[1][1] = new FieldEnemy
			{
				enemyName = "InfernalDrummer_EN",
				enemySlot = 2
			};
			avianhard.variations[1][2] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 4
			};
			avianhard.variations[1][3] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 3
			};
			avianhard.variations[2] = new FieldEnemy[4];
			Debug.Log("DEBUG MOMENT");
			avianhard.variations[2][0] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 1
			};
			Debug.Log("DEBUG MOMENT");
			avianhard.variations[2][1] = new FieldEnemy
			{
				enemyName = "HowlingAvian_EN",
				enemySlot = 2
			};
			Debug.Log("DEBUG MOMENT");
			avianhard.variations[2][2] = new FieldEnemy
			{
				enemyName = "Harbinger_EN",
				enemySlot = 3
			};
			Debug.Log("DEBUG MOMENT");
			avianhard.variations[2][3] = new FieldEnemy
			{
				enemyName = "ChoirBoy_EN",
				enemySlot = 4
			};
			Debug.Log("DEBUG MOMENT");
			BrutalAPI.BrutalAPI.AddSignType(avianhard.signType, ResourceLoader.LoadSprite("HowlingAvianOverworld", 32, null));
			avianhard.AddEncounter();
		}
	}
}
