using System;
using System.Collections.Generic;
using System.Text;
using BrutalAPI;

namespace sinnersSymphony
{
	class GordoEncounters
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter gordomed = new BrutalAPI.EnemyEncounter();
			gordomed.encounterName = "GordoMed";
			gordomed.area = 1;
			gordomed.randomPlacement = true;
			gordomed.hardmodeEncounter = true;
			gordomed.difficulty = EncounterDifficulty.Medium;
			gordomed.rarity = 10;
			gordomed.variations = new FieldEnemy[3][];
			gordomed.signType = (SignType)464682636;
			gordomed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Flarb_Hard_EnemyBundle")._musicEventReference;
			gordomed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Flarb_Hard_EnemyBundle")._roarReference.roarEvent;
			gordomed.variations[0] = new FieldEnemy[3];
			gordomed.variations[0][0] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 1
			};
			gordomed.variations[0][1] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 2
			};
			gordomed.variations[0][2] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Hollowing_EN",
				enemySlot = 4
			};
			gordomed.variations[1] = new FieldEnemy[4];
			gordomed.variations[1][0] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 1
			};
			gordomed.variations[1][1] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Hollowing_EN",
				enemySlot = 2
			};
			gordomed.variations[1][2] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Clotted_EN",
				enemySlot = 4
			};
			gordomed.variations[1][3] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 3
			};
			gordomed.variations[2] = new FieldEnemy[3];
			gordomed.variations[2][0] = new FieldEnemy
			{
				enemyName = "Pacemaker_EN",
				enemySlot = 1
			};
			gordomed.variations[2][1] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 2
			};
			gordomed.variations[2][2] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(gordomed.signType, ResourceLoader.LoadSprite("GordoIcon", 32, null));
			gordomed.AddEncounter();

			BrutalAPI.EnemyEncounter gordohard = new BrutalAPI.EnemyEncounter();
			gordohard.encounterName = "GordoHard";
			gordohard.area = 1;
			gordohard.randomPlacement = true;
			gordohard.hardmodeEncounter = true;
			gordohard.difficulty = EncounterDifficulty.Hard;
			gordohard.rarity = 8;
			gordohard.variations = new FieldEnemy[3][];
			gordohard.signType = (SignType)9396496;
			gordohard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Flarb_Hard_EnemyBundle")._musicEventReference;
			gordohard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Flarb_Hard_EnemyBundle")._roarReference.roarEvent;
			gordohard.variations[0] = new FieldEnemy[4];
			gordohard.variations[0][0] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 1
			};
			gordohard.variations[0][1] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 2
			};
			gordohard.variations[0][2] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Hollowing_EN",
				enemySlot = 3
			};
			gordohard.variations[0][3] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Waning_EN",
				enemySlot = 4
			};
			gordohard.variations[1] = new FieldEnemy[4];
			gordohard.variations[1][0] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 1
			};
			gordohard.variations[1][1] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 2
			};
			gordohard.variations[1][2] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Clotted_EN",
				enemySlot = 4
			};
			gordohard.variations[1][3] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Hollowing_EN",
				enemySlot = 3
			};
			gordohard.variations[2] = new FieldEnemy[4];
			gordohard.variations[2][0] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 1
			};
			gordohard.variations[2][1] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 2
			};
			gordohard.variations[2][2] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 3
			};
			gordohard.variations[2][3] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Hollowing_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(gordohard.signType, ResourceLoader.LoadSprite("GordoIcon", 32, null));
			gordohard.AddEncounter();
		}
	}
}
