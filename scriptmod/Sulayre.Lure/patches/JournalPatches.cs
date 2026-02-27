using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/*
This patch was commented out, I'll create it for completeness sake tho
*/

public static class JournalPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Journal Patches")
			.Patching("res://Scenes/HUD/journal.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Get a reference to modded journal categories")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGlobalsPattern())
					.With(
                        """

                        onready var ready_categories = get_node("/root/SulayreLure").journal_categories

                        """
					)
			)
            .AddRule(
				new TransformationRuleBuilder()
					.Named("Redirect vanilla journal categories to Lure")
					.Do(Operation.ReplaceAll)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                        for category in [\
                        ["freshwater", ["lake"]], \
                        ["saltwater", ["ocean"]], \
                        ["misc", ["water_trash", "deep", "rain", "alien", "void", "cave"]]]:
                        """
                        ))
					.With(
                        """

                        for category in ready_categories:

                        """,
                        1
					)
			)
			.Build();
	}
}
