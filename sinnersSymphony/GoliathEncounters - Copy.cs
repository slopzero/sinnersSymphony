using System;
using System.Collections.Generic;
using System.Text;
using BrutalAPI;

namespace sinnersSymphony
{
	class GoliathEncounters
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter goliathgordoHard = new BrutalAPI.EnemyEncounter();
			goliathgordoHard.encounterName = "GoliathGordoHard";
			goliathgordoHard.area = 1;
			goliathgordoHard.randomPlacement = true;
			goliathgordoHard.hardmodeEncounter = true;
			goliathgordoHard.difficulty = EncounterDifficulty.Hard;
			goliathgordoHard.rarity = 10;
			goliathgordoHard.variations = new FieldEnemy[2][];
			goliathgordoHard.signType = (SignType)635785488;
			goliathgordoHard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Flarb_Hard_EnemyBundle")._musicEventReference;
			goliathgordoHard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Flarb_Hard_EnemyBundle")._roarReference.roarEvent;
			goliathgordoHard.variations[0] = new FieldEnemy[3];
			goliathgordoHard.variations[0][0] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 1
			};
			goliathgordoHard.variations[0][1] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 2
			};
			goliathgordoHard.variations[0][2] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 4
			};
			goliathgordoHard.variations[1] = new FieldEnemy[3];
			goliathgordoHard.variations[1][0] = new FieldEnemy
			{
				enemyName = "Gordo_EN",
				enemySlot = 1
			};
			goliathgordoHard.variations[1][1] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Hollowing_EN",
				enemySlot = 2
			};
			goliathgordoHard.variations[1][2] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(goliathgordoHard.signType, ResourceLoader.LoadSprite("GordoIcon", 32, null));
			goliathgordoHard.AddEncounter();

			BrutalAPI.EnemyEncounter GoliathMusicManMed = new BrutalAPI.EnemyEncounter();
			GoliathMusicManMed.encounterName = "GoliathMusicManMed";
			GoliathMusicManMed.area = 1;
			GoliathMusicManMed.randomPlacement = true;
			GoliathMusicManMed.hardmodeEncounter = true;
			GoliathMusicManMed.difficulty = EncounterDifficulty.Medium;
			GoliathMusicManMed.rarity = 8;
			GoliathMusicManMed.variations = new FieldEnemy[3][];
			GoliathMusicManMed.signType = (SignType)476000644;
			GoliathMusicManMed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._musicEventReference;
			GoliathMusicManMed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._roarReference.roarEvent;
			GoliathMusicManMed.variations[0] = new FieldEnemy[3];
			GoliathMusicManMed.variations[0][0] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 1
			};
			GoliathMusicManMed.variations[0][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			GoliathMusicManMed.variations[0][2] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 3
			};
			GoliathMusicManMed.variations[1] = new FieldEnemy[4];
			GoliathMusicManMed.variations[1][0] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 1
			};
			GoliathMusicManMed.variations[1][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			GoliathMusicManMed.variations[1][2] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 4
			};
			GoliathMusicManMed.variations[1][3] = new FieldEnemy
			{
				enemyName = "SingingStone_EN",
				enemySlot = 3
			};
			GoliathMusicManMed.variations[2] = new FieldEnemy[4];
			GoliathMusicManMed.variations[2][0] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 1
			};
			GoliathMusicManMed.variations[2][1] = new FieldEnemy
			{
				enemyName = "SingingStone_EN",
				enemySlot = 2
			};
			GoliathMusicManMed.variations[2][2] = new FieldEnemy
			{
				enemyName = "SingingStone_EN",
				enemySlot = 3
			};
			GoliathMusicManMed.variations[2][3] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(GoliathMusicManMed.signType, ResourceLoader.LoadSprite("MusicManIcon", 32, null));
			GoliathMusicManMed.AddEncounter();

			BrutalAPI.EnemyEncounter GoliathMusicManHard = new BrutalAPI.EnemyEncounter();
			GoliathMusicManHard.encounterName = "GoliathMusicManHard";
			GoliathMusicManHard.area = 1;
			GoliathMusicManHard.randomPlacement = true;
			GoliathMusicManHard.hardmodeEncounter = true;
			GoliathMusicManHard.difficulty = EncounterDifficulty.Medium;
			GoliathMusicManHard.rarity = 8;
			GoliathMusicManHard.variations = new FieldEnemy[3][];
			GoliathMusicManHard.signType = (SignType)476189655;
			GoliathMusicManHard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._musicEventReference;
			GoliathMusicManHard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._roarReference.roarEvent;
			GoliathMusicManHard.variations[0] = new FieldEnemy[3];
			GoliathMusicManHard.variations[0][0] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 1
			};
			GoliathMusicManHard.variations[0][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			GoliathMusicManHard.variations[0][2] = new FieldEnemy
			{
				enemyName = "Revola_EN",
				enemySlot = 3
			};
			GoliathMusicManHard.variations[1] = new FieldEnemy[4];
			GoliathMusicManHard.variations[1][0] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 1
			};
			GoliathMusicManHard.variations[1][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			GoliathMusicManHard.variations[1][2] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 4
			};
			GoliathMusicManHard.variations[1][3] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 3
			};
			GoliathMusicManHard.variations[2] = new FieldEnemy[4];
			GoliathMusicManHard.variations[2][0] = new FieldEnemy
			{
				enemyName = "Goliath_EN",
				enemySlot = 1
			};
			GoliathMusicManHard.variations[2][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			GoliathMusicManHard.variations[2][2] = new FieldEnemy
			{
				enemyName = "Conductor_EN",
				enemySlot = 3
			};
			GoliathMusicManHard.variations[2][3] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(GoliathMusicManHard.signType, ResourceLoader.LoadSprite("MusicManIcon", 32, null));
			GoliathMusicManHard.AddEncounter();
		}
	}
}
