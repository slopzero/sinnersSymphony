using BrutalAPI;

namespace sinnersSymphony
{
	public static class LurchinEncounters
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter lurchinmed = new BrutalAPI.EnemyEncounter();
			lurchinmed.encounterName = "LurchinMedium";
			lurchinmed.area = 0;
			lurchinmed.randomPlacement = true;
			lurchinmed.hardmodeEncounter = true;
			lurchinmed.difficulty = EncounterDifficulty.Medium;
			lurchinmed.rarity = 10;
			lurchinmed.variations = new FieldEnemy[3][];
			lurchinmed.signType = (SignType)368745;
			lurchinmed.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Spoggle_Ruminating_Medium_EnemyBundle")._musicEventReference;
			lurchinmed.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Keko_Medium_EnemyBundle")._roarReference.roarEvent;
			lurchinmed.variations[0] = new FieldEnemy[3];
			lurchinmed.variations[0][0] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 1
			};
			lurchinmed.variations[0][1] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 2
			};
			lurchinmed.variations[0][2] = new FieldEnemy
			{
				enemyName = "Lurchin_EN",
				enemySlot = 4
			};
			lurchinmed.variations[1] = new FieldEnemy[4];
			lurchinmed.variations[1][0] = new FieldEnemy
			{
				enemyName = "Lurchin_EN",
				enemySlot = 1
			};
			lurchinmed.variations[1][1] = new FieldEnemy
			{
				enemyName = "Keko_EN",
				enemySlot = 2
			};
			lurchinmed.variations[1][2] = new FieldEnemy
			{
				enemyName = "Keko_EN",
				enemySlot = 4
			};
			lurchinmed.variations[1][3] = new FieldEnemy
			{
				enemyName = "Keko_EN",
				enemySlot = 3
			};
			lurchinmed.variations[2] = new FieldEnemy[2];
			lurchinmed.variations[2][0] = new FieldEnemy
			{
				enemyName = "Lurchin_EN",
				enemySlot = 1
			};
			lurchinmed.variations[2][1] = new FieldEnemy
			{
				enemyName = "Voboola_EN",
				enemySlot = 2
			};
			BrutalAPI.BrutalAPI.AddSignType(lurchinmed.signType, ResourceLoader.LoadSprite("LurchinOveworld", 32, null));
			lurchinmed.AddEncounter();

			BrutalAPI.EnemyEncounter lurchinhard = new BrutalAPI.EnemyEncounter();
			lurchinhard.encounterName = "LurchinHard";
			lurchinhard.area = 0;
			lurchinhard.randomPlacement = true;
			lurchinhard.hardmodeEncounter = true;
			lurchinhard.difficulty = EncounterDifficulty.Hard;
			lurchinhard.rarity = 8;
			lurchinhard.variations = new FieldEnemy[3][];
			lurchinhard.signType = (SignType)6483469;
			lurchinhard.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Spoggle_Ruminating_Medium_EnemyBundle")._musicEventReference;
			lurchinhard.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Keko_Medium_EnemyBundle")._roarReference.roarEvent;
			lurchinhard.variations[0] = new FieldEnemy[4];
			lurchinhard.variations[0][0] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 1
			};
			lurchinhard.variations[0][1] = new FieldEnemy
			{
				enemyName = "Lurchin_EN",
				enemySlot = 2
			};
			lurchinhard.variations[0][2] = new FieldEnemy
			{
				enemyName = "Lurchin_EN",
				enemySlot = 3
			};
			lurchinhard.variations[0][3] = new FieldEnemy
			{
				enemyName = "MunglingMudLung_EN",
				enemySlot = 4
			};
			lurchinhard.variations[1] = new FieldEnemy[5];
			lurchinhard.variations[1][0] = new FieldEnemy
			{
				enemyName = "Lurchin_EN",
				enemySlot = 1
			};
			lurchinhard.variations[1][1] = new FieldEnemy
			{
				enemyName = "Keko_EN",
				enemySlot = 2
			};
			lurchinhard.variations[1][2] = new FieldEnemy
			{
				enemyName = "Keko_EN",
				enemySlot = 4
			};
			lurchinhard.variations[1][3] = new FieldEnemy
			{
				enemyName = "Keko_EN",
				enemySlot = 3
			};
			lurchinhard.variations[1][4] = new FieldEnemy
			{
				enemyName = "Keko_EN",
				enemySlot = 0
			};
			lurchinhard.variations[2] = new FieldEnemy[3];
			lurchinhard.variations[2][0] = new FieldEnemy
			{
				enemyName = "Lurchin_EN",
				enemySlot = 1
			};
			lurchinhard.variations[2][1] = new FieldEnemy
			{
				enemyName = "FesteringFaction_EN",
				enemySlot = 2
			};
			lurchinhard.variations[2][2] = new FieldEnemy
			{
				enemyName = "Voboola_EN",
				enemySlot = 4
			};
			BrutalAPI.BrutalAPI.AddSignType(lurchinhard.signType, ResourceLoader.LoadSprite("LurchinOveworld", 32, null));
			lurchinhard.AddEncounter();
		}
	}
}
