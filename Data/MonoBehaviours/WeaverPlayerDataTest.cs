using WorldWeaver.Managers;

namespace WorldWeaver.Data.MonoBehaviours;

public class WeaverPlayerDataTest : PlayerDataTest
{
    public string ModId = string.Empty;

    public WeaverPlayerDataTest(string ModId)
    {
        this.ModId = ModId;

        if (Plugin.Instance == null || !WeaverDataManager.TryGetWorldWeaverPlugin(ModId, out var plugin))
            return;

        AccessTools.Field(typeof(WeaverPlayerDataTest), nameof(playerDataOverride)).SetValue(this, plugin);
    }
}
