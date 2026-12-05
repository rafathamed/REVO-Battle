#if UNITY_EDITOR
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace RevoBattle.Editor
{
    public static class REVOArenaGenerator
    {
        private static readonly string[] Names =
        {
            "Arena_Desert", "Arena_ForestVillage", "Arena_SnowCity",
            "Arena_Quarry", "Arena_OldHarbor", "Arena_RelayStation"
        };

        private static readonly Color[] GroundColors =
        {
            new Color(0.66f, 0.48f, 0.29f), new Color(0.24f, 0.38f, 0.25f),
            new Color(0.72f, 0.78f, 0.82f), new Color(0.43f, 0.43f, 0.40f),
            new Color(0.31f, 0.39f, 0.42f), new Color(0.34f, 0.36f, 0.40f)
        };

        [MenuItem("REVO/Create Demo Arenas")]
        public static void CreateArenas() => GenerateArenas(true);

        public static void GenerateArenasForBuild() => GenerateArenas(false);

        private static void GenerateArenas(bool showDialog)
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/REVO/Content/Weapons");
            MatchSettings settings = EnsureMatchSettings();
            WeaponDefinition rifle = EnsureStarterWeapon();
            WeaponDefinition[] weaponCatalog = EnsureWeaponCatalog(rifle);
            EnsureCharacterCatalog();
            EnsureArenaDefinitions();

            for (int i = 0; i < Names.Length; i++)
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                scene.name = Names[i];
                new GameObject("Game Settings").AddComponent<RevoBattle.Core.GameSettings>();
                new GameObject("Localization Service").AddComponent<RevoBattle.UI.LocalizationService>();
                Random.InitState(7300 + i);
                RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.54f);

                Material groundMaterial = MakeMaterial(GroundColors[i]);
                Material wallMaterial = MakeMaterial(Color.Lerp(GroundColors[i], Color.gray, 0.35f));
                Material accentMaterial = MakeMaterial(new Color(0.18f, 0.25f, 0.31f));
                Material foliageMaterial = MakeMaterial(i == 2 ? new Color(0.83f, 0.88f, 0.92f) : new Color(0.19f, 0.34f, 0.18f));

                GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "Arena Ground";
                ground.transform.localScale = new Vector3(10f, 1f, 10f);
                ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

                BuildMapLandmarks(i, wallMaterial, accentMaterial, foliageMaterial);
                BuildPerimeter(wallMaterial);

                GameObject spawnRoot = new GameObject("Spawn Points");
                Transform[] spawns = new Transform[10];
                for (int p = 0; p < spawns.Length; p++)
                {
                    float angle = p * Mathf.PI * 2f / spawns.Length;
                    GameObject point = new GameObject("Spawn_" + (p + 1).ToString("00"));
                    point.transform.SetParent(spawnRoot.transform);
                    point.transform.position = new Vector3(Mathf.Cos(angle) * 34f, 1f, Mathf.Sin(angle) * 34f);
                    spawns[p] = point.transform;
                    CreateWeaponPickup(point.transform.position + new Vector3(2.5f, 0.7f, 0f), weaponCatalog[p % weaponCatalog.Length], accentMaterial, "Spawn Weapon " + (p + 1));
                }

                for (int loot = 0; loot < 14; loot++)
                {
                    Vector3 lootPosition = new Vector3(Random.Range(-29f, 29f), 0.55f, Random.Range(-29f, 29f));
                    string[] ammoTypes = { "ammo_rifle", "ammo_pistol", "ammo_smg", "ammo_shell", "ammo_sniper" };
                    CreateAmmoPickup(lootPosition, ammoTypes[Random.Range(0, ammoTypes.Length)], Random.Range(12, 46), accentMaterial, "Arena Loot " + (loot + 1));
                }

                MatchRoster roster = new GameObject("Match Roster").AddComponent<MatchRoster>();
                SeedLocalRoster(roster);
                MatchFlowController flow = new GameObject("Match Flow").AddComponent<MatchFlowController>();
                SetReference(flow, "settings", settings);
                SetReference(flow, "roster", roster);

                GameObject zoneObject = new GameObject("Zone Controller");
                zoneObject.transform.position = Vector3.zero;
                ZoneController zone = zoneObject.AddComponent<ZoneController>();
                Transform zoneVisual = CreateZoneRing(zoneObject.transform);
                ConfigureZone(zone, zoneVisual);

                ArenaSpawnManager spawnManager = new GameObject("Arena Spawn Manager").AddComponent<ArenaSpawnManager>();
                SetArrayReferences(spawnManager, "spawnPoints", spawns);

                GameObject player = CreatePlayer(spawns[0].position, rifle, roster, flow, zone);
                RevoBattle.UI.MobileInputBridge mobileInput = SetupMainCamera(player.transform);
                CreateHud(flow, roster, player.GetComponent<Health>(), player.GetComponent<RevoBattle.Combat.WeaponController>(), zone, mobileInput, player.transform);

                string scenePath = "Assets/Scenes/" + Names[i] + ".unity";
                EditorSceneManager.SaveScene(scene, scenePath);
            }

            GenerateMainMenu();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (showDialog)
                EditorUtility.DisplayDialog("REVO BATTLE",
                    "Six compact arena scenes were regenerated with map blockouts, spawn points, safe zones, a local player prototype, match systems and a live HUD. Replace the greybox art with production assets before release.",
                    "OK");
        }

        private static MatchSettings EnsureMatchSettings()
        {
            const string path = "Assets/REVO/Content/MatchSettings.asset";
            MatchSettings asset = AssetDatabase.LoadAssetAtPath<MatchSettings>(path);
            if (asset) return asset;
            Directory.CreateDirectory("Assets/REVO/Content");
            asset = ScriptableObject.CreateInstance<MatchSettings>();
            asset.maxPlayers = 10;
            asset.duration = MatchDuration.FifteenMinutes;
            asset.initialZoneRadius = 44f;
            asset.finalZoneRadius = 5f;
            asset.safeZoneDamagePerSecond = 5f;
            asset.warmupSeconds = 8f;
            asset.finalDuelSeconds = 120f;
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static WeaponDefinition EnsureStarterWeapon()
        {
            const string path = "Assets/REVO/Content/Weapons/REVO_AssaultRifle.asset";
            WeaponDefinition asset = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(path);
            if (asset) return asset;
            asset = ScriptableObject.CreateInstance<WeaponDefinition>();
            asset.weaponId = "revo_assault_rifle";
            asset.displayName = "REVO Assault Rifle";
            asset.weaponClass = RevoBattle.Combat.WeaponClass.AssaultRifle;
            asset.ammoType = "ammo_rifle";
            asset.damage = 24f;
            asset.range = 120f;
            asset.roundsPerSecond = 8f;
            asset.magazineSize = 30;
            asset.reloadSeconds = 1.9f;
            asset.spreadDegrees = 1.1f;
            asset.automatic = true;
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static WeaponDefinition[] EnsureWeaponCatalog(WeaponDefinition rifle)
        {
            return new[]
            {
                rifle,
                EnsureWeapon("REVO_Pistol", "revo_pistol", "REVO Pistol", RevoBattle.Combat.WeaponClass.Pistol, "ammo_pistol", 30f, 48f, 3.2f, 15, 1.35f, 1.5f, 1),
                EnsureWeapon("REVO_SMG", "revo_smg", "REVO SMG", RevoBattle.Combat.WeaponClass.SMG, "ammo_smg", 18f, 75f, 11f, 32, 1.65f, 2.1f, 1),
                EnsureWeapon("REVO_Shotgun", "revo_shotgun", "REVO Shotgun", RevoBattle.Combat.WeaponClass.Shotgun, "ammo_shell", 9f, 32f, 1.1f, 8, 2.5f, 5.2f, 8),
                EnsureWeapon("REVO_Sniper", "revo_sniper", "REVO Sniper", RevoBattle.Combat.WeaponClass.Sniper, "ammo_sniper", 86f, 180f, 0.75f, 5, 2.8f, 0.15f, 1)
            };
        }

        private static WeaponDefinition EnsureWeapon(string fileName, string id, string displayName,
            RevoBattle.Combat.WeaponClass weaponClass, string ammoType, float damage, float range,
            float rate, int magazine, float reload, float spread, int pellets)
        {
            string path = "Assets/REVO/Content/Weapons/" + fileName + ".asset";
            WeaponDefinition asset = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(path);
            if (asset) return asset;
            asset = ScriptableObject.CreateInstance<WeaponDefinition>();
            asset.weaponId = id;
            asset.displayName = displayName;
            asset.weaponClass = weaponClass;
            asset.ammoType = ammoType;
            asset.damage = damage;
            asset.range = range;
            asset.roundsPerSecond = rate;
            asset.magazineSize = magazine;
            asset.reloadSeconds = reload;
            asset.spreadDegrees = spread;
            asset.pelletCount = pellets;
            asset.automatic = weaponClass != RevoBattle.Combat.WeaponClass.Sniper && weaponClass != RevoBattle.Combat.WeaponClass.Shotgun;
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureArenaDefinitions()
        {
            Directory.CreateDirectory("Assets/REVO/Content/Arenas");
            string[] ids = { "desert", "forest-village", "snow-city", "quarry", "old-harbor", "relay-station" };
            string[] english = { "Dune Outpost", "Green Hollow", "Frostline City", "Stonebreak Quarry", "Old Harbor", "Relay Point" };
            string[] arabic = { "مخفر الكثبان", "قرية الغابة", "مدينة الصقيع", "محجر الصخور", "الميناء القديم", "محطة الإرسال" };
            string[] notes =
            {
                "Compact desert outpost with exposed lanes, low rock cover and a central depot.",
                "Compact woodland village with tree cover, a central hall and short sightlines.",
                "Snow-covered compact city block with shelter buildings and mixed visibility.",
                "Rocky quarry with uneven cover, industrial obstacles and elevation changes.",
                "Harbor container yard with a crane landmark and short container corridors.",
                "Compact relay facility with a central core and four antenna structures."
            };

            for (int i = 0; i < ids.Length; i++)
            {
                string path = "Assets/REVO/Content/Arenas/" + ids[i] + ".asset";
                RevoBattle.World.ArenaDefinition arena = AssetDatabase.LoadAssetAtPath<RevoBattle.World.ArenaDefinition>(path);
                if (!arena)
                {
                    arena = ScriptableObject.CreateInstance<RevoBattle.World.ArenaDefinition>();
                    AssetDatabase.CreateAsset(arena, path);
                }
                arena.arenaId = ids[i];
                arena.displayNameEnglish = english[i];
                arena.displayNameArabic = arabic[i];
                arena.playableDiameter = 100f;
                arena.recommendedMinPlayers = 2;
                arena.recommendedMaxPlayers = 10;
                arena.designNotes = notes[i];
                EditorUtility.SetDirty(arena);
            }
        }

        private static RevoBattle.Player.CharacterCatalog EnsureCharacterCatalog()
        {
            Directory.CreateDirectory("Assets/REVO/Content/Characters");
            const string catalogPath = "Assets/REVO/Content/CharacterCatalog.asset";
            RevoBattle.Player.CharacterCatalog catalog = AssetDatabase.LoadAssetAtPath<RevoBattle.Player.CharacterCatalog>(catalogPath);
            if (!catalog)
            {
                catalog = ScriptableObject.CreateInstance<RevoBattle.Player.CharacterCatalog>();
                AssetDatabase.CreateAsset(catalog, catalogPath);
            }

            string[] maleIds = { "fares", "nader", "salim", "mazen", "raed", "yazan", "kenan", "jad", "taim", "asim" };
            string[] maleEn = { "Fares", "Nader", "Salim", "Mazen", "Raed", "Yazan", "Kenan", "Jad", "Taim", "Asim" };
            string[] maleAr = { "فارس", "نادر", "سليم", "مازن", "رائد", "يزن", "كنان", "جاد", "تيم", "عاصم" };
            string[] femaleIds = { "layan", "nour", "salma", "mira", "jana", "tala", "rana", "yara", "dima", "lara" };
            string[] femaleEn = { "Layan", "Nour", "Salma", "Mira", "Jana", "Tala", "Rana", "Yara", "Dima", "Lara" };
            string[] femaleAr = { "ليان", "نور", "سلمى", "ميرا", "جنى", "تالا", "رنا", "يارا", "ديمة", "لارا" };
            List<RevoBattle.Player.CharacterDefinition> definitions = new List<RevoBattle.Player.CharacterDefinition>();
            for (int i = 0; i < 10; i++)
            {
                definitions.Add(EnsureCharacter(maleIds[i], maleEn[i], maleAr[i], RevoBattle.Player.CharacterGender.Male));
                definitions.Add(EnsureCharacter(femaleIds[i], femaleEn[i], femaleAr[i], RevoBattle.Player.CharacterGender.Female));
            }
            catalog.characters = definitions;
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static RevoBattle.Player.CharacterDefinition EnsureCharacter(string id, string english,
            string arabic, RevoBattle.Player.CharacterGender gender)
        {
            string path = "Assets/REVO/Content/Characters/" + id + ".asset";
            RevoBattle.Player.CharacterDefinition character = AssetDatabase.LoadAssetAtPath<RevoBattle.Player.CharacterDefinition>(path);
            if (character) return character;
            character = ScriptableObject.CreateInstance<RevoBattle.Player.CharacterDefinition>();
            character.characterId = id;
            character.displayNameEnglish = english;
            character.displayNameArabic = arabic;
            character.gender = gender;
            character.cosmeticNotes = "Original REVO BATTLE character data placeholder. Assign a finished rigged prefab and portrait before production.";
            AssetDatabase.CreateAsset(character, path);
            return character;
        }

        private static void SeedLocalRoster(MatchRoster roster)
        {
            SerializedObject so = new SerializedObject(roster);
            SerializedProperty list = so.FindProperty("players");
            list.arraySize = 1;
            SerializedProperty entry = list.GetArrayElementAtIndex(0);
            entry.FindPropertyRelative("playerId").stringValue = "LOCAL_PLAYER";
            entry.FindPropertyRelative("displayName").stringValue = "Local Player";
            entry.FindPropertyRelative("isAlive").boolValue = true;
            entry.FindPropertyRelative("eliminations").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreatePlayer(Vector3 position, WeaponDefinition rifle, MatchRoster roster, MatchFlowController flow, ZoneController zone)
        {
            GameObject player = new GameObject("Player Prototype");
            player.transform.position = position;
            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            RevoBattle.Player.PlayerMotor motor = player.AddComponent<RevoBattle.Player.PlayerMotor>();
            player.AddComponent<RevoBattle.Combat.Health>();
            RevoBattle.World.ZoneDamageReceiver zoneDamage = player.AddComponent<RevoBattle.World.ZoneDamageReceiver>();
            SetReference(zoneDamage, "zone", zone);
            RevoBattle.Items.Inventory inventory = player.AddComponent<RevoBattle.Items.Inventory>();
            SeedAmmo(inventory);
            RevoBattle.Combat.WeaponController weapon = player.AddComponent<RevoBattle.Combat.WeaponController>();
            SetReference(weapon, "equipped", rifle);
            Transform muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(player.transform, false);
            muzzle.localPosition = new Vector3(0f, 1.35f, 0.45f);
            SetReference(weapon, "muzzle", muzzle);

            RevoBattle.Core.PlayerElimination elimination = player.AddComponent<RevoBattle.Core.PlayerElimination>();
            SetString(elimination, "playerId", "LOCAL_PLAYER");
            SetReference(elimination, "roster", roster);
            SetReference(elimination, "matchFlow", flow);

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Greybox Character Visual";
            visual.transform.SetParent(player.transform, false);
            visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            visual.transform.localScale = new Vector3(0.72f, 0.9f, 0.72f);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.16f, 0.48f, 0.82f));
            return player;
        }

        private static void CreateWeaponPickup(Vector3 position, WeaponDefinition weapon, Material material, string name)
        {
            GameObject pickup = new GameObject(name, typeof(SphereCollider), typeof(Rigidbody));
            pickup.transform.position = position;
            pickup.GetComponent<SphereCollider>().radius = 1.1f;
            RevoBattle.Items.WeaponPickup component = pickup.AddComponent<RevoBattle.Items.WeaponPickup>();
            SetReference(component, "weapon", weapon);
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Weapon Pickup Visual";
            visual.transform.SetParent(pickup.transform, false);
            visual.transform.localScale = new Vector3(0.9f, 0.18f, 0.22f);
            visual.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(visual.GetComponent<Collider>());
        }

        private static void CreateAmmoPickup(Vector3 position, string itemId, int amount, Material material, string name)
        {
            GameObject pickup = new GameObject(name, typeof(BoxCollider), typeof(Rigidbody));
            pickup.transform.position = position;
            BoxCollider trigger = pickup.GetComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.1f, 1f, 1.1f);
            Rigidbody body = pickup.GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            RevoBattle.Items.LootPickup loot = pickup.AddComponent<RevoBattle.Items.LootPickup>();
            SetString(loot, "itemId", itemId);
            SetInt(loot, "amount", amount);
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Loot Visual";
            visual.transform.SetParent(pickup.transform, false);
            visual.transform.localScale = new Vector3(0.55f, 0.28f, 0.42f);
            visual.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(visual.GetComponent<Collider>());
        }

        private static void SetInt(Object target, string property, int value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty field = so.FindProperty(property);
            if (field != null) { field.intValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        private static void SeedAmmo(RevoBattle.Items.Inventory inventory)
        {
            SerializedObject so = new SerializedObject(inventory);
            SerializedProperty entries = so.FindProperty("entries");
            string[] ammoTypes = { "ammo_rifle", "ammo_pistol", "ammo_smg", "ammo_shell", "ammo_sniper" };
            int[] amounts = { 120, 45, 96, 24, 15 };
            entries.arraySize = ammoTypes.Length;
            for (int i = 0; i < ammoTypes.Length; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("itemId").stringValue = ammoTypes[i];
                entry.FindPropertyRelative("amount").intValue = amounts[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RevoBattle.UI.MobileInputBridge SetupMainCamera(Transform player)
        {
            Camera camera = Camera.main;
            if (!camera) return null;
            RevoBattle.Player.OrbitCamera orbit = camera.gameObject.AddComponent<RevoBattle.Player.OrbitCamera>();
            SetReference(orbit, "target", player);
            RevoBattle.Player.PlayerMotor motor = player.GetComponent<RevoBattle.Player.PlayerMotor>();
            SetReference(motor, "cameraBasis", camera.transform);
            RevoBattle.Combat.WeaponController weapon = player.GetComponent<RevoBattle.Combat.WeaponController>();
            SetReference(weapon, "aimCamera", camera);
            RevoBattle.UI.MobileInputBridge bridge = player.gameObject.AddComponent<RevoBattle.UI.MobileInputBridge>();
            SetReference(bridge, "motor", motor);
            SetReference(bridge, "orbitCamera", orbit);
            SetReference(bridge, "weapon", weapon);
            return bridge;
        }

        private static Transform CreateZoneRing(Transform parent)
        {
            GameObject ring = new GameObject("Safe Zone Boundary", typeof(MeshFilter), typeof(MeshRenderer));
            ring.transform.SetParent(parent, false);
            ring.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            ring.transform.localScale = new Vector3(1f, 1f, 1f);
            const int segments = 96;
            const float outer = 0.5f;
            const float inner = 0.49f;
            Vector3[] vertices = new Vector3[segments * 2];
            int[] triangles = new int[segments * 6];
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                float x = Mathf.Cos(angle), z = Mathf.Sin(angle);
                vertices[i * 2] = new Vector3(x * outer, 0f, z * outer);
                vertices[i * 2 + 1] = new Vector3(x * inner, 0f, z * inner);
                int next = (i + 1) % segments;
                int index = i * 6;
                triangles[index] = i * 2;
                triangles[index + 1] = i * 2 + 1;
                triangles[index + 2] = next * 2;
                triangles[index + 3] = i * 2 + 1;
                triangles[index + 4] = next * 2 + 1;
                triangles[index + 5] = next * 2;
            }
            Mesh mesh = new Mesh { name = "Safe Zone Ring Mesh" };
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            ring.GetComponent<MeshFilter>().sharedMesh = mesh;
            ring.GetComponent<MeshRenderer>().sharedMaterial = MakeMaterial(new Color(0.12f, 0.65f, 1f));
            return ring.transform;
        }

        private static void ConfigureZone(ZoneController zone, Transform visual)
        {
            SerializedObject so = new SerializedObject(zone);
            so.FindProperty("visual").objectReferenceValue = visual;
            so.FindProperty("currentRadius").floatValue = 44f;
            so.FindProperty("damagePerSecond").floatValue = 5f;
            SerializedProperty phases = so.FindProperty("phases");
            phases.arraySize = 4;
            float[] durations = { 60f, 55f, 45f, 35f };
            float[] radii = { 30f, 19f, 10f, 5f };
            for (int i = 0; i < phases.arraySize; i++)
            {
                SerializedProperty phase = phases.GetArrayElementAtIndex(i);
                phase.FindPropertyRelative("duration").floatValue = durations[i];
                phase.FindPropertyRelative("targetRadius").floatValue = radii[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateHud(MatchFlowController flow, MatchRoster roster,
            RevoBattle.Combat.Health health, RevoBattle.Combat.WeaponController weapon, ZoneController zone, RevoBattle.UI.MobileInputBridge mobileInput, Transform player)
        {
            GameObject canvasObject = new GameObject("REVO Match HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<RevoBattle.Player.SafeAreaFitter>();
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Text state = HudText(canvasObject.transform, "Match State", new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(480f, 54f), 28);
            Text timer = HudText(canvasObject.transform, "Match Timer", new Vector2(0.5f, 1f), new Vector2(0f, -91f), new Vector2(220f, 48f), 26);
            Text alive = HudText(canvasObject.transform, "Alive Count", new Vector2(1f, 1f), new Vector2(-120f, -42f), new Vector2(230f, 48f), 22);
            Text zoneText = HudText(canvasObject.transform, "Zone Radius", new Vector2(0f, 1f), new Vector2(130f, -42f), new Vector2(260f, 48f), 20);
            Text healthText = HudText(canvasObject.transform, "Health", new Vector2(0f, 0f), new Vector2(140f, 45f), new Vector2(260f, 52f), 22);
            Text ammoText = HudText(canvasObject.transform, "Ammo", new Vector2(1f, 0f), new Vector2(-140f, 45f), new Vector2(250f, 52f), 24);
            Button startButton = HudButton(canvasObject.transform, "Start Match", "START MATCH", new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(260f, 58f));
            Button languageButton = HudButton(canvasObject.transform, "Language Toggle", "EN / AR", new Vector2(0f, 1f), new Vector2(70f, -145f), new Vector2(110f, 52f));
            RevoBattle.UI.LanguageToggleButton languageToggle = languageButton.gameObject.AddComponent<RevoBattle.UI.LanguageToggleButton>();
            UnityEventTools.AddPersistentListener(languageButton.onClick, languageToggle.ToggleLanguage);

            RevoBattle.UI.MatchHudPresenter presenter = canvasObject.AddComponent<RevoBattle.UI.MatchHudPresenter>();
            SerializedObject so = new SerializedObject(presenter);
            so.FindProperty("matchFlow").objectReferenceValue = flow;
            so.FindProperty("roster").objectReferenceValue = roster;
            so.FindProperty("localHealth").objectReferenceValue = health;
            so.FindProperty("localWeapon").objectReferenceValue = weapon;
            so.FindProperty("zone").objectReferenceValue = zone;
            so.FindProperty("stateLabel").objectReferenceValue = state;
            so.FindProperty("timerLabel").objectReferenceValue = timer;
            so.FindProperty("aliveLabel").objectReferenceValue = alive;
            so.FindProperty("healthLabel").objectReferenceValue = healthText;
            so.FindProperty("ammoLabel").objectReferenceValue = ammoText;
            so.FindProperty("zoneLabel").objectReferenceValue = zoneText;
            so.FindProperty("startButton").objectReferenceValue = startButton;
            so.ApplyModifiedPropertiesWithoutUndo();
            CreateMobileControls(canvasObject.transform, mobileInput);
            CreateMinimap(canvasObject.transform, player);
        }

        private static Button HudButton(Transform parent, string name, string label, Vector2 anchor, Vector2 position, Vector2 size)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            obj.GetComponent<Image>().color = new Color(0.12f, 0.42f, 0.68f, 0.9f);
            Text caption = HudText(obj.transform, label + " Label", new Vector2(0.5f, 0.5f), Vector2.zero, size, 20);
            caption.text = label;
            AddLocalizedLabel(caption, label, ArabicActionLabel(label));
            return obj.GetComponent<Button>();
        }

        private static void GenerateMainMenu()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "REVO_MainMenu";
            new GameObject("Game Settings").AddComponent<RevoBattle.Core.GameSettings>();
            new GameObject("Localization Service").AddComponent<RevoBattle.UI.LocalizationService>();
            GameObject canvasObject = new GameObject("REVO Main Menu Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<RevoBattle.Player.SafeAreaFitter>();
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            RevoBattle.UI.MainMenuController controller = canvasObject.AddComponent<RevoBattle.UI.MainMenuController>();
            Text title = HudText(canvasObject.transform, "Game Title", new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(800f, 110f), 64);
            title.text = "REVO BATTLE";
            Text subtitle = HudText(canvasObject.transform, "Game Subtitle", new Vector2(0.5f, 1f), new Vector2(0f, -220f), new Vector2(720f, 48f), 22);
            subtitle.text = "COMPACT BATTLE ROYALE";
            Text status = HudText(canvasObject.transform, "Menu Status", new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(1000f, 58f), 18);
            status.text = "Choose Practice to enter the prototype arena.";
            SetReference(controller, "statusLabel", status);

            Button practice = MenuButton(canvasObject.transform, "Practice", "PRACTICE", "تدريب", new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(420f, 72f));
            Button online = MenuButton(canvasObject.transform, "Online", "ONLINE MULTIPLAYER", "اللعب الجماعي", new Vector2(0.5f, 0.5f), new Vector2(0f, 32f), new Vector2(420f, 72f));
            Button language = MenuButton(canvasObject.transform, "Language", "EN / AR", "اللغة", new Vector2(0.5f, 0.5f), new Vector2(0f, -56f), new Vector2(200f, 62f));
            Button quit = MenuButton(canvasObject.transform, "Quit", "QUIT", "خروج", new Vector2(0.5f, 0.5f), new Vector2(0f, -138f), new Vector2(200f, 62f));
            Button low = MenuButton(canvasObject.transform, "Graphics Low", "LOW", "منخفض", new Vector2(0.5f, 0.5f), new Vector2(-250f, -245f), new Vector2(150f, 56f));
            Button medium = MenuButton(canvasObject.transform, "Graphics Medium", "MEDIUM", "متوسط", new Vector2(0.5f, 0.5f), new Vector2(0f, -245f), new Vector2(150f, 56f));
            Button high = MenuButton(canvasObject.transform, "Graphics High", "HIGH", "مرتفع", new Vector2(0.5f, 0.5f), new Vector2(250f, -245f), new Vector2(150f, 56f));

            UnityEventTools.AddPersistentListener(practice.onClick, controller.StartPractice);
            UnityEventTools.AddPersistentListener(online.onClick, controller.ShowOnlineUnavailable);
            UnityEventTools.AddPersistentListener(language.onClick, controller.ToggleLanguage);
            UnityEventTools.AddPersistentListener(quit.onClick, controller.QuitGame);
            UnityEventTools.AddPersistentListener(low.onClick, controller.SetGraphicsLow);
            UnityEventTools.AddPersistentListener(medium.onClick, controller.SetGraphicsMedium);
            UnityEventTools.AddPersistentListener(high.onClick, controller.SetGraphicsHigh);

            if (!EventSystem.current)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/REVO_MainMenu.unity");
        }

        private static Button MenuButton(Transform parent, string name, string english, string arabic,
            Vector2 anchor, Vector2 position, Vector2 size)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            obj.GetComponent<Image>().color = new Color(0.1f, 0.19f, 0.28f, 0.92f);
            Text caption = HudText(obj.transform, name + " Label", new Vector2(0.5f, 0.5f), Vector2.zero, size, 20);
            caption.text = english;
            AddLocalizedLabel(caption, english, arabic);
            return obj.GetComponent<Button>();
        }

        private static void CreateMinimap(Transform canvas, Transform player)
        {
            RenderTexture texture = EnsureMinimapTexture();
            GameObject cameraObject = new GameObject("Minimap Camera", typeof(Camera), typeof(RevoBattle.World.MinimapCameraFollow));
            Camera minimapCamera = cameraObject.GetComponent<Camera>();
            minimapCamera.orthographic = true;
            minimapCamera.orthographicSize = 52f;
            minimapCamera.clearFlags = CameraClearFlags.SolidColor;
            minimapCamera.backgroundColor = new Color(0.08f, 0.11f, 0.14f, 1f);
            minimapCamera.targetTexture = texture;
            minimapCamera.cullingMask = ~(1 << 5);
            SetReference(cameraObject.GetComponent<RevoBattle.World.MinimapCameraFollow>(), "target", player);

            GameObject frame = new GameObject("Minimap Frame", typeof(RectTransform), typeof(Image));
            frame.transform.SetParent(canvas, false);
            RectTransform frameRect = frame.GetComponent<RectTransform>();
            frameRect.anchorMin = new Vector2(1f, 1f);
            frameRect.anchorMax = new Vector2(1f, 1f);
            frameRect.pivot = new Vector2(1f, 1f);
            frameRect.anchoredPosition = new Vector2(-22f, -124f);
            frameRect.sizeDelta = new Vector2(190f, 190f);
            frame.GetComponent<Image>().color = new Color(0.025f, 0.04f, 0.06f, 0.92f);

            GameObject map = new GameObject("Minimap", typeof(RectTransform), typeof(RawImage));
            map.transform.SetParent(canvas, false);
            RectTransform mapRect = map.GetComponent<RectTransform>();
            mapRect.anchorMin = new Vector2(1f, 1f);
            mapRect.anchorMax = new Vector2(1f, 1f);
            mapRect.pivot = new Vector2(1f, 1f);
            mapRect.anchoredPosition = new Vector2(-27f, -129f);
            mapRect.sizeDelta = new Vector2(180f, 180f);
            RawImage image = map.GetComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = true;
        }

        private static RenderTexture EnsureMinimapTexture()
        {
            const string path = "Assets/REVO/Content/REVO_Minimap.renderTexture";
            RenderTexture texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (texture) return texture;
            texture = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
            texture.name = "REVO Minimap Render Texture";
            texture.Create();
            AssetDatabase.CreateAsset(texture, path);
            return texture;
        }

        private static void CreateMobileControls(Transform canvas, RevoBattle.UI.MobileInputBridge input)
        {
            if (!EventSystem.current)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject look = new GameObject("Touch Look Area", typeof(RectTransform), typeof(Image), typeof(RevoBattle.UI.TouchLookArea));
            look.transform.SetParent(canvas, false);
            RectTransform lookRect = look.GetComponent<RectTransform>();
            lookRect.anchorMin = new Vector2(0.42f, 0.12f);
            lookRect.anchorMax = new Vector2(1f, 0.88f);
            lookRect.offsetMin = Vector2.zero;
            lookRect.offsetMax = Vector2.zero;
            Image lookImage = look.GetComponent<Image>();
            lookImage.color = new Color(1f, 1f, 1f, 0.015f);
            lookImage.raycastTarget = true;
            SetReference(look.GetComponent<RevoBattle.UI.TouchLookArea>(), "input", input);

            GameObject joystick = new GameObject("Movement Joystick", typeof(RectTransform), typeof(Image), typeof(RevoBattle.UI.TouchJoystick));
            joystick.transform.SetParent(canvas, false);
            RectTransform joystickRect = joystick.GetComponent<RectTransform>();
            joystickRect.anchorMin = Vector2.zero;
            joystickRect.anchorMax = Vector2.zero;
            joystickRect.pivot = new Vector2(0.5f, 0.5f);
            joystickRect.anchoredPosition = new Vector2(150f, 160f);
            joystickRect.sizeDelta = new Vector2(220f, 220f);
            joystick.GetComponent<Image>().color = new Color(0.12f, 0.16f, 0.2f, 0.48f);
            GameObject handle = new GameObject("Joystick Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(joystick.transform, false);
            RectTransform handleRect = handle.GetComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(0.5f, 0.5f);
            handleRect.anchorMax = new Vector2(0.5f, 0.5f);
            handleRect.pivot = new Vector2(0.5f, 0.5f);
            handleRect.sizeDelta = new Vector2(88f, 88f);
            handle.GetComponent<Image>().color = new Color(0.75f, 0.82f, 0.9f, 0.8f);
            RevoBattle.UI.TouchJoystick stick = joystick.GetComponent<RevoBattle.UI.TouchJoystick>();
            SetReference(stick, "background", joystickRect);
            SetReference(stick, "handle", handleRect);
            SetReference(stick, "input", input);

            CreateActionButton(canvas, input, "FIRE", RevoBattle.UI.MobileAction.Fire, new Vector2(1f, 0f), new Vector2(-150f, 175f), new Vector2(145f, 145f));
            CreateActionButton(canvas, input, "JUMP", RevoBattle.UI.MobileAction.Jump, new Vector2(1f, 0f), new Vector2(-315f, 285f), new Vector2(104f, 88f));
            CreateActionButton(canvas, input, "RELOAD", RevoBattle.UI.MobileAction.Reload, new Vector2(1f, 0f), new Vector2(-315f, 175f), new Vector2(104f, 88f));
            CreateActionButton(canvas, input, "AIM", RevoBattle.UI.MobileAction.Aim, new Vector2(1f, 0f), new Vector2(-150f, 340f), new Vector2(104f, 88f));
            CreateActionButton(canvas, input, "SPRINT", RevoBattle.UI.MobileAction.Sprint, new Vector2(1f, 0f), new Vector2(-470f, 175f), new Vector2(104f, 88f));
            CreateActionButton(canvas, input, "CROUCH", RevoBattle.UI.MobileAction.Crouch, new Vector2(1f, 0f), new Vector2(-470f, 285f), new Vector2(104f, 88f));
            CreateActionButton(canvas, input, "PRONE", RevoBattle.UI.MobileAction.Prone, new Vector2(1f, 0f), new Vector2(-590f, 285f), new Vector2(104f, 88f));
        }

        private static void CreateActionButton(Transform parent, RevoBattle.UI.MobileInputBridge input, string label,
            RevoBattle.UI.MobileAction action, Vector2 anchor, Vector2 position, Vector2 size)
        {
            GameObject button = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(RevoBattle.UI.MobileActionButton));
            button.transform.SetParent(parent, false);
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            button.GetComponent<Image>().color = action == RevoBattle.UI.MobileAction.Fire
                ? new Color(0.72f, 0.18f, 0.12f, 0.78f)
                : new Color(0.1f, 0.17f, 0.24f, 0.72f);
            RevoBattle.UI.MobileActionButton handler = button.GetComponent<RevoBattle.UI.MobileActionButton>();
            SerializedObject so = new SerializedObject(handler);
            so.FindProperty("input").objectReferenceValue = input;
            so.FindProperty("action").enumValueIndex = (int)action;
            so.ApplyModifiedPropertiesWithoutUndo();
            Text caption = HudText(button.transform, label + " Label", new Vector2(0.5f, 0.5f), Vector2.zero, size, action == RevoBattle.UI.MobileAction.Fire ? 23 : 16);
            caption.text = label;
            AddLocalizedLabel(caption, label, ArabicActionLabel(label));
        }

        private static void AddLocalizedLabel(Text target, string english, string arabic)
        {
            RevoBattle.UI.LocalizedLabel label = target.gameObject.AddComponent<RevoBattle.UI.LocalizedLabel>();
            SerializedObject so = new SerializedObject(label);
            so.FindProperty("target").objectReferenceValue = target;
            so.FindProperty("english").stringValue = english;
            so.FindProperty("arabic").stringValue = arabic;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string ArabicActionLabel(string label)
        {
            switch (label)
            {
                case "FIRE": return "إطلاق";
                case "JUMP": return "قفز";
                case "RELOAD": return "تلقيم";
                case "AIM": return "تصويب";
                case "SPRINT": return "ركض";
                case "CROUCH": return "انحناء";
                case "PRONE": return "انبطاح";
                case "START MATCH": return "ابدأ الجولة";
                case "EN / AR": return "اللغة";
                default: return label;
            }
        }

        private static Text HudText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, int fontSize)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = obj.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            text.raycastTarget = false;
            text.text = "--";
            return text;
        }

        private static void BuildMapLandmarks(int map, Material wall, Material accent, Material foliage)
        {
            BuildBuilding(new Vector3(-14f, 0f, 10f), new Vector3(12f, 5f, 9f), wall, accent, "Main Compound");
            BuildBuilding(new Vector3(17f, 0f, -12f), new Vector3(10f, 4f, 8f), accent, wall, "Outpost");
            CreateBlock(new Vector3(0f, 1f, 23f), new Vector3(12f, 2f, 3f), wall, "Central Cover");
            CreateBlock(new Vector3(-27f, 1f, -20f), new Vector3(4f, 2f, 12f), accent, "Outer Cover");

            if (map == 0)
            {
                for (int i = 0; i < 7; i++) CreateBlock(new Vector3(-30f + i * 9f, 1f, 1f), new Vector3(3f, 2f, 3f), accent, "Desert Rock " + i);
                BuildBuilding(new Vector3(2f, 0f, -23f), new Vector3(14f, 6f, 9f), wall, accent, "Desert Depot");
            }
            else if (map == 1 || map == 2)
            {
                for (int i = 0; i < 12; i++)
                {
                    float x = Random.Range(-39f, 39f), z = Random.Range(-39f, 39f);
                    CreateTree(new Vector3(x, 0f, z), foliage, accent, "Tree " + i);
                }
                BuildBuilding(new Vector3(0f, 0f, -25f), new Vector3(11f, 5f, 10f), wall, accent, map == 1 ? "Village Hall" : "Snow Shelter");
            }
            else if (map == 3)
            {
                for (int i = 0; i < 8; i++) CreateBlock(new Vector3(Random.Range(-35f, 35f), 1f, Random.Range(-35f, 35f)), new Vector3(Random.Range(3f, 8f), Random.Range(2f, 6f), Random.Range(3f, 8f)), accent, "Quarry Boulder " + i);
                CreateBlock(new Vector3(0f, 3f, 0f), new Vector3(16f, 6f, 5f), wall, "Processing Conveyor");
            }
            else if (map == 4)
            {
                for (int i = 0; i < 4; i++) CreateBlock(new Vector3(-27f + i * 18f, 1.5f, 29f), new Vector3(11f, 3f, 5f), accent, "Harbor Container " + i);
                CreateBlock(new Vector3(27f, 4f, -27f), new Vector3(3f, 8f, 3f), wall, "Harbor Crane Tower");
            }
            else
            {
                CreateBlock(new Vector3(0f, 3f, 0f), new Vector3(16f, 6f, 16f), accent, "Relay Core");
                for (int i = 0; i < 4; i++) CreateBlock(new Vector3(-28f + i * 18f, 2f, -28f), new Vector3(5f, 4f, 5f), wall, "Antenna Base " + i);
            }
        }

        private static void BuildBuilding(Vector3 position, Vector3 size, Material walls, Material roof, string name)
        {
            float t = 0.45f;
            CreateBlock(position + new Vector3(0f, size.y * 0.5f, -size.z * 0.5f), new Vector3(size.x, size.y, t), walls, name + " Back");
            CreateBlock(position + new Vector3(-size.x * 0.5f, size.y * 0.5f, 0f), new Vector3(t, size.y, size.z), walls, name + " Left");
            CreateBlock(position + new Vector3(size.x * 0.5f, size.y * 0.5f, 0f), new Vector3(t, size.y, size.z), walls, name + " Right");
            CreateBlock(position + new Vector3(-size.x * 0.32f, size.y * 0.5f, size.z * 0.5f), new Vector3(size.x * 0.36f, size.y, t), walls, name + " Front Left");
            CreateBlock(position + new Vector3(size.x * 0.32f, size.y * 0.5f, size.z * 0.5f), new Vector3(size.x * 0.36f, size.y, t), walls, name + " Front Right");
            CreateBlock(position + new Vector3(0f, size.y + 0.25f, 0f), new Vector3(size.x + 0.8f, 0.5f, size.z + 0.8f), roof, name + " Roof");
        }

        private static void BuildPerimeter(Material material)
        {
            CreateBlock(new Vector3(0f, 1.2f, 49f), new Vector3(100f, 2.4f, 1f), material, "North Boundary");
            CreateBlock(new Vector3(0f, 1.2f, -49f), new Vector3(100f, 2.4f, 1f), material, "South Boundary");
            CreateBlock(new Vector3(49f, 1.2f, 0f), new Vector3(1f, 2.4f, 100f), material, "East Boundary");
            CreateBlock(new Vector3(-49f, 1.2f, 0f), new Vector3(1f, 2.4f, 100f), material, "West Boundary");
        }

        private static void CreateTree(Vector3 position, Material leaves, Material trunk, string name)
        {
            GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.name = name + " Trunk";
            stem.transform.position = position + Vector3.up * 1.1f;
            stem.transform.localScale = new Vector3(0.45f, 1.1f, 0.45f);
            stem.GetComponent<Renderer>().sharedMaterial = trunk;
            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = name + " Crown";
            crown.transform.position = position + Vector3.up * 3f;
            crown.transform.localScale = new Vector3(3.2f, 3.5f, 3.2f);
            crown.GetComponent<Renderer>().sharedMaterial = leaves;
        }

        private static void CreateBlock(Vector3 position, Vector3 scale, Material material, string name)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private static void SetReference(Object target, string property, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty field = so.FindProperty(property);
            if (field != null) { field.objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        private static void SetString(Object target, string property, string value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty field = so.FindProperty(property);
            if (field != null) { field.stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        }

        private static void SetArrayReferences(Object target, string property, Object[] values)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty array = so.FindProperty(property);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
