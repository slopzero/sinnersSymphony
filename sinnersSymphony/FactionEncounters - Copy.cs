using BrutalAPI;

namespace sinnersSymphony
{
    public static class FactionEncounters
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter factionmed = new BrutalAPI.EnemyEncounter();
			factionmed.encounterName = "FactionMedium";
			factionmed.area = 0;
			factionmed.randomPlacement = true;
			factionmed.hardmodeEncounter = true;
			factionmed.difficulty = EncounterDifficulty.Medium;
			factionmed.rarity = 10;
			factionmed.variations = new FieldEnemy[3][];
			factionmed.signType = (SignType)368747;
			factionmed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Kekastle_Hard_EnemyBundle")._musicEventReference;
			factionmed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Kekastle_Hard_EnemyBundle")._roarReference.roarEvent;
			factionmed.variations[0] = new FieldEnemy[3];
			factionmed.variations[0][0] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 1
			};
			factionmed.variations[0][1] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 2
			};
			factionmed.variations[0][2] = new FieldEnemy
			{
				enemyName = "Mudlung_EN",
				enemySlot = 4
			};
			factionmed.variations[1] = new FieldEnemy[4];
			factionmed.variations[1][0] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 1
			};
			factionmed.variations[1][1] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 2
			};
			factionmed.variations[1][2] = new FieldEnemy
			{
				enemyName = "Mudlung_EN",
				enemySlot = 4
			};
			factionmed.variations[1][3] = new FieldEnemy
			{
				enemyName = "Mung_EN",
				enemySlot = 3
			};
			factionmed.variations[2] = new FieldEnemy[3];
			factionmed.variations[2][0] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 1
			};
			factionmed.variations[2][1] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 2
			};
			factionmed.variations[2][2] = new FieldEnemy
			{
				enemyName = "Voboola_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(factionmed.signType, ResourceLoader.LoadSprite("FactionOverworld", 32, null));
			factionmed.AddEncounter();

			BrutalAPI.EnemyEncounter factionhard = new BrutalAPI.EnemyEncounter();
			factionhard.encounterName = "FactionHard";
			factionhard.area = 0;
			factionhard.randomPlacement = true;
			factionhard.hardmodeEncounter = true;
			factionhard.difficulty = EncounterDifficulty.Hard;
			factionhard.rarity = 8;
			factionhard.variations = new FieldEnemy[3][];
			factionhard.signType = (SignType)368748;
			factionhard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Kekastle_Hard_EnemyBundle")._musicEventReference;
			factionhard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Kekastle_Hard_EnemyBundle")._roarReference.roarEvent;
			factionhard.variations[0] = new FieldEnemy[3];
			factionhard.variations[0][0] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 1
			};
			factionhard.variations[0][1] = new FieldEnemy
			{
				enemyName = "MunglingMudLung_EN",
				enemySlot = 2
			};
			factionhard.variations[0][2] = new FieldEnemy
			{
				enemyName = "MunglingMudLung_EN",
				enemySlot = 4
			};
			factionhard.variations[1] = new FieldEnemy[4];
			factionhard.variations[1][0] = new FieldEnemy
			{
				enemyName = "MunglingMudLung_EN",
				enemySlot = 1
			};
			factionhard.variations[1][1] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 2
			};
			factionhard.variations[1][2] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 4
			};
			factionhard.variations[1][3] = new FieldEnemy
			{
				enemyName = "Mudlung_EN",
				enemySlot = 3
			};
			factionhard.variations[2] = new FieldEnemy[3];
			factionhard.variations[2][0] = new FieldEnemy
			{
				enemyName = "MunglingMudLung_EN",
				enemySlot = 1
			};
			factionhard.variations[2][1] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 2
			};
			factionhard.variations[2][2] = new FieldEnemy
			{
				enemyName = "Voboola_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(factionhard.signType, ResourceLoader.LoadSprite("FactionOverworld", 32, null));
			factionhard.AddEncounter();
		}
	}
}
