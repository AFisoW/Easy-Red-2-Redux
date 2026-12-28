using System;
using System.Collections.Generic;

namespace ER2RockTraversal;

internal static class ObstacleNames
{
	private static readonly HashSet<string> Wood = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"Cypress02_DESTROYED", "prefab_cypress_DESTROYED", "DatePalm01_DST", "Eukalyptos01_DST", "Maple_Dead_DST", "PhoenixPalm01_DESTROYED", "Plant_Bamboo_2_DST", "Plant_Hickory_1_DST", "Plant_Hickory_2_DST", "Plant_Hornbeam_2_DST",
		"Plant_Maple_1_DST", "Plant_Maple_2_DST", "WeepingWillow_DST", "coconut_palm2_DST", "coconut_palm3_DST", "coconut_palm4_DST", "coconut_palm4b1_DST", "coconut_palm4b2_DST", "coconut_palm4b3_DST", "coconut_palm4f2_DST",
		"AcaciaTree01_DST", "AcaciaTree02_DST", "AppleTree01_DESTROYED", "AppleTree02_DESTROYED", "AshTree01_DESTROYED", "BeechTree01_DST", "BeechTree02_DST", "BeechTree03_DST", "BeechTree04_DST", "BeechTree05_DST",
		"BirchTree01_DST", "BirchTree02_DST", "BirchTree03_DST", "BirchTree04_DST", "BirchTree05_DST", "BrokenTreeStump01", "BrokenTreeStump02", "BrokenTreeStump03", "BrokenTreeStump04", "BrokenTreeStump05",
		"BrokenTreeStump06", "BrokenTreeStump06_b", "BrokenTreeStump07", "BrokenTreeStump07_b", "BrokenTreeStump08", "BrokenTreeStump08_b", "BrokenTreeStump09", "BrokenTreeStump09_b", "FirTree01_DST", "Oaktree01_DESTROYED",
		"Oaktree02_DESTROYED", "OliveTree_DST", "Palm Tree 2DESTROYED", "Pine-Nord 1 DESTROYED", "Pine-Nord 2 DESTROYED", "Pine-Nord 3 DESTROYED", "PinePonderosa01_DESTROYED", "PineSugar01_DESTROYED", "PineSugar02_DESTROYED", "StonePine01_DESTROYED",
		"StonePine02_DESTROYED", "prefab_Baked_03_Poplar_DST", "prefab_Baked_03_Poplar_DST Fall", "prefab_Baked_03_Poplar_DST Winter", "SorbusTree01_DST", "Tree 1 DESTROYED", "Tree Broadleaf XL2 DST", "Tree lp 2 DESTROYED", "tree_europ_maple_1_DST", "tree_europ_poplar_1_DST"
	};

	internal static bool IsWood(string name)
	{
		return Wood.Contains(name.Replace("(Clone)", "").Trim());
	}
}
