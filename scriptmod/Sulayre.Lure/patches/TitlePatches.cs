using GDWeave;
using GDWeave.Modding;
using util.LexicalTransformer;

namespace patches;

/// <summary>
/// A template patch to use as a starting point for new patches.
/// </summary>
public static class TitlePatches
{
	public static IScriptMod Create(IModInterface mi)
	{
		return new TransformationRuleScriptModBuilder()
			.ForMod(mi)
			.Named("Title Patches")
			.Patching("res://Scenes/Entities/Player/player_label.gdc")
			.AddRule(
				new TransformationRuleBuilder()
					.Named("Create new label scene")
					.Do(Operation.Append)
					.Matching(TransformationPatternFactory.CreateGlobalsPattern())
					.With(
                        """

                        func _enter_tree():
                            var new_label = RichTextLabel.new()
                            new_label.bbcode_enabled = true
                            new_label.fit_content_height = true
                            new_label.add_font_override("normal_font", load("res://mods/Sulayre.Lure/Assets/Fonts/title_font.tres"))
                            var old_label = get_node("VBoxContainer/Label2")
                            old_label.free()
                            get_node("VBoxContainer").add_child(new_label)
                            new_label.name = "Label2"

                        """
					)
			)
            .AddRule(
				new TransformationRuleBuilder()
					.Named("Set BBCode text for Label2")
					.Do(Operation.ReplaceAll)
					.Matching(TransformationPatternFactory.CreateGdSnippetPattern("Label2.text = title"))
					.With(
                        """
                        Label2.bbcode_text = "[center]" + title + "[/center]"

                        """
					)
			)
			.Build();
	}
}
