#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace OxideOld.EditorTools
{
    /// <summary>
    /// Creates an original, large-scale island environment inspired by the broad
    /// biome and landmark descriptions of early Oxide: Survival Island.
    /// It does not extract or reproduce proprietary game files.
    /// </summary>
    public static class OxideIsland2022Generator
    {
        private const int Resolution = 257;
        private const float IslandSize = 1200f;
        private const float MaxHeight = 185f;
        private const string ScenePath = "Assets/OXIDE/Scenes/OxideIsland2022_Blockout.unity";
        private const string MeshPath = "Assets/OXIDE/World/OxideIsland2022_Terrain.asset";

        [MenuItem("OXIDE OLD/World/Generate 2022 Island")]
        public static void Generate()
        {
            if (!EditorUtility.DisplayDialog(
                "Generate OXIDE OLD island",
                "Create a new island scene? This saves a new scene and terrain mesh. Existing scenes are not overwritten.",
                "Generate", "Cancel"))
                return;

            EnsureFolder("Assets/OXIDE/World");
            EnsureFolder("Assets/OXIDE/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "OxideIsland2022_Blockout";

            var terrainMesh = BuildIslandMesh();
            AssetDatabase.DeleteAsset(MeshPath);
            AssetDatabase.CreateAsset(terrainMesh, MeshPath);

            var land = new GameObject("Island Terrain - 1200m");
            var filter = land.AddComponent<MeshFilter>();
            filter.sharedMesh = terrainMesh;
            var renderer = land.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = CreateTerrainMaterial();
            land.AddComponent<MeshCollider>().sharedMesh = terrainMesh;
            land.isStatic = true;

            CreateOcean();
            CreateRoadLoop();
            CreateLandmarkGuides();
            CreateLighting();

            var spawn = new GameObject("Player Spawn - Central Coast");
            spawn.transform.position = new Vector3(-30f, 8f, -390f);
            spawn.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeGameObject = land;

            EditorUtility.DisplayDialog(
                "Island generated",
                "The island scene and terrain mesh were created. This is the terrain/layout foundation; licensed detailed buildings, foliage and props are still required for a final visual match.",
                "OK");
        }

        private static Mesh BuildIslandMesh()
        {
            int count = Resolution * Resolution;
            var vertices = new Vector3[count];
            var colors = new Color[count];
            var uvs = new Vector2[count];
            var triangles = new int[(Resolution - 1) * (Resolution - 1) * 6];

            float half = IslandSize * 0.5f;
            float seed = 37.4f;
            int v = 0;
            for (int z = 0; z < Resolution; z++)
            {
                float nz = z / (float)(Resolution - 1);
                float worldZ = (nz - 0.5f) * IslandSize;
                for (int x = 0; x < Resolution; x++)
                {
                    float nx = x / (float)(Resolution - 1);
                    float worldX = (nx - 0.5f) * IslandSize;

                    // An elongated, asymmetrical coastline with several broad bays and headlands.
                    float angle = Mathf.Atan2(worldZ / 1.12f, worldX / 0.88f);
                    float radius = Mathf.Sqrt(
                        (worldX / 0.88f) * (worldX / 0.88f) +
                        (worldZ / 1.12f) * (worldZ / 1.12f));
                    float edgeNoise =
                        (Mathf.PerlinNoise(Mathf.Cos(angle) * 1.55f + seed, Mathf.Sin(angle) * 1.55f + seed) - 0.5f) * 155f +
                        (Mathf.PerlinNoise(Mathf.Cos(angle) * 4.2f + 8f, Mathf.Sin(angle) * 4.2f + 8f) - 0.5f) * 62f +
                        Mathf.Sin(angle * 3f + 0.7f) * 24f +
                        Mathf.Sin(angle * 7f - 1.1f) * 13f;
                    float boundary = 475f + edgeNoise;
                    float coast = Mathf.Clamp01((boundary - radius) / 78f);
                    coast = coast * coast * (3f - 2f * coast);

                    float broad = Fractal(worldX, worldZ, 0.0018f, 4, 2.05f, 0.48f);
                    float detail = Fractal(worldX + 190f, worldZ - 70f, 0.009f, 4, 2.1f, 0.5f);
                    float ridge = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(Fractal(worldX - 80f, worldZ + 40f, 0.0032f, 3, 2f, 0.52f) - 0.5f) * 2f), 2.2f);

                    // Elevated northern highlands and a broken interior ridge.
                    float north = Mathf.SmoothStep(-120f, 390f, worldZ);
                    float ridgeBand = Mathf.Exp(-Mathf.Pow((worldX + 115f + Mathf.Sin(worldZ * 0.004f) * 85f) / 145f, 2f));
                    float mountain = north * ridgeBand * (38f + ridge * 55f);
                    float centralHills = Mathf.Max(0f, broad - 0.36f) * 145f;
                    float height = (3f + centralHills + mountain + detail * 19f) * coast;

                    // Carve a few natural low valleys without making a circular arena.
                    float valley = Mathf.Exp(-Mathf.Pow((worldX - 180f) / 95f, 2f)) *
                                   Mathf.Exp(-Mathf.Pow((worldZ + 20f) / 330f, 2f));
                    height *= 1f - valley * 0.32f;
                    height = Mathf.Max(0f, height);

                    vertices[v] = new Vector3(worldX, height, worldZ);
                    uvs[v] = new Vector2(nx * 12f, nz * 12f);
                    colors[v] = BiomeColor(worldX, worldZ, height, coast, detail);
                    v++;
                }
            }

            int t = 0;
            for (int z = 0; z < Resolution - 1; z++)
            {
                for (int x = 0; x < Resolution - 1; x++)
                {
                    int a = z * Resolution + x;
                    int b = a + Resolution;
                    triangles[t++] = a; triangles[t++] = b; triangles[t++] = a + 1;
                    triangles[t++] = a + 1; triangles[t++] = b; triangles[t++] = b + 1;
                }
            }

            var mesh = new Mesh { name = "OXIDE OLD - Island Terrain 1200m", indexFormat = IndexFormat.UInt32 };
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.colors = colors;
            mesh.uv = uvs;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Color BiomeColor(float x, float z, float h, float coast, float detail)
        {
            Color beach = new Color(0.64f, 0.56f, 0.39f);
            Color temperate = new Color(0.20f, 0.29f, 0.17f);
            Color cold = new Color(0.36f, 0.39f, 0.37f);
            Color dry = new Color(0.43f, 0.36f, 0.22f);
            Color rock = new Color(0.30f, 0.30f, 0.28f);

            Color c = Color.Lerp(beach, temperate, Mathf.Clamp01(coast * 2.7f));
            float coldMask = Mathf.SmoothStep(80f, 360f, z);
            float dryMask = Mathf.SmoothStep(250f, -320f, x) * (1f - coldMask * 0.65f);
            c = Color.Lerp(c, cold, coldMask * 0.82f);
            c = Color.Lerp(c, dry, dryMask * 0.62f);
            float rockMask = Mathf.Clamp01((h - 85f) / 75f);
            c = Color.Lerp(c, rock, rockMask * 0.8f);
            c *= 0.92f + detail * 0.16f;
            return c;
        }

        private static float Fractal(float x, float z, float scale, int octaves, float lacunarity, float persistence)
        {
            float sum = 0f, amplitude = 1f, total = 0f, frequency = scale;
            for (int i = 0; i < octaves; i++)
            {
                sum += Mathf.PerlinNoise((x + 9000f) * frequency, (z + 9000f) * frequency) * amplitude;
                total += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }
            return sum / total;
        }

        private static Material CreateTerrainMaterial()
        {
            Shader shader = Shader.Find("OXIDE/Vertex Biome Terrain");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = "OXIDE OLD - Island Biome Vertex Material" };
            material.SetColor("_BaseColor", Color.white);
            material.SetColor("_Color", Color.white);
            material.enableInstancing = true;
            return material;
        }

        private static void CreateOcean()
        {
            var ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ocean.name = "Ocean - Deep Water";
            ocean.transform.position = new Vector3(0f, -1.8f, 0f);
            ocean.transform.localScale = new Vector3(135f, 1f, 135f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.name = "OXIDE OLD - Ocean Material";
            mat.color = new Color(0.035f, 0.13f, 0.19f, 1f);
            mat.SetFloat("_Smoothness", 0.82f);
            ocean.GetComponent<Renderer>().sharedMaterial = mat;
            ocean.isStatic = true;
        }

        private static void CreateRoadLoop()
        {
            // A broad, gently winding coastal/interior road loop; detailed markings can be added later.
            var points = new List<Vector3>();
            for (int i = 0; i < 48; i++)
            {
                float a = i / 48f * Mathf.PI * 2f;
                float r = 322f + Mathf.Sin(a * 2.4f + 0.6f) * 38f + Mathf.Sin(a * 5f) * 17f;
                float x = Mathf.Cos(a) * r * 0.88f;
                float z = Mathf.Sin(a) * r * 1.12f;
                points.Add(new Vector3(x, SampleRoadHeight(x, z) + 1.15f, z));
            }
            var road = new GameObject("Main Island Road - Dirt Loop");
            var mf = road.AddComponent<MeshFilter>();
            var mr = road.AddComponent<MeshRenderer>();
            mf.sharedMesh = BuildRibbon(points, 8.5f, "Main Dirt Road");
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.name = "OXIDE OLD - Packed Dirt Road";
            mat.color = new Color(0.24f, 0.19f, 0.13f);
            mr.sharedMaterial = mat;
            road.isStatic = true;
        }

        private static float SampleRoadHeight(float x, float z)
        {
            float n = Mathf.PerlinNoise((x + 9000f) * 0.0018f, (z + 9000f) * 0.0018f);
            float d = Mathf.PerlinNoise((x + 9190f) * 0.009f, (z + 8930f) * 0.009f);
            float north = Mathf.SmoothStep(-120f, 390f, z);
            float ridgeBand = Mathf.Exp(-Mathf.Pow((x + 115f + Mathf.Sin(z * 0.004f) * 85f) / 145f, 2f));
            float h = (3f + Mathf.Max(0f, n - 0.36f) * 145f + north * ridgeBand * 45f + d * 12f);
            float radius = Mathf.Sqrt((x / 0.88f) * (x / 0.88f) + (z / 1.12f) * (z / 1.12f));
            float coast = Mathf.Clamp01((475f - radius) / 78f);
            return h * coast;
        }

        private static Mesh BuildRibbon(List<Vector3> points, float width, string meshName)
        {
            var verts = new Vector3[points.Count * 2];
            var tris = new int[points.Count * 6];
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 tangent = (points[(i + 1) % points.Count] - points[(i - 1 + points.Count) % points.Count]).normalized;
                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized * (width * 0.5f);
                verts[i * 2] = points[i] - side;
                verts[i * 2 + 1] = points[i] + side;
                int next = (i + 1) % points.Count;
                int k = i * 6;
                tris[k] = i * 2; tris[k + 1] = next * 2; tris[k + 2] = i * 2 + 1;
                tris[k + 3] = i * 2 + 1; tris[k + 4] = next * 2; tris[k + 5] = next * 2 + 1;
            }
            var mesh = new Mesh { name = meshName };
            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void CreateLandmarkGuides()
        {
            // Non-rendering guides make the intended 2022-style landmark placement easy to find in the Hierarchy.
            CreateGuide("Gas Station District - guide", new Vector3(185f, 8f, -265f));
            CreateGuide("Abandoned Base - north", new Vector3(-145f, 12f, 275f));
            CreateGuide("Coastal Settlement - west", new Vector3(-390f, 6f, 35f));
            CreateGuide("Cold Highlands - region center", new Vector3(-95f, 72f, 345f));
            CreateGuide("Hot Lowlands - region center", new Vector3(285f, 12f, -115f));
            CreateGuide("Central Forest - region center", new Vector3(-25f, 18f, 35f));
            CreateGuide("Interior Ruins - guide", new Vector3(115f, 10f, 150f));
        }

        private static void CreateGuide(string name, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.AddComponent<IslandLandmarkGuide>();
        }

        private static void CreateLighting()
        {
            var lightObject = new GameObject("Sun - Island Daylight");
            var sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.color = new Color(1f, 0.91f, 0.78f);
            lightObject.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.43f, 0.53f, 0.62f);
            RenderSettings.ambientEquatorColor = new Color(0.31f, 0.34f, 0.31f);
            RenderSettings.ambientGroundColor = new Color(0.12f, 0.14f, 0.13f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.55f, 0.61f, 0.63f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.00065f;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            string folder = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }

    public sealed class IslandLandmarkGuide : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.72f, 0.22f, 0.9f);
            Gizmos.DrawWireSphere(transform.position, 12f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 28f);
        }
    }
}
#endif
