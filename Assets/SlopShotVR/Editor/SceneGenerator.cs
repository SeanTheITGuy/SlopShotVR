using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SlopShotVR.Editor
{
    /// <summary>
    /// Generates the SlopShotVR shooting-gallery scene procedurally:
    /// XR Origin rig (Starter Assets), floor, counter, backdrop, targets,
    /// controller-mounted pistols, score display and a ScoreManager.
    /// Run via Tools &gt; SlopShotVR &gt; Generate Shooting Gallery Scene,
    /// or batch mode: -executeMethod SlopShotVR.Editor.SceneGenerator.GenerateScene
    /// </summary>
    public static class SceneGenerator
    {
        const string ScenePath = "Assets/SlopShotVR/Scenes/ShootingGallery.unity";
        const string RigPrefabPath =
            "Assets/Samples/XR Interaction Toolkit/3.6.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";
        const string FontPath =
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        [MenuItem("Tools/SlopShotVR/Generate Shooting Gallery Scene")]
        public static void GenerateScene()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // --- Lighting: one directional light, no real-time shadows cost ---
            GameObject lightObj = new GameObject("Directional Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // --- Environment ---
            Material floorMat = MakeMaterial("Floor", new Color(0.25f, 0.55f, 0.85f));
            Material counterMat = MakeMaterial("Counter", new Color(0.85f, 0.35f, 0.15f));
            Material backdropMat = MakeMaterial("Backdrop", new Color(0.95f, 0.75f, 0.25f));
            Material stripeMat = MakeMaterial("Stripe", new Color(0.9f, 0.15f, 0.2f));

            AddBox("Floor", new Vector3(0f, -0.05f, 0f), new Vector3(12f, 0.1f, 12f), floorMat);
            AddBox("Counter", new Vector3(0f, 0.5f, 0.6f), new Vector3(4f, 1f, 0.8f), counterMat);
            AddBox("Backdrop", new Vector3(0f, 2.2f, -4f), new Vector3(10f, 4.4f, 0.2f), backdropMat);
            // Carnival stripes along the top of the backdrop.
            for (int i = 0; i < 8; i++)
            {
                float x = -3.5f + i * 1.0f;
                AddBox($"Stripe{i}", new Vector3(x, 4.1f, -3.88f), new Vector3(0.5f, 0.5f, 0.05f), stripeMat);
            }

            // --- Targets ---
            Material targetMat = MakeMaterial("Target", new Color(0.95f, 0.2f, 0.25f));
            Material targetMat2 = MakeMaterial("TargetBlue", new Color(0.15f, 0.45f, 0.95f));

            AddTarget("StationaryTarget", new Vector3(-1.5f, 1.6f, -3.5f), 0.35f, targetMat, 10, 1.2f, moving: false);
            AddTarget("StationaryTarget2", new Vector3(1.5f, 1.6f, -3.5f), 0.35f, targetMat2, 10, 1.2f, moving: false);
            AddTarget("MovingTarget", new Vector3(0f, 1.6f, -3.5f), 0.4f, targetMat, 25, 1.5f, moving: true);

            // --- Score display above the counter ---
            GameObject scoreObj = new GameObject("ScoreDisplay");
            scoreObj.transform.position = new Vector3(0f, 2.6f, 0.2f);
            scoreObj.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro label = scoreObj.AddComponent<TextMeshPro>();
            label.text = "SCORE 0";
            label.fontSize = 2.2f;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font != null)
                label.font = font;
            scoreObj.AddComponent<ScoreDisplay>();

            // --- Score manager ---
            new GameObject("ScoreManager").AddComponent<ScoreManager>();

            // --- XR Origin rig + pistols ---
            GameObject rig = PrefabUtility.InstantiatePrefab(
                AssetDatabase.LoadAssetAtPath<GameObject>(RigPrefabPath)) as GameObject;
            if (rig == null)
            {
                Debug.LogError($"[SlopShotVR] Could not load XR Origin rig at {RigPrefabPath}");
                return;
            }
            rig.name = "XR Origin (XR Rig)";

            AttachPistol(rig, "Left Controller", new Color(0.2f, 0.7f, 0.9f));
            AttachPistol(rig, "Right Controller", new Color(0.9f, 0.45f, 0.15f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[SlopShotVR] Generated scene at {ScenePath}");
        }

        static void AddSceneToBuildSettings(string scenePath)
        {
            // The first enabled scene in EditorBuildSettings is the startup scene,
            // so the game scene must be at index 0, not appended after the template.
            System.Collections.Generic.List<EditorBuildSettingsScene> list =
                new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].path == scenePath)
                {
                    list.RemoveAt(i);
                    break;
                }
            }
            list.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        static Material MakeMaterial(string name, Color color)
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.name = name;
            mat.color = color;
            return mat;
        }

        static GameObject AddBox(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = scale;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            go.AddComponent<BoxCollider>();
            return go;
        }

        static void AddTarget(string name, Vector3 position, float radius, Material material,
            int points, float respawnDelay, bool moving)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            go.AddComponent<SphereCollider>().radius = radius;

            Target target = moving ? go.AddComponent<MovingTarget>() : go.AddComponent<Target>();
            // Configure serialized fields via reflection-free approach: use defaults
            // set in the component, then adjust through the inspector-facing API.
            // Points/respawn are set by the generator through serialized fields.
            SetSerializedInt(target, "m_Points", points);
            SetSerializedFloat(target, "m_RespawnDelay", respawnDelay);
            if (target is MovingTarget movingTarget)
            {
                SetSerializedFloat(movingTarget, "m_Speed", 1.2f);
                SetSerializedFloat(movingTarget, "m_Range", 1.5f);
            }
        }

        static void AttachPistol(GameObject rig, string controllerName, Color bodyColor)
        {
            // Controllers are nested under "Camera Offset", so a direct-child
            // Transform.Find() misses them; search the whole rig subtree.
            Transform controller = FindDescendant(rig.transform, controllerName);
            if (controller == null)
            {
                Debug.LogError($"[SlopShotVR] Controller '{controllerName}' not found under rig.");
                return;
            }

            GameObject pistol = new GameObject("Pistol");
            pistol.transform.SetParent(controller, false);
            // This rig's controller forward is +Z, so build the geometry
            // along +Z: then the muzzle's Transform.forward (used for the
            // raycast) points the same way as the barrel.
            pistol.transform.localPosition = new Vector3(0f, -0.05f, 0.02f);
            pistol.transform.localRotation = Quaternion.identity;

            Material bodyMat = MakeMaterial($"{controllerName} Pistol Body", bodyColor);
            Material darkMat = MakeMaterial($"{controllerName} Pistol Dark", new Color(0.15f, 0.15f, 0.18f));

            // Body: a chunky cartoon blaster pointing forward (+Z).
            GameObject body = new GameObject("Body");
            body.transform.SetParent(pistol.transform, false);
            body.transform.localPosition = new Vector3(0f, 0f, 0.1f);
            body.transform.localScale = new Vector3(0.09f, 0.11f, 0.28f);
            MeshRenderer bodyRenderer = body.AddComponent<MeshRenderer>();
            bodyRenderer.sharedMaterial = bodyMat;
            MeshFilter bodyFilter = body.AddComponent<MeshFilter>();
            bodyFilter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            // Barrel.
            GameObject barrel = new GameObject("Barrel");
            barrel.transform.SetParent(pistol.transform, false);
            barrel.transform.localPosition = new Vector3(0f, 0.02f, 0.3f);
            barrel.transform.localScale = new Vector3(0.05f, 0.05f, 0.12f);
            MeshRenderer barrelRenderer = barrel.AddComponent<MeshRenderer>();
            barrelRenderer.sharedMaterial = darkMat;
            MeshFilter barrelFilter = barrel.AddComponent<MeshFilter>();
            barrelFilter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            // Grip.
            GameObject grip = new GameObject("Grip");
            grip.transform.SetParent(pistol.transform, false);
            grip.transform.localPosition = new Vector3(0f, -0.1f, -0.02f);
            grip.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);
            grip.transform.localScale = new Vector3(0.07f, 0.16f, 0.09f);
            MeshRenderer gripRenderer = grip.AddComponent<MeshRenderer>();
            gripRenderer.sharedMaterial = darkMat;
            MeshFilter gripFilter = grip.AddComponent<MeshFilter>();
            gripFilter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            // Muzzle marker (raycast origin).
            GameObject muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(pistol.transform, false);
            muzzle.transform.localPosition = new Vector3(0f, 0.02f, 0.38f);

            // Muzzle flash: small emissive sphere, hidden until fired.
            GameObject flash = new GameObject("MuzzleFlash");
            flash.transform.SetParent(pistol.transform, false);
            flash.transform.localPosition = new Vector3(0f, 0.02f, 0.4f);
            flash.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);
            MeshRenderer flashRenderer = flash.AddComponent<MeshRenderer>();
            Material flashMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            flashMat.color = new Color(1f, 0.85f, 0.3f);
            flashRenderer.sharedMaterial = flashMat;
            MeshFilter flashFilter = flash.AddComponent<MeshFilter>();
            flashFilter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            flash.SetActive(false);

            pistol.AddComponent<Pistol>();
        }

        static Transform FindDescendant(Transform root, string name)
        {
            if (root.name == name)
            {
                return root;
            }

            foreach (Transform child in root)
            {
                Transform found = FindDescendant(child, name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        static void SetSerializedInt(Object target, string fieldName, int value)
        {
            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(target, value);
        }

        static void SetSerializedFloat(Object target, string fieldName, float value)
        {
            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(target, value);
        }
    }
}
