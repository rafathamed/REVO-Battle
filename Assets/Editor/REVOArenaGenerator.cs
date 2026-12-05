#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

namespace RevoBattle.Editor
{
    public static class REVOArenaGenerator
    {
        private static readonly string[] Names = { "Arena_Desert", "Arena_ForestVillage", "Arena_SnowCity", "Arena_Quarry", "Arena_OldHarbor", "Arena_RelayStation" };
        [MenuItem("REVO/Create Demo Arenas")]
        public static void CreateArenas() => GenerateArenas(true);

        public static void GenerateArenasForBuild() => GenerateArenas(false);

        private static void GenerateArenas(bool showDialog)
        {
            Directory.CreateDirectory("Assets/Scenes");
            for (int i = 0; i < Names.Length; i++)
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                scene.name = Names[i];
                RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.54f);
                GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "Arena Ground";
                ground.transform.localScale = new Vector3(12f, 1f, 12f);
                CreateCover(new Vector3(-12, 1, 8), new Vector3(5, 2, 2), "Cover A");
                CreateCover(new Vector3(10, 1, -7), new Vector3(3, 2, 7), "Cover B");
                CreateCover(new Vector3(1, 1, 13), new Vector3(7, 2, 2), "Cover C");
                GameObject spawnRoot = new GameObject("Spawn Points");
                for (int p = 0; p < 10; p++)
                {
                    float angle = p * Mathf.PI * 2f / 10f;
                    GameObject point = new GameObject("Spawn_" + (p + 1).ToString("00"));
                    point.transform.SetParent(spawnRoot.transform);
                    point.transform.position = new Vector3(Mathf.Cos(angle) * 22f, 1f, Mathf.Sin(angle) * 22f);
                }
                GameObject zone = new GameObject("Zone Controller");
                zone.transform.position = Vector3.zero;
                GameObject player = new GameObject("Player Prototype");
                player.transform.position = new Vector3(0, 1, -8);
                player.AddComponent<CharacterController>();
                player.AddComponent<RevoBattle.Player.PlayerMotor>();
                player.AddComponent<RevoBattle.Combat.Health>();
                string path = "Assets/Scenes/" + Names[i] + ".unity";
                EditorSceneManager.SaveScene(scene, path);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (showDialog) EditorUtility.DisplayDialog("REVO BATTLE", "Six compact arena blockout scenes were created in Assets/Scenes.", "OK");
        }
        private static void CreateCover(Vector3 position, Vector3 scale, string name)
        {
            GameObject cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cover.name = name; cover.transform.position = position; cover.transform.localScale = scale;
        }
    }
}
#endif
