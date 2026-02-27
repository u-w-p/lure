using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/*
I can't even tell what the intentions were because they dont return new tokens in the original mod
*/
public static class ShopPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("template patch")
			.Patching("res://example.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("template rule")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(""))
					.With(
						"""

						"""
					)
			)
			.Build();
	}
}
