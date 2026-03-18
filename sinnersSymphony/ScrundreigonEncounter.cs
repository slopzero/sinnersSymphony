using System;
using System.Collections.Generic;
using System.Text;
using BrutalAPI;

namespace sinnersSymphony
{
	public static class ScrundreigonEncounter
	{
		public static void Add()
		{
			BrutalAPI.EnemyEncounter dreigonfight = new BrutalAPI.EnemyEncounter();
			dreigonfight.encounterName = "Scrundreigon";
			dreigonfight.area = 1;
			dreigonfight.randomPlacement = false;
			dreigonfight.hardmodeEncounter = true;
			dreigonfight.difficulty = EncounterDifficulty.Hard;
			dreigonfight.rarity = 12;
			dreigonfight.variations = new FieldEnemy[1][];
			dreigonfight.signType = (SignType)87264;
			dreigonfight.musicEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone01_TaMaGoa_Hard_EnemyBundle")._musicEventReference;
			dreigonfight.roarEvent = LoadedAssetsHandler.GetEnemyBundle("H_Zone02_InnerChild_Hard_EnemyBundle")._roarReference.roarEvent;
			dreigonfight.variations[0] = new FieldEnemy[1];
			dreigonfight.variations[0][0] = new FieldEnemy
			{
				enemyName = "LostChild_EN",
				enemySlot = 2
			};
			BrutalAPI.BrutalAPI.AddSignType(dreigonfight.signType, ResourceLoader.LoadSprite("LostChildOverworld", 32, null));
			dreigonfight.AddEncounter();
		}
	}
}
