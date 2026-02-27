using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;


/*
Commented out, recreating (and guessing) for completeness
*/

public static class PropPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Prop Patches")
			.Patching("res://Scenes/World/world.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("I don't know")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                        var owner_id = dict["creator_id"] if network_sender == - 1 else network_sender
                        """
                        )
                    )
					.With(
                        """

                        var Lure = get_node("/root/SulayreLure")
                        var modactors = {}
                        if Lure:
                            modactors = Lure.get("modded_actors")

                        """,
                        1
					)
			)
            .AddRule(
				new TransformationRuleBuilder()
					.Named("I don't know the second")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                        if not ACTOR_BANK.keys().has(actor_type)
                        """
                        )
                    )
					.With(
						"""
                         and not actor_type in modactors.keys()
                        """
					)
			)
			.Build();
	}
}
