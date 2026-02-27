using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class AquaPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Aqua Patches")
			.Patching("res://Scenes/Entities/AquaFish/aqua_fish.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Invalid fish texture protection")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                            item_sprite.texture = null
                        else:
                        """))
					.With(
                        """

                        if not Globals.item_data.keys().has(id): id = "fish_lake_carp"

                        """,
                        2
					)
			)
			.Build();
	}
}
