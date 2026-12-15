using WorldWeaver.Managers;

namespace WorldWeaver.Patches;

// Override tilemap sizing cleanly
[HarmonyPatch(typeof(CameraController), nameof(CameraController.GetTilemapInfo))]
internal static class TilemapCameraPatches
{
    [HarmonyPrefix]
    static bool OverrideTilemapInfo(CameraController __instance)
    {
        if (!WeaverTilemapManager.IsCustomTilemapScene())
            return true;

        WeaverTilemapManager.UpdateCameraController(__instance);
        return false;
    }
}