using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class FacePatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Face Patches")
			.Patching("res://Scenes/Entities/Player/Face/player_face.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Set up custom species face")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                        "species_dog": $AnimationPlayer.play("dog_face")
                        """
                        )
                    )
					.With(
                        """

                        get_node("/root/SulayreLure/Patches")._custom_species_faces(get_node("AnimationPlayer"), data["species"])

                        """,
                        1
					)
			)
			.Build();
	}
}
