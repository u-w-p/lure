using System.Text.Json.Serialization;

namespace Sulayre.Lure;

public class Config(ConfigFileSchema configFile)
{
	[JsonInclude]
	public bool infiniteChatRange = configFile.infiniteChatRange;
}
