using UnityEngine;

namespace MobiusGame
{
    /// <summary>
    /// Builds the entire game from code the moment Play is pressed - no scene
    /// setup, prefabs or asset wiring required. Just open the project and hit
    /// Play. Everything you see (band, marble, orbs, camera, lights, HUD) is
    /// generated here.
    /// </summary>
    public static class GameBootstrap
    {
        // Shared band parameters.
        const float Radius = 6f;
        const float HalfWidth = 1.6f;
        const float Thickness = 0.25f;
        const int OrbCount = 28;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            // Avoid double-building if a scene already contains the game.
            if (Object.FindObjectOfType<GameManager>() != null) return;

            var root = new GameObject("MobiusGame");

            SetupEnvironment();
            GameObject band = BuildBand(root.transform);
            GameObject player = BuildPlayer(root.transform, out PlayerController controller);
            Camera cam = SetupCamera(controller.transform);
            var manager = BuildManager(root.transform, controller);
            BuildOrbs(root.transform, manager);

            // Keep the warnings quiet for unused locals while making intent clear.
            _ = band;
            _ = cam;
        }

        // ---------------------------------------------------------------- env

        private static void SetupEnvironment()
        {
            var bg = new Color(0.03f, 0.04f, 0.08f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.25f, 0.28f, 0.38f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = bg;
            RenderSettings.fogStartDistance = 18f;
            RenderSettings.fogEndDistance = 55f;

            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.96f, 0.9f);
            sun.intensity = 1.15f;
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var fillGo = new GameObject("Fill");
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.4f, 0.55f, 1f);
            fill.intensity = 0.45f;
            fillGo.transform.rotation = Quaternion.Euler(-30f, 140f, 0f);
        }

        // --------------------------------------------------------------- band

        private static GameObject BuildBand(Transform parent)
        {
            var go = new GameObject("MobiusBand");
            go.transform.SetParent(parent, false);

            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = MobiusMeshBuilder.Build(360, 10, Radius, HalfWidth, Thickness);

            var mr = go.AddComponent<MeshRenderer>();
            var mat = MakeMaterial(new Color(0.15f, 0.6f, 0.7f));
            mat.mainTexture = MakeStripeTexture();
            SetIfHas(mat, "_Metallic", 0.55f);
            SetIfHas(mat, "_Glossiness", 0.7f);
            SetIfHas(mat, "_Smoothness", 0.7f);
            mr.sharedMaterial = mat;

            return go;
        }

        // ------------------------------------------------------------- player

        private static GameObject BuildPlayer(Transform parent, out PlayerController controller)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(parent, false);

            // A visible marble as a child so we can spin it independently.
            var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "Marble";
            Object.Destroy(visual.GetComponent<Collider>());
            visual.transform.SetParent(go.transform, false);
            visual.transform.localScale = Vector3.one * 0.7f;

            var mat = MakeMaterial(new Color(1f, 0.45f, 0.2f));
            SetEmission(mat, new Color(1f, 0.3f, 0.05f) * 0.6f);
            SetIfHas(mat, "_Metallic", 0.1f);
            SetIfHas(mat, "_Glossiness", 0.85f);
            SetIfHas(mat, "_Smoothness", 0.85f);
            visual.GetComponent<MeshRenderer>().sharedMaterial = mat;

            controller = go.AddComponent<PlayerController>();
            controller.Radius = Radius;
            controller.HalfWidth = HalfWidth;
            controller.Thickness = Thickness;
            controller.Init(visual.transform);

            return go;
        }

        // ------------------------------------------------------------- camera

        private static Camera SetupCamera(Transform target)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("MobiusCamera") { tag = "MainCamera" };
                cam = camGo.AddComponent<Camera>();
            }
            cam.backgroundColor = new Color(0.03f, 0.04f, 0.08f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.fieldOfView = 62f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 200f;

            var rig = cam.GetComponent<MobiusCameraRig>();
            if (rig == null) rig = cam.gameObject.AddComponent<MobiusCameraRig>();
            rig.Target = target;
            return cam;
        }

        // ------------------------------------------------------------ manager

        private static GameManager BuildManager(Transform parent, PlayerController player)
        {
            var go = new GameObject("GameManager");
            go.transform.SetParent(parent, false);
            var gm = go.AddComponent<GameManager>();
            gm.Player = player;
            gm.Radius = Radius;
            gm.HalfWidth = HalfWidth;
            gm.Thickness = Thickness;
            return gm;
        }

        // -------------------------------------------------------------- orbs

        private static void BuildOrbs(Transform parent, GameManager manager)
        {
            var orbMat = MakeMaterial(new Color(1f, 0.92f, 0.35f));
            SetEmission(orbMat, new Color(1f, 0.85f, 0.2f) * 1.4f);

            const float uPeriod = Mathf.PI * 4f;
            for (int i = 0; i < OrbCount; i++)
            {
                float u = (i / (float)OrbCount) * uPeriod + Random.Range(-0.05f, 0.05f);
                float v = Random.Range(-0.7f, 0.7f);

                var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orb.name = "Orb";
                orb.transform.SetParent(parent, false);
                orb.transform.localScale = Vector3.one * 0.45f;
                Object.Destroy(orb.GetComponent<Collider>());
                orb.GetComponent<MeshRenderer>().sharedMaterial = orbMat;

                var c = orb.AddComponent<Collectible>();
                c.Place(u, v, Radius, HalfWidth, Thickness);
                manager.RegisterCollectible(c);
            }
        }

        // --------------------------------------------------------- materials

        private static Material MakeMaterial(Color color)
        {
            Shader shader =
                Shader.Find("Standard") ??
                Shader.Find("Universal Render Pipeline/Lit") ??
                Shader.Find("Sprites/Default") ??
                Shader.Find("Unlit/Color");

            var mat = new Material(shader);
            if (mat.HasProperty("_Color")) mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            return mat;
        }

        private static void SetEmission(Material mat, Color emission)
        {
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                mat.SetColor("_EmissionColor", emission);
            }
        }

        private static void SetIfHas(Material mat, string prop, float value)
        {
            if (mat.HasProperty(prop)) mat.SetFloat(prop, value);
        }

        private static Texture2D MakeStripeTexture()
        {
            const int w = 256, h = 16;
            var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Repeat };
            var a = new Color(0.18f, 0.62f, 0.72f);
            var b = new Color(0.10f, 0.40f, 0.52f);
            for (int x = 0; x < w; x++)
            {
                Color col = ((x / 16) % 2 == 0) ? a : b;
                for (int y = 0; y < h; y++) tex.SetPixel(x, y, col);
            }
            tex.Apply();
            return tex;
        }
    }
}
