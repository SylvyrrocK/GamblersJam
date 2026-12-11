using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BuildPhase5
{
    private const string ArenaPath = "Assets/Scenes/Arena.unity";
    private const string Content = "Assets/Data/Combat";
    private const string Casino = "Assets/Data/Casino";
    private static bool created;

    private static SerializedObject Asset<T>(string path, out T asset) where T : ScriptableObject
    {
        asset = AssetDatabase.LoadAssetAtPath<T>(path);
        created = asset == null;
        if (created)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return new SerializedObject(asset);
    }

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Stop Play Mode before adding Phase 5 content.");
        if (!AssetDatabase.IsValidFolder(Content)) AssetDatabase.CreateFolder("Assets/Data", "Combat");
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = SceneManager.GetSceneByPath(ArenaPath);
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(ArenaPath, OpenSceneMode.Additive);
        if (scene.isDirty) throw new InvalidOperationException("Save Arena before integrating Phase 5.");
        SceneManager.SetActiveScene(scene);
        var roots = scene.GetRootGameObjects();
        var player = roots.Select(root => root.GetComponent<PlayerController>()).Single(value => value != null);
        var spawner = roots.Select(root => root.GetComponent<ArenaSpawner>()).Single(value => value != null);
        var weapon = player.GetComponent<WeaponController>();
        var weaponData = new SerializedObject(weapon);
        float existingVelocity = weaponData.FindProperty("projectileSpeed").floatValue;
        WeaponDefinition dagger = Weapon("Dagger", WeaponKind.Dagger, 5, 0.65f, 0f, 1.35f, 1, 0f, 0, 0f);
        WeaponDefinition pistol = Weapon("Pistol", WeaponKind.Pistol, 2, 0.3f, existingVelocity, 0f, 1, 0f, 6, 1.25f);
        WeaponDefinition shotgun = Weapon("Shotgun", WeaponKind.Shotgun, 1, 1.1f, 7f, 0f, 7, 32f, 0, 0f);
        var arsenal = weaponData.FindProperty("arsenal");
        if (arsenal.arraySize == 0)
        {
            arsenal.arraySize = 3;
            arsenal.GetArrayElementAtIndex(0).objectReferenceValue = dagger;
            arsenal.GetArrayElementAtIndex(1).objectReferenceValue = pistol;
            arsenal.GetArrayElementAtIndex(2).objectReferenceValue = shotgun;
        }
        var square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Prototype/Square.png");
        var material = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        var blade = player.transform.Find("Dagger Blade");
        if (blade == null)
        {
            var renderer = new GameObject("Dagger Blade").AddComponent<SpriteRenderer>();
            renderer.sprite = square;
            renderer.sharedMaterial = material;
            renderer.color = new Color(0.9f, 0.96f, 1f);
            renderer.sortingOrder = 12;
            renderer.transform.SetParent(player.transform, false);
            renderer.transform.localPosition = new Vector3(0f, 0.51f, 0f);
            renderer.transform.localScale = new Vector3(0.09f / square.bounds.size.x, 0.72f / square.bounds.size.y, 1f);
            blade = renderer.transform;
        }
        var arc = player.transform.Find("Dagger Sweep");
        if (arc == null)
        {
            arc = new GameObject("Dagger Sweep").transform;
            arc.SetParent(player.transform, false);
            var line = arc.gameObject.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.startWidth = line.endWidth = 0.055f;
            line.startColor = line.endColor = new Color(1f, 0.83f, 0.3f);
            line.sortingOrder = 15;
            line.useWorldSpace = true;
            line.enabled = false;
        }
        weaponData.FindProperty("bladeVisual").objectReferenceValue = blade.gameObject;
        weaponData.FindProperty("gunVisual").objectReferenceValue = player.transform.Find("Barrel").gameObject;
        weaponData.FindProperty("swingArc").objectReferenceValue = arc.GetComponent<LineRenderer>();
        weaponData.ApplyModifiedPropertiesWithoutUndo();

        var basePrefab = AssetDatabase.LoadAssetAtPath<EnemyChaser>("Assets/Prefabs/Combat/CasinoGoon.prefab");
        EnemyDefinition goon = Enemy("Goon", EnemyKind.Chaser, basePrefab, 1f, 1f, new Color(0.95f, 0.32f, 0.3f));
        EnemyDefinition gunner = Enemy("Gunner", EnemyKind.Gunner, Variant(basePrefab, "Gunner", new Color(0.72f, 0.4f, 1f), 1f),
            1f, 0.5f, new Color(0.72f, 0.4f, 1f));
        EnemyDefinition charger = Enemy("Charger", EnemyKind.Charger, Variant(basePrefab, "Charger", new Color(1f, 0.65f, 0.2f), 1f),
            1.5f, 0.7f, new Color(1f, 0.65f, 0.2f));
        EnemyDefinition boss = Enemy("ThePitBoss", EnemyKind.Boss, Variant(basePrefab, "ThePitBoss", new Color(1f, 0.82f, 0.25f), 2f),
            12f, 0.4f, new Color(1f, 0.82f, 0.25f));
        ConfigureCampaign(goon, gunner, charger, boss);
        ConfigureUpgrades();
        if (!roots.Any(root => root.GetComponent<ArenaCombatView>() != null)) CreateHud(weapon, spawner);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save Phase 5 Arena integration.");
        if (previous.isLoaded) SceneManager.SetActiveScene(previous);
        if (opened) EditorSceneManager.CloseScene(scene, true);
        return "Integrated three weapons, three enemies, Pit Boss, five arenas, eight merchant upgrades and five slot jackpot upgrades.";
    }

    private static WeaponDefinition Weapon(string name, WeaponKind kind, int damage, float cooldown, float velocity,
        float range, int pellets, float spread, int magazine, float reload)
    {
        var data = Asset<WeaponDefinition>(Content + "/" + name + ".asset", out var asset);
        if (!created) return asset;
        data.FindProperty("displayName").stringValue = name;
        data.FindProperty("kind").enumValueIndex = (int)kind;
        data.FindProperty("damage").intValue = damage;
        data.FindProperty("cooldown").floatValue = cooldown;
        data.FindProperty("projectileSpeed").floatValue = velocity;
        data.FindProperty("range").floatValue = range;
        data.FindProperty("pelletCount").intValue = pellets;
        data.FindProperty("spreadAngle").floatValue = spread;
        data.FindProperty("magazineSize").intValue = magazine;
        data.FindProperty("reloadSeconds").floatValue = reload;
        data.ApplyModifiedPropertiesWithoutUndo();
        return asset;
    }

    private static EnemyChaser Variant(EnemyChaser source, string name, Color tint, float scale)
    {
        string path = "Assets/Prefabs/Combat/" + name + ".prefab";
        var existing = AssetDatabase.LoadAssetAtPath<EnemyChaser>(path);
        if (existing != null) return existing;
        var root = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(source));
        try
        {
            root.name = name;
            root.transform.localScale *= scale;
            root.GetComponent<SpriteRenderer>().color = tint;
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
        return AssetDatabase.LoadAssetAtPath<EnemyChaser>(path);
    }

    private static EnemyDefinition Enemy(string name, EnemyKind kind, EnemyChaser prefab, float health, float speed, Color tint)
    {
        var data = Asset<EnemyDefinition>(Content + "/" + name + ".asset", out var asset);
        if (!created) return asset;
        data.FindProperty("displayName").stringValue = kind == EnemyKind.Boss ? "THE PIT BOSS" : name.ToUpperInvariant();
        data.FindProperty("kind").enumValueIndex = (int)kind;
        data.FindProperty("prefab").objectReferenceValue = prefab;
        data.FindProperty("healthMultiplier").floatValue = health;
        data.FindProperty("speedMultiplier").floatValue = speed;
        data.FindProperty("tint").colorValue = tint;
        data.FindProperty("projectilePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Projectile>("Assets/Prefabs/Combat/Projectile.prefab");
        data.FindProperty("attackInterval").floatValue = kind == EnemyKind.Boss ? 2f : 2.2f;
        data.ApplyModifiedPropertiesWithoutUndo();
        return asset;
    }

    private static void ConfigureCampaign(EnemyDefinition goon, EnemyDefinition gunner, EnemyDefinition charger, EnemyDefinition boss)
    {
        var campaign = AssetDatabase.LoadAssetAtPath<ArenaCampaign>("Assets/Data/Progression/PrototypeCampaign.asset");
        var data = new SerializedObject(campaign);
        var levels = data.FindProperty("levels");
        int previousCount = levels.arraySize;
        if (previousCount >= 5) return;
        levels.arraySize = 5;
        string[] names = { "THE BUY-IN", "DOUBLE DOWN", "LOADED DICE", "HIGH STAKES", "THE PIT BOSS" };
        int[] counts = { 8, 10, 14, 18, 9 };
        for (int i = 0; i < 5; i++)
        {
            var level = levels.GetArrayElementAtIndex(i);
            if (i >= previousCount)
            {
                level.FindPropertyRelative("title").stringValue = names[i];
                level.FindPropertyRelative("enemyCount").intValue = counts[i];
                level.FindPropertyRelative("spawnInterval").floatValue = i == 4 ? 1f : 0.8f - i * 0.08f;
                level.FindPropertyRelative("enemySpeed").floatValue = 2.3f + i * 0.12f;
                level.FindPropertyRelative("enemyHealth").intValue = 3 + i;
                level.FindPropertyRelative("cashPerEnemy").intValue = 5 + i;
                level.FindPropertyRelative("clearUpgrade").objectReferenceValue = null;
            }
            EnemyDefinition[] roster = i == 0 ? new[] { goon } : i == 1 ? new[] { goon, goon, gunner }
                : new[] { goon, gunner, goon, charger };
            var entries = level.FindPropertyRelative("enemyRoster");
            entries.arraySize = roster.Length;
            for (int j = 0; j < roster.Length; j++) entries.GetArrayElementAtIndex(j).objectReferenceValue = roster[j];
            level.FindPropertyRelative("boss").objectReferenceValue = i == 4 ? boss : null;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static UpgradeDefinition Upgrade(string id, string name, string description, bool jackpot,
        params (RunStat Stat, ModifierOperation Operation, float Amount)[] modifiers)
    {
        var data = Asset<UpgradeDefinition>(Casino + "/" + id + ".asset", out var asset);
        if (!created) return asset;
        data.FindProperty("displayName").stringValue = name;
        data.FindProperty("description").stringValue = description;
        data.FindProperty("rarity").enumValueIndex = (int)(jackpot ? UpgradeRarity.Rare : UpgradeRarity.Common);
        data.FindProperty("maxStacks").intValue = jackpot ? 1 : 3;
        var entries = data.FindProperty("modifiers");
        entries.arraySize = modifiers.Length;
        for (int i = 0; i < modifiers.Length; i++)
        {
            var entry = entries.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("stat").enumValueIndex = (int)modifiers[i].Stat;
            entry.FindPropertyRelative("operation").enumValueIndex = (int)modifiers[i].Operation;
            entry.FindPropertyRelative("amount").floatValue = modifiers[i].Amount;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        return asset;
    }

    private static void ConfigureUpgrades()
    {
        var reach = Upgrade("LongReach", "Long Reach", "+25% melee reach", false, (RunStat.AttackRange, ModifierOperation.AdditivePercent, 0.25f));
        var hands = Upgrade("QuickHands", "Quick Hands", "+30% reload speed", false, (RunStat.ReloadSpeed, ModifierOperation.AdditivePercent, 0.3f));
        var magnet = Upgrade("Scavenger", "Scavenger", "+50% cash collection radius", false, (RunStat.PickupRange, ModifierOperation.AdditivePercent, 0.5f));
        var catalog = AssetDatabase.LoadAssetAtPath<MerchantCatalog>(Casino + "/MerchantCatalog.asset");
        var data = new SerializedObject(catalog);
        var offers = data.FindProperty("statOffers");
        foreach (var upgrade in new[] { reach, hands, magnet })
        {
            bool present = false;
            for (int i = 0; i < offers.arraySize; i++)
                present |= offers.GetArrayElementAtIndex(i).FindPropertyRelative("upgrade").objectReferenceValue == upgrade;
            if (present) continue;
            int index = offers.arraySize++;
            var entry = offers.GetArrayElementAtIndex(index);
            entry.FindPropertyRelative("upgrade").objectReferenceValue = upgrade;
            entry.FindPropertyRelative("price").intValue = 25;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        var jackpots = new[]
        {
            Upgrade("BulletStorm", "Bullet Storm", "+4 projectiles per firearm attack", true,
                (RunStat.ProjectileCount, ModifierOperation.Flat, 4f)),
            Upgrade("DoubleDown", "Double Down", "Double damage, 25% less max health", true,
                (RunStat.Damage, ModifierOperation.Multiplier, 2f), (RunStat.MaxHealth, ModifierOperation.Multiplier, 0.75f)),
            Upgrade("GlassCannon", "Glass Cannon", "Triple damage, half max health", true,
                (RunStat.Damage, ModifierOperation.Multiplier, 3f), (RunStat.MaxHealth, ModifierOperation.Multiplier, 0.5f)),
            Upgrade("TimeThief", "Time Thief", "+75% attack speed and +10% movement", true,
                (RunStat.FireRate, ModifierOperation.AdditivePercent, 0.75f), (RunStat.MoveSpeed, ModifierOperation.AdditivePercent, 0.1f)),
            Upgrade("RoyalArsenal", "Royal Arsenal", "+50% reach, +2 projectiles, +50% reload speed", true,
                (RunStat.AttackRange, ModifierOperation.AdditivePercent, 0.5f), (RunStat.ProjectileCount, ModifierOperation.Flat, 2f),
                (RunStat.ReloadSpeed, ModifierOperation.AdditivePercent, 0.5f))
        };
        var slots = AssetDatabase.LoadAssetAtPath<CasinoGameDefinition>(Casino + "/OverkillSlots.asset");
        var slotsData = new SerializedObject(slots);
        var pool = slotsData.FindProperty("outcomes").GetArrayElementAtIndex(3).FindPropertyRelative("upgradePool");
        if (pool.arraySize == 0)
        {
            pool.arraySize = jackpots.Length;
            for (int i = 0; i < jackpots.Length; i++) pool.GetArrayElementAtIndex(i).objectReferenceValue = jackpots[i];
            slotsData.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void CreateHud(WeaponController weapon, ArenaSpawner spawner)
    {
        var root = new GameObject("Combat HUD", typeof(Canvas), typeof(CanvasScaler));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 15;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        TMP_Text Text(string name, Vector2 anchor, Vector2 position, Vector2 size, float fontSize, Color color)
        {
            var text = new GameObject(name, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.rectTransform.SetParent(root.transform, false);
            text.rectTransform.anchorMin = text.rectTransform.anchorMax = anchor;
            text.rectTransform.anchoredPosition = position;
            text.rectTransform.sizeDelta = size;
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }
        var status = Text("Weapon Status", new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(700f, 45f), 25f, Color.white);
        var controls = Text("Weapon Controls", new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(1000f, 34f), 17f, new Color(1f, 0.83f, 0.4f));
        controls.text = "1  DAGGER     2  PISTOL     3  SHOTGUN     |     R  RELOAD     |     HOLD LEFT MOUSE  ATTACK";
        var boss = Text("Boss Health", new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(600f, 48f), 27f, new Color(1f, 0.45f, 0.3f));
        var view = root.AddComponent<ArenaCombatView>();
        var data = new SerializedObject(view);
        data.FindProperty("weapon").objectReferenceValue = weapon;
        data.FindProperty("spawner").objectReferenceValue = spawner;
        data.FindProperty("status").objectReferenceValue = status;
        data.FindProperty("bossText").objectReferenceValue = boss;
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}
