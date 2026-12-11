using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BuildSharedPlayer
{
    private const string ArenaPath = "Assets/Scenes/Arena.unity";
    private const string HubPath = "Assets/Scenes/CasinoHub.unity";
    private const string PrefabPath = "Assets/Prefabs/Player/Player.prefab";

    private static void Bind(UnityEngine.Object target, params (string Field, UnityEngine.Object Value)[] references)
    {
        var data = new SerializedObject(target);
        foreach (var reference in references) data.FindProperty(reference.Field).objectReferenceValue = reference.Value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Use Edit Mode to share the character.");
        Scene previous = SceneManager.GetActiveScene();
        Scene arena = SceneManager.GetSceneByPath(ArenaPath);
        Scene hubScene = SceneManager.GetSceneByPath(HubPath);
        bool openedArena = !arena.isLoaded;
        bool openedHub = !hubScene.isLoaded;
        if (openedArena) arena = EditorSceneManager.OpenScene(ArenaPath, OpenSceneMode.Additive);
        if (openedHub) hubScene = EditorSceneManager.OpenScene(HubPath, OpenSceneMode.Additive);
        if (arena.isDirty || hubScene.isDirty) throw new InvalidOperationException("Save Arena and CasinoHub before integrating the shared player.");
        var arenaRoots = arena.GetRootGameObjects();
        var loop = arenaRoots.Select(root => root.GetComponent<ArenaLoop>()).Single(value => value != null);
        var spawner = arenaRoots.Select(root => root.GetComponent<ArenaSpawner>()).Single(value => value != null);
        var oldPlayer = arenaRoots.Select(root => root.GetComponent<PlayerController>()).Single(value => value != null);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Player")) AssetDatabase.CreateFolder("Assets/Prefabs", "Player");
            SceneManager.SetActiveScene(arena);
            var source = UnityEngine.Object.Instantiate(oldPlayer.gameObject);
            try
            {
                source.name = "Player";
                source.transform.position = Vector3.zero;
                source.transform.rotation = Quaternion.identity;
                Bind(source.GetComponent<PlayerController>(), ("aimCamera", null), ("arenaLoop", null), ("casinoHub", null));
                prefab = PrefabUtility.SaveAsPrefabAsset(source, PrefabPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(source); }
        }

        SceneManager.SetActiveScene(arena);
        var arenaPlayer = Replace(oldPlayer.gameObject, prefab, true).GetComponent<PlayerController>();
        var arenaCamera = arenaRoots.Where(root => root != null).Select(root => root.GetComponent<Camera>()).Single(value => value != null);
        Bind(arenaPlayer, ("aimCamera", arenaCamera), ("arenaLoop", loop), ("casinoHub", null));
        Bind(loop, ("player", arenaPlayer));
        Bind(spawner, ("player", arenaPlayer.transform));
        foreach (var view in arenaRoots.Where(root => root != null).Select(root => root.GetComponent<ArenaCombatView>()).Where(value => value != null))
            Bind(view, ("weapon", arenaPlayer.GetComponent<WeaponController>()), ("player", arenaPlayer));

        SceneManager.SetActiveScene(hubScene);
        var hubRoots = hubScene.GetRootGameObjects();
        var hub = hubRoots.Select(root => root.GetComponent<CasinoHubController>()).Single(value => value != null);
        var hubCamera = hubRoots.Select(root => root.GetComponent<Camera>()).Single(value => value != null);
        var hubPlayer = Replace(hubRoots.Single(root => root.name == "Player"), prefab, false).GetComponent<PlayerController>();
        Bind(hubPlayer, ("aimCamera", hubCamera), ("arenaLoop", null), ("casinoHub", hub));
        Bind(hub, ("player", hubPlayer.transform), ("character", hubPlayer));
        var canvas = hubRoots.Where(root => root != null).Select(root => root.GetComponent<Canvas>()).Single(value => value != null);
        CreateHud(canvas, hubPlayer);
        EditorSceneManager.MarkSceneDirty(arena);
        EditorSceneManager.MarkSceneDirty(hubScene);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(arena) || !EditorSceneManager.SaveScene(hubScene))
            throw new InvalidOperationException("Could not save shared player integration.");
        if (previous.isLoaded) SceneManager.SetActiveScene(previous);
        if (openedHub) EditorSceneManager.CloseScene(hubScene, true);
        if (openedArena) EditorSceneManager.CloseScene(arena, true);
        return "Both scenes now use Player.prefab, with scene-specific cameras/controllers and a live hub weapon/stats HUD.";
    }

    private static GameObject Replace(GameObject original, GameObject prefab, bool preserveScale)
    {
        if (PrefabUtility.GetCorrespondingObjectFromSource(original) == prefab) return original;
        var replacement = (GameObject)PrefabUtility.InstantiatePrefab(prefab, original.scene);
        replacement.name = original.name;
        replacement.transform.SetPositionAndRotation(original.transform.position, original.transform.rotation);
        if (preserveScale) replacement.transform.localScale = original.transform.localScale;
        UnityEngine.Object.DestroyImmediate(original);
        return replacement;
    }

    private static void CreateHud(Canvas canvas, PlayerController player)
    {
        var view = canvas.GetComponent<ArenaCombatView>();
        if (view == null)
        {
            var root = new GameObject("Player Weapon HUD", typeof(RectTransform), typeof(Image));
            var rect = root.GetComponent<RectTransform>();
            rect.SetParent(canvas.transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 166f);
            rect.sizeDelta = new Vector2(900f, 86f);
            root.GetComponent<Image>().color = new Color(0.07f, 0.045f, 0.12f, 0.95f);
            root.GetComponent<Image>().raycastTarget = false;
            var overlay = canvas.transform.Find("Merchant Overlay");
            if (overlay != null) rect.SetSiblingIndex(overlay.GetSiblingIndex());
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            TMP_Text Text(string name, float y, float size)
            {
                var text = new GameObject(name, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
                text.rectTransform.SetParent(root.transform, false);
                text.rectTransform.sizeDelta = new Vector2(870f, 38f);
                text.rectTransform.anchoredPosition = new Vector2(0f, y);
                text.font = font;
                text.fontSize = size;
                text.alignment = TextAlignmentOptions.Center;
                text.color = new Color(1f, 0.9f, 0.65f);
                text.raycastTarget = false;
                return text;
            }
            TMP_Text status = Text("Weapon Status", 20f, 22f);
            TMP_Text stats = Text("Player Stats", -16f, 15f);
            view = canvas.gameObject.AddComponent<ArenaCombatView>();
            Bind(view, ("status", status), ("stats", stats));
        }
        Bind(view, ("weapon", player.GetComponent<WeaponController>()), ("player", player));
    }
}
