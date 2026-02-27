using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class ItemPatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("ItemPatches")
			.Patching("res://Scenes/Entities/Player/player.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Custom item use signal") //this patch was actually broken in the original mod. youre welcome!
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                        if not controlled: return

                        if held_item.empty(): return
                        var item_data = Globals.item_data[held_item["id"]]["file"]
                        if has_method(item_data.action) and item_data.action != "":
                            callv(item_data.action, item_data.action_params)
                        """
                        )
                    )
					.With(
                        """

                        if get_node("/root/SulayreLure/Patches")._call_action(item_data.action,item_data.action_params): return

                        """,
                        1
					)
			)
            .AddRule(
				new TransformationRuleBuilder()
					.Named("Custom item release signal")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern(
                        """
                        func _release_item():
                            if held_item.empty(): return
                            var item_data = Globals.item_data[held_item["id"]]["file"]
                        """
                        )
                    )
					.With(
                        """

                        if get_node_or_null("/root/SulayreLure/Patches")._call_release(item_data.release_action): return

                        """,
                        1
					)
			)
			.Build();
	}
}
