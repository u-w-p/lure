using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class SavePatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Save Patches")
			.Patching("res://Scenes/Singletons/UserSave/usersave.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Filter new save")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                            "voice_speed": PlayerData.voice_speed,
                            "locked_refs": PlayerData.locked_refs,
                        }
                        """
                        )
                    )
					.With(
                        """

                        new_save = get_node("/root/SulayreLure/Patches")._filter_save(new_save, slot)

                        """,
                        1
					)
			)
            .AddRule(
				new TransformationRuleBuilder()
					.Named("Filter loaded save")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                        loaded_save = _version_key_check(loaded_save, false)
                        """
                        )
                    )
					.With(
                        """

                        loaded_save = get_node("/root/SulayreLure/Patches")._filter_load(loaded_save, slot)

                        """,
                        1
					)
			)
			.Build();
	}
}
