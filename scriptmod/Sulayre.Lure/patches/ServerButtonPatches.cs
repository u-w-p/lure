using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class ServerButtonPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Server Button Patches")
			.Patching("res://Scenes/Menus/Main Menu/ServerButton/server_button.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Lure active switch")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGlobalsPattern())
					.With(
                        """

                        var lure_on := false

                        """
					)
			)
// Other waiters are broken, im not adding that

			.Build();
	}
}
