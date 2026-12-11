using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BuildArena
{
    private const string ScenePath = "Assets/Scenes/Arena.unity";
    private const string ArtFolder = "Assets/Art/Prototype";
    private const string PrefabFolder = "Assets/Prefabs/Combat";
    private const string ProgressionFolder = "Assets/Data/Progression";

    public static string Build()
    {
        Directory.CreateDirectory(ArtFolder);
        Directory.CreateDirectory(PrefabFolder);

        Sprite circle = LoadOrCreateSprite("Circle.png", true);
        Sprite square = LoadOrCreateSprite("Square.png", false);
        Projectile projectilePrefab = CreateProjectilePrefab(circle);
        CashPickup cashPrefab = CreateCashPrefab(circle);
        EnemyChaser enemyPrefab = CreateEnemyPrefab(circle);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera camera = CreateCamera();
        CreateArenaFloor(square);
        CreateArenaWalls(square);

        GameObject loopObject = new GameObject("Arena Run");
        ArenaLoop loop = loopObject.AddComponent<ArenaLoop>();

        GameObject playerObject = new GameObject("Player");
        playerObject.tag = "Player";
        playerObject.transform.position = Vector3.zero;
        SpriteRenderer playerRenderer = playerObject.AddComponent<SpriteRenderer>();
        playerRenderer.sprite = circle;
        playerRenderer.color = new Color(0.18f, 0.92f, 0.82f);
        playerRenderer.sortingOrder = 10;
        playerObject.transform.localScale = Vector3.one * 1.275f;
        Rigidbody2D playerBody = playerObject.AddComponent<Rigidbody2D>();
        playerBody.gravityScale = 0f;
        playerBody.constraints = RigidbodyConstraints2D.FreezeRotation;
        playerBody.interpolation = RigidbodyInterpolation2D.Interpolate;
        playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D playerCollider = playerObject.AddComponent<CircleCollider2D>();
        playerCollider.radius = 0.14f;
        Health playerHealth = playerObject.AddComponent<Health>();
        playerHealth.Configure(6, 0.55f);
        WeaponController weapon = playerObject.AddComponent<WeaponController>();
        weapon.Configure(projectilePrefab, 5f, 16f, 1);
        PlayerController player = playerObject.AddComponent<PlayerController>();
        player.Configure(weapon, camera, loop, PlayerController.DefaultMoveSpeed);

        GameObject barrel = new GameObject("Barrel");
        barrel.transform.SetParent(playerObject.transform, false);
        barrel.transform.localPosition = new Vector3(0f, 0.48f, 0f);
        barrel.transform.localScale = new Vector3(0.2f, 0.48f, 1f);
        SpriteRenderer barrelRenderer = barrel.AddComponent<SpriteRenderer>();
        barrelRenderer.sprite = square;
        barrelRenderer.color = new Color(1f, 0.78f, 0.33f);
        barrelRenderer.sortingOrder = 11;

        GameObject spawnerObject = new GameObject("Enemy Spawner");
        ArenaSpawner spawner = spawnerObject.AddComponent<ArenaSpawner>();
        spawner.Configure(enemyPrefab, cashPrefab, player.transform, loop);
        loop.Configure(player, spawner);
        AssignCampaign(loop, GetOrCreateCampaign());

        EditorSceneManager.SaveScene(scene, ScenePath);
        RegisterArena();

        AssetDatabase.SaveAssets();
        return "Created " + ScenePath + " with player, arena bounds, weapon, enemy, cash, and run loop. Added Arena to Build Settings.";
    }

    public static string ConfigureCampaign()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.isLoaded || scene.isDirty)
            throw new InvalidOperationException("Open the saved Arena in Edit Mode before configuring its campaign.");

        ArenaLoop loop = scene.GetRootGameObjects().Select(root => root.GetComponent<ArenaLoop>()).Single(component => component != null);
        ArenaCampaign campaign = GetOrCreateCampaign();
        AssignCampaign(loop, campaign);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save the Arena campaign reference.");

        RegisterArena();
        AssetDatabase.SaveAssets();
        return "Configured " + campaign.LevelCount + " levels on " + ScenePath + ".";
    }

    private static void RegisterArena()
    {
        EditorBuildSettingsScene[] otherScenes = EditorBuildSettings.scenes.Where(scene => scene.path != ScenePath).ToArray();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }.Concat(otherScenes).ToArray();
    }

    private static void AssignCampaign(ArenaLoop loop, ArenaCampaign campaign)
    {
        var serialized = new SerializedObject(loop);
        var property = serialized.FindProperty("campaign");
        if (property.objectReferenceValue == null)
        {
            property.objectReferenceValue = campaign;
            serialized.ApplyModifiedProperties();
        }
    }

    private static ArenaCampaign GetOrCreateCampaign()
    {
        string path = ProgressionFolder + "/PrototypeCampaign.asset";
        ArenaCampaign existing = AssetDatabase.LoadAssetAtPath<ArenaCampaign>(path);
        if (existing != null)
            return existing;

        if (!AssetDatabase.IsValidFolder("Assets/Data"))
            AssetDatabase.CreateFolder("Assets", "Data");
        if (!AssetDatabase.IsValidFolder(ProgressionFolder))
            AssetDatabase.CreateFolder("Assets/Data", "Progression");

        var campaign = ScriptableObject.CreateInstance<ArenaCampaign>();
        var serialized = new SerializedObject(campaign);
        var levels = serialized.FindProperty("levels");
        levels.arraySize = 2;
        ConfigureLevel(levels.GetArrayElementAtIndex(0), "THE BUY-IN", 8, 1f, 2.3f, 3, 5, GetOrCreateClearUpgrade());
        ConfigureLevel(levels.GetArrayElementAtIndex(1), "DOUBLE DOWN", 10, 0.8f, 2.7f, 4, 6, null);
        serialized.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(campaign, path);
        return campaign;
    }

    private static UpgradeDefinition GetOrCreateClearUpgrade()
    {
        string path = ProgressionFolder + "/LoadedChamber.asset";
        UpgradeDefinition existing = AssetDatabase.LoadAssetAtPath<UpgradeDefinition>(path);
        if (existing != null)
            return existing;

        var upgrade = ScriptableObject.CreateInstance<UpgradeDefinition>();
        var serialized = new SerializedObject(upgrade);
        serialized.FindProperty("displayName").stringValue = "Loaded Chamber";
        serialized.FindProperty("description").stringValue = "+1 damage and 20% faster fire in the next arena.";
        serialized.FindProperty("maxStacks").intValue = 1;
        var modifiers = serialized.FindProperty("modifiers");
        modifiers.arraySize = 2;
        ConfigureModifier(modifiers.GetArrayElementAtIndex(0), RunStat.Damage, ModifierOperation.Flat, 1f, 0);
        ConfigureModifier(modifiers.GetArrayElementAtIndex(1), RunStat.FireRate, ModifierOperation.AdditivePercent, 0.2f, 1);
        serialized.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(upgrade, path);
        return upgrade;
    }

    private static void ConfigureLevel(SerializedProperty level, string title, int count, float interval, float speed,
        int health, int cash, UpgradeDefinition reward)
    {
        level.FindPropertyRelative("title").stringValue = title;
        level.FindPropertyRelative("enemyCount").intValue = count;
        level.FindPropertyRelative("spawnInterval").floatValue = interval;
        level.FindPropertyRelative("enemySpeed").floatValue = speed;
        level.FindPropertyRelative("enemyHealth").intValue = health;
        level.FindPropertyRelative("cashPerEnemy").intValue = cash;
        level.FindPropertyRelative("clearUpgrade").objectReferenceValue = reward;
    }

    private static void ConfigureModifier(SerializedProperty modifier, RunStat stat, ModifierOperation operation,
        float amount, int duration)
    {
        modifier.FindPropertyRelative("stat").enumValueIndex = (int)stat;
        modifier.FindPropertyRelative("operation").enumValueIndex = (int)operation;
        modifier.FindPropertyRelative("amount").floatValue = amount;
        modifier.FindPropertyRelative("durationLevels").intValue = duration;
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6.8f;
        camera.backgroundColor = new Color(0.055f, 0.035f, 0.085f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();
        return camera;
    }

    private static void CreateArenaFloor(Sprite square)
    {
        GameObject floor = new GameObject("Casino Floor");
        SpriteRenderer renderer = floor.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = new Color(0.12f, 0.085f, 0.18f);
        renderer.sortingOrder = -20;
        SetSpriteDimensions(floor.transform, square, new Vector2(21f, 13f));

        for (int i = -8; i <= 8; i += 2)
        {
            GameObject stripe = new GameObject("Floor Inlay");
            stripe.transform.position = new Vector3(i, 0f, 0f);
            SetSpriteDimensions(stripe.transform, square, new Vector2(0.035f, 12.4f));
            SpriteRenderer stripeRenderer = stripe.AddComponent<SpriteRenderer>();
            stripeRenderer.sprite = square;
            stripeRenderer.color = new Color(0.23f, 0.15f, 0.31f, 0.5f);
            stripeRenderer.sortingOrder = -19;
        }
    }

    private static void CreateArenaWalls(Sprite square)
    {
        CreateWall("Left Rail", new Vector2(-10f, 0f), new Vector2(0.6f, 12.5f), square);
        CreateWall("Right Rail", new Vector2(10f, 0f), new Vector2(0.6f, 12.5f), square);
        CreateWall("Top Rail", new Vector2(0f, 6.15f), new Vector2(20.3f, 0.6f), square);
        CreateWall("Bottom Rail", new Vector2(0f, -6.15f), new Vector2(20.3f, 0.6f), square);
    }

    private static void CreateWall(string name, Vector2 position, Vector2 size, Sprite square)
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = position;
        SetSpriteDimensions(wall.transform, square, size);
        SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = new Color(0.88f, 0.49f, 0.28f);
        renderer.sortingOrder = 2;
        wall.AddComponent<BoxCollider2D>().size = square.bounds.size;
    }

    private static void SetSpriteDimensions(Transform target, Sprite sprite, Vector2 size)
    {
        Vector3 spriteSize = sprite.bounds.size;
        target.localScale = new Vector3(size.x / spriteSize.x, size.y / spriteSize.y, 1f);
    }

    private static Projectile CreateProjectilePrefab(Sprite circle)
    {
        GameObject projectile = new GameObject("Projectile");
        SpriteRenderer renderer = projectile.AddComponent<SpriteRenderer>();
        renderer.sprite = circle;
        renderer.color = new Color(1f, 0.86f, 0.44f);
        renderer.sortingOrder = 8;
        projectile.transform.localScale = Vector3.one * 0.24f;
        Rigidbody2D body = projectile.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D collider = projectile.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.14f;
        Projectile behavior = projectile.AddComponent<Projectile>();
        PrefabUtility.SaveAsPrefabAsset(projectile, PrefabFolder + "/Projectile.prefab");
        UnityEngine.Object.DestroyImmediate(projectile);
        return AssetDatabase.LoadAssetAtPath<Projectile>(PrefabFolder + "/Projectile.prefab");
    }

    private static CashPickup CreateCashPrefab(Sprite circle)
    {
        GameObject pickup = new GameObject("Cash Pickup");
        SpriteRenderer renderer = pickup.AddComponent<SpriteRenderer>();
        renderer.sprite = circle;
        renderer.color = new Color(1f, 0.78f, 0.23f);
        renderer.sortingOrder = 6;
        pickup.transform.localScale = Vector3.one * 0.42f;
        Rigidbody2D body = pickup.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        CircleCollider2D collider = pickup.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.16f;
        CashPickup behavior = pickup.AddComponent<CashPickup>();
        PrefabUtility.SaveAsPrefabAsset(pickup, PrefabFolder + "/CashPickup.prefab");
        UnityEngine.Object.DestroyImmediate(pickup);
        return AssetDatabase.LoadAssetAtPath<CashPickup>(PrefabFolder + "/CashPickup.prefab");
    }

    private static EnemyChaser CreateEnemyPrefab(Sprite circle)
    {
        GameObject enemy = new GameObject("Casino Goon");
        SpriteRenderer renderer = enemy.AddComponent<SpriteRenderer>();
        renderer.sprite = circle;
        renderer.color = new Color(0.94f, 0.23f, 0.41f);
        renderer.sortingOrder = 5;
        enemy.transform.localScale = Vector3.one * 1.26f;
        Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D collider = enemy.AddComponent<CircleCollider2D>();
        collider.radius = 0.13f;
        Health health = enemy.AddComponent<Health>();
        health.Configure(3);
        EnemyChaser behavior = enemy.AddComponent<EnemyChaser>();
        PrefabUtility.SaveAsPrefabAsset(enemy, PrefabFolder + "/CasinoGoon.prefab");
        UnityEngine.Object.DestroyImmediate(enemy);
        return AssetDatabase.LoadAssetAtPath<EnemyChaser>(PrefabFolder + "/CasinoGoon.prefab");
    }

    private static Sprite LoadOrCreateSprite(string fileName, bool circle)
    {
        string path = ArtFolder + "/" + fileName;
        if (!File.Exists(path))
        {
            const int size = 32;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f - size * 0.5f) / (size * 0.5f);
                float ny = (y + 0.5f - size * 0.5f) / (size * 0.5f);
                bool inside = !circle || nx * nx + ny * ny <= 1f;
                pixels[y * size + x] = inside ? Color.white : Color.clear;
            }
            texture.SetPixels(pixels);
            texture.Apply();
            string absolutePath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, path);
            File.WriteAllBytes(absolutePath, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32f;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
