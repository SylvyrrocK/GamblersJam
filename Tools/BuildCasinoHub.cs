using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BuildCasinoHub
{
    private const string HubPath = "Assets/Scenes/CasinoHub.unity";
    private const string ArenaPath = "Assets/Scenes/Arena.unity";
    private const string CasinoData = "Assets/Data/Casino";
    private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    private const string InputPath = "Assets/Settings/InputSystem_Actions.inputactions";
    private static readonly Color Ink = new Color32(19, 13, 30, 255);
    private static readonly Color Velvet = new Color32(48, 29, 66, 255);
    private static readonly Color Gold = new Color32(255, 202, 105, 255);
    private static readonly Color Teal = new Color32(82, 226, 190, 255);
    private static readonly Color Cream = new Color32(253, 245, 225, 255);
    private static readonly Color Lavender = new Color32(205, 188, 219, 255);

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Create the casino hub in Edit Mode.");

        var campaign = AssetDatabase.LoadAssetAtPath<ArenaCampaign>("Assets/Data/Progression/PrototypeCampaign.asset");
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        var tile = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Prototype/Square.png");
        var circle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Prototype/Circle.png");
        var material = AssetDatabase.LoadAssetAtPath<Material>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        if (campaign == null || font == null || tile == null || circle == null || material == null)
            throw new InvalidOperationException("The prototype campaign, sprites, TMP Essentials and sprite material must be available.");

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(HubPath) == null)
            CreateScene(font, tile, circle, material, GetOrCreateCatalog());

        var serialized = new SerializedObject(campaign);
        serialized.FindProperty("casinoScenePath").stringValue = HubPath;
        serialized.ApplyModifiedProperties();
        if (!EditorBuildSettings.scenes.Any(scene => scene.path == HubPath && scene.enabled))
        {
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Where(scene => scene.path != HubPath)
                .Concat(new[] { new EditorBuildSettingsScene(HubPath, true) }).ToArray();
        }

        AssetDatabase.SaveAssets();
        return "Casino hub registered and linked to the prototype campaign.";
    }

    // Adds Phase 4 to the existing hub without rebuilding either scene or its current UI.
    public static string AddSlots()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Add slots in Edit Mode.");
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = SceneManager.GetSceneByPath(HubPath);
        bool opened = !scene.isLoaded;
        if (opened)
            scene = EditorSceneManager.OpenScene(HubPath, OpenSceneMode.Additive);
        if (scene.isDirty)
            throw new InvalidOperationException("Save the Casino Hub before adding slots.");
        SceneManager.SetActiveScene(scene);
        var roots = scene.GetRootGameObjects();
        var hub = roots.Select(root => root.GetComponent<CasinoHubController>()).Single(value => value != null);
        var canvas = roots.Select(root => root.GetComponent<Canvas>()).Single(value => value != null);
        if (canvas.GetComponent<CasinoSlotsView>() != null)
        {
            if (previous.isLoaded) SceneManager.SetActiveScene(previous);
            if (opened) EditorSceneManager.CloseScene(scene, true);
            return "Slots already installed; existing tuning preserved.";
        }

        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        var tile = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Prototype/Square.png");
        var circle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Prototype/Circle.png");
        var material = AssetDatabase.LoadAssetAtPath<Material>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        string gamePath = CasinoData + "/OverkillSlots.asset";
        var game = AssetDatabase.LoadAssetAtPath<CasinoGameDefinition>(gamePath);
        if (game == null)
        {
            game = ScriptableObject.CreateInstance<CasinoGameDefinition>();
            var data = new SerializedObject(game);
            var outcomes = data.FindProperty("outcomes");
            outcomes.arraySize = 4;
            var entries = new[]
            {
                ("NO MATCH", "BAR  |  CHERRY  |  7", 65, 0),
                ("PAIR", "CHERRY  |  CHERRY  |  BAR", 20, 5),
                ("TRIPLE BAR", "BAR  |  BAR  |  BAR", 10, 15),
                ("JACKPOT!", "7  |  7  |  7", 5, 40)
            };
            for (int i = 0; i < entries.Length; i++)
            {
                var entry = outcomes.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("displayName").stringValue = entries[i].Item1;
                entry.FindPropertyRelative("reels").stringValue = entries[i].Item2;
                entry.FindPropertyRelative("weight").intValue = entries[i].Item3;
                entry.FindPropertyRelative("payout").intValue = entries[i].Item4;
            }
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(game, gamePath);
        }
        Transform station = Station("Overkill Slots", new Vector2(0f, 1.65f), Gold, tile, circle, material, font);
        SetReferences(hub, ("slotMachine", station), ("slotGame", game));
        Transform footer = canvas.transform.Find("Controls");
        Button open = Button("Open Slots", footer, font, new Vector2(0f, -17f), new Vector2(238f, 32f), "PLAY SLOTS", Gold, out _);
        RectTransform overlay = Panel("Slots Overlay", canvas.transform, Vector2.zero, Vector2.zero, Vector2.zero,
            new Color32(11, 6, 19, 210), true);
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        RectTransform panel = Panel("Slots Panel", overlay, Vector2.one * 0.5f, Vector2.zero, new Vector2(680f, 540f), Ink);
        TMP_Text title = Label("Machine Title", panel, font, new Vector2(-60f, 222f), new Vector2(450f, 46f),
            game.DisplayName, 34f, Gold, true);
        TMP_Text balance = Label("Slot Balance", panel, font, new Vector2(240f, 222f), new Vector2(135f, 46f), "$0", 30f, Teal, true);
        RectTransform reelPanel = Panel("Reel Window", panel, Vector2.one * 0.5f, new Vector2(0f, 140f), new Vector2(610f, 90f), Velvet);
        TMP_Text reels = Label("Reels", reelPanel, font, Vector2.zero, new Vector2(590f, 80f), "7  |  7  |  7", 35f, Gold, true);
        TMP_Text result = Label("Round Result", panel, font, new Vector2(0f, 55f), new Vector2(610f, 76f), "", 20f, Cream, true);
        TMP_Text table = Label("Paytable", panel, font, new Vector2(0f, -60f), new Vector2(610f, 144f), "", 20f, Lavender, false);
        Button spin = Button("Spin", panel, font, new Vector2(0f, -170f), new Vector2(280f, 52f), "SPIN $5", Gold, out TMP_Text spinText);
        Button close = Button("Close Slots", panel, font, new Vector2(0f, -230f), new Vector2(230f, 38f), "BACK TO FLOOR", Teal, out _);
        var view = canvas.gameObject.AddComponent<CasinoSlotsView>();
        SetReferences(view, ("hub", hub), ("overlay", overlay.gameObject), ("title", title), ("balance", balance),
            ("reels", reels), ("result", result), ("paytable", table), ("open", open), ("spin", spin),
            ("spinLabel", spinText), ("close", close));
        overlay.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save slots integration.");
        if (previous.isLoaded) SceneManager.SetActiveScene(previous);
        if (opened) EditorSceneManager.CloseScene(scene, true);
        return "Added Overkill Slots, payout data and wired uGUI controls to the existing casino hub.";
    }

    private static void CreateScene(TMP_FontAsset font, Sprite tile, Sprite circle, Material material, MerchantCatalog catalog)
    {
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        var cameraRoot = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraRoot.tag = "MainCamera";
        cameraRoot.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraRoot.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Ink;

        SpriteObject("Casino Floor", tile, material, Vector2.zero, new Vector2(17f, 9f), Velvet, -10);
        SpriteObject("Main Walkway", tile, material, Vector2.zero, new Vector2(14.5f, 0.6f), Ink, -9);
        for (int i = -7; i <= 7; i++)
            SpriteObject("Floor Inlay", tile, material, new Vector2(i, 0f), new Vector2(0.13f, 0.13f), Gold, -8)
                .rotation = Quaternion.Euler(0f, 0f, 45f);

        Vector2 merchantSpot = new Vector2(-5.6f, 1.65f);
        Vector2 exitSpot = new Vector2(5.6f, 1.65f);
        Transform merchant = Station("Merchant", merchantSpot, Gold, tile, circle, material, font);
        Transform exit = Station("Arena Exit", exitSpot, Teal, tile, circle, material, font);
        Transform player = SpriteObject("Player", circle, material, new Vector2(0f, -1.5f),
            new Vector2(0.58f, 0.58f), Teal, 5);
        SpriteObject("Player Center", circle, material, Vector2.zero, new Vector2(0.28f, 0.28f), Ink, 6)
            .SetParent(player, true);
        player.GetChild(0).localPosition = Vector3.zero;
        player.localScale *= 1.5f;

        var hub = new GameObject("Casino Hub").AddComponent<CasinoHubController>();
        SetReferences(hub, ("player", player), ("merchant", merchant), ("exit", exit), ("catalog", catalog));
        var controller = new SerializedObject(hub);
        controller.FindProperty("arenaScenePath").stringValue = ArenaPath;
        controller.ApplyModifiedPropertiesWithoutUndo();
        CreateUi(hub, camera, font);

        if (!EditorSceneManager.SaveScene(scene, HubPath))
            throw new InvalidOperationException("Could not save CasinoHub.unity.");
        if (previous.isLoaded)
            SceneManager.SetActiveScene(previous);
        EditorSceneManager.CloseScene(scene, true);
    }

    private static Transform Station(string name, Vector2 position, Color accent, Sprite tile, Sprite circle,
        Material material, TMP_FontAsset font)
    {
        var baseTile = SpriteObject(name, tile, material, position, new Vector2(2.6f, 1.35f), accent, -5);
        SpriteObject(name + " Inset", tile, material, position, new Vector2(2.43f, 1.18f), Ink, -4);
        SpriteObject(name + " Chip", circle, material, position, new Vector2(0.6f, 0.6f), accent, -3);
        SpriteObject(name + " Chip Center", circle, material, position, new Vector2(0.35f, 0.35f), Ink, -2);
        var label = new GameObject(name + " Sign", typeof(RectTransform)).AddComponent<TextMeshPro>();
        label.font = font;
        label.text = name.ToUpperInvariant();
        label.fontSize = 3.2f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = accent;
        label.rectTransform.sizeDelta = new Vector2(4f, 0.8f);
        label.transform.position = position + new Vector2(0f, 1.2f);
        label.GetComponent<MeshRenderer>().sortingOrder = 8;
        return baseTile;
    }

    private static Transform SpriteObject(string name, Sprite sprite, Material material, Vector2 position,
        Vector2 size, Color tint, int sort)
    {
        var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = material;
        renderer.color = tint;
        renderer.sortingOrder = sort;
        renderer.transform.position = position;
        Vector3 importedSize = sprite.bounds.size;
        renderer.transform.localScale = new Vector3(size.x / importedSize.x, size.y / importedSize.y, 1f);
        return renderer.transform;
    }

    private static void CreateUi(CasinoHubController hub, Camera camera, TMP_FontAsset font)
    {
        var canvasObject = new GameObject("Casino HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 1f;
        canvas.sortingOrder = 20;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var input = new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule))
            .GetComponent<InputSystemUIInputModule>();
        input.actionsAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
        var actions = AssetDatabase.LoadAllAssetsAtPath(InputPath).OfType<InputActionReference>()
            .Where(reference => reference.action?.actionMap?.name == "UI")
            .ToLookup(reference => reference.action.name);
        InputActionReference FindAction(string name) => actions[name].First();
        input.move = FindAction("Navigate");
        input.submit = FindAction("Submit");
        input.cancel = FindAction("Cancel");
        input.point = FindAction("Point");
        input.leftClick = FindAction("Click");
        input.deselectOnBackgroundClick = false;

        Transform root = canvas.transform;
        RectTransform header = Panel("Header", root, new Vector2(0.5f, 1f), new Vector2(0f, -48f), new Vector2(640f, 58f), Ink);
        Label("Title", header, font, new Vector2(-145f, 0f), new Vector2(320f, 48f), "THE CASINO", 28f, Gold, true);
        TMP_Text cash = Label("Balance", header, font, new Vector2(125f, 0f), new Vector2(350f, 48f), "", 23f, Cream, true);
        RectTransform footer = Panel("Controls", root, new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(640f, 82f), Ink);
        TMP_Text prompt = Label("Prompt", footer, font, new Vector2(0f, 19f), new Vector2(610f, 30f), "", 19f, Cream, true);
        Button open = Button("Open Merchant", footer, font, new Vector2(0f, -17f), new Vector2(238f, 32f), "SHOP", Gold, out _);
        Button leave = Button("Leave Casino", footer, font, new Vector2(0f, -17f), new Vector2(238f, 32f), "ENTER ARENA", Teal, out TMP_Text leaveText);

        RectTransform overlay = Panel("Merchant Overlay", root, Vector2.zero, Vector2.zero, Vector2.zero,
            new Color32(11, 6, 19, 192), true);
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        RectTransform shop = Panel("Merchant Panel", overlay, Vector2.one * 0.5f, Vector2.zero, new Vector2(660f, 490f), Ink);
        Label("Merchant Title", shop, font, new Vector2(-100f, 204f), new Vector2(390f, 48f), "THE MERCHANT", 35f, Gold, true, true);
        TMP_Text shopCash = Label("Shop Balance", shop, font, new Vector2(218f, 204f), new Vector2(157f, 48f), "", 32f, Teal, true);
        Button close = Button("Close Shop", shop, font, new Vector2(0f, -204f), new Vector2(208f, 42f), "BACK TO FLOOR", Teal, out _);
        var view = canvasObject.AddComponent<CasinoHubView>();
        SetReferences(view, ("hub", hub), ("cashText", cash), ("shopCashText", shopCash),
            ("prompt", prompt), ("shop", overlay.gameObject), ("openShop", open), ("leave", leave),
            ("leaveLabel", leaveText), ("closeShop", close));
        var serialized = new SerializedObject(view);
        var rows = serialized.FindProperty("rows");
        rows.arraySize = 4;
        for (int i = 0; i < rows.arraySize; i++)
        {
            RectTransform card = Panel("Offer " + (i + 1), shop, Vector2.one * 0.5f, new Vector2(0f, 130f - i * 78f),
                new Vector2(600f, 68f), Velvet);
            TMP_Text title = Label("Upgrade Name", card, font, new Vector2(-86f, 13f), new Vector2(410f, 30f), "", 24f, Cream, true, true);
            TMP_Text details = Label("Upgrade Details", card, font, new Vector2(-86f, -14f), new Vector2(410f, 26f), "", 18f, Lavender, false, true);
            Button buy = Button("Buy Upgrade", card, font, new Vector2(223f, 0f), new Vector2(124f, 42f), "", Gold, out TMP_Text price);
            var row = rows.GetArrayElementAtIndex(i);
            foreach (var binding in new (string, UnityEngine.Object)[]
                { ("root", card.gameObject), ("title", title), ("details", details), ("priceLabel", price), ("buy", buy) })
                row.FindPropertyRelative(binding.Item1).objectReferenceValue = binding.Item2;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
        overlay.gameObject.SetActive(false);
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return rect;
    }

    private static RectTransform Panel(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size,
        Color color, bool raycast = false)
    {
        RectTransform rect = Rect(name, parent, anchor, position, size);
        var image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
        image.color = color;
        image.raycastTarget = raycast;
        return rect;
    }

    private static TMP_Text Label(string name, Transform parent, TMP_FontAsset font, Vector2 position, Vector2 size,
        string value, float fontSize, Color tint, bool bold, bool alignLeft = false)
    {
        var text = Rect(name, parent, Vector2.one * 0.5f, position, size).gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        text.alignment = alignLeft ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
        text.color = tint;
        text.raycastTarget = false;
        return text;
    }

    private static Button Button(string name, Transform parent, TMP_FontAsset font, Vector2 position, Vector2 size,
        string value, Color tint, out TMP_Text label)
    {
        RectTransform rect = Panel(name, parent, Vector2.one * 0.5f, position, size, tint, true);
        Button button = rect.gameObject.AddComponent<UnityEngine.UI.Button>();
        button.targetGraphic = rect.GetComponent<UnityEngine.UI.Image>();
        label = Label("Label", rect, font, Vector2.zero, size, value, 18f, Ink, true);
        return button;
    }

    private static void SetReferences(UnityEngine.Object target, params (string Field, UnityEngine.Object Value)[] references)
    {
        var serialized = new SerializedObject(target);
        foreach (var reference in references)
            serialized.FindProperty(reference.Field).objectReferenceValue = reference.Value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static MerchantCatalog GetOrCreateCatalog()
    {
        string path = CasinoData + "/MerchantCatalog.asset";
        var existing = AssetDatabase.LoadAssetAtPath<MerchantCatalog>(path);
        if (existing != null)
            return existing;
        if (!AssetDatabase.IsValidFolder(CasinoData))
            AssetDatabase.CreateFolder("Assets/Data", "Casino");
        var catalog = ScriptableObject.CreateInstance<MerchantCatalog>();
        var serialized = new SerializedObject(catalog);
        var offers = serialized.FindProperty("statOffers");
        offers.arraySize = 4;
        SetOffer(offers.GetArrayElementAtIndex(0), CreateUpgrade("FleetFoot", "Fleet Foot", "+20% movement speed",
            UpgradeRarity.Common, RunStat.MoveSpeed, ModifierOperation.AdditivePercent, 0.2f), 25);
        SetOffer(offers.GetArrayElementAtIndex(1), CreateUpgrade("HighRoller", "High Roller", "+2 max health and +2 health",
            UpgradeRarity.Common, RunStat.MaxHealth, ModifierOperation.Flat, 2f), 25);
        SetOffer(offers.GetArrayElementAtIndex(2), CreateUpgrade("HairTrigger", "Hair Trigger", "+25% fire rate",
            UpgradeRarity.Common, RunStat.FireRate, ModifierOperation.AdditivePercent, 0.25f), 25);
        SetOffer(offers.GetArrayElementAtIndex(3), CreateUpgrade("FastDraw", "Fast Draw", "+35% projectile speed",
            UpgradeRarity.Common, RunStat.ProjectileSpeed, ModifierOperation.AdditivePercent, 0.35f), 25);
        SetOffer(serialized.FindProperty("weaponOffer"), CreateUpgrade("HeavyRounds", "Heavy Rounds", "+1 damage per shot",
            UpgradeRarity.Uncommon, RunStat.Damage, ModifierOperation.Flat, 1f), 35);
        serialized.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(catalog, path);
        return catalog;
    }

    private static void SetOffer(SerializedProperty offer, UpgradeDefinition upgrade, int price)
    {
        offer.FindPropertyRelative("upgrade").objectReferenceValue = upgrade;
        offer.FindPropertyRelative("price").intValue = price;
    }

    private static UpgradeDefinition CreateUpgrade(string id, string name, string description, UpgradeRarity rarity,
        RunStat stat, ModifierOperation operation, float amount)
    {
        string path = CasinoData + "/" + id + ".asset";
        var upgrade = AssetDatabase.LoadAssetAtPath<UpgradeDefinition>(path);
        if (upgrade != null)
            return upgrade;
        upgrade = ScriptableObject.CreateInstance<UpgradeDefinition>();
        var serialized = new SerializedObject(upgrade);
        serialized.FindProperty("displayName").stringValue = name;
        serialized.FindProperty("description").stringValue = description;
        serialized.FindProperty("rarity").enumValueIndex = (int)rarity;
        var modifiers = serialized.FindProperty("modifiers");
        modifiers.arraySize = 1;
        var modifier = modifiers.GetArrayElementAtIndex(0);
        modifier.FindPropertyRelative("stat").enumValueIndex = (int)stat;
        modifier.FindPropertyRelative("operation").enumValueIndex = (int)operation;
        modifier.FindPropertyRelative("amount").floatValue = amount;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(upgrade, path);
        return upgrade;
    }
}
