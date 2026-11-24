using System;
using System.Collections;
using UnityEngine;

namespace FarmGame2D.Core
{
    public sealed class LocalDemoGrant : MonoBehaviour
    {
        private const string GrantToken = "golden-carp-10";
        private const string AppliedPreferenceKey = "farmgame2d.demo-grant.golden-carp-10";
        private const int GoldenCarpQuantity = 10;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!IsEligibleLocalDemoUrl(Application.absoluteURL)
                || PlayerPrefs.GetInt(AppliedPreferenceKey, 0) == 1)
            {
                return;
            }

            var host = new GameObject(nameof(LocalDemoGrant));
            DontDestroyOnLoad(host);
            host.AddComponent<LocalDemoGrant>();
#endif
        }

        private IEnumerator Start()
        {
            while (GameSession.Instance == null)
            {
                yield return null;
            }

            if (PlayerPrefs.GetInt(AppliedPreferenceKey, 0) == 1)
            {
                Destroy(gameObject);
                yield break;
            }

            ApplyGoldenCarpGrant(GameSession.Instance.Data, GoldenCarpQuantity);
            GameSession.Instance.SaveCurrentStateSilently();
            PlayerPrefs.SetInt(AppliedPreferenceKey, 1);
            PlayerPrefs.Save();
            Destroy(gameObject);
        }

        public static bool IsEligibleLocalDemoUrl(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var parsed)) return false;
            if (parsed.Host != "127.0.0.1" && parsed.Host != "localhost") return false;

            var query = parsed.Query.TrimStart('?').Split('&');
            foreach (var pair in query)
            {
                var parts = pair.Split(new[] { '=' }, 2);
                if (parts.Length != 2) continue;
                if (Uri.UnescapeDataString(parts[0]) != "demoGrant") continue;
                return Uri.UnescapeDataString(parts[1]) == GrantToken;
            }

            return false;
        }

        public static void ApplyGoldenCarpGrant(GameSaveData data, int quantity)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            data.inventory.Add(GameItem.GoldenCarp, quantity);
        }
    }
}
