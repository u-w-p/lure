using GDWeave;
using patches;

namespace Sulayre.Lure;

public class Mod : IMod
{
	public Mod(IModInterface mi)
	{

		mi.RegisterScriptMod(AquaPatches.Create(mi));
		mi.RegisterScriptMod(BarkPatches.Create(mi));
		mi.RegisterScriptMod(FacePatches.Create(mi));
		mi.RegisterScriptMod(ItemPatches.Create(mi));
		mi.RegisterScriptMod(SavePatches.Create(mi));
		mi.RegisterScriptMod(ServerButtonPatches.Create(mi));
		//mi.RegisterScriptMod(TitlePatches.Create(mi));

	}

	public void Dispose()
	{
		// Post-injection cleanup (optional)
	}
}
