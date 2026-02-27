using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class BarkPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Bark and Animations patch")
			.Patching("res://Scenes/Entities/Player/player.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Instance custom species voices")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateFunctionDefinitionPattern("_ready", []))
					.With(
                        """

                        get_node("/root/SulayreLure/Patches")._instance_species_voices(sound_manager)
                        get_node("/root/SulayreLure/Patches")._load_emotes(get_node("body/player_body/AnimationPlayer"))

                        """,
                        1
					)
			)
            .AddRule(
				new TransformationRuleBuilder()
					.Named("Fetch custom species sound")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                            "species_cat": ["bark_cat", "growl_cat", "whine_cat"],
                            "species_dog": ["bark_dog", "growl_dog", "whine_dog"],
                        } [PlayerData.cosmetics_equipped.species]
                        """
                        )
                    )
					.With(
                        """

                        bark_id = get_node("/root/SulayreLure/Patches")._get_voice_bundle(PlayerData.cosmetics_equipped.species)

                        """,
                        1
					)
			)
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Filter for invalid cosmetics")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateFunctionDefinitionPattern("_update_cosmetics", ["data"]))
					.With(
                        """

                        data = get_node("/root/SulayreLure/Patches")._improved_fallback(data)

                        """,
                        1
					)
			)
			.Build();
	}
}
