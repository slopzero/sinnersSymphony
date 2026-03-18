using System;
using System.Collections.Generic;
using System.Text;
using BrutalAPI;

namespace sinnersSymphony
{
    class PulserEncounters
    {
		public static void Add()
		{
			BrutalAPI.EnemyEncounter pulsermed = new BrutalAPI.EnemyEncounter();
			pulsermed.encounterName = "PulserMed";
			pulsermed.area = 1;
			pulsermed.randomPlacement = true;
			pulsermed.hardmodeEncounter = true;
			pulsermed.difficulty = EncounterDifficulty.Medium;
			pulsermed.rarity = 10;
			pulsermed.variations = new FieldEnemy[3][];
			pulsermed.signType = (SignType)476189643;
			pulsermed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._musicEventReference;
			pulsermed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._roarReference.roarEvent;
			pulsermed.variations[0] = new FieldEnemy[3];
			pulsermed.variations[0][0] = new FieldEnemy
			{
				enemyName = "Pacemaker_EN",
				enemySlot = 1
			};
			pulsermed.variations[0][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			pulsermed.variations[0][2] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 4
			};
			pulsermed.variations[1] = new FieldEnemy[4];
			pulsermed.variations[1][0] = new FieldEnemy
			{
				enemyName = "Pacemaker_EN",
				enemySlot = 1
			};
			pulsermed.variations[1][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			pulsermed.variations[1][2] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 4
			};
			pulsermed.variations[1][3] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 3
			};
			pulsermed.variations[2] = new FieldEnemy[3];
			pulsermed.variations[2][0] = new FieldEnemy
			{
				enemyName = "Pacemaker_EN",
				enemySlot = 1
			};
			pulsermed.variations[2][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			pulsermed.variations[2][2] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(pulsermed.signType, ResourceLoader.LoadSprite("MusicManIcon", 32, null));
			pulsermed.AddEncounter();

			BrutalAPI.EnemyEncounter pulserhard = new BrutalAPI.EnemyEncounter();
			pulserhard.encounterName = "PulserHard";
			pulserhard.area = 1;
			pulserhard.randomPlacement = true;
			pulserhard.hardmodeEncounter = true;
			pulserhard.difficulty = EncounterDifficulty.Hard;
			pulserhard.rarity = 8;
			pulserhard.variations = new FieldEnemy[3][];
			pulserhard.signType = (SignType)476189644;
			pulserhard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._musicEventReference;
			pulserhard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_MusicMan_Medium_EnemyBundle")._roarReference.roarEvent;
			pulserhard.variations[0] = new FieldEnemy[4];
			pulserhard.variations[0][0] = new FieldEnemy
			{
				enemyName = "Pacemaker_EN",
				enemySlot = 1
			};
			pulserhard.variations[0][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			pulserhard.variations[0][2] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 3
			};
			pulserhard.variations[0][3] = new FieldEnemy
			{
				enemyName = "Conductor_EN",
				enemySlot = 4
			};
			pulserhard.variations[1] = new FieldEnemy[5];
			pulserhard.variations[1][0] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 1
			};
			pulserhard.variations[1][1] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 2
			};
			pulserhard.variations[1][2] = new FieldEnemy
			{
				enemyName = "Pacemaker_EN",
				enemySlot = 4
			};
			pulserhard.variations[1][3] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 3
			};
			pulserhard.variations[1][4] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 0
			};
			pulserhard.variations[2] = new FieldEnemy[5];
			pulserhard.variations[2][0] = new FieldEnemy
			{
				enemyName = "MusicMan_EN",
				enemySlot = 1
			};
			pulserhard.variations[2][1] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Hollowing_EN",
				enemySlot = 2
			};
			pulserhard.variations[2][2] = new FieldEnemy
			{
				enemyName = "Pacemaker_EN",
				enemySlot = 3
			};
			pulserhard.variations[2][3] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Clotted_EN",
				enemySlot = 4
			};
			pulserhard.variations[2][4] = new FieldEnemy
			{
				enemyName = "JumbleGuts_Flummoxing_EN",
				enemySlot = 0
			};
			BrutalAPI.BrutalAPI.AddSignType(pulserhard.signType, ResourceLoader.LoadSprite("MusicManIcon", 32, null));
			pulserhard.AddEncounter();
		}
	}
}
