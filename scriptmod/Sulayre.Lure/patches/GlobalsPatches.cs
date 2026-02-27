using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class GlobalsPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Globals Patches")
			.Patching("res://Scenes/Singletons/globals.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Add Lure game version to Globals")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGlobalsPattern())
					.With(
                        """

                        var GAME_VERSION_LURE = str(GAME_VERSION)

                        """
					)
			)
			.Build();
	}
}
