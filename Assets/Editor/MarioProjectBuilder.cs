using System;
using System.IO;
using Cinemachine;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class MarioProjectBuilder
{
    private const string PendingFlagPath = "Temp/pending_mario_upgrade_v4.flag";
    private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    private const string Level1Path = "Assets/Scenes/MainScene.unity";
    private const string Level2Path = "Assets/Scenes/Level2.unity";
    private const string Level3Path = "Assets/Scenes/Level3.unity";
    private const string CoinPrefabPath = "Assets/Prefabs/Coin.prefab";
    private const string MushroomPrefabPath = "Assets/Prefabs/Mushroom.prefab";

    private const float TilePitch = 1.28f;
    private const float GroundY = -3.86f;
    private const float GroundTopY = -3.22f;

    static MarioProjectBuilder()
    {
        EditorApplication.delayCall += TryRunPendingUpgrade;
    }

    static void TryRunPendingUpgrade()
    {
        if (Application.isBatchMode) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (!File.Exists(PendingFlagPath)) return;

        File.Delete(PendingFlagPath);
        BuildAll();
    }

    [MenuItem("MarioBOS/Apply Full Project Upgrade")]
    public static void BuildAll()
    {
        try
        {
            Debug.Log("[MarioProjectBuilder] Starting Pass-4 Grand Finale upgrade...");

            ConfigureAllSprites();
            EnsureTagsAndLayers();

            GameObject coinPrefab = EnsureCoinPrefab();
            GameObject mushroomPrefab = EnsureMushroomPrefab();

            UpgradeLevel1(coinPrefab, mushroomPrefab);
            BuildLevel2(coinPrefab, mushroomPrefab);
            BuildLevel3(coinPrefab, mushroomPrefab);
            UpgradeMainMenu();
            UpdateBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AuditAllScenesAndPrefabs();

            EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
            Debug.Log("[MarioProjectBuilder] ALL PASS-4 GRAND FINALE UPGRADES COMPLETED SUCCESSFULLY!");
        }
        catch (Exception ex)
        {
            Debug.LogError("[MarioProjectBuilder] FAILED: " + ex);
            throw;
        }
    }

    // -------------------------------------------------------------------------
    // 1. SPRITE IMPORT CONSISTENCY
    // -------------------------------------------------------------------------
    static void ConfigureAllSprites()
    {
        string[] worldSprites =
        {
            "Assets/Sprites/brick.png",
            "Assets/Sprites/bush.png",
            "Assets/Sprites/cloud.png",
            "Assets/Sprites/coin.png",
            "Assets/Sprites/flagpole.png",
            "Assets/Sprites/goomba.png",
            "Assets/Sprites/ground.png",
            "Assets/Sprites/ground_long.png",
            "Assets/Sprites/ground_tile.png",
            "Assets/Sprites/pipe.png",
            "Assets/Sprites/player.png",
            "Assets/Sprites/question_block.png",
            "Assets/Sprites/sky_background.png",
            // Player animation frames
            "Assets/Sprites/Player/player_idle.png",
            "Assets/Sprites/Player/player_walk1.png",
            "Assets/Sprites/Player/player_walk2.png",
            "Assets/Sprites/Player/player_walk3.png",
            "Assets/Sprites/Player/player_jump.png",
            "Assets/Sprites/Player/player_fall.png",
            // Themes
            "Assets/Sprites/Themes/ground_sunset.png",
            "Assets/Sprites/Themes/ground_tile_sunset.png",
            "Assets/Sprites/Themes/brick_sunset.png",
            "Assets/Sprites/Themes/ground_night.png",
            "Assets/Sprites/Themes/ground_tile_night.png",
            "Assets/Sprites/Themes/brick_night.png",
            "Assets/Sprites/Themes/pipe_day_std.png",
            "Assets/Sprites/Themes/pipe_day_med.png",
            "Assets/Sprites/Themes/pipe_day_tall.png",
            "Assets/Sprites/Themes/pipe_sunset_std.png",
            "Assets/Sprites/Themes/pipe_sunset_med.png",
            "Assets/Sprites/Themes/pipe_sunset_tall.png",
            "Assets/Sprites/Themes/pipe_night_std.png",
            "Assets/Sprites/Themes/pipe_night_med.png",
            "Assets/Sprites/Themes/pipe_night_tall.png",
            // Blocks, Items, Enemies, Decorations
            "Assets/Sprites/Blocks/question_block_used.png",
            "Assets/Sprites/Blocks/castle.png",
            "Assets/Sprites/Blocks/flagpole_tall.png",
            "Assets/Sprites/Blocks/checkpoint_off.png",
            "Assets/Sprites/Blocks/checkpoint_on.png",
            "Assets/Sprites/Blocks/moving_platform.png",
            "Assets/Sprites/Blocks/boss_gate.png",
            "Assets/Sprites/Items/mushroom.png",
            "Assets/Sprites/Items/mushroom_1up.png",
            "Assets/Sprites/Items/piranha_plant_closed.png",
            "Assets/Sprites/Items/piranha_plant_open.png",
            "Assets/Sprites/Items/miniboss.png",
            "Assets/Sprites/Decorations/grass_tuft.png",
            "Assets/Sprites/Decorations/flower.png",
            "Assets/Sprites/Decorations/rock_small.png",
            "Assets/Sprites/Decorations/lantern.png",
            "Assets/Sprites/Decorations/star_sparkle.png"
        };
        foreach (string path in worldSprites)
            ConfigureSprite(path, 50f, FilterMode.Point, Vector4.zero, TextureWrapMode.Clamp);

        ConfigureSprite("Assets/Sprites/Backgrounds/bg_day.png", 50f, FilterMode.Point, Vector4.zero, TextureWrapMode.Repeat);
        ConfigureSprite("Assets/Sprites/Backgrounds/bg_sunset.png", 50f, FilterMode.Point, Vector4.zero, TextureWrapMode.Repeat);
        ConfigureSprite("Assets/Sprites/Backgrounds/bg_night.png", 50f, FilterMode.Point, Vector4.zero, TextureWrapMode.Repeat);

        // UI Sprites (PPU=100, Point)
        string[] uiFlat =
        {
            "Assets/Sprites/heart_full.png",
            "Assets/Sprites/heart_empty.png",
            "Assets/Sprites/coin_icon.png",
            "Assets/Sprites/UI/ui_slider_handle.png",
            "Assets/Sprites/UI/icon_world.png",
            "Assets/Sprites/UI/icon_pause.png",
            "Assets/Sprites/UI/icon_check.png",
            "Assets/Sprites/UI/icon_trophy.png",
            "Assets/Sprites/UI/icon_star.png",
            "Assets/Sprites/UI/icon_star_empty.png",
            "Assets/Sprites/UI/icon_clock.png",
            "Assets/Sprites/UI/map_node.png",
            "Assets/Sprites/UI/map_path_dot.png"
        };
        foreach (string path in uiFlat)
            ConfigureSprite(path, 100f, FilterMode.Point, Vector4.zero, TextureWrapMode.Clamp);

        ConfigureSprite("Assets/Sprites/UI/ui_panel.png", 100f, FilterMode.Point, new Vector4(12, 12, 12, 12), TextureWrapMode.Clamp);
        ConfigureSprite("Assets/Sprites/UI/ui_hud_pill.png", 100f, FilterMode.Point, new Vector4(12, 12, 12, 12), TextureWrapMode.Clamp);
        ConfigureSprite("Assets/Sprites/UI/ui_button.png", 100f, FilterMode.Point, new Vector4(8, 8, 8, 8), TextureWrapMode.Clamp);
        ConfigureSprite("Assets/Sprites/UI/ui_slider_bg.png", 100f, FilterMode.Point, new Vector4(6, 6, 6, 6), TextureWrapMode.Clamp);
        ConfigureSprite("Assets/Sprites/UI/ui_slider_fill.png", 100f, FilterMode.Point, new Vector4(6, 6, 6, 6), TextureWrapMode.Clamp);
        ConfigureSprite("Assets/Sprites/UI/ui_badge_gold.png", 100f, FilterMode.Point, new Vector4(8, 8, 8, 8), TextureWrapMode.Clamp);

        AssetDatabase.Refresh();
    }

    static void ConfigureSprite(string path, float ppu, FilterMode filterMode, Vector4 border, TextureWrapMode wrapMode)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("[MarioProjectBuilder] TextureImporter not found at: " + path);
            return;
        }

        bool changed = false;
        if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; }
        if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; }
        if (Mathf.Abs(importer.spritePixelsPerUnit - ppu) > 0.01f) { importer.spritePixelsPerUnit = ppu; changed = true; }
        if (importer.filterMode != filterMode) { importer.filterMode = filterMode; changed = true; }
        if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
        if (importer.wrapMode != wrapMode) { importer.wrapMode = wrapMode; changed = true; }
        if (importer.spriteBorder != border) { importer.spriteBorder = border; changed = true; }
        if (importer.textureCompression != TextureImporterCompression.Uncompressed) { importer.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }

        if (changed) importer.SaveAndReimport();
    }

    static void EnsureTagsAndLayers()
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        EnsureTag(tagsProp, "Ground");
        EnsureTag(tagsProp, "Enemy");
        EnsureTag(tagsProp, "goomba");
        EnsureTag(tagsProp, "Coin");
        tagManager.ApplyModifiedProperties();
    }

    static void EnsureTag(SerializedProperty tagsProp, string tag)
    {
        for (int i = 0; i < tagsProp.arraySize; i++)
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag) return;
        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
    }

    static Sprite LoadSprite(string path)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) Debug.LogError("[MarioProjectBuilder] Failed to load Sprite: " + path);
        return s;
    }

    static TMP_FontAsset LoadDefaultFont()
    {
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        return font != null ? font : TMP_Settings.defaultFontAsset;
    }

    static TMP_FontAsset LoadTitleFont()
    {
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset");
        return font != null ? font : LoadDefaultFont();
    }

    // -------------------------------------------------------------------------
    // 2. PREFABS (COIN & SUPER MUSHROOM)
    // -------------------------------------------------------------------------
    static GameObject EnsureCoinPrefab()
    {
        Directory.CreateDirectory("Assets/Prefabs");
        GameObject tempCoin = new GameObject("Coin");
        tempCoin.tag = "Coin";

        SpriteRenderer sr = tempCoin.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Assets/Sprites/coin.png");
        sr.sortingOrder = 2;

        BoxCollider2D col = tempCoin.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.85f, 1.0f);

        Coin coinScript = tempCoin.AddComponent<Coin>();
        coinScript.animateBob = true;
        coinScript.bobAmplitude = 0.08f;
        coinScript.bobSpeed = 3.2f;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(tempCoin, CoinPrefabPath);
        UnityEngine.Object.DestroyImmediate(tempCoin);
        return prefab;
    }

    static GameObject EnsureMushroomPrefab()
    {
        Directory.CreateDirectory("Assets/Prefabs");
        GameObject tempMush = new GameObject("Mushroom");

        SpriteRenderer sr = tempMush.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Assets/Sprites/Items/mushroom.png");
        sr.sortingOrder = 2;

        Rigidbody2D rb = tempMush.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        CapsuleCollider2D col = tempMush.AddComponent<CapsuleCollider2D>();
        col.direction = CapsuleDirection2D.Vertical;
        col.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/ZeroFriction.physicsMaterial2D");
        col.size = new Vector2(0.92f, 1.00f);

        PowerUpMushroom pm = tempMush.AddComponent<PowerUpMushroom>();
        pm.moveSpeed = 2.6f;
        pm.groundLayer = LayerMask.GetMask("Ground");

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(tempMush, MushroomPrefabPath);
        UnityEngine.Object.DestroyImmediate(tempMush);
        return prefab;
    }

    // -------------------------------------------------------------------------
    // 3. UPGRADE LEVEL 1 (MainScene.unity — Day + Hidden Blocks + Animated Player + bgm_day)
    // -------------------------------------------------------------------------
    static void UpgradeLevel1(GameObject coinPrefab, GameObject mushroomPrefab)
    {
        Scene scene = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);
        int groundLayer = LayerMask.NameToLayer("Ground");
        LayerMask groundMask = LayerMask.GetMask("Ground");

        Sprite bgDay = LoadSprite("Assets/Sprites/Backgrounds/bg_day.png");
        Sprite groundSprite = LoadSprite("Assets/Sprites/ground.png");
        Sprite brickSprite = LoadSprite("Assets/Sprites/brick.png");
        Sprite qBlockSprite = LoadSprite("Assets/Sprites/question_block.png");
        Sprite usedBlockSprite = LoadSprite("Assets/Sprites/Blocks/question_block_used.png");
        Sprite pipeDayStd = LoadSprite("Assets/Sprites/Themes/pipe_day_std.png");
        Sprite flagpoleTall = LoadSprite("Assets/Sprites/Blocks/flagpole_tall.png");
        Sprite castleSprite = LoadSprite("Assets/Sprites/Blocks/castle.png");
        Sprite grassTuft = LoadSprite("Assets/Sprites/Decorations/grass_tuft.png");
        Sprite flowerSprite = LoadSprite("Assets/Sprites/Decorations/flower.png");
        Sprite rockSprite = LoadSprite("Assets/Sprites/Decorations/rock_small.png");
        Sprite oneUpSprite = LoadSprite("Assets/Sprites/Items/mushroom_1up.png");

        // Remove OpeningSound & any stray AudioSource
        GameObject openingSound = GameObject.Find("OpeningSound");
        if (openingSound != null) UnityEngine.Object.DestroyImmediate(openingSound);
        foreach (AudioSource strayAudio in UnityEngine.Object.FindObjectsOfType<AudioSource>(true))
            UnityEngine.Object.DestroyImmediate(strayAudio.gameObject);

        // Strip stray invisible colliders from empty container objects
        foreach (string cName in new[] { "Coin", "Bush", "Clauds", "Groundd", "long_ground" })
        {
            GameObject cObj = GameObject.Find(cName);
            if (cObj != null)
                foreach (Collider2D c in cObj.GetComponents<Collider2D>())
                    UnityEngine.Object.DestroyImmediate(c);
        }

        foreach (AudioManager am in UnityEngine.Object.FindObjectsOfType<AudioManager>(true))
            UnityEngine.Object.DestroyImmediate(am.gameObject);

        // Rebuild seamless ground
        foreach (string oldName in new[] { "Groundd", "long_ground", "Level1_FinishExtension", "Level1_CleanGround", "Level1_PolishElements" })
        {
            GameObject g = GameObject.Find(oldName);
            if (g != null) UnityEngine.Object.DestroyImmediate(g);
        }

        GameObject cleanGround = new GameObject("Level1_CleanGround");
        PlaceGroundRow(cleanGround.transform, "Ground", -18.56f, 48, GroundY, groundSprite, Color.white, groundLayer);

        Transform playerTransform = null;
        foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>(true))
        {
            string lower = go.name.ToLowerInvariant();
            if (lower == "ground_tile")
            {
                go.layer = groundLayer;
                go.tag = "Ground";
                go.transform.position = new Vector3(go.transform.position.x, go.transform.position.y, 0f);
                go.transform.localScale = Vector3.one;
                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sortingOrder = 0;
            }
            else if (lower == "pipe")
            {
                go.layer = groundLayer;
                go.tag = "Ground";
                go.transform.position = new Vector3(10.81f, GroundTopY + 0.64f, 0f);
                go.transform.localScale = Vector3.one;
                SpriteRenderer psr = go.GetComponent<SpriteRenderer>();
                if (psr != null) { psr.sprite = pipeDayStd; psr.sortingOrder = 1; }
                BoxCollider2D bc = go.GetComponent<BoxCollider2D>();
                if (bc != null) bc.size = new Vector2(1.24f, 1.28f);
            }
            else if (lower == "brick" || lower == "brick (1)")
            {
                go.layer = groundLayer;
                go.tag = "Ground";
                go.transform.position = new Vector3(go.transform.position.x, -0.83f, 0f);
                go.transform.localScale = Vector3.one;
                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sortingOrder = 1;
                BrickBlock bb = go.GetComponent<BrickBlock>();
                if (bb == null) bb = go.AddComponent<BrickBlock>();
                bb.breakable = true;
            }
            else if (lower == "question_block")
            {
                go.layer = groundLayer;
                go.tag = "Ground";
                go.transform.position = new Vector3(go.transform.position.x, -0.83f, 0f);
                go.transform.localScale = Vector3.one;
                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sortingOrder = 1;
                QuestionBlock qb = go.GetComponent<QuestionBlock>();
                if (qb == null) qb = go.AddComponent<QuestionBlock>();
                qb.rewardType = QuestionBlock.RewardType.Mushroom;
                qb.coinPrefab = coinPrefab;
                qb.mushroomPrefab = mushroomPrefab;
                qb.usedSprite = usedBlockSprite;
            }
            else if (lower == "goomba")
            {
                go.transform.position = new Vector3(go.transform.position.x, -2.62f, 0f);
                foreach (BoxCollider2D oldBox in go.GetComponents<BoxCollider2D>())
                    UnityEngine.Object.DestroyImmediate(oldBox);
                CapsuleCollider2D gCol = go.GetComponent<CapsuleCollider2D>();
                if (gCol == null) gCol = go.AddComponent<CapsuleCollider2D>();
                gCol.direction = CapsuleDirection2D.Horizontal;
                gCol.size = new Vector2(1.04f, 1.00f);
                gCol.offset = new Vector2(0f, -0.10f);
                gCol.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/ZeroFriction.physicsMaterial2D");

                EnemyGoomba eg = go.GetComponent<EnemyGoomba>();
                if (eg != null)
                {
                    Transform wc = go.transform.Find("WallCheck");
                    if (wc == null) { GameObject wcObj = new GameObject("WallCheck"); wcObj.transform.SetParent(go.transform, false); wc = wcObj.transform; }
                    wc.localPosition = new Vector3(-0.56f, 0.1f, 0f);
                    eg.wallCheck = wc;
                    eg.wallCheckDistance = 0.35f;
                    eg.groundLayer = groundMask;
                }
                SpriteRenderer gsr = go.GetComponent<SpriteRenderer>();
                if (gsr != null) gsr.sortingOrder = 3;
            }
            else if (lower == "player")
            {
                playerTransform = SetupPlayerVisualAndPhysics(go, groundMask);
            }
            else if (lower.StartsWith("cloud"))
            {
                go.transform.position = new Vector3(go.transform.position.x, go.transform.position.y, 0f);
                SpriteRenderer csr = go.GetComponent<SpriteRenderer>();
                if (csr != null) csr.sortingOrder = -10;
            }
            else if (lower.StartsWith("bush"))
            {
                go.transform.position = new Vector3(go.transform.position.x, GroundTopY + 0.54f, 0f);
                SpriteRenderer bsr = go.GetComponent<SpriteRenderer>();
                if (bsr != null) bsr.sortingOrder = -3;
            }
            else if (lower == "flagpole")
            {
                go.transform.position = new Vector3(33.59f, GroundTopY + 1.92f, 0f);
                go.transform.localScale = Vector3.one;
                SpriteRenderer fsr = go.GetComponent<SpriteRenderer>();
                if (fsr != null) { fsr.sprite = flagpoleTall; fsr.sortingOrder = 1; }
                BoxCollider2D fcol = go.GetComponent<BoxCollider2D>();
                if (fcol != null) { fcol.isTrigger = true; fcol.size = new Vector2(0.7f, 3.84f); }
            }
            else if (go.GetComponent<Coin>() != null)
            {
                go.transform.position = new Vector3(go.transform.position.x, go.transform.position.y, 0f);
                SpriteRenderer csr = go.GetComponent<SpriteRenderer>();
                if (csr != null) csr.sortingOrder = 2;
            }
            else if (go.GetComponentInChildren<SpriteRenderer>() == null && go.name != "CameraBounds" && !go.name.EndsWith("_Segment"))
            {
                foreach (Collider2D strayCol in go.GetComponents<Collider2D>())
                    if (!strayCol.isTrigger) UnityEngine.Object.DestroyImmediate(strayCol);
            }
        }

        // Bonus Blocks + 2 Hidden Blocks (1-UP & MultiCoin) + Castle + Decorations
        GameObject polish = new GameObject("Level1_PolishElements");
        CreateBrick(polish.transform, "Brick_Bonus1", new Vector3(18.5f, -0.83f, 0f), brickSprite, Color.white, groundLayer);
        CreateQuestionBlock(polish.transform, "QBlock_CoinBonus", new Vector3(19.78f, -0.83f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(polish.transform, "Brick_Bonus2", new Vector3(21.06f, -0.83f, 0f), brickSprite, Color.white, groundLayer);
        InstantiateCoinPrefab(polish.transform, coinPrefab, "Coin_Bonus1", new Vector3(19.78f, 0.55f, 0f));
        InstantiateCoinPrefab(polish.transform, coinPrefab, "Coin_Bonus2", new Vector3(24.5f, -1.6f, 0f));
        InstantiateCoinPrefab(polish.transform, coinPrefab, "Coin_Bonus3", new Vector3(26.0f, -1.6f, 0f));

        // Hidden Blocks in Level 1
        CreateHiddenBlock(polish.transform, "HiddenBlock_L1_1UP", new Vector3(14.05f, 0.85f, 0f),
            HiddenBlock.SecretReward.OneUp, 0, usedBlockSprite, oneUpSprite);
        CreateHiddenBlock(polish.transform, "HiddenBlock_L1_Coins", new Vector3(29.50f, -0.83f, 0f),
            HiddenBlock.SecretReward.MultiCoin, 4, usedBlockSprite, oneUpSprite);

        CreateProp(polish.transform, "Castle", new Vector3(38.4f, GroundTopY + 1.28f, 0f), castleSprite, Color.white, -5, Vector3.one);

        float[] grassXs = { -15.2f, -10.8f, -3.5f, 1.8f, 8.2f, 16.4f, 22.8f, 29.2f };
        for (int i = 0; i < grassXs.Length; i++)
            CreateProp(polish.transform, "GrassTuft_" + i, new Vector3(grassXs[i], GroundTopY + 0.30f, 0f), grassTuft, Color.white, 8, Vector3.one);
        float[] flowerXs = { -14.0f, -2.0f, 6.0f, 21.8f, 30.8f };
        for (int i = 0; i < flowerXs.Length; i++)
            CreateProp(polish.transform, "Flower_" + i, new Vector3(flowerXs[i], GroundTopY + 0.32f, 0f), flowerSprite, Color.white, -3, Vector3.one);
        float[] rockXs = { -5.2f, 12.6f, 27.6f };
        for (int i = 0; i < rockXs.Length; i++)
            CreateProp(polish.transform, "Rock_" + i, new Vector3(rockXs[i], GroundTopY + 0.30f, 0f), rockSprite, Color.white, -3, Vector3.one);

        GameObject oldBg = GameObject.Find("ThemeBackground");
        if (oldBg != null) UnityEngine.Object.DestroyImmediate(oldBg);
        CreateParallaxBackground("ThemeBackground", bgDay, Camera.main != null ? Camera.main.transform : null);

        ConfigureCameraAndConfiner(Camera.main, playerTransform, new Color(0.47f, 0.78f, 1f, 1f), -18.0f, 41.5f, -4.5f, 9.0f);

        GameHUD hud = BuildOrReplaceHUD();
        EnsureEventSystem();

        GameManager gm = UnityEngine.Object.FindObjectOfType<GameManager>();
        if (gm == null) { GameObject gmObj = new GameObject("GameManager"); gm = gmObj.AddComponent<GameManager>(); }
        gm.levelIndex = 0;
        gm.levelDisplayName = "WORLD 1-1";
        gm.levelThemeSubtitle = "PADANG RUMPUT";
        gm.levelBgmTrack = "bgm_day";
        gm.nextSceneName = "Level2";
        gm.levelTimeLimit = 180f;
        gm.coinStarTarget = 4;     // 4 dari 6 koin terlihat (plus 4 rahasia!)
        gm.scoreStarTarget = 2200;
        gm.hud = hud;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, Level1Path);
        Debug.Log("[MarioProjectBuilder] Upgraded Level 1: " + Level1Path);
    }

    // -------------------------------------------------------------------------
    // 4. BUILD LEVEL 2 (Senja — Piranha Plant + Moving Platforms + Hidden Blocks + bgm_sunset)
    // -------------------------------------------------------------------------
    static void BuildLevel2(GameObject coinPrefab, GameObject mushroomPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        int groundLayer = LayerMask.NameToLayer("Ground");
        LayerMask groundMask = LayerMask.GetMask("Ground");

        Sprite bgSunset = LoadSprite("Assets/Sprites/Backgrounds/bg_sunset.png");
        Sprite groundSunset = LoadSprite("Assets/Sprites/Themes/ground_sunset.png");
        Sprite groundTileSunset = LoadSprite("Assets/Sprites/Themes/ground_tile_sunset.png");
        Sprite brickSunset = LoadSprite("Assets/Sprites/Themes/brick_sunset.png");
        Sprite pipeStd = LoadSprite("Assets/Sprites/Themes/pipe_sunset_std.png");
        Sprite pipeMed = LoadSprite("Assets/Sprites/Themes/pipe_sunset_med.png");
        Sprite pipeTall = LoadSprite("Assets/Sprites/Themes/pipe_sunset_tall.png");
        Sprite qBlockSprite = LoadSprite("Assets/Sprites/question_block.png");
        Sprite usedBlockSprite = LoadSprite("Assets/Sprites/Blocks/question_block_used.png");
        Sprite cloudSprite = LoadSprite("Assets/Sprites/cloud.png");
        Sprite bushSprite = LoadSprite("Assets/Sprites/bush.png");
        Sprite flagpoleTall = LoadSprite("Assets/Sprites/Blocks/flagpole_tall.png");
        Sprite castleSprite = LoadSprite("Assets/Sprites/Blocks/castle.png");
        Sprite cpOff = LoadSprite("Assets/Sprites/Blocks/checkpoint_off.png");
        Sprite cpOn = LoadSprite("Assets/Sprites/Blocks/checkpoint_on.png");
        Sprite movingPlatSprite = LoadSprite("Assets/Sprites/Blocks/moving_platform.png");
        Sprite piranhaClosed = LoadSprite("Assets/Sprites/Items/piranha_plant_closed.png");
        Sprite piranhaOpen = LoadSprite("Assets/Sprites/Items/piranha_plant_open.png");
        Sprite oneUpSprite = LoadSprite("Assets/Sprites/Items/mushroom_1up.png");
        Sprite grassTuft = LoadSprite("Assets/Sprites/Decorations/grass_tuft.png");
        Sprite flowerSprite = LoadSprite("Assets/Sprites/Decorations/flower.png");
        Sprite rockSprite = LoadSprite("Assets/Sprites/Decorations/rock_small.png");

        Color bushTint = new Color(0.82f, 0.58f, 0.40f, 1f);
        Color grassTint = new Color(0.95f, 0.72f, 0.42f, 1f);
        Color cloudTint = new Color(1f, 0.80f, 0.70f, 0.90f);
        Color castleTint = new Color(0.94f, 0.74f, 0.64f, 1f);
        Color rockTint = new Color(0.88f, 0.68f, 0.62f, 1f);

        GameObject envRoot = new GameObject("Environment");
        GameObject blocksRoot = new GameObject("Blocks");
        GameObject coinsRoot = new GameObject("Coins");
        GameObject enemiesRoot = new GameObject("Enemies");
        GameObject decoRoot = new GameObject("Decorations");

        // Seamless ground rows
        PlaceGroundRow(envRoot.transform, "GroundA", -17.92f, 20, GroundY, groundSunset, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "GroundB", 8.96f, 14, GroundY, groundSunset, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "MidPlatform", 28.16f, 3, -2.50f, groundTileSunset, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "GroundC", 33.28f, 23, GroundY, groundSunset, Color.white, groundLayer);

        PlaceGroundRow(envRoot.transform, "StepPlat1", 43.52f, 3, GroundY + 1.28f, groundTileSunset, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "StepPlat2", 46.08f, 2, GroundY + 2.56f, groundTileSunset, Color.white, groundLayer);

        // Moving Platforms in Level 2 (1 horizontal over chasm + 1 vertical elevator!)
        CreateMovingPlatform(envRoot.transform, "MovingPlatform_L2_Horiz", new Vector3(25.8f, -1.65f, 0f),
            new Vector2(3.4f, 0f), 1.0f, 0f, movingPlatSprite, groundLayer);
        CreateMovingPlatform(envRoot.transform, "MovingPlatform_L2_Vert", new Vector3(41.8f, -2.30f, 0f),
            new Vector2(0f, 2.35f), 1.15f, 0.6f, movingPlatSprite, groundLayer);

        // Pipes + Piranha Plants on Pipe_2 & Pipe_4!
        CreatePipe(envRoot.transform, "Pipe_1", new Vector3(-2.5f, GroundTopY + 0.64f, 0f), pipeStd, Color.white, groundLayer);
        CreatePipe(envRoot.transform, "Pipe_2", new Vector3(11.6f, GroundTopY + 0.64f, 0f), pipeStd, Color.white, groundLayer);
        CreatePiranhaPlant(enemiesRoot.transform, "PiranhaPlant_L2_1", new Vector3(11.6f, GroundTopY + 0.10f, 0f), 1.22f, 0.3f, piranhaClosed, piranhaOpen);

        CreatePipe(envRoot.transform, "Pipe_3", new Vector3(22.4f, GroundTopY + 0.96f, 0f), pipeTall, Color.white, groundLayer);
        CreatePipe(envRoot.transform, "Pipe_4", new Vector3(40.0f, GroundTopY + 0.80f, 0f), pipeMed, Color.white, groundLayer);
        CreatePiranhaPlant(enemiesRoot.transform, "PiranhaPlant_L2_2", new Vector3(40.0f, GroundTopY + 0.42f, 0f), 1.22f, 1.1f, piranhaClosed, piranhaOpen);

        // Bricks & Question Blocks
        CreateBrick(blocksRoot.transform, "Brick_1", new Vector3(-8.20f, -0.83f, 0f), brickSunset, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_1_Mushroom", new Vector3(-6.92f, -0.83f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Mushroom, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_2", new Vector3(-5.64f, -0.83f, 0f), brickSunset, Color.white, groundLayer);

        CreateBrick(blocksRoot.transform, "Brick_3", new Vector3(14.50f, -0.83f, 0f), brickSunset, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_2", new Vector3(15.78f, -0.83f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_4", new Vector3(17.06f, -0.83f, 0f), brickSunset, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_3", new Vector3(18.34f, -0.83f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_5", new Vector3(19.62f, -0.83f, 0f), brickSunset, Color.white, groundLayer);

        CreateQuestionBlock(blocksRoot.transform, "QBlock_4", new Vector3(29.44f, 0.55f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);

        CreateBrick(blocksRoot.transform, "Brick_6", new Vector3(35.60f, -0.83f, 0f), brickSunset, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_5_Mushroom", new Vector3(36.88f, -0.83f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Mushroom, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_7", new Vector3(38.16f, -0.83f, 0f), brickSunset, Color.white, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_8", new Vector3(49.20f, 0.80f, 0f), brickSunset, Color.white, groundLayer);

        // Hidden Blocks in Level 2
        CreateHiddenBlock(blocksRoot.transform, "HiddenBlock_L2_Coins", new Vector3(5.8f, -0.83f, 0f),
            HiddenBlock.SecretReward.MultiCoin, 4, usedBlockSprite, oneUpSprite);
        CreateHiddenBlock(blocksRoot.transform, "HiddenBlock_L2_1UP", new Vector3(49.20f, 3.10f, 0f),
            HiddenBlock.SecretReward.OneUp, 0, usedBlockSprite, oneUpSprite);

        // Checkpoint
        CreateCheckpoint(envRoot.transform, "Checkpoint_L2", "L2_MID", new Vector3(33.8f, GroundTopY + 0.96f, 0f), cpOff, cpOn);

        // Coins (13 placed + 3 from QBlocks)
        Vector3[] coinPositions =
        {
            new Vector3(-8.20f, 0.45f, 0f), new Vector3(-5.64f, 0.45f, 0f),
            new Vector3(6.90f, -1.20f, 0f), new Vector3(7.70f, -0.70f, 0f), new Vector3(8.50f, -1.20f, 0f),
            new Vector3(15.78f, 0.50f, 0f), new Vector3(17.06f, 0.50f, 0f), new Vector3(18.34f, 0.50f, 0f),
            new Vector3(26.80f, -0.50f, 0f), new Vector3(32.00f, -1.00f, 0f),
            new Vector3(44.80f, -1.10f, 0f), new Vector3(46.72f, 0.20f, 0f), new Vector3(49.20f, 2.10f, 0f)
        };
        for (int i = 0; i < coinPositions.Length; i++)
            InstantiateCoinPrefab(coinsRoot.transform, coinPrefab, "Coin_" + (i + 1), coinPositions[i]);

        // Goombas
        CreateGoomba(enemiesRoot.transform, "Goomba_1", new Vector3(2.2f, -2.62f, 0f), Color.white, groundMask, 2.1f);
        CreateGoomba(enemiesRoot.transform, "Goomba_2", new Vector3(17.0f, -2.62f, 0f), Color.white, groundMask, 2.3f);
        CreateGoomba(enemiesRoot.transform, "Goomba_3", new Vector3(36.8f, -2.62f, 0f), Color.white, groundMask, 2.4f);

        // Decorations
        Vector3[] cloudPos = { new Vector3(-12f, 3.2f, 0f), new Vector3(-2f, 2.2f, 0f), new Vector3(9f, 3.6f, 0f),
            new Vector3(20f, 2.5f, 0f), new Vector3(31f, 3.7f, 0f), new Vector3(43f, 2.8f, 0f), new Vector3(53f, 3.5f, 0f) };
        for (int i = 0; i < cloudPos.Length; i++)
            CreateProp(decoRoot.transform, "Cloud_" + i, cloudPos[i], cloudSprite, cloudTint, -10, Vector3.one);

        foreach (float x in new[] { -10.5f, 4.0f, 14.0f, 35.0f, 50.5f })
            CreateProp(decoRoot.transform, "Bush_" + x, new Vector3(x, GroundTopY + 0.54f, 0f), bushSprite, bushTint, -3, Vector3.one);
        foreach (float x in new[] { -15.0f, -5.0f, 0.5f, 10.2f, 19.5f, 38.2f, 49.0f, 52.0f })
            CreateProp(decoRoot.transform, "GrassTuft_" + x, new Vector3(x, GroundTopY + 0.30f, 0f), grassTuft, grassTint, 8, Vector3.one);
        foreach (float x in new[] { -12.2f, 13.0f, 24.4f, 41.8f })
            CreateProp(decoRoot.transform, "Rock_" + x, new Vector3(x, GroundTopY + 0.30f, 0f), rockSprite, rockTint, -3, Vector3.one);
        foreach (float x in new[] { -9.2f, 3.2f, 18.2f, 34.8f })
            CreateProp(decoRoot.transform, "Flower_" + x, new Vector3(x, GroundTopY + 0.32f, 0f), flowerSprite, new Color(1f, 0.85f, 0.65f, 1f), -3, Vector3.one);

        CreateFlagpole(envRoot.transform, new Vector3(54.0f, GroundTopY + 1.92f, 0f), flagpoleTall);
        CreateProp(decoRoot.transform, "Castle", new Vector3(58.4f, GroundTopY + 1.28f, 0f), castleSprite, castleTint, -5, Vector3.one);

        Transform playerTransform = CreatePlayer(new Vector3(-13.5f, -2.5f, 0f), groundMask);

        Camera cam = CreateMainCamera(new Color(0.78f, 0.40f, 0.34f, 1f));
        CreateParallaxBackground("ThemeBackground", bgSunset, cam.transform);
        ConfigureCameraAndConfiner(cam, playerTransform, new Color(0.78f, 0.40f, 0.34f, 1f), -17.5f, 61.5f, -4.5f, 9.5f);

        GameHUD hud = BuildOrReplaceHUD();
        EnsureEventSystem();

        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.levelIndex = 1;
        gm.levelDisplayName = "WORLD 1-2";
        gm.levelThemeSubtitle = "SENJA BERKILAU";
        gm.levelBgmTrack = "bgm_sunset";
        gm.nextSceneName = "Level3";
        gm.levelTimeLimit = 180f;
        gm.coinStarTarget = 10;    // ~75% dari 13 koin terlihat
        gm.scoreStarTarget = 4500;
        gm.hud = hud;

        EditorSceneManager.SaveScene(scene, Level2Path);
        Debug.Log("[MarioProjectBuilder] Created and saved Level 2: " + Level2Path);
    }

    // -------------------------------------------------------------------------
    // 5. BUILD LEVEL 3 (Malam Kastil — Piranha + Moving Platforms + Hidden Blocks + MINI-BOSS + bgm_night/bgm_boss)
    // -------------------------------------------------------------------------
    static void BuildLevel3(GameObject coinPrefab, GameObject mushroomPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        int groundLayer = LayerMask.NameToLayer("Ground");
        LayerMask groundMask = LayerMask.GetMask("Ground");

        Sprite bgNight = LoadSprite("Assets/Sprites/Backgrounds/bg_night.png");
        Sprite groundNight = LoadSprite("Assets/Sprites/Themes/ground_night.png");
        Sprite groundTileNight = LoadSprite("Assets/Sprites/Themes/ground_tile_night.png");
        Sprite brickNight = LoadSprite("Assets/Sprites/Themes/brick_night.png");
        Sprite pipeStd = LoadSprite("Assets/Sprites/Themes/pipe_night_std.png");
        Sprite pipeMed = LoadSprite("Assets/Sprites/Themes/pipe_night_med.png");
        Sprite pipeTall = LoadSprite("Assets/Sprites/Themes/pipe_night_tall.png");
        Sprite qBlockSprite = LoadSprite("Assets/Sprites/question_block.png");
        Sprite usedBlockSprite = LoadSprite("Assets/Sprites/Blocks/question_block_used.png");
        Sprite cloudSprite = LoadSprite("Assets/Sprites/cloud.png");
        Sprite bushSprite = LoadSprite("Assets/Sprites/bush.png");
        Sprite flagpoleTall = LoadSprite("Assets/Sprites/Blocks/flagpole_tall.png");
        Sprite castleSprite = LoadSprite("Assets/Sprites/Blocks/castle.png");
        Sprite cpOff = LoadSprite("Assets/Sprites/Blocks/checkpoint_off.png");
        Sprite cpOn = LoadSprite("Assets/Sprites/Blocks/checkpoint_on.png");
        Sprite movingPlatSprite = LoadSprite("Assets/Sprites/Blocks/moving_platform.png");
        Sprite piranhaClosed = LoadSprite("Assets/Sprites/Items/piranha_plant_closed.png");
        Sprite piranhaOpen = LoadSprite("Assets/Sprites/Items/piranha_plant_open.png");
        Sprite oneUpSprite = LoadSprite("Assets/Sprites/Items/mushroom_1up.png");
        Sprite miniBossSprite = LoadSprite("Assets/Sprites/Items/miniboss.png");
        Sprite bossGateSprite = LoadSprite("Assets/Sprites/Blocks/boss_gate.png");
        Sprite lanternSprite = LoadSprite("Assets/Sprites/Decorations/lantern.png");
        Sprite rockSprite = LoadSprite("Assets/Sprites/Decorations/rock_small.png");
        Sprite starSprite = LoadSprite("Assets/Sprites/Decorations/star_sparkle.png");

        Color bushTint = new Color(0.32f, 0.48f, 0.58f, 1f);
        Color cloudTint = new Color(0.50f, 0.62f, 0.84f, 0.42f);
        Color castleTint = new Color(0.76f, 0.82f, 0.94f, 1f);
        Color rockTint = new Color(0.68f, 0.78f, 0.94f, 1f);

        GameObject envRoot = new GameObject("Environment");
        GameObject blocksRoot = new GameObject("Blocks");
        GameObject coinsRoot = new GameObject("Coins");
        GameObject enemiesRoot = new GameObject("Enemies");
        GameObject decoRoot = new GameObject("Decorations");

        // Seamless ground sections
        PlaceGroundRow(envRoot.transform, "GroundA", -17.92f, 19, GroundY, groundNight, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "GroundB", 7.68f, 11, GroundY, groundNight, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "Island_1", 23.04f, 3, -2.90f, groundTileNight, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "Island_2", 28.48f, 3, -1.90f, groundTileNight, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "Island_3", 33.92f, 3, -2.90f, groundTileNight, Color.white, groundLayer);
        PlaceGroundRow(envRoot.transform, "GroundC", 39.36f, 13, GroundY, groundNight, Color.white, groundLayer);
        // Extended Section D: Boss Courtyard (57.28..70.0) + Victory Flagpole & Castle (72..83)!
        PlaceGroundRow(envRoot.transform, "GroundD_BossAndFinish", 57.28f, 22, GroundY, groundNight, Color.white, groundLayer);

        // Moving Platforms across the pit gauntlet!
        CreateMovingPlatform(envRoot.transform, "MovingPlatform_L3_Horiz", new Vector3(25.2f, -1.95f, 0f),
            new Vector2(3.1f, 0f), 1.15f, 0f, movingPlatSprite, groundLayer);
        CreateMovingPlatform(envRoot.transform, "MovingPlatform_L3_Vert", new Vector3(36.9f, -2.75f, 0f),
            new Vector2(0f, 2.30f), 1.25f, 0.5f, movingPlatSprite, groundLayer);

        // Pipes + 3 Piranha Plants
        CreatePipe(envRoot.transform, "Pipe_1", new Vector3(-3.0f, GroundTopY + 0.64f, 0f), pipeStd, Color.white, groundLayer);
        CreatePipe(envRoot.transform, "Pipe_2", new Vector3(8.8f, GroundTopY + 0.64f, 0f), pipeStd, Color.white, groundLayer);
        CreatePiranhaPlant(enemiesRoot.transform, "PiranhaPlant_L3_1", new Vector3(8.8f, GroundTopY + 0.10f, 0f), 1.22f, 0.2f, piranhaClosed, piranhaOpen);

        CreatePipe(envRoot.transform, "Pipe_3", new Vector3(19.2f, GroundTopY + 0.96f, 0f), pipeTall, Color.white, groundLayer);
        CreatePipe(envRoot.transform, "Pipe_4", new Vector3(41.6f, GroundTopY + 0.64f, 0f), pipeStd, Color.white, groundLayer);
        CreatePiranhaPlant(enemiesRoot.transform, "PiranhaPlant_L3_2", new Vector3(41.6f, GroundTopY + 0.10f, 0f), 1.22f, 0.9f, piranhaClosed, piranhaOpen);

        CreatePipe(envRoot.transform, "Pipe_5", new Vector3(47.4f, GroundTopY + 0.96f, 0f), pipeTall, Color.white, groundLayer);
        CreatePipe(envRoot.transform, "Pipe_6", new Vector3(53.2f, GroundTopY + 0.80f, 0f), pipeMed, Color.white, groundLayer);
        CreatePiranhaPlant(enemiesRoot.transform, "PiranhaPlant_L3_3", new Vector3(53.2f, GroundTopY + 0.42f, 0f), 1.22f, 1.5f, piranhaClosed, piranhaOpen);

        // Bricks & Question Blocks
        CreateBrick(blocksRoot.transform, "Brick_1", new Vector3(-9.00f, -0.83f, 0f), brickNight, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_1_Mushroom", new Vector3(-7.72f, -0.83f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Mushroom, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_2", new Vector3(-6.44f, -0.83f, 0f), brickNight, Color.white, groundLayer);

        CreateBrick(blocksRoot.transform, "Brick_3", new Vector3(11.20f, -0.55f, 0f), brickNight, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_2", new Vector3(12.48f, -0.55f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_4", new Vector3(13.76f, -0.55f, 0f), brickNight, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_3", new Vector3(15.04f, -0.55f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_5", new Vector3(16.32f, -0.55f, 0f), brickNight, Color.white, groundLayer);

        CreateQuestionBlock(blocksRoot.transform, "QBlock_4", new Vector3(29.76f, 1.15f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);

        CreateBrick(blocksRoot.transform, "Brick_6", new Vector3(43.20f, 0.25f, 0f), brickNight, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_5_Mushroom", new Vector3(44.48f, 0.25f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Mushroom, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_7", new Vector3(45.76f, 0.25f, 0f), brickNight, Color.white, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_8", new Vector3(49.20f, 0.25f, 0f), brickNight, Color.white, groundLayer);
        CreateQuestionBlock(blocksRoot.transform, "QBlock_6", new Vector3(50.48f, 0.25f, 0f), qBlockSprite, usedBlockSprite,
            Color.white, QuestionBlock.RewardType.Coin, coinPrefab, mushroomPrefab, groundLayer);
        CreateBrick(blocksRoot.transform, "Brick_9", new Vector3(51.76f, 0.25f, 0f), brickNight, Color.white, groundLayer);

        // Hidden Blocks in Level 3
        CreateHiddenBlock(blocksRoot.transform, "HiddenBlock_L3_Coins", new Vector3(29.76f, 3.20f, 0f),
            HiddenBlock.SecretReward.MultiCoin, 5, usedBlockSprite, oneUpSprite);
        CreateHiddenBlock(blocksRoot.transform, "HiddenBlock_L3_1UP", new Vector3(55.00f, -0.45f, 0f),
            HiddenBlock.SecretReward.OneUp, 0, usedBlockSprite, oneUpSprite);

        // Checkpoint
        CreateCheckpoint(envRoot.transform, "Checkpoint_L3", "L3_MID", new Vector3(39.9f, GroundTopY + 0.96f, 0f), cpOff, cpOn);

        // Coins (16 placed)
        Vector3[] coinPositions =
        {
            new Vector3(-7.72f, 0.55f, 0f), new Vector3(5.80f, -1.10f, 0f), new Vector3(6.80f, -0.80f, 0f),
            new Vector3(12.48f, 0.85f, 0f), new Vector3(13.76f, 0.85f, 0f), new Vector3(15.04f, 0.85f, 0f),
            new Vector3(24.32f, -1.40f, 0f), new Vector3(27.00f, -0.40f, 0f), new Vector3(29.76f, -0.40f, 0f),
            new Vector3(32.50f, -0.40f, 0f), new Vector3(35.20f, -1.40f, 0f), new Vector3(44.48f, 1.65f, 0f),
            new Vector3(47.40f, 0.95f, 0f), new Vector3(50.48f, 1.65f, 0f), new Vector3(56.00f, -1.00f, 0f),
            new Vector3(63.20f, 0.20f, 0f)
        };
        for (int i = 0; i < coinPositions.Length; i++)
            InstantiateCoinPrefab(coinsRoot.transform, coinPrefab, "Coin_" + (i + 1), coinPositions[i]);

        // Goombas (5)
        CreateGoomba(enemiesRoot.transform, "Goomba_1", new Vector3(1.5f, -2.62f, 0f), Color.white, groundMask, 2.3f);
        CreateGoomba(enemiesRoot.transform, "Goomba_2", new Vector3(12.2f, -2.62f, 0f), Color.white, groundMask, 2.4f);
        CreateGoomba(enemiesRoot.transform, "Goomba_3", new Vector3(16.2f, -2.62f, 0f), Color.white, groundMask, 2.6f);
        CreateGoomba(enemiesRoot.transform, "Goomba_4", new Vector3(44.5f, -2.62f, 0f), Color.white, groundMask, 2.5f);
        CreateGoomba(enemiesRoot.transform, "Goomba_5", new Vector3(50.4f, -2.62f, 0f), Color.white, groundMask, 2.7f);

        // BOSS GATE + KING GOOMBA MINI-BOSS (3x stomps -> +2000 & opens BossGate to Flagpole!)
        GameObject bossGate = new GameObject("BossGate");
        bossGate.transform.SetParent(envRoot.transform, false);
        bossGate.transform.position = new Vector3(70.4f, GroundTopY + 1.92f, 0f);
        bossGate.layer = groundLayer;
        bossGate.tag = "Ground";
        SpriteRenderer gateSr = bossGate.AddComponent<SpriteRenderer>();
        gateSr.sprite = bossGateSprite;
        gateSr.sortingOrder = 2;
        BoxCollider2D gateCol = bossGate.AddComponent<BoxCollider2D>();
        gateCol.size = new Vector2(0.64f, 3.84f);

        CreateMiniBoss(enemiesRoot.transform, "KingGoomba_MiniBoss", new Vector3(65.0f, GroundTopY + 0.96f, 0f),
            58.2f, 68.4f, miniBossSprite, bossGate, groundMask);

        // Decorations (Lanterns, Rocks, Twinkling Stars, Clouds, Bushes)
        foreach (float x in new[] { -11.5f, -0.5f, 10.2f, 17.6f, 40.7f, 49.0f, 58.2f, 69.2f, 73.2f })
            CreateProp(decoRoot.transform, "Lantern_" + x, new Vector3(x, GroundTopY + 0.64f, 0f), lanternSprite, Color.white, -3, Vector3.one);
        foreach (float x in new[] { -15.2f, 3.8f, 14.0f, 43.2f, 51.8f, 72.2f })
            CreateProp(decoRoot.transform, "Rock_" + x, new Vector3(x, GroundTopY + 0.30f, 0f), rockSprite, rockTint, -3, Vector3.one);

        Vector3[] starPos = { new Vector3(-13f, 4.4f, 0f), new Vector3(-4f, 3.8f, 0f), new Vector3(6f, 4.6f, 0f),
            new Vector3(16f, 3.5f, 0f), new Vector3(26f, 4.5f, 0f), new Vector3(36f, 3.9f, 0f),
            new Vector3(46f, 4.7f, 0f), new Vector3(56f, 3.8f, 0f), new Vector3(66f, 4.4f, 0f), new Vector3(76f, 4.2f, 0f) };
        for (int i = 0; i < starPos.Length; i++)
            CreateProp(decoRoot.transform, "Star_" + i, starPos[i], starSprite, new Color(1f, 0.97f, 0.78f, 0.85f), -8, Vector3.one * 0.85f);

        Vector3[] cloudPos = { new Vector3(-11f, 3.6f, 0f), new Vector3(4f, 2.8f, 0f), new Vector3(18f, 4.0f, 0f),
            new Vector3(33f, 3.2f, 0f), new Vector3(48f, 3.9f, 0f), new Vector3(63f, 3.3f, 0f), new Vector3(76f, 3.7f, 0f) };
        for (int i = 0; i < cloudPos.Length; i++)
            CreateProp(decoRoot.transform, "Cloud_" + i, cloudPos[i], cloudSprite, cloudTint, -10, Vector3.one);

        foreach (float x in new[] { -12.8f, 2.5f, 15.0f, 45.2f, 74.0f })
            CreateProp(decoRoot.transform, "Bush_" + x, new Vector3(x, GroundTopY + 0.54f, 0f), bushSprite, bushTint, -3, Vector3.one);

        // Final Flagpole + Castle (right past BossGate!)
        CreateFlagpole(envRoot.transform, new Vector3(75.8f, GroundTopY + 1.92f, 0f), flagpoleTall);
        CreateProp(decoRoot.transform, "Castle", new Vector3(80.2f, GroundTopY + 1.28f, 0f), castleSprite, castleTint, -5, Vector3.one);

        Transform playerTransform = CreatePlayer(new Vector3(-13.5f, -2.5f, 0f), groundMask);

        Camera cam = CreateMainCamera(new Color(0.06f, 0.09f, 0.18f, 1f));
        CreateParallaxBackground("ThemeBackground", bgNight, cam.transform);
        ConfigureCameraAndConfiner(cam, playerTransform, new Color(0.06f, 0.09f, 0.18f, 1f), -17.5f, 83.5f, -4.5f, 10.0f);

        GameHUD hud = BuildOrReplaceHUD();
        EnsureEventSystem();

        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.levelIndex = 2;
        gm.levelDisplayName = "WORLD 1-3";
        gm.levelThemeSubtitle = "MALAM KASTIL";
        gm.levelBgmTrack = "bgm_night";
        gm.nextSceneName = "";
        gm.levelTimeLimit = 180f;
        gm.coinStarTarget = 12;    // ~75% dari 16 koin terlihat
        gm.scoreStarTarget = 7000;
        gm.hud = hud;

        EditorSceneManager.SaveScene(scene, Level3Path);
        Debug.Log("[MarioProjectBuilder] Created and saved Level 3: " + Level3Path);
    }

    // -------------------------------------------------------------------------
    // 6. MAIN MENU (Play, Level Select + 3 Stars, Settings, Quit, Credits)
    // -------------------------------------------------------------------------
    static void UpgradeMainMenu()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera cam = CreateMainCamera(new Color(0.32f, 0.66f, 1f, 1f));
        cam.transform.position = new Vector3(0f, 0f, -10f);
        CinemachineBrain unusedBrain = cam.GetComponent<CinemachineBrain>();
        if (unusedBrain != null) UnityEngine.Object.DestroyImmediate(unusedBrain);

        EnsureEventSystem();

        TMP_FontAsset bodyFont = LoadDefaultFont();
        TMP_FontAsset titleFont = LoadTitleFont();
        Sprite bgDay = LoadSprite("Assets/Sprites/Backgrounds/bg_day.png");
        Sprite cloudSprite = LoadSprite("Assets/Sprites/cloud.png");
        Sprite bushSprite = LoadSprite("Assets/Sprites/bush.png");
        Sprite groundLong = LoadSprite("Assets/Sprites/ground_long.png");
        Sprite playerSprite = LoadSprite("Assets/Sprites/Player/player_idle.png");
        Sprite goombaSprite = LoadSprite("Assets/Sprites/goomba.png");
        Sprite pipeSprite = LoadSprite("Assets/Sprites/Themes/pipe_day_std.png");
        Sprite brickSprite = LoadSprite("Assets/Sprites/brick.png");
        Sprite qBlockSprite = LoadSprite("Assets/Sprites/question_block.png");
        Sprite coinSprite = LoadSprite("Assets/Sprites/coin.png");
        Sprite mushroomSprite = LoadSprite("Assets/Sprites/Items/mushroom.png");
        Sprite castleSprite = LoadSprite("Assets/Sprites/Blocks/castle.png");
        Sprite panelSprite = LoadSprite("Assets/Sprites/UI/ui_panel.png");
        Sprite pillSprite = LoadSprite("Assets/Sprites/UI/ui_hud_pill.png");
        Sprite buttonSprite = LoadSprite("Assets/Sprites/UI/ui_button.png");
        Sprite sliderBg = LoadSprite("Assets/Sprites/UI/ui_slider_bg.png");
        Sprite sliderFill = LoadSprite("Assets/Sprites/UI/ui_slider_fill.png");
        Sprite sliderHandle = LoadSprite("Assets/Sprites/UI/ui_slider_handle.png");
        Sprite trophySprite = LoadSprite("Assets/Sprites/UI/icon_trophy.png");
        Sprite starFull = LoadSprite("Assets/Sprites/UI/icon_star.png");
        Sprite starEmpty = LoadSprite("Assets/Sprites/UI/icon_star_empty.png");

        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        MainMenu menuScript = canvasObj.AddComponent<MainMenu>();
        MenuBackgroundAnimator bgAnim = canvasObj.AddComponent<MenuBackgroundAnimator>();

        // Sky & Clouds
        Image skyImg = CreateUIImage(canvasObj.transform, "SkyBackdrop", bgDay, Color.white);
        StretchFull(skyImg.rectTransform);
        skyImg.preserveAspect = false;

        GameObject cloudsLayer = new GameObject("CloudsLayer", typeof(RectTransform));
        cloudsLayer.transform.SetParent(canvasObj.transform, false);
        StretchFull(cloudsLayer.GetComponent<RectTransform>());

        Vector2[] cloudPositions = { new Vector2(-780f, 360f), new Vector2(-240f, 430f), new Vector2(360f, 340f),
            new Vector2(820f, 410f), new Vector2(-500f, 220f) };
        Vector2[] cloudSizes = { new Vector2(210f, 130f), new Vector2(170f, 110f), new Vector2(230f, 145f),
            new Vector2(180f, 115f), new Vector2(150f, 95f) };
        float[] cloudSpeeds = { 28f, 18f, 24f, 34f, 14f };

        bgAnim.clouds = new RectTransform[cloudPositions.Length];
        bgAnim.cloudSpeeds = cloudSpeeds;
        bgAnim.wrapMinX = -1180f;
        bgAnim.wrapMaxX = 1180f;
        for (int i = 0; i < cloudPositions.Length; i++)
        {
            Image cImg = CreateUIImage(cloudsLayer.transform, "Cloud_" + (i + 1), cloudSprite, new Color(1f, 1f, 1f, 0.92f));
            cImg.rectTransform.anchoredPosition = cloudPositions[i];
            cImg.rectTransform.sizeDelta = cloudSizes[i];
            cImg.preserveAspect = true;
            bgAnim.clouds[i] = cImg.rectTransform;
        }

        // World Backdrop Decorations
        GameObject worldLayer = new GameObject("WorldBackdrop", typeof(RectTransform));
        worldLayer.transform.SetParent(canvasObj.transform, false);
        StretchFull(worldLayer.GetComponent<RectTransform>());

        Image castleImg = CreateUIImage(worldLayer.transform, "DecoCastle", castleSprite, Color.white);
        SetBottomAnchored(castleImg.rectTransform, new Vector2(720f, 128f), new Vector2(240f, 240f));
        castleImg.preserveAspect = true;

        foreach (float bx in new[] { -760f, -380f, 390f })
        {
            Image bush = CreateUIImage(worldLayer.transform, "DecoBush_" + bx, bushSprite, Color.white);
            SetBottomAnchored(bush.rectTransform, new Vector2(bx, 122f), new Vector2(145f, 110f));
            bush.preserveAspect = true;
        }

        Image pipe = CreateUIImage(worldLayer.transform, "DecoPipe", pipeSprite, Color.white);
        SetBottomAnchored(pipe.rectTransform, new Vector2(-620f, 126f), new Vector2(128f, 128f));
        pipe.preserveAspect = true;

        Image br1 = CreateUIImage(worldLayer.transform, "DecoBrick1", brickSprite, Color.white);
        SetBottomAnchored(br1.rectTransform, new Vector2(-590f, 385f), new Vector2(82f, 82f));
        Image qb = CreateUIImage(worldLayer.transform, "DecoQBlock", qBlockSprite, Color.white);
        SetBottomAnchored(qb.rectTransform, new Vector2(-508f, 385f), new Vector2(82f, 82f));
        Image br2 = CreateUIImage(worldLayer.transform, "DecoBrick2", brickSprite, Color.white);
        SetBottomAnchored(br2.rectTransform, new Vector2(-426f, 385f), new Vector2(82f, 82f));

        Image decoMush = CreateUIImage(worldLayer.transform, "DecoMushroom", mushroomSprite, Color.white);
        SetBottomAnchored(decoMush.rectTransform, new Vector2(-426f, 467f), new Vector2(64f, 64f));
        decoMush.preserveAspect = true;

        Image decoCoin = CreateUIImage(worldLayer.transform, "DecoCoin", coinSprite, Color.white);
        SetBottomAnchored(decoCoin.rectTransform, new Vector2(-508f, 495f), new Vector2(68f, 68f));
        decoCoin.preserveAspect = true;
        bgAnim.coinDeco = decoCoin.rectTransform;

        Image decoPlayer = CreateUIImage(worldLayer.transform, "DecoPlayer", playerSprite, Color.white);
        SetBottomAnchored(decoPlayer.rectTransform, new Vector2(-460f, 128f), new Vector2(105f, 105f));
        decoPlayer.preserveAspect = true;
        bgAnim.playerDeco = decoPlayer.rectTransform;

        Image decoGoomba = CreateUIImage(worldLayer.transform, "DecoGoomba", goombaSprite, Color.white);
        SetBottomAnchored(decoGoomba.rectTransform, new Vector2(490f, 128f), new Vector2(94f, 94f));
        decoGoomba.preserveAspect = true;
        bgAnim.goombaDeco = decoGoomba.rectTransform;

        for (int i = 0; i < 2; i++)
        {
            Image gStrip = CreateUIImage(worldLayer.transform, "GroundStrip_" + i, groundLong, Color.white);
            gStrip.rectTransform.anchorMin = new Vector2(i * 0.5f, 0f);
            gStrip.rectTransform.anchorMax = new Vector2((i + 1) * 0.5f, 0f);
            gStrip.rectTransform.pivot = new Vector2(0.5f, 0f);
            gStrip.rectTransform.offsetMin = Vector2.zero;
            gStrip.rectTransform.offsetMax = new Vector2(0f, 130f);
        }

        // Title Group
        GameObject titleHolder = new GameObject("TitleGroup", typeof(RectTransform));
        titleHolder.transform.SetParent(canvasObj.transform, false);
        RectTransform titleRt = titleHolder.GetComponent<RectTransform>();
        titleRt.anchoredPosition = new Vector2(0f, 275f);
        titleRt.sizeDelta = new Vector2(860f, 210f);
        bgAnim.titleTransform = titleRt;

        TMP_Text titleShadow = CreateTMPText(titleHolder.transform, "TitleShadow", "MARIO BOS", titleFont, 122f,
            new Color(0.10f, 0.08f, 0.16f, 0.72f), TextAlignmentOptions.Center, FontStyles.Bold);
        titleShadow.rectTransform.anchoredPosition = new Vector2(8f, 16f);
        titleShadow.rectTransform.sizeDelta = new Vector2(860f, 145f);

        TMP_Text titleText = CreateTMPText(titleHolder.transform, "TitleText", "MARIO BOS", titleFont, 122f,
            new Color(1f, 0.87f, 0.24f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        titleText.rectTransform.anchoredPosition = new Vector2(0f, 24f);
        titleText.rectTransform.sizeDelta = new Vector2(860f, 145f);

        Image subPill = CreateSlicedImage(titleHolder.transform, "SubtitlePill", pillSprite, new Color(0.08f, 0.12f, 0.24f, 0.88f));
        subPill.rectTransform.anchoredPosition = new Vector2(0f, -68f);
        subPill.rectTransform.sizeDelta = new Vector2(560f, 44f);
        TMP_Text subText = CreateTMPText(subPill.transform, "SubtitleText", "2D PLATFORMER ADVENTURE  •  3 WORLDS", bodyFont, 21f,
            new Color(0.95f, 0.97f, 1f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        StretchFull(subText.rectTransform);

        // High Score Pill
        Image hiPill = CreateSlicedImage(canvasObj.transform, "HighScorePill", pillSprite, new Color(0.10f, 0.14f, 0.28f, 0.90f));
        hiPill.rectTransform.anchoredPosition = new Vector2(0f, 136f);
        hiPill.rectTransform.sizeDelta = new Vector2(360f, 46f);
        Image hiTrophy = CreateUIImage(hiPill.transform, "TrophyIcon", trophySprite, Color.white);
        hiTrophy.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        hiTrophy.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        hiTrophy.rectTransform.anchoredPosition = new Vector2(30f, 0f);
        hiTrophy.rectTransform.sizeDelta = new Vector2(26f, 26f);
        hiTrophy.preserveAspect = true;
        TMP_Text hiMenuText = CreateTMPText(hiPill.transform, "HighScoreText", "HIGH SCORE  000000", bodyFont, 21f,
            new Color(1f, 0.88f, 0.28f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        StretchFull(hiMenuText.rectTransform);
        hiMenuText.rectTransform.offsetMin = new Vector2(34f, 0f);
        menuScript.highScoreText = hiMenuText;

        // 4 Main Buttons (Play, Level Select, Setting, Quit)
        GameObject btnStack = new GameObject("MenuButtons", typeof(RectTransform));
        btnStack.transform.SetParent(canvasObj.transform, false);
        btnStack.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -68f);
        btnStack.GetComponent<RectTransform>().sizeDelta = new Vector2(380f, 340f);

        Button playBtn = CreateStyledButton(btnStack.transform, "PlayButton", "PLAY", bodyFont, buttonSprite,
            new Color(0.22f, 0.76f, 0.36f, 1f), new Vector2(0f, 118f), new Vector2(360f, 68f), 32f);
        UnityEventTools.AddPersistentListener(playBtn.onClick, menuScript.PlayGame);

        Button levelSelectBtn = CreateStyledButton(btnStack.transform, "LevelSelectButton", "LEVEL SELECT", bodyFont, buttonSprite,
            new Color(0.22f, 0.58f, 0.92f, 1f), new Vector2(0f, 38f), new Vector2(360f, 64f), 28f);
        UnityEventTools.AddPersistentListener(levelSelectBtn.onClick, menuScript.OpenLevelSelect);

        Button settingsBtn = CreateStyledButton(btnStack.transform, "SettingButton", "SETTING", bodyFont, buttonSprite,
            new Color(0.94f, 0.65f, 0.16f, 1f), new Vector2(0f, -40f), new Vector2(360f, 64f), 28f);
        UnityEventTools.AddPersistentListener(settingsBtn.onClick, menuScript.OpenSettings);

        Button quitBtn = CreateStyledButton(btnStack.transform, "QuitButton", "QUIT", bodyFont, buttonSprite,
            new Color(0.86f, 0.29f, 0.25f, 1f), new Vector2(0f, -118f), new Vector2(360f, 64f), 28f);
        UnityEventTools.AddPersistentListener(quitBtn.onClick, menuScript.QuitGame);

        // Compact Credits Button (bottom-right above ground)
        Button creditsBtn = CreateStyledButton(canvasObj.transform, "CreditsButton", "CREDITS", bodyFont, buttonSprite,
            new Color(0.30f, 0.38f, 0.58f, 0.95f), Vector2.zero, new Vector2(180f, 52f), 22f);
        RectTransform crRt = creditsBtn.GetComponent<RectTransform>();
        crRt.anchorMin = new Vector2(1f, 0f);
        crRt.anchorMax = new Vector2(1f, 0f);
        crRt.pivot = new Vector2(1f, 0f);
        crRt.anchoredPosition = new Vector2(-36f, 24f);
        UnityEventTools.AddPersistentListener(creditsBtn.onClick, menuScript.OpenCredits);

        TMP_Text controlsHint = CreateTMPText(canvasObj.transform, "ControlsHint",
            "Kontrol: A / D atau Panah jalan   •   SPACE lompat   •   ESC / P pause", bodyFont, 21f,
            new Color(1f, 1f, 1f, 0.95f), TextAlignmentOptions.Center, FontStyles.Bold);
        controlsHint.rectTransform.anchorMin = new Vector2(0.5f, 0f);
        controlsHint.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        controlsHint.rectTransform.pivot = new Vector2(0.5f, 0f);
        controlsHint.rectTransform.anchoredPosition = new Vector2(0f, 26f);
        controlsHint.rectTransform.sizeDelta = new Vector2(1150f, 38f);

        // --- LEVEL SELECT POPUP ---
        GameObject lvlSelectOverlay = new GameObject("LevelSelectPanel", typeof(RectTransform));
        lvlSelectOverlay.transform.SetParent(canvasObj.transform, false);
        StretchFull(lvlSelectOverlay.GetComponent<RectTransform>());
        Image lsDim = lvlSelectOverlay.AddComponent<Image>();
        lsDim.color = new Color(0.04f, 0.06f, 0.12f, 0.78f);

        Image lsCard = CreateSlicedImage(lvlSelectOverlay.transform, "LevelSelectCard", panelSprite, Color.white);
        lsCard.rectTransform.anchoredPosition = Vector2.zero;
        lsCard.rectTransform.sizeDelta = new Vector2(960f, 540f);

        TMP_Text lsTitle = CreateTMPText(lsCard.transform, "LevelSelectTitle", "PILIH LEVEL", titleFont, 60f,
            new Color(1f, 0.87f, 0.24f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        lsTitle.rectTransform.anchoredPosition = new Vector2(0f, 198f);
        lsTitle.rectTransform.sizeDelta = new Vector2(760f, 74f);

        menuScript.levelSelectStarImages = new Image[9];
        menuScript.starFullSprite = starFull;
        menuScript.starEmptySprite = starEmpty;

        string[] worldCodes = { "WORLD 1-1", "WORLD 1-2", "WORLD 1-3" };
        string[] worldThemes = { "Padang Rumput\n(Siang)", "Senja Berkilau\n(Sore)", "Malam Kastil\n(Mini-Boss)" };
        Color[] cardColors =
        {
            new Color(0.22f, 0.70f, 0.36f, 1f),
            new Color(0.88f, 0.50f, 0.24f, 1f),
            new Color(0.28f, 0.36f, 0.72f, 1f)
        };
        float[] cardXs = { -286f, 0f, 286f };

        for (int i = 0; i < 3; i++)
        {
            Image wCard = CreateSlicedImage(lsCard.transform, "WorldCard_" + (i + 1), pillSprite, new Color(0.08f, 0.12f, 0.24f, 0.96f));
            wCard.rectTransform.anchoredPosition = new Vector2(cardXs[i], 14f);
            wCard.rectTransform.sizeDelta = new Vector2(262f, 270f);

            TMP_Text wCode = CreateTMPText(wCard.transform, "Code", worldCodes[i], titleFont, 40f,
                new Color(1f, 0.88f, 0.28f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
            wCode.rectTransform.anchoredPosition = new Vector2(0f, 88f);
            wCode.rectTransform.sizeDelta = new Vector2(236f, 50f);

            TMP_Text wTheme = CreateTMPText(wCard.transform, "Theme", worldThemes[i], bodyFont, 20f,
                new Color(0.88f, 0.93f, 1f, 1f), TextAlignmentOptions.Center, FontStyles.Normal);
            wTheme.rectTransform.anchoredPosition = new Vector2(0f, 24f);
            wTheme.rectTransform.sizeDelta = new Vector2(236f, 56f);

            // 3 Stars per world card
            for (int s = 0; s < 3; s++)
            {
                Image st = CreateUIImage(wCard.transform, "Star_" + s, starEmpty, Color.white);
                st.rectTransform.anchoredPosition = new Vector2((s - 1) * 44f, -34f);
                st.rectTransform.sizeDelta = new Vector2(36f, 36f);
                st.preserveAspect = true;
                menuScript.levelSelectStarImages[i * 3 + s] = st;
            }

            Button goBtn = CreateStyledButton(wCard.transform, "PlayLevelBtn_" + (i + 1), "MAIN", bodyFont, buttonSprite,
                cardColors[i], new Vector2(0f, -92f), new Vector2(190f, 52f), 24f);
            if (i == 0) UnityEventTools.AddPersistentListener(goBtn.onClick, menuScript.PlayLevel1);
            else if (i == 1) UnityEventTools.AddPersistentListener(goBtn.onClick, menuScript.PlayLevel2);
            else UnityEventTools.AddPersistentListener(goBtn.onClick, menuScript.PlayLevel3);
        }

        Button closeLsBtn = CreateStyledButton(lsCard.transform, "CloseLevelSelectBtn", "TUTUP", bodyFont, buttonSprite,
            new Color(0.84f, 0.30f, 0.26f, 1f), new Vector2(0f, -196f), new Vector2(240f, 60f), 26f);
        UnityEventTools.AddPersistentListener(closeLsBtn.onClick, menuScript.CloseLevelSelect);

        lvlSelectOverlay.SetActive(false);
        menuScript.levelSelectPanel = lvlSelectOverlay;

        // --- SETTINGS POPUP ---
        GameObject settingsOverlay = new GameObject("SettingsPanel", typeof(RectTransform));
        settingsOverlay.transform.SetParent(canvasObj.transform, false);
        StretchFull(settingsOverlay.GetComponent<RectTransform>());
        Image dimBg = settingsOverlay.AddComponent<Image>();
        dimBg.color = new Color(0.04f, 0.06f, 0.12f, 0.74f);

        Image modalCard = CreateSlicedImage(settingsOverlay.transform, "SettingsCard", panelSprite, Color.white);
        modalCard.rectTransform.anchoredPosition = Vector2.zero;
        modalCard.rectTransform.sizeDelta = new Vector2(720f, 490f);

        TMP_Text modalTitle = CreateTMPText(modalCard.transform, "SettingsTitle", "PENGATURAN AUDIO", titleFont, 54f,
            new Color(1f, 0.87f, 0.24f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        modalTitle.rectTransform.anchoredPosition = new Vector2(0f, 175f);
        modalTitle.rectTransform.sizeDelta = new Vector2(640f, 70f);

        Slider bgmSlider, sfxSlider;
        TMP_Text bgmValText, sfxValText;
        CreateSliderRow(modalCard.transform, "BgmRow", "Musik (BGM)", new Vector2(0f, 65f), bodyFont,
            sliderBg, sliderFill, sliderHandle, new Color(0.28f, 0.76f, 0.98f, 1f), out bgmSlider, out bgmValText);
        CreateSliderRow(modalCard.transform, "SfxRow", "Efek Suara (SFX)", new Vector2(0f, -45f), bodyFont,
            sliderBg, sliderFill, sliderHandle, new Color(0.32f, 0.84f, 0.48f, 1f), out sfxSlider, out sfxValText);

        Button testSfxBtn = CreateStyledButton(modalCard.transform, "TestSfxButton", "TES SFX", bodyFont, buttonSprite,
            new Color(0.24f, 0.56f, 0.88f, 1f), new Vector2(-145f, -165f), new Vector2(220f, 64f), 26f);
        UnityEventTools.AddPersistentListener(testSfxBtn.onClick, menuScript.TestSfxSound);

        Button closeSettingsBtn = CreateStyledButton(modalCard.transform, "CloseSettingsButton", "TUTUP", bodyFont, buttonSprite,
            new Color(0.86f, 0.30f, 0.26f, 1f), new Vector2(145f, -165f), new Vector2(220f, 64f), 26f);
        UnityEventTools.AddPersistentListener(closeSettingsBtn.onClick, menuScript.CloseSettings);

        settingsOverlay.SetActive(false);
        menuScript.settingsPanel = settingsOverlay;
        menuScript.bgmSlider = bgmSlider;
        menuScript.sfxSlider = sfxSlider;
        menuScript.bgmValueText = bgmValText;
        menuScript.sfxValueText = sfxValText;

        // --- SCROLLING CREDITS PANEL ---
        menuScript.creditsPanel = BuildCreditsPanel(canvasObj.transform, bodyFont, titleFont, panelSprite, pillSprite, buttonSprite);

        EditorSceneManager.SaveScene(scene, MainMenuPath);
        Debug.Log("[MarioProjectBuilder] Upgraded and saved: " + MainMenuPath);
    }

    // -------------------------------------------------------------------------
    // 7. SHARED HUD BUILDER (LIVES, TIMER, LEVEL, SCORE+HI, PAUSE, SCORE CARD+3 STARS, WORLD MAP+3 STARS, CREDITS)
    // -------------------------------------------------------------------------
    static GameHUD BuildOrReplaceHUD()
    {
        GameObject existing = GameObject.Find("HUDCanvas");
        if (existing != null) UnityEngine.Object.DestroyImmediate(existing);

        TMP_FontAsset bodyFont = LoadDefaultFont();
        TMP_FontAsset titleFont = LoadTitleFont();
        Sprite heartFull = LoadSprite("Assets/Sprites/heart_full.png");
        Sprite heartEmpty = LoadSprite("Assets/Sprites/heart_empty.png");
        Sprite coinIcon = LoadSprite("Assets/Sprites/coin_icon.png");
        Sprite worldIcon = LoadSprite("Assets/Sprites/UI/icon_world.png");
        Sprite pauseIcon = LoadSprite("Assets/Sprites/UI/icon_pause.png");
        Sprite checkIcon = LoadSprite("Assets/Sprites/UI/icon_check.png");
        Sprite trophyIcon = LoadSprite("Assets/Sprites/UI/icon_trophy.png");
        Sprite starFull = LoadSprite("Assets/Sprites/UI/icon_star.png");
        Sprite starEmpty = LoadSprite("Assets/Sprites/UI/icon_star_empty.png");
        Sprite clockIcon = LoadSprite("Assets/Sprites/UI/icon_clock.png");
        Sprite mapNodeSprite = LoadSprite("Assets/Sprites/UI/map_node.png");
        Sprite mapDotSprite = LoadSprite("Assets/Sprites/UI/map_path_dot.png");
        Sprite goldBadgeSprite = LoadSprite("Assets/Sprites/UI/ui_badge_gold.png");
        Sprite playerSprite = LoadSprite("Assets/Sprites/Player/player_idle.png");
        Sprite castleSprite = LoadSprite("Assets/Sprites/Blocks/castle.png");
        Sprite bgDaySprite = LoadSprite("Assets/Sprites/Backgrounds/bg_day.png");
        Sprite pillSprite = LoadSprite("Assets/Sprites/UI/ui_hud_pill.png");
        Sprite panelSprite = LoadSprite("Assets/Sprites/UI/ui_panel.png");
        Sprite buttonSprite = LoadSprite("Assets/Sprites/UI/ui_button.png");
        Sprite sliderBg = LoadSprite("Assets/Sprites/UI/ui_slider_bg.png");
        Sprite sliderFill = LoadSprite("Assets/Sprites/UI/ui_slider_fill.png");
        Sprite sliderHandle = LoadSprite("Assets/Sprites/UI/ui_slider_handle.png");

        GameObject canvasObj = new GameObject("HUDCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        GameHUD hud = canvasObj.AddComponent<GameHUD>();
        hud.heartFullSprite = heartFull;
        hud.heartEmptySprite = heartEmpty;
        hud.starFullSprite = starFull;
        hud.starEmptySprite = starEmpty;

        // --- TOP-LEFT: LIVES PILL ---
        Image livesPill = CreateSlicedImage(canvasObj.transform, "LivesPill", pillSprite, Color.white);
        RectTransform livesRt = livesPill.rectTransform;
        livesRt.anchorMin = new Vector2(0f, 1f);
        livesRt.anchorMax = new Vector2(0f, 1f);
        livesRt.pivot = new Vector2(0f, 1f);
        livesRt.anchoredPosition = new Vector2(36f, -24f);
        livesRt.sizeDelta = new Vector2(246f, 84f);

        TMP_Text livesCaption = CreateTMPText(livesPill.transform, "LivesLabel", "NYAWA", bodyFont, 15f,
            new Color(0.75f, 0.84f, 0.98f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        livesCaption.rectTransform.anchorMin = new Vector2(0f, 1f);
        livesCaption.rectTransform.anchorMax = new Vector2(1f, 1f);
        livesCaption.rectTransform.pivot = new Vector2(0f, 1f);
        livesCaption.rectTransform.anchoredPosition = new Vector2(20f, -10f);
        livesCaption.rectTransform.sizeDelta = new Vector2(-40f, 20f);

        hud.heartImages = new Image[GameManager.MaxLives];
        for (int i = 0; i < GameManager.MaxLives; i++)
        {
            Image heart = CreateUIImage(livesPill.transform, "Heart_" + (i + 1), heartFull, Color.white);
            RectTransform hrt = heart.rectTransform;
            hrt.anchorMin = new Vector2(0f, 0.5f);
            hrt.anchorMax = new Vector2(0f, 0.5f);
            hrt.anchoredPosition = new Vector2(48f + i * 56f, -10f);
            hrt.sizeDelta = new Vector2(44f, 40f);
            heart.preserveAspect = true;
            hud.heartImages[i] = heart;
        }

        // --- TOP-LEFT-2: TIMER PILL (180s + HURRY UP!) ---
        Image timerPill = CreateSlicedImage(canvasObj.transform, "TimerPill", pillSprite, Color.white);
        RectTransform timerRt = timerPill.rectTransform;
        timerRt.anchorMin = new Vector2(0f, 1f);
        timerRt.anchorMax = new Vector2(0f, 1f);
        timerRt.pivot = new Vector2(0f, 1f);
        timerRt.anchoredPosition = new Vector2(300f, -24f);
        timerRt.sizeDelta = new Vector2(166f, 84f);
        hud.timerPillTransform = timerRt;

        Image tIcon = CreateUIImage(timerPill.transform, "ClockIcon", clockIcon, Color.white);
        tIcon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        tIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        tIcon.rectTransform.anchoredPosition = new Vector2(34f, 0f);
        tIcon.rectTransform.sizeDelta = new Vector2(34f, 34f);
        tIcon.preserveAspect = true;

        TMP_Text tCap = CreateTMPText(timerPill.transform, "TimerLabel", "WAKTU", bodyFont, 14f,
            new Color(0.75f, 0.84f, 0.98f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        tCap.rectTransform.anchorMin = new Vector2(0f, 1f);
        tCap.rectTransform.anchorMax = new Vector2(1f, 1f);
        tCap.rectTransform.pivot = new Vector2(0f, 1f);
        tCap.rectTransform.anchoredPosition = new Vector2(60f, -10f);
        tCap.rectTransform.sizeDelta = new Vector2(-68f, 20f);

        TMP_Text tVal = CreateTMPText(timerPill.transform, "TimerValue", "180", bodyFont, 34f,
            Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
        tVal.rectTransform.anchorMin = new Vector2(0f, 0f);
        tVal.rectTransform.anchorMax = new Vector2(1f, 0f);
        tVal.rectTransform.pivot = new Vector2(0f, 0f);
        tVal.rectTransform.anchoredPosition = new Vector2(60f, 10f);
        tVal.rectTransform.sizeDelta = new Vector2(-68f, 42f);
        hud.timerText = tVal;

        // --- TOP-CENTER: LEVEL INDICATOR PILL ---
        Image levelPill = CreateSlicedImage(canvasObj.transform, "LevelPill", pillSprite, Color.white);
        RectTransform levelRt = levelPill.rectTransform;
        levelRt.anchorMin = new Vector2(0.5f, 1f);
        levelRt.anchorMax = new Vector2(0.5f, 1f);
        levelRt.pivot = new Vector2(0.5f, 1f);
        levelRt.anchoredPosition = new Vector2(0f, -24f);
        levelRt.sizeDelta = new Vector2(320f, 84f);

        Image wIcon = CreateUIImage(levelPill.transform, "WorldIcon", worldIcon, Color.white);
        wIcon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        wIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        wIcon.rectTransform.anchoredPosition = new Vector2(42f, 0f);
        wIcon.rectTransform.sizeDelta = new Vector2(42f, 42f);
        wIcon.preserveAspect = true;

        TMP_Text lvlText = CreateTMPText(levelPill.transform, "WorldNameText", "WORLD 1-1", bodyFont, 28f,
            new Color(1f, 0.88f, 0.30f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        lvlText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        lvlText.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        lvlText.rectTransform.anchoredPosition = new Vector2(36f, 12f);
        lvlText.rectTransform.sizeDelta = new Vector2(-90f, 34f);

        TMP_Text lvlSub = CreateTMPText(levelPill.transform, "WorldThemeText", "PADANG RUMPUT", bodyFont, 15f,
            new Color(0.80f, 0.88f, 1f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        lvlSub.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        lvlSub.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        lvlSub.rectTransform.anchoredPosition = new Vector2(36f, -15f);
        lvlSub.rectTransform.sizeDelta = new Vector2(-90f, 22f);

        hud.levelText = lvlText;
        hud.levelSubtitleText = lvlSub;

        // --- TOP-RIGHT: SCORE, HIGH SCORE & COIN CARD ---
        Image scorePill = CreateSlicedImage(canvasObj.transform, "ScoreCoinPill", pillSprite, Color.white);
        RectTransform scoreRt = scorePill.rectTransform;
        scoreRt.anchorMin = new Vector2(1f, 1f);
        scoreRt.anchorMax = new Vector2(1f, 1f);
        scoreRt.pivot = new Vector2(1f, 1f);
        scoreRt.anchoredPosition = new Vector2(-128f, -24f);
        scoreRt.sizeDelta = new Vector2(448f, 84f);
        hud.scoreBadgeTransform = scoreRt;

        Image cIcon = CreateUIImage(scorePill.transform, "CoinIcon", coinIcon, Color.white);
        cIcon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        cIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        cIcon.rectTransform.anchoredPosition = new Vector2(38f, 0f);
        cIcon.rectTransform.sizeDelta = new Vector2(36f, 44f);
        cIcon.preserveAspect = true;

        TMP_Text coinTxt = CreateTMPText(scorePill.transform, "CoinCountText", "x00", bodyFont, 30f,
            new Color(1f, 0.88f, 0.28f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        coinTxt.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        coinTxt.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        coinTxt.rectTransform.anchoredPosition = new Vector2(104f, 0f);
        coinTxt.rectTransform.sizeDelta = new Vector2(92f, 44f);

        Image divider = CreateUIImage(scorePill.transform, "Divider", null, new Color(1f, 1f, 1f, 0.24f));
        divider.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        divider.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        divider.rectTransform.anchoredPosition = new Vector2(162f, 0f);
        divider.rectTransform.sizeDelta = new Vector2(2f, 52f);

        Image hudTrophy = CreateUIImage(scorePill.transform, "HudTrophyIcon", trophyIcon, Color.white);
        hudTrophy.rectTransform.anchorMin = new Vector2(0f, 1f);
        hudTrophy.rectTransform.anchorMax = new Vector2(0f, 1f);
        hudTrophy.rectTransform.pivot = new Vector2(0f, 1f);
        hudTrophy.rectTransform.anchoredPosition = new Vector2(178f, -10f);
        hudTrophy.rectTransform.sizeDelta = new Vector2(20f, 20f);
        hudTrophy.preserveAspect = true;

        TMP_Text hiHudTxt = CreateTMPText(scorePill.transform, "HighScoreHudText", "HI 000000", bodyFont, 15f,
            new Color(0.76f, 0.85f, 0.98f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        hiHudTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
        hiHudTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
        hiHudTxt.rectTransform.pivot = new Vector2(0f, 1f);
        hiHudTxt.rectTransform.anchoredPosition = new Vector2(204f, -10f);
        hiHudTxt.rectTransform.sizeDelta = new Vector2(-224f, 22f);

        TMP_Text scoreCaption = CreateTMPText(scorePill.transform, "ScoreCaption", "SKOR", bodyFont, 15f,
            new Color(1f, 0.88f, 0.35f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        scoreCaption.rectTransform.anchorMin = new Vector2(0f, 0f);
        scoreCaption.rectTransform.anchorMax = new Vector2(0f, 0f);
        scoreCaption.rectTransform.pivot = new Vector2(0f, 0f);
        scoreCaption.rectTransform.anchoredPosition = new Vector2(178f, 16f);
        scoreCaption.rectTransform.sizeDelta = new Vector2(64f, 24f);

        TMP_Text scoreTxt = CreateTMPText(scorePill.transform, "ScoreValueText", "000000", bodyFont, 34f,
            Color.white, TextAlignmentOptions.Right, FontStyles.Bold);
        scoreTxt.rectTransform.anchorMin = new Vector2(1f, 0f);
        scoreTxt.rectTransform.anchorMax = new Vector2(1f, 0f);
        scoreTxt.rectTransform.pivot = new Vector2(1f, 0f);
        scoreTxt.rectTransform.anchoredPosition = new Vector2(-22f, 10f);
        scoreTxt.rectTransform.sizeDelta = new Vector2(210f, 42f);

        hud.coinText = coinTxt;
        hud.scoreText = scoreTxt;
        hud.highScoreHudText = hiHudTxt;

        // --- TOP-RIGHT CORNER: PAUSE BUTTON ---
        Image pauseBtnBg = CreateSlicedImage(canvasObj.transform, "PauseButton", pillSprite, new Color(0.92f, 0.95f, 1f, 1f));
        RectTransform pauseBtnRt = pauseBtnBg.rectTransform;
        pauseBtnRt.anchorMin = new Vector2(1f, 1f);
        pauseBtnRt.anchorMax = new Vector2(1f, 1f);
        pauseBtnRt.pivot = new Vector2(1f, 1f);
        pauseBtnRt.anchoredPosition = new Vector2(-36f, -24f);
        pauseBtnRt.sizeDelta = new Vector2(84f, 84f);

        Button pauseBtn = pauseBtnBg.gameObject.AddComponent<Button>();
        pauseBtn.targetGraphic = pauseBtnBg;
        pauseBtnBg.gameObject.AddComponent<UIButtonFX>();

        Image pIconImg = CreateUIImage(pauseBtnBg.transform, "PauseIcon", pauseIcon, Color.white);
        pIconImg.rectTransform.sizeDelta = new Vector2(36f, 36f);
        pIconImg.preserveAspect = true;
        pIconImg.raycastTarget = false;
        hud.pauseButton = pauseBtn;

        // --- PAUSE MENU + IN-GAME SETTINGS ---
        GameObject pauseRoot = new GameObject("PauseOverlay", typeof(RectTransform));
        pauseRoot.transform.SetParent(canvasObj.transform, false);
        StretchFull(pauseRoot.GetComponent<RectTransform>());
        pauseRoot.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.12f, 0.74f);

        Image pauseCard = CreateSlicedImage(pauseRoot.transform, "PauseCard", panelSprite, Color.white);
        pauseCard.rectTransform.sizeDelta = new Vector2(560f, 540f);

        TMP_Text pauseTitle = CreateTMPText(pauseCard.transform, "PauseTitle", "JEDA", titleFont, 70f,
            new Color(1f, 0.87f, 0.24f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        pauseTitle.rectTransform.anchoredPosition = new Vector2(0f, 195f);
        pauseTitle.rectTransform.sizeDelta = new Vector2(460f, 84f);

        TMP_Text pauseHint = CreateTMPText(pauseCard.transform, "PauseHint", "Tekan ESC atau P untuk melanjutkan", bodyFont, 18f,
            new Color(0.76f, 0.84f, 0.96f, 1f), TextAlignmentOptions.Center, FontStyles.Italic);
        pauseHint.rectTransform.anchoredPosition = new Vector2(0f, 132f);
        pauseHint.rectTransform.sizeDelta = new Vector2(460f, 30f);

        hud.pauseRoot = pauseRoot;
        hud.pauseCard = pauseCard.rectTransform;
        hud.resumeButton = CreateStyledButton(pauseCard.transform, "ResumeButton", "LANJUT", bodyFont, buttonSprite,
            new Color(0.22f, 0.76f, 0.38f, 1f), new Vector2(0f, 56f), new Vector2(360f, 66f), 28f);
        hud.restartLevelButton = CreateStyledButton(pauseCard.transform, "RestartLevelButton", "ULANG LEVEL", bodyFont, buttonSprite,
            new Color(0.22f, 0.62f, 0.92f, 1f), new Vector2(0f, -26f), new Vector2(360f, 66f), 26f);
        hud.pauseSettingsButton = CreateStyledButton(pauseCard.transform, "PauseSettingsButton", "SETTINGS", bodyFont, buttonSprite,
            new Color(0.92f, 0.64f, 0.16f, 1f), new Vector2(0f, -108f), new Vector2(360f, 66f), 26f);
        hud.pauseMenuButton = CreateStyledButton(pauseCard.transform, "PauseMenuButton", "MENU UTAMA", bodyFont, buttonSprite,
            new Color(0.84f, 0.30f, 0.26f, 1f), new Vector2(0f, -190f), new Vector2(360f, 66f), 26f);

        GameObject settingsRoot = new GameObject("InGameSettingsPanel", typeof(RectTransform));
        settingsRoot.transform.SetParent(pauseRoot.transform, false);
        StretchFull(settingsRoot.GetComponent<RectTransform>());
        settingsRoot.AddComponent<Image>().color = new Color(0.02f, 0.04f, 0.10f, 0.65f);

        Image setCard = CreateSlicedImage(settingsRoot.transform, "InGameSettingsCard", panelSprite, Color.white);
        setCard.rectTransform.sizeDelta = new Vector2(700f, 470f);
        TMP_Text setTitle = CreateTMPText(setCard.transform, "SettingsTitle", "PENGATURAN AUDIO", titleFont, 54f,
            new Color(1f, 0.87f, 0.24f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        setTitle.rectTransform.anchoredPosition = new Vector2(0f, 168f);
        setTitle.rectTransform.sizeDelta = new Vector2(620f, 68f);

        Slider bgmSlider, sfxSlider;
        TMP_Text bgmValText, sfxValText;
        CreateSliderRow(setCard.transform, "BgmRow", "Musik (BGM)", new Vector2(0f, 58f), bodyFont,
            sliderBg, sliderFill, sliderHandle, new Color(0.28f, 0.76f, 0.98f, 1f), out bgmSlider, out bgmValText);
        CreateSliderRow(setCard.transform, "SfxRow", "Efek Suara (SFX)", new Vector2(0f, -48f), bodyFont,
            sliderBg, sliderFill, sliderHandle, new Color(0.32f, 0.84f, 0.48f, 1f), out sfxSlider, out sfxValText);

        hud.settingsRoot = settingsRoot;
        hud.bgmSlider = bgmSlider;
        hud.sfxSlider = sfxSlider;
        hud.bgmValueText = bgmValText;
        hud.sfxValueText = sfxValText;
        hud.testSfxButton = CreateStyledButton(setCard.transform, "TestSfxButton", "TES SFX", bodyFont, buttonSprite,
            new Color(0.24f, 0.56f, 0.88f, 1f), new Vector2(-145f, -158f), new Vector2(220f, 62f), 25f);
        hud.closeSettingsButton = CreateStyledButton(setCard.transform, "CloseSettingsButton", "KEMBALI", bodyFont, buttonSprite,
            new Color(0.86f, 0.30f, 0.26f, 1f), new Vector2(145f, -158f), new Vector2(220f, 62f), 25f);

        settingsRoot.SetActive(false);
        pauseRoot.SetActive(false);

        // --- OVERLAY KARTU SKOR + 3 BINTANG + BONUS WAKTU + CREDITS ---
        GameObject overlayRoot = new GameObject("StateOverlay", typeof(RectTransform));
        overlayRoot.transform.SetParent(canvasObj.transform, false);
        StretchFull(overlayRoot.GetComponent<RectTransform>());
        overlayRoot.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.11f, 0.78f);

        Image card = CreateSlicedImage(overlayRoot.transform, "OverlayCard", panelSprite, Color.white);
        card.rectTransform.sizeDelta = new Vector2(840f, 680f);

        Image accentBar = CreateUIImage(card.transform, "AccentBar", null, new Color(1f, 0.84f, 0.25f, 1f));
        accentBar.rectTransform.anchorMin = new Vector2(0.10f, 1f);
        accentBar.rectTransform.anchorMax = new Vector2(0.90f, 1f);
        accentBar.rectTransform.pivot = new Vector2(0.5f, 1f);
        accentBar.rectTransform.anchoredPosition = new Vector2(0f, -18f);
        accentBar.rectTransform.sizeDelta = new Vector2(0f, 6f);

        TMP_Text oTitle = CreateTMPText(card.transform, "OverlayTitle", "LEVEL SELESAI!", titleFont, 64f,
            new Color(1f, 0.85f, 0.25f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        oTitle.rectTransform.anchoredPosition = new Vector2(0f, 262f);
        oTitle.rectTransform.sizeDelta = new Vector2(760f, 76f);

        TMP_Text oSub = CreateTMPText(card.transform, "OverlaySubtitle", "World 1-1 berhasil diselesaikan!", bodyFont, 21f,
            new Color(0.86f, 0.92f, 1f, 1f), TextAlignmentOptions.Center, FontStyles.Normal);
        oSub.rectTransform.anchoredPosition = new Vector2(0f, 208f);
        oSub.rectTransform.sizeDelta = new Vector2(740f, 30f);

        // 3 Stars Row
        GameObject starsRow = new GameObject("StarsRow", typeof(RectTransform));
        starsRow.transform.SetParent(card.transform, false);
        starsRow.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 158f);
        starsRow.GetComponent<RectTransform>().sizeDelta = new Vector2(260f, 58f);
        hud.starsRow = starsRow;
        hud.overlayStarImages = new Image[3];
        for (int s = 0; s < 3; s++)
        {
            Image st = CreateUIImage(starsRow.transform, "Star_" + (s + 1), starEmpty, Color.white);
            st.rectTransform.anchoredPosition = new Vector2((s - 1) * 68f, 0f);
            st.rectTransform.sizeDelta = new Vector2(52f, 52f);
            st.preserveAspect = true;
            hud.overlayStarImages[s] = st;
        }

        // Score Breakdown Box (4 rows + Total!)
        Image breakdownCard = CreateSlicedImage(card.transform, "ScoreBreakdownBox", pillSprite, new Color(0.06f, 0.09f, 0.19f, 0.94f));
        breakdownCard.rectTransform.anchoredPosition = new Vector2(0f, -4f);
        breakdownCard.rectTransform.sizeDelta = new Vector2(720f, 260f);

        TMP_Text playVal, coinLbl, coinVal, timeLbl, timeVal, lifeLbl, lifeVal;
        CreateBreakdownRow(breakdownCard.transform, "PlayScoreRow", starFull, "Skor Bermain", "000000",
            new Vector2(0f, 94f), bodyFont, Color.white, out _, out playVal);
        CreateBreakdownRow(breakdownCard.transform, "CoinBonusRow", coinIcon, "Bonus Koin (x0)", "+0",
            new Vector2(0f, 52f), bodyFont, new Color(1f, 0.88f, 0.30f, 1f), out coinLbl, out coinVal);
        GameObject timeRowObj = CreateBreakdownRow(breakdownCard.transform, "TimeBonusRow", clockIcon, "Bonus Waktu (180 dtk)", "+1800",
            new Vector2(0f, 10f), bodyFont, new Color(0.48f, 0.86f, 1f, 1f), out timeLbl, out timeVal);
        GameObject lifeRowObj = CreateBreakdownRow(breakdownCard.transform, "LifeBonusRow", heartFull, "Bonus Sisa Nyawa (x3)", "+1500",
            new Vector2(0f, -32f), bodyFont, new Color(1f, 0.56f, 0.62f, 1f), out lifeLbl, out lifeVal);

        Image totalDivider = CreateUIImage(breakdownCard.transform, "TotalDivider", null, new Color(1f, 1f, 1f, 0.22f));
        totalDivider.rectTransform.anchoredPosition = new Vector2(0f, -58f);
        totalDivider.rectTransform.sizeDelta = new Vector2(650f, 2f);

        TMP_Text totalCaption = CreateTMPText(breakdownCard.transform, "TotalScoreLabel", "TOTAL SKOR", bodyFont, 26f,
            new Color(1f, 0.88f, 0.32f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        totalCaption.rectTransform.anchoredPosition = new Vector2(-180f, -94f);
        totalCaption.rectTransform.sizeDelta = new Vector2(280f, 44f);

        TMP_Text totalVal = CreateTMPText(breakdownCard.transform, "TotalScoreValue", "000000", bodyFont, 40f,
            new Color(1f, 0.90f, 0.26f, 1f), TextAlignmentOptions.Right, FontStyles.Bold);
        totalVal.rectTransform.anchoredPosition = new Vector2(170f, -94f);
        totalVal.rectTransform.sizeDelta = new Vector2(300f, 50f);

        // High Score Bar
        Image hiBar = CreateSlicedImage(card.transform, "HighScoreBar", pillSprite, new Color(0.08f, 0.13f, 0.26f, 0.94f));
        hiBar.rectTransform.anchoredPosition = new Vector2(0f, -172f);
        hiBar.rectTransform.sizeDelta = new Vector2(720f, 54f);

        Image hiBarIcon = CreateUIImage(hiBar.transform, "TrophyIcon", trophyIcon, Color.white);
        hiBarIcon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        hiBarIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        hiBarIcon.rectTransform.anchoredPosition = new Vector2(38f, 0f);
        hiBarIcon.rectTransform.sizeDelta = new Vector2(28f, 28f);
        hiBarIcon.preserveAspect = true;

        TMP_Text hiBarLabel = CreateTMPText(hiBar.transform, "HighScoreLabel", "HIGH SCORE", bodyFont, 21f,
            new Color(0.80f, 0.88f, 1f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        hiBarLabel.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        hiBarLabel.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        hiBarLabel.rectTransform.anchoredPosition = new Vector2(150f, 0f);
        hiBarLabel.rectTransform.sizeDelta = new Vector2(180f, 34f);

        TMP_Text hiBarVal = CreateTMPText(hiBar.transform, "HighScoreValue", "000000", bodyFont, 28f,
            Color.white, TextAlignmentOptions.Right, FontStyles.Bold);
        hiBarVal.rectTransform.anchorMin = new Vector2(1f, 0.5f);
        hiBarVal.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        hiBarVal.rectTransform.pivot = new Vector2(1f, 0.5f);
        hiBarVal.rectTransform.anchoredPosition = new Vector2(-28f, 0f);
        hiBarVal.rectTransform.sizeDelta = new Vector2(180f, 38f);

        Image newBestImg = CreateSlicedImage(hiBar.transform, "NewBestBadge", goldBadgeSprite, Color.white);
        newBestImg.rectTransform.anchoredPosition = new Vector2(45f, 0f);
        newBestImg.rectTransform.sizeDelta = new Vector2(166f, 34f);
        TMP_Text newBestTxt = CreateTMPText(newBestImg.transform, "NewBestText", "NEW BEST!", bodyFont, 18f,
            new Color(0.24f, 0.12f, 0.02f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        StretchFull(newBestTxt.rectTransform);
        newBestImg.gameObject.SetActive(false);

        // Action Buttons Row (Primary + Optional Credits on Victory + Menu)
        Button primaryBtn = CreateStyledButton(card.transform, "PrimaryButton", "LANJUTKAN", bodyFont, buttonSprite,
            new Color(0.24f, 0.78f, 0.42f, 1f), new Vector2(-225f, -264f), new Vector2(220f, 66f), 25f);
        Button creditsBtn = CreateStyledButton(card.transform, "CreditsButton", "CREDITS", bodyFont, buttonSprite,
            new Color(0.92f, 0.64f, 0.16f, 1f), new Vector2(0f, -264f), new Vector2(190f, 66f), 24f);
        Button menuBtn = CreateStyledButton(card.transform, "MenuButton", "MENU UTAMA", bodyFont, buttonSprite,
            new Color(0.32f, 0.40f, 0.56f, 1f), new Vector2(225f, -264f), new Vector2(220f, 66f), 23f);

        hud.overlayRoot = overlayRoot;
        hud.overlayCard = card.rectTransform;
        hud.overlayAccentBar = accentBar;
        hud.overlayTitleText = oTitle;
        hud.overlaySubtitleText = oSub;
        hud.playScoreValueText = playVal;
        hud.coinBonusLabelText = coinLbl;
        hud.coinBonusValueText = coinVal;
        hud.timeBonusRow = timeRowObj;
        hud.timeBonusLabelText = timeLbl;
        hud.timeBonusValueText = timeVal;
        hud.lifeBonusRow = lifeRowObj;
        hud.lifeBonusLabelText = lifeLbl;
        hud.lifeBonusValueText = lifeVal;
        hud.totalScoreValueText = totalVal;
        hud.highScoreValueText = hiBarVal;
        hud.newBestBadge = newBestImg.gameObject;
        hud.primaryButton = primaryBtn;
        hud.primaryButtonText = primaryBtn.GetComponentInChildren<TMP_Text>();
        hud.creditsButton = creditsBtn;
        hud.menuButton = menuBtn;

        overlayRoot.SetActive(false);

        // --- WORLD MAP PROGRESSION OVERLAY (with 3 Stars per node!) ---
        hud.worldMapPanel = BuildWorldMapPanel(
            canvasObj.transform, bodyFont, titleFont, panelSprite, pillSprite, buttonSprite,
            mapNodeSprite, mapDotSprite, checkIcon, starFull, starEmpty, playerSprite, castleSprite, bgDaySprite);

        // --- SCROLLING CREDITS PANEL ---
        hud.creditsPanel = BuildCreditsPanel(canvasObj.transform, bodyFont, titleFont, panelSprite, pillSprite, buttonSprite);

        return hud;
    }

    static CreditsPanel BuildCreditsPanel(Transform canvasParent, TMP_FontAsset bodyFont, TMP_FontAsset titleFont,
        Sprite panelSprite, Sprite pillSprite, Sprite buttonSprite)
    {
        GameObject root = new GameObject("CreditsOverlay", typeof(RectTransform));
        root.transform.SetParent(canvasParent, false);
        StretchFull(root.GetComponent<RectTransform>());
        root.AddComponent<Image>().color = new Color(0.02f, 0.04f, 0.10f, 0.86f);

        CreditsPanel cp = root.AddComponent<CreditsPanel>();
        cp.creditsRoot = root;

        Image card = CreateSlicedImage(root.transform, "CreditsCard", panelSprite, Color.white);
        card.rectTransform.sizeDelta = new Vector2(820f, 640f);

        TMP_Text title = CreateTMPText(card.transform, "CreditsTitle", "CREDITS", titleFont, 62f,
            new Color(1f, 0.87f, 0.24f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        title.rectTransform.anchoredPosition = new Vector2(0f, 248f);
        title.rectTransform.sizeDelta = new Vector2(700f, 74f);

        // Masked Scroll Viewport
        Image viewport = CreateSlicedImage(card.transform, "ScrollViewport", pillSprite, new Color(0.05f, 0.08f, 0.17f, 0.96f));
        viewport.rectTransform.anchoredPosition = new Vector2(0f, 16f);
        viewport.rectTransform.sizeDelta = new Vector2(710f, 368f);
        viewport.gameObject.AddComponent<RectMask2D>();

        string creditsBody =
            "<size=42><color=#FFD84D><b>MARIO BOS</b></color></size>\n" +
            "<size=22>2D Platformer Adventure</size>\n\n\n" +
            "<color=#7FD8FF><b>PEMBUAT / DEVELOPER</b></color>\n" +
            "Ketut Sumantre\n\n" +
            "<color=#7FD8FF><b>FITUR UTAMA</b></color>\n" +
            "• 3 World Bertema (Siang, Senja, Malam Kastil)\n" +
            "• World Map Animasi & Level Select\n" +
            "• Power-Up Super Mushroom & 1-UP Hidden Block\n" +
            "• Musuh Goomba, Piranha Plant & King Goomba Mini-Boss\n" +
            "• Platform Bergerak & Checkpoint Tengah Level\n" +
            "• Timer 180 Detik (Hurry Up!), 3 Bintang & High Score\n" +
            "• Musik Chiptune Unik Tiap Level + Pause & Settings\n\n" +
            "<color=#7FD8FF><b>ENGINE & ASET</b></color>\n" +
            "• Unity 2021.3.24f1 • Cinemachine • TextMeshPro\n" +
            "• Pixel Art Sprites & Chiptune Audio\n\n\n" +
            "<color=#FFD84D><b>TERIMA KASIH TELAH BERMAIN!</b></color>";

        TMP_Text scrollTxt = CreateTMPText(viewport.transform, "ScrollContent", creditsBody, bodyFont, 24f,
            new Color(0.92f, 0.96f, 1f, 1f), TextAlignmentOptions.Center, FontStyles.Normal);
        scrollTxt.rectTransform.anchoredPosition = new Vector2(0f, -340f);
        scrollTxt.rectTransform.sizeDelta = new Vector2(650f, 760f);
        cp.scrollContent = scrollTxt.rectTransform;
        cp.startY = -360f;
        cp.endY = 640f;
        cp.scrollSpeed = 58f;

        Button closeBtn = CreateStyledButton(card.transform, "CloseCreditsBtn", "TUTUP", bodyFont, buttonSprite,
            new Color(0.86f, 0.30f, 0.26f, 1f), new Vector2(0f, -242f), new Vector2(240f, 62f), 26f);
        cp.closeButton = closeBtn;

        root.SetActive(false);
        return cp;
    }

    static GameObject CreateBreakdownRow(Transform parent, string name, Sprite iconSprite, string label, string value,
        Vector2 pos, TMP_FontAsset font, Color valueColor, out TMP_Text labelOut, out TMP_Text valueOut)
    {
        GameObject row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(parent, false);
        RectTransform rt = row.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(650f, 36f);

        Image icon = CreateUIImage(row.transform, "Icon", iconSprite, Color.white);
        icon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        icon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        icon.rectTransform.anchoredPosition = new Vector2(20f, 0f);
        icon.rectTransform.sizeDelta = new Vector2(26f, 26f);
        icon.preserveAspect = true;

        labelOut = CreateTMPText(row.transform, "Label", label, font, 21f,
            new Color(0.88f, 0.93f, 1f, 1f), TextAlignmentOptions.Left, FontStyles.Normal);
        labelOut.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        labelOut.rectTransform.anchorMax = new Vector2(0.68f, 0.5f);
        labelOut.rectTransform.anchoredPosition = new Vector2(24f, 0f);
        labelOut.rectTransform.sizeDelta = new Vector2(-52f, 34f);

        valueOut = CreateTMPText(row.transform, "Value", value, font, 24f,
            valueColor, TextAlignmentOptions.Right, FontStyles.Bold);
        valueOut.rectTransform.anchorMin = new Vector2(0.65f, 0.5f);
        valueOut.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        valueOut.rectTransform.anchoredPosition = Vector2.zero;
        valueOut.rectTransform.sizeDelta = new Vector2(0f, 34f);

        return row;
    }

    static WorldMapPanel BuildWorldMapPanel(
        Transform canvasParent, TMP_FontAsset bodyFont, TMP_FontAsset titleFont,
        Sprite panelSprite, Sprite pillSprite, Sprite buttonSprite,
        Sprite nodeSprite, Sprite dotSprite, Sprite checkSprite, Sprite starFull, Sprite starEmpty,
        Sprite playerSprite, Sprite castleSprite, Sprite bgDaySprite)
    {
        GameObject mapOverlay = new GameObject("WorldMapOverlay", typeof(RectTransform));
        mapOverlay.transform.SetParent(canvasParent, false);
        StretchFull(mapOverlay.GetComponent<RectTransform>());
        mapOverlay.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.12f, 0.84f);

        WorldMapPanel panel = mapOverlay.AddComponent<WorldMapPanel>();
        panel.mapRoot = mapOverlay;
        panel.starFullSprite = starFull;
        panel.starEmptySprite = starEmpty;

        Image mapCard = CreateSlicedImage(mapOverlay.transform, "WorldMapCard", panelSprite, Color.white);
        mapCard.rectTransform.sizeDelta = new Vector2(1040f, 640f);
        panel.mapCard = mapCard.rectTransform;

        TMP_Text mTitle = CreateTMPText(mapCard.transform, "MapTitle", "PETA PETUALANGAN", titleFont, 64f,
            new Color(1f, 0.87f, 0.24f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        mTitle.rectTransform.anchoredPosition = new Vector2(0f, 242f);
        mTitle.rectTransform.sizeDelta = new Vector2(880f, 78f);
        panel.titleText = mTitle;

        TMP_Text mSub = CreateTMPText(mapCard.transform, "MapSubtitle", "Menuju World 1-2...", bodyFont, 24f,
            new Color(0.88f, 0.94f, 1f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        mSub.rectTransform.anchoredPosition = new Vector2(0f, 184f);
        mSub.rectTransform.sizeDelta = new Vector2(880f, 36f);
        panel.subtitleText = mSub;

        Image stageBox = CreateSlicedImage(mapCard.transform, "MapStageBox", pillSprite, new Color(0.07f, 0.11f, 0.22f, 0.95f));
        stageBox.rectTransform.anchoredPosition = new Vector2(0f, 12f);
        stageBox.rectTransform.sizeDelta = new Vector2(920f, 304f);

        Image mapBgDeco = CreateUIImage(stageBox.transform, "MapHorizonDeco", bgDaySprite, new Color(0.65f, 0.82f, 1f, 0.20f));
        StretchFull(mapBgDeco.rectTransform);
        mapBgDeco.rectTransform.offsetMin = new Vector2(8f, 8f);
        mapBgDeco.rectTransform.offsetMax = new Vector2(-8f, -8f);

        Image mapCastle = CreateUIImage(stageBox.transform, "MapCastleDeco", castleSprite, new Color(0.88f, 0.92f, 1f, 0.95f));
        mapCastle.rectTransform.anchoredPosition = new Vector2(382f, 22f);
        mapCastle.rectTransform.sizeDelta = new Vector2(96f, 96f);
        mapCastle.preserveAspect = true;

        Vector2[] nodePos = { new Vector2(-290f, -8f), new Vector2(0f, 28f), new Vector2(280f, -8f) };
        string[] nodeCodes = { "1-1", "1-2", "1-3" };
        string[] nodeNames = { "Padang Rumput", "Senja Berkilau", "Malam Kastil" };

        panel.pathDots1To2 = CreatePathDots(stageBox.transform, "Path1To2", nodePos[0], nodePos[1], 6, dotSprite);
        panel.pathDots2To3 = CreatePathDots(stageBox.transform, "Path2To3", nodePos[1], nodePos[2], 6, dotSprite);

        panel.nodeTransforms = new RectTransform[3];
        panel.nodeBackgrounds = new Image[3];
        panel.nodeCheckmarks = new GameObject[3];
        panel.nodeStarImages = new Image[9];

        for (int i = 0; i < 3; i++)
        {
            Image nodeBg = CreateUIImage(stageBox.transform, "LevelNode_" + (i + 1), nodeSprite, Color.white);
            nodeBg.rectTransform.anchoredPosition = nodePos[i];
            nodeBg.rectTransform.sizeDelta = new Vector2(94f, 94f);
            nodeBg.preserveAspect = true;

            TMP_Text codeTxt = CreateTMPText(nodeBg.transform, "Code", nodeCodes[i], titleFont, 38f,
                new Color(0.10f, 0.12f, 0.22f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
            StretchFull(codeTxt.rectTransform);

            TMP_Text nameTxt = CreateTMPText(nodeBg.transform, "ThemeName", nodeNames[i], bodyFont, 19f,
                new Color(0.92f, 0.96f, 1f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
            nameTxt.rectTransform.anchoredPosition = new Vector2(0f, -64f);
            nameTxt.rectTransform.sizeDelta = new Vector2(210f, 26f);

            // 3 Star icons beneath each node!
            for (int s = 0; s < 3; s++)
            {
                Image st = CreateUIImage(nodeBg.transform, "NodeStar_" + s, starEmpty, Color.white);
                st.rectTransform.anchoredPosition = new Vector2((s - 1) * 30f, -94f);
                st.rectTransform.sizeDelta = new Vector2(26f, 26f);
                st.preserveAspect = true;
                panel.nodeStarImages[i * 3 + s] = st;
            }

            Image check = CreateUIImage(nodeBg.transform, "Checkmark", checkSprite, Color.white);
            check.rectTransform.anchoredPosition = new Vector2(34f, 34f);
            check.rectTransform.sizeDelta = new Vector2(38f, 38f);
            check.preserveAspect = true;
            check.gameObject.SetActive(false);

            panel.nodeTransforms[i] = nodeBg.rectTransform;
            panel.nodeBackgrounds[i] = nodeBg;
            panel.nodeCheckmarks[i] = check.gameObject;
        }

        Image playerMarker = CreateUIImage(stageBox.transform, "PlayerMapMarker", playerSprite, Color.white);
        playerMarker.rectTransform.anchoredPosition = nodePos[0] + new Vector2(0f, 68f);
        playerMarker.rectTransform.sizeDelta = new Vector2(72f, 72f);
        playerMarker.preserveAspect = true;
        panel.playerMarker = playerMarker.rectTransform;
        panel.playerMarkerOffset = new Vector2(0f, 68f);

        TMP_Text cdTxt = CreateTMPText(mapCard.transform, "MapCountdown", "", bodyFont, 20f,
            new Color(0.76f, 0.86f, 1f, 1f), TextAlignmentOptions.Center, FontStyles.Italic);
        cdTxt.rectTransform.anchoredPosition = new Vector2(0f, -172f);
        cdTxt.rectTransform.sizeDelta = new Vector2(680f, 32f);
        panel.countdownText = cdTxt;

        Button startBtn = CreateStyledButton(mapCard.transform, "StartNextLevelButton", "MULAI", bodyFont, buttonSprite,
            new Color(0.22f, 0.78f, 0.40f, 1f), new Vector2(0f, -238f), new Vector2(340f, 70f), 30f);
        panel.startButton = startBtn;
        panel.startButtonText = startBtn.GetComponentInChildren<TMP_Text>();

        mapOverlay.SetActive(false);
        return panel;
    }

    static Image[] CreatePathDots(Transform parent, string prefix, Vector2 from, Vector2 to, int count, Sprite dotSprite)
    {
        Image[] dots = new Image[count];
        for (int i = 0; i < count; i++)
        {
            float t = (i + 1f) / (count + 1f);
            Vector2 pos = Vector2.Lerp(from, to, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * 14f;
            Image dot = CreateUIImage(parent, prefix + "_Dot_" + i, dotSprite, new Color(0.45f, 0.52f, 0.68f, 0.65f));
            dot.rectTransform.anchoredPosition = pos;
            dot.rectTransform.sizeDelta = new Vector2(20f, 20f);
            dot.preserveAspect = true;
            dots[i] = dot;
        }
        return dots;
    }

    // -------------------------------------------------------------------------
    // 8. CAMERA + CINEMACHINE CONFINER2D + SCREEN SHAKE
    // -------------------------------------------------------------------------
    static Camera CreateMainCamera(Color bgColor)
    {
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(-12f, 0f, -10f);

        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.2f;
        cam.backgroundColor = bgColor;
        cam.clearFlags = CameraClearFlags.SolidColor;

        camObj.AddComponent<AudioListener>();
        camObj.AddComponent<CinemachineBrain>();
        return cam;
    }

    static void ConfigureCameraAndConfiner(Camera cam, Transform playerTransform, Color bgColor,
        float minX, float maxX, float minY, float maxY)
    {
        if (cam == null) cam = CreateMainCamera(bgColor);
        cam.orthographic = true;
        cam.orthographicSize = 5.2f;
        cam.backgroundColor = bgColor;

        CinemachineBrain brain = cam.GetComponent<CinemachineBrain>();
        if (brain == null) brain = cam.gameObject.AddComponent<CinemachineBrain>();
        brain.m_UpdateMethod = CinemachineBrain.UpdateMethod.SmartUpdate;
        brain.m_BlendUpdateMethod = CinemachineBrain.BrainUpdateMethod.LateUpdate;

        CameraFollow legacyFollow = cam.GetComponent<CameraFollow>();
        if (legacyFollow != null) UnityEngine.Object.DestroyImmediate(legacyFollow);

        GameObject boundsObj = GameObject.Find("CameraBounds");
        if (boundsObj != null) UnityEngine.Object.DestroyImmediate(boundsObj);
        boundsObj = new GameObject("CameraBounds");
        boundsObj.layer = LayerMask.NameToLayer("Ignore Raycast");

        PolygonCollider2D poly = boundsObj.AddComponent<PolygonCollider2D>();
        poly.isTrigger = true;
        poly.pathCount = 1;
        poly.SetPath(0, new[] { new Vector2(minX, minY), new Vector2(maxX, minY), new Vector2(maxX, maxY), new Vector2(minX, maxY) });

        CinemachineVirtualCamera vcam = UnityEngine.Object.FindObjectOfType<CinemachineVirtualCamera>();
        if (vcam == null)
        {
            GameObject vcamObj = new GameObject("CM vcam1");
            vcam = vcamObj.AddComponent<CinemachineVirtualCamera>();
        }

        vcam.m_Priority = 10;
        vcam.m_Follow = playerTransform;
        vcam.m_LookAt = null;
        vcam.m_Lens.OrthographicSize = 5.2f;
        vcam.m_Lens.NearClipPlane = 0.3f;
        vcam.m_Lens.FarClipPlane = 1000f;

        vcam.DestroyCinemachineComponent<CinemachineComposer>();
        vcam.DestroyCinemachineComponent<CinemachineTransposer>();
        CinemachineFramingTransposer framing = vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
        if (framing == null) framing = vcam.AddCinemachineComponent<CinemachineFramingTransposer>();

        framing.m_CameraDistance = 10f;
        framing.m_TrackedObjectOffset = new Vector3(0f, 0.7f, 0f);
        framing.m_XDamping = 0.65f;
        framing.m_YDamping = 1.15f;
        framing.m_ZDamping = 0f;
        framing.m_ScreenX = 0.42f;
        framing.m_ScreenY = 0.58f;
        framing.m_DeadZoneWidth = 0.08f;
        framing.m_DeadZoneHeight = 0.14f;
        framing.m_SoftZoneWidth = 0.62f;
        framing.m_SoftZoneHeight = 0.62f;
        framing.m_LookaheadTime = 0.14f;
        framing.m_LookaheadSmoothing = 4.5f;
        framing.m_LookaheadIgnoreY = true;
        framing.m_CenterOnActivate = true;

        CinemachineConfiner2D confiner = vcam.GetComponent<CinemachineConfiner2D>();
        if (confiner == null) confiner = vcam.gameObject.AddComponent<CinemachineConfiner2D>();
        confiner.m_BoundingShape2D = poly;
        confiner.m_Damping = 0.25f;
        confiner.m_MaxWindowSize = 0f;
        confiner.InvalidateCache();

        if (vcam.GetComponent<CinemachineScreenShake>() == null)
            vcam.gameObject.AddComponent<CinemachineScreenShake>();
    }

    static void CreateParallaxBackground(string name, Sprite bgSprite, Transform camTransform)
    {
        GameObject bgObj = new GameObject(name);
        bgObj.transform.position = new Vector3(0f, 0f, 10f);

        SpriteRenderer sr = bgObj.AddComponent<SpriteRenderer>();
        sr.sprite = bgSprite;
        sr.sortingOrder = -100;

        ParallaxBackground pb = bgObj.AddComponent<ParallaxBackground>();
        pb.cameraTransform = camTransform;
        pb.parallaxFactorX = 0.12f;
        pb.verticalOffset = 0.15f;
    }

    // -------------------------------------------------------------------------
    // 9. LEVEL ENTITY HELPERS (PLAYER VISUAL, ENEMIES, PLATFORMS, HIDDEN BLOCKS, MINI-BOSS)
    // -------------------------------------------------------------------------
    static Transform SetupPlayerVisualAndPhysics(GameObject player, LayerMask groundMask)
    {
        player.tag = "Player";
        player.layer = 0;
        player.transform.position = new Vector3(player.transform.position.x, -2.50f, 0f);
        player.transform.localScale = Vector3.one;

        // Pindahkan SpriteRenderer ke child "Visual" agar Squash & Stretch tidak mengubah collider!
        SpriteRenderer rootSr = player.GetComponent<SpriteRenderer>();
        if (rootSr != null) UnityEngine.Object.DestroyImmediate(rootSr);

        Transform visTf = player.transform.Find("Visual");
        if (visTf == null)
        {
            GameObject visObj = new GameObject("Visual");
            visObj.transform.SetParent(player.transform, false);
            visTf = visObj.transform;
        }
        visTf.localPosition = Vector3.zero;
        visTf.localScale = Vector3.one;

        SpriteRenderer visSr = visTf.GetComponent<SpriteRenderer>();
        if (visSr == null) visSr = visTf.gameObject.AddComponent<SpriteRenderer>();
        Sprite idleSpr = LoadSprite("Assets/Sprites/Player/player_idle.png");
        visSr.sprite = idleSpr;
        visSr.sortingOrder = 5;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 4f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        foreach (BoxCollider2D oldBox in player.GetComponents<BoxCollider2D>())
            UnityEngine.Object.DestroyImmediate(oldBox);
        CapsuleCollider2D col = player.GetComponent<CapsuleCollider2D>();
        if (col == null) col = player.AddComponent<CapsuleCollider2D>();
        col.direction = CapsuleDirection2D.Vertical;
        col.size = new Vector2(0.84f, 1.24f);
        col.offset = Vector2.zero;
        col.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/NoFriction.physicsMaterial2D");

        Transform gc = player.transform.Find("GroundCheck");
        if (gc == null) { GameObject gcObj = new GameObject("GroundCheck"); gcObj.transform.SetParent(player.transform, false); gc = gcObj.transform; }
        gc.localPosition = new Vector3(0f, -0.62f, 0f);

        PlayerController pc = player.GetComponent<PlayerController>();
        if (pc == null) pc = player.AddComponent<PlayerController>();
        pc.moveSpeed = 5f;
        pc.jumpForce = 17f;
        pc.groundCheck = gc;
        pc.groundCheckRadius = 0.18f;
        pc.groundLayer = groundMask;
        pc.fallDeathY = -10f;
        pc.visualTransform = visTf;
        pc.idleSprite = idleSpr;
        pc.walkSprites = new[]
        {
            LoadSprite("Assets/Sprites/Player/player_walk1.png"),
            LoadSprite("Assets/Sprites/Player/player_walk2.png"),
            LoadSprite("Assets/Sprites/Player/player_walk3.png")
        };
        pc.jumpSprite = LoadSprite("Assets/Sprites/Player/player_jump.png");
        pc.fallSprite = LoadSprite("Assets/Sprites/Player/player_fall.png");
        pc.walkFrameRate = 10f;

        return player.transform;
    }

    static Transform CreatePlayer(Vector3 position, LayerMask groundMask)
    {
        GameObject player = new GameObject("player");
        player.transform.position = position;
        return SetupPlayerVisualAndPhysics(player, groundMask);
    }

    static void CreateGoomba(Transform parent, string name, Vector3 position, Color tint, LayerMask groundMask, float speed)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.tag = "goomba";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Assets/Sprites/goomba.png");
        sr.color = tint;
        sr.sortingOrder = 3;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        CapsuleCollider2D col = go.AddComponent<CapsuleCollider2D>();
        col.direction = CapsuleDirection2D.Horizontal;
        col.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/ZeroFriction.physicsMaterial2D");
        col.size = new Vector2(1.04f, 1.00f);
        col.offset = new Vector2(0f, -0.10f);

        GameObject wc = new GameObject("WallCheck");
        wc.transform.SetParent(go.transform, false);
        wc.transform.localPosition = new Vector3(-0.56f, 0.1f, 0f);

        EnemyGoomba eg = go.AddComponent<EnemyGoomba>();
        eg.moveSpeed = speed;
        eg.wallCheck = wc.transform;
        eg.wallCheckDistance = 0.35f;
        eg.groundLayer = groundMask;
    }

    static void CreatePiranhaPlant(Transform parent, string name, Vector3 hiddenPos, float riseHeight, float delay,
        Sprite closedSpr, Sprite openSpr)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = hiddenPos;
        go.tag = "Enemy";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = openSpr;
        sr.sortingOrder = 0; // Di belakang pipa (sortingOrder=1) agar tampak muncul dari dalam pipa!

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.76f, 1.05f);

        PiranhaPlant pp = go.AddComponent<PiranhaPlant>();
        pp.riseHeight = riseHeight;
        pp.startDelay = delay;
        pp.closedSprite = closedSpr;
        pp.openSprite = openSpr;
    }

    static void CreateMovingPlatform(Transform parent, string name, Vector3 startPos, Vector2 moveOffset,
        float speed, float phaseOffset, Sprite sprite, int groundLayer)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = startPos;
        go.layer = groundLayer;
        go.tag = "Ground";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(2.52f, 0.56f);

        MovingPlatform mp = go.AddComponent<MovingPlatform>();
        mp.moveOffset = moveOffset;
        mp.cycleSpeed = speed;
        mp.phaseOffset = phaseOffset;
    }

    static void CreateHiddenBlock(Transform parent, string name, Vector3 pos, HiddenBlock.SecretReward reward,
        int coinCount, Sprite revealedSprite, Sprite oneUpIconSprite)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = revealedSprite;
        sr.sortingOrder = 1;
        sr.enabled = false;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.24f, 1.24f);

        HiddenBlock hb = go.AddComponent<HiddenBlock>();
        hb.reward = reward;
        hb.multiCoinCount = coinCount;
        hb.revealedSprite = revealedSprite;
        hb.oneUpIconSprite = oneUpIconSprite;
    }

    static void CreateMiniBoss(Transform parent, string name, Vector3 pos, float minX, float maxX,
        Sprite sprite, GameObject bossGate, LayerMask groundMask)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.tag = "Enemy";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.2f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        CapsuleCollider2D col = go.AddComponent<CapsuleCollider2D>();
        col.direction = CapsuleDirection2D.Vertical;
        col.size = new Vector2(1.50f, 1.72f);
        col.offset = new Vector2(0f, -0.08f);
        col.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/ZeroFriction.physicsMaterial2D");

        MiniBoss mb = go.AddComponent<MiniBoss>();
        mb.maxHealth = 3;
        mb.moveSpeed = 2.6f;
        mb.jumpForce = 11.5f;
        mb.jumpInterval = 2.6f;
        mb.patrolMinX = minX;
        mb.patrolMaxX = maxX;
        mb.activationDistance = 12f;
        mb.groundLayer = groundMask;
        mb.bossGate = bossGate;
    }

    static void PlaceGroundRow(Transform parent, string prefix, float startX, int count, float y, Sprite sprite, Color tint, int groundLayer)
    {
        if (count <= 0) return;

        float totalWidth = count * TilePitch;
        float centerX = startX + (count - 1) * TilePitch * 0.5f;

        GameObject segment = new GameObject(prefix + "_Segment");
        segment.transform.SetParent(parent, false);
        segment.transform.position = new Vector3(centerX, y, 0f);
        segment.layer = groundLayer;
        segment.tag = "Ground";

        BoxCollider2D segCol = segment.AddComponent<BoxCollider2D>();
        segCol.size = new Vector2(totalWidth, TilePitch);

        for (int i = 0; i < count; i++)
        {
            GameObject tile = new GameObject(prefix + "_" + i);
            tile.transform.SetParent(segment.transform, false);
            tile.transform.position = new Vector3(startX + i * TilePitch, y, 0f);
            tile.layer = groundLayer;
            tile.tag = "Ground";

            SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = 0;
        }
    }

    static void CreatePipe(Transform parent, string name, Vector3 pos, Sprite sprite, Color tint, int groundLayer)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.layer = groundLayer;
        go.tag = "Ground";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = 1;
        go.AddComponent<BoxCollider2D>();
    }

    static void CreateBrick(Transform parent, string name, Vector3 pos, Sprite sprite, Color tint, int groundLayer)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.layer = groundLayer;
        go.tag = "Ground";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = 1;
        go.AddComponent<BoxCollider2D>();
        go.AddComponent<BrickBlock>().breakable = true;
    }

    static void CreateQuestionBlock(Transform parent, string name, Vector3 pos, Sprite sprite, Sprite usedSprite,
        Color tint, QuestionBlock.RewardType rewardType, GameObject coinPrefab, GameObject mushroomPrefab, int groundLayer)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.layer = groundLayer;
        go.tag = "Ground";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = 1;
        go.AddComponent<BoxCollider2D>();

        QuestionBlock qb = go.AddComponent<QuestionBlock>();
        qb.rewardType = rewardType;
        qb.coinPrefab = coinPrefab;
        qb.mushroomPrefab = mushroomPrefab;
        qb.usedSprite = usedSprite;
    }

    static void CreateCheckpoint(Transform parent, string name, string checkpointId, Vector3 pos, Sprite offSprite, Sprite onSprite)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = offSprite;
        sr.sortingOrder = 1;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.0f, 1.92f);

        Checkpoint cp = go.AddComponent<Checkpoint>();
        cp.checkpointId = checkpointId;
        cp.offSprite = offSprite;
        cp.onSprite = onSprite;
    }

    static void InstantiateCoinPrefab(Transform parent, GameObject coinPrefab, string name, Vector3 pos)
    {
        GameObject coin = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab, parent);
        coin.name = name;
        coin.transform.position = pos;
    }

    static void CreateFlagpole(Transform parent, Vector3 pos, Sprite sprite)
    {
        GameObject go = new GameObject("flagpole");
        go.transform.SetParent(parent, false);
        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.7f, 3.84f);

        go.AddComponent<Flagpole>();
    }

    static void CreateProp(Transform parent, string name, Vector3 pos, Sprite sprite, Color tint, int sortingOrder, Vector3 scale)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = sortingOrder;
    }

    // -------------------------------------------------------------------------
    // 10. UI HELPERS
    // -------------------------------------------------------------------------
    static void EnsureEventSystem()
    {
        if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }

    static Image CreateUIImage(Transform parent, string name, Sprite sprite, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        return img;
    }

    static Image CreateSlicedImage(Transform parent, string name, Sprite sprite, Color color)
    {
        Image img = CreateUIImage(parent, name, sprite, color);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        return img;
    }

    static TMP_Text CreateTMPText(Transform parent, string name, string text, TMP_FontAsset font,
        float fontSize, Color color, TextAlignmentOptions align, FontStyles style)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.fontStyle = style;
        tmp.raycastTarget = false;
        return tmp;
    }

    static Button CreateStyledButton(Transform parent, string name, string label, TMP_FontAsset font,
        Sprite buttonSprite, Color baseColor, Vector2 pos, Vector2 size, float fontSize)
    {
        Image img = CreateSlicedImage(parent, name, buttonSprite, baseColor);
        img.rectTransform.anchoredPosition = pos;
        img.rectTransform.sizeDelta = size;

        Button btn = img.gameObject.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
        cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        cb.selectedColor = new Color(1.05f, 1.05f, 1.05f, 1f);
        cb.fadeDuration = 0.1f;
        btn.colors = cb;
        btn.targetGraphic = img;
        img.gameObject.AddComponent<UIButtonFX>();

        TMP_Text txt = CreateTMPText(img.transform, "Label", label, font, fontSize, Color.white,
            TextAlignmentOptions.Center, FontStyles.Bold);
        StretchFull(txt.rectTransform);
        txt.rectTransform.offsetMin = new Vector2(10f, 4f);
        txt.rectTransform.offsetMax = new Vector2(-10f, -2f);
        return btn;
    }

    static void CreateSliderRow(Transform parent, string name, string label, Vector2 pos, TMP_FontAsset font,
        Sprite trackSprite, Sprite fillSprite, Sprite handleSprite, Color fillColor,
        out Slider slider, out TMP_Text valueText)
    {
        GameObject row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(parent, false);
        RectTransform rowRt = row.GetComponent<RectTransform>();
        rowRt.anchoredPosition = pos;
        rowRt.sizeDelta = new Vector2(580f, 82f);

        TMP_Text lbl = CreateTMPText(row.transform, "Label", label, font, 26f,
            new Color(0.92f, 0.96f, 1f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        lbl.rectTransform.anchorMin = new Vector2(0f, 1f);
        lbl.rectTransform.anchorMax = new Vector2(0.7f, 1f);
        lbl.rectTransform.pivot = new Vector2(0f, 1f);
        lbl.rectTransform.sizeDelta = new Vector2(0f, 34f);

        valueText = CreateTMPText(row.transform, "ValueText", "50%", font, 26f,
            new Color(1f, 0.88f, 0.30f, 1f), TextAlignmentOptions.Right, FontStyles.Bold);
        valueText.rectTransform.anchorMin = new Vector2(0.7f, 1f);
        valueText.rectTransform.anchorMax = new Vector2(1f, 1f);
        valueText.rectTransform.pivot = new Vector2(1f, 1f);
        valueText.rectTransform.sizeDelta = new Vector2(0f, 34f);

        GameObject sliderObj = new GameObject("Slider", typeof(RectTransform));
        sliderObj.transform.SetParent(row.transform, false);
        RectTransform sRt = sliderObj.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0f, 0f);
        sRt.anchorMax = new Vector2(1f, 0f);
        sRt.pivot = new Vector2(0.5f, 0f);
        sRt.anchoredPosition = new Vector2(0f, 6f);
        sRt.sizeDelta = new Vector2(0f, 34f);

        slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;

        Image bg = CreateSlicedImage(sliderObj.transform, "Background", trackSprite, Color.white);
        bg.rectTransform.anchorMin = new Vector2(0f, 0.25f);
        bg.rectTransform.anchorMax = new Vector2(1f, 0.75f);
        bg.rectTransform.offsetMin = Vector2.zero;
        bg.rectTransform.offsetMax = Vector2.zero;

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRt = fillArea.GetComponent<RectTransform>();
        fillAreaRt.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRt.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRt.offsetMin = new Vector2(4f, 0f);
        fillAreaRt.offsetMax = new Vector2(-4f, 0f);

        Image fill = CreateSlicedImage(fillArea.transform, "Fill", fillSprite, fillColor);
        StretchFull(fill.rectTransform);

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform handleAreaRt = handleArea.GetComponent<RectTransform>();
        StretchFull(handleAreaRt);
        handleAreaRt.offsetMin = new Vector2(14f, 0f);
        handleAreaRt.offsetMax = new Vector2(-14f, 0f);

        Image handle = CreateUIImage(handleArea.transform, "Handle", handleSprite, Color.white);
        handle.rectTransform.sizeDelta = new Vector2(34f, 34f);
        handle.preserveAspect = true;

        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
    }

    static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void SetBottomAnchored(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    // -------------------------------------------------------------------------
    // 11. BUILD SETTINGS & COMPREHENSIVE PASS-4 AUDIT
    // -------------------------------------------------------------------------
    static void UpdateBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuPath, true),
            new EditorBuildSettingsScene(Level1Path, true),
            new EditorBuildSettingsScene(Level2Path, true),
            new EditorBuildSettingsScene(Level3Path, true)
        };
    }

    static void AuditAllScenesAndPrefabs()
    {
        int issues = 0;

        if (AssetDatabase.LoadAssetAtPath<GameObject>(CoinPrefabPath) == null) { Debug.LogError("[AUDIT] Missing Coin.prefab"); issues++; }
        if (AssetDatabase.LoadAssetAtPath<GameObject>(MushroomPrefabPath) == null) { Debug.LogError("[AUDIT] Missing Mushroom.prefab"); issues++; }

        string[] scenes = { MainMenuPath, Level1Path, Level2Path, Level3Path };
        foreach (string scenePath in scenes)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>(true))
            {
                Component[] comps = go.GetComponents<Component>();
                for (int i = 0; i < comps.Length; i++)
                {
                    if (comps[i] == null)
                    {
                        Debug.LogError($"[AUDIT] Missing Script on '{go.name}' in {scenePath}");
                        issues++;
                        continue;
                    }
                    SerializedObject so = new SerializedObject(comps[i]);
                    SerializedProperty sp = so.GetIterator();
                    while (sp.NextVisible(true))
                    {
                        if (sp.propertyType == SerializedPropertyType.ObjectReference &&
                            sp.objectReferenceValue == null && sp.objectReferenceInstanceIDValue != 0)
                        {
                            Debug.LogError($"[AUDIT] Missing ObjectReference '{sp.name}' on '{go.name}.{comps[i].GetType().Name}' in {scenePath}");
                            issues++;
                        }
                    }
                }
            }

            if (scenePath == MainMenuPath)
            {
                MainMenu mm = UnityEngine.Object.FindObjectOfType<MainMenu>();
                if (mm == null || mm.settingsPanel == null || mm.levelSelectPanel == null ||
                    mm.creditsPanel == null || mm.highScoreText == null ||
                    mm.levelSelectStarImages == null || mm.levelSelectStarImages.Length != 9)
                {
                    Debug.LogError("[AUDIT] MainMenu missing required UI/LevelSelect/Credits references!");
                    issues++;
                }
            }
            else
            {
                GameManager gm = UnityEngine.Object.FindObjectOfType<GameManager>();
                if (gm == null || gm.hud == null || string.IsNullOrEmpty(gm.levelBgmTrack))
                {
                    Debug.LogError($"[AUDIT] GameManager incomplete in {scenePath}");
                    issues++;
                }
                else
                {
                    GameHUD h = gm.hud;
                    if (h.timerText == null || h.timeBonusValueText == null || h.overlayStarImages == null ||
                        h.overlayStarImages.Length != 3 || h.creditsPanel == null || h.worldMapPanel == null ||
                        h.worldMapPanel.nodeStarImages == null || h.worldMapPanel.nodeStarImages.Length != 9)
                    {
                        Debug.LogError($"[AUDIT] GameHUD Timer/3-Star/Credits/WorldMap wiring incomplete in {scenePath}");
                        issues++;
                    }
                }

                PlayerController pc = UnityEngine.Object.FindObjectOfType<PlayerController>();
                if (pc == null || pc.groundCheck == null || pc.visualTransform == null ||
                    pc.walkSprites == null || pc.walkSprites.Length != 3 || pc.jumpSprite == null ||
                    pc.GetComponent<CapsuleCollider2D>() == null || Mathf.Abs(pc.groundCheck.localPosition.x) > 0.01f)
                {
                    Debug.LogError($"[AUDIT] PlayerController animation/Visual/Capsule wiring incomplete in {scenePath}");
                    issues++;
                }

                if (UnityEngine.Object.FindObjectsOfType<HiddenBlock>(true).Length == 0)
                {
                    Debug.LogError($"[AUDIT] No HiddenBlock in {scenePath}");
                    issues++;
                }

                if (scenePath == Level2Path || scenePath == Level3Path)
                {
                    if (UnityEngine.Object.FindObjectsOfType<PiranhaPlant>(true).Length == 0)
                    {
                        Debug.LogError($"[AUDIT] No PiranhaPlant in {scenePath}");
                        issues++;
                    }
                    if (UnityEngine.Object.FindObjectsOfType<MovingPlatform>(true).Length == 0)
                    {
                        Debug.LogError($"[AUDIT] No MovingPlatform in {scenePath}");
                        issues++;
                    }
                    if (UnityEngine.Object.FindObjectOfType<Checkpoint>() == null)
                    {
                        Debug.LogError($"[AUDIT] No Checkpoint in {scenePath}");
                        issues++;
                    }
                }

                if (scenePath == Level3Path)
                {
                    MiniBoss mb = UnityEngine.Object.FindObjectOfType<MiniBoss>();
                    if (mb == null || mb.bossGate == null)
                    {
                        Debug.LogError("[AUDIT] MiniBoss or BossGate missing in Level3!");
                        issues++;
                    }
                }

                foreach (Collider2D col in UnityEngine.Object.FindObjectsOfType<Collider2D>(true))
                {
                    if (col.isTrigger) continue;
                    bool hasVisual = col.GetComponentInChildren<SpriteRenderer>() != null ||
                                     (col.name.EndsWith("_Segment") && col.transform.childCount > 0);
                    if (!hasVisual)
                    {
                        Debug.LogError($"[AUDIT] Invisible solid Collider2D on '{col.name}' in {scenePath}!");
                        issues++;
                    }
                }
            }
        }

        if (issues > 0) throw new Exception($"[AUDIT] Found {issues} issue(s)!");
        Debug.Log("[AUDIT] PASS-4 GRAND FINALE AUDIT PASSED: 0 ERRORS, 0 MISSING REFS ACROSS ALL 4 SCENES!");
    }
}
