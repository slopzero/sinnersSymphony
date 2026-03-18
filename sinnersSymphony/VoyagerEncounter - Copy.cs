using System;
using System.Collections.Generic;
using System.Text;
using BrutalAPI;

namespace sinnersSymphony
{
	public static class VoyagerEncounter
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter voyagerencounter = new BrutalAPI.EnemyEncounter();
			voyagerencounter.encounterName = "Voyager";
			voyagerencounter.area = 2;
			voyagerencounter.randomPlacement = false;
			voyagerencounter.hardmodeEncounter = true;
			voyagerencounter.difficulty = EncounterDifficulty.Hard;
			voyagerencounter.rarity = 12;
			voyagerencounter.variations = new FieldEnemy[1][];
			voyagerencounter.signType = (SignType)46373;
			voyagerencounter.musicEvent = LoadedAssetsHandler.GetEnemyBundle("BOSS_Zone01_TriggerFingers_EnemyBundle")._musicEventReference;
			voyagerencounter.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_Voboola_Hard_EnemyBundle")._roarReference.roarEvent;
			voyagerencounter.variations[0] = new FieldEnemy[1];
			voyagerencounter.variations[0][0] = new FieldEnemy
			{
				enemyName = "VoyagerofWar_EN",
				enemySlot = 1
			};
			BrutalAPI.BrutalAPI.AddSignType(voyagerencounter.signType, ResourceLoader.LoadSprite("VoyagerIcon", 32, null));
			voyagerencounter.AddEncounter();
		}
	}
}
