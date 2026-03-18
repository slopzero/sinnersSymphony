using System;
using System.Collections.Generic;
using System.Text;
using BrutalAPI;

namespace sinnersSymphony
{
    public static class MungodEncounter
    {
		public static void Add()
		{
			BrutalAPI.EnemyEncounter enemyEncounter = new BrutalAPI.EnemyEncounter();
			enemyEncounter.encounterName = "Mungod";
			enemyEncounter.area = 0;
			enemyEncounter.randomPlacement = false;
			enemyEncounter.hardmodeEncounter = true;
			enemyEncounter.difficulty = EncounterDifficulty.Hard;
			enemyEncounter.rarity = 12;
			enemyEncounter.variations = new FieldEnemy[1][];
			enemyEncounter.signType = (SignType)37456;
			enemyEncounter.musicEvent = LoadedAssetsHandler.GetEnemyBundle("BOSS_Zone01_Mobius_EnemyBundle")._musicEventReference;
			enemyEncounter.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Voboola_Hard_EnemyBundle")._roarReference.roarEvent;
			enemyEncounter.variations[0] = new FieldEnemy[1];
			enemyEncounter.variations[0][0] = new FieldEnemy
			{
				enemyName = "Mungod_EN",
				enemySlot = 1
			};
			BrutalAPI.BrutalAPI.AddSignType(enemyEncounter.signType, ResourceLoader.LoadSprite("MungodIcon", 32, null));
			enemyEncounter.AddEncounter();
		}
	}
}
