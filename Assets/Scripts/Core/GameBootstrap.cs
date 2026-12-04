using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Builds the game automatically when Play is pressed in any scene, so the repo needs no
    /// hand edited scene or prefab files. If a GameManager already exists in the scene it is used instead.
    /// </summary>
    public static class GameBootstrap
    {
        // Static state survives between play sessions when Domain Reload is disabled, so reset it here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Enemy.Active.Clear();
            SpawnMarker.ResetCount();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CreateGame()
        {
            if (GameManager.Instance != null) return;
            new GameObject("NeonSiege").AddComponent<GameManager>();
        }
    }
}
