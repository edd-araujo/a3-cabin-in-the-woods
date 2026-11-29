using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace CabinInTheWoods.Environment
{
    /// <summary>
    /// Builds the clearing's Unity Terrain from <see cref="ClearingTerrain"/> and fits the rest of the exterior to it:
    /// invisible boundary walls and the trees and rocks resting on the ground.
    /// Running it again overwrites any sculpting or painting done by hand on the terrain.
    /// The Terreno and Vegetacao prefabs are assumed to sit at the world origin, as they do in the main scene.
    /// </summary>
    public static class ClearingTerrainBuilder
    {
        const string GroundPrefabPath = "Assets/_Project/Prefabs/Exterior/Terreno.prefab";
        const string VegetationPrefabPath = "Assets/_Project/Prefabs/Exterior/Vegetacao.prefab";
        const string TerrainDataPath = "Assets/_Project/Art/Terreno/Clareira.asset";
        const string GrassLayerPath = "Assets/_Project/Materials/Terreno/Grama.terrainlayer";
        const string DirtLayerPath = "Assets/_Project/Materials/Terreno/Terra.terrainlayer";
        const string GrassTexturePath = "Assets/_Project/Textures/Terreno/Grama.png";
        const string DirtTexturePath = "Assets/_Project/Textures/Terreno/Terra.png";

        // Same colors as the gray-box Grama and Terra materials.
        static readonly Color GrassColor = new(0.306f, 0.420f, 0.247f);
        static readonly Color DirtColor = new(0.627f, 0.471f, 0.353f);

        // Square terrain centered on the cabin, wide enough for the whole forest around the clearing.
        const float Size = 120f;
        // The terrain sits this far below y = 0, so the ground can dip under the clearing's level.
        const float HeightBelowZero = 1f;
        const float MaxHeight = 10f;
        const int HeightmapResolution = 257;
        const int AlphamapResolution = 512;
        const float LayerTileSize = 4f;

        // Boundary walls reach this far below the lowest ground under them and this high above the highest.
        const float WallDepth = 1f;
        const float WallHeight = 5f;

        // Trees stand on the lowest ground under their trunk, a little sunk so they never float on a slope.
        // Same radius as the trunk collider of the Pinheiro1-3 prefabs.
        const float TrunkRadius = 0.3f;
        const float TreeSink = 0.05f;
        // A rock's pivot sits on the lowest ground under it: the models keep a slice buried below the pivot.
        const float RockRadius = 0.6f;

        [MenuItem("Cabana/Gerar terreno da clareira")]
        public static void Build()
        {
            var data = BuildTerrainData();
            BuildTerrain(data);
            FitVegetation();
            AssetDatabase.SaveAssets();
            Debug.Log("Terreno da clareira gerado.");
        }

        static TerrainData BuildTerrainData()
        {
            var grass = SaveLayer(GrassLayerPath, SaveTexture(GrassTexturePath, GrassColor, seed: 11));
            var dirt = SaveLayer(DirtLayerPath, SaveTexture(DirtTexturePath, DirtColor, seed: 23));

            var data = AssetDatabase.LoadAssetAtPath<TerrainData>(TerrainDataPath);
            if (data == null)
            {
                data = new TerrainData();
                EnsureFolder(TerrainDataPath);
                AssetDatabase.CreateAsset(data, TerrainDataPath);
            }

            data.heightmapResolution = HeightmapResolution;
            data.size = new Vector3(Size, MaxHeight, Size);
            data.alphamapResolution = AlphamapResolution;
            data.baseMapResolution = AlphamapResolution;
            data.terrainLayers = new[] { grass, dirt };

            var heights = new float[HeightmapResolution, HeightmapResolution];
            for (var row = 0; row < HeightmapResolution; row++)
            for (var column = 0; column < HeightmapResolution; column++)
            {
                var x = column / (HeightmapResolution - 1f) * Size - Size / 2f;
                var z = row / (HeightmapResolution - 1f) * Size - Size / 2f;
                heights[row, column] = Mathf.Clamp01((ClearingTerrain.HeightAt(x, z) + HeightBelowZero) / MaxHeight);
            }
            data.SetHeights(0, 0, heights);

            var paint = new float[AlphamapResolution, AlphamapResolution, 2];
            for (var row = 0; row < AlphamapResolution; row++)
            for (var column = 0; column < AlphamapResolution; column++)
            {
                var x = (column + 0.5f) / AlphamapResolution * Size - Size / 2f;
                var z = (row + 0.5f) / AlphamapResolution * Size - Size / 2f;
                var dirtAmount = ClearingTerrain.DirtAt(x, z);
                paint[row, column, 0] = 1f - dirtAmount;
                paint[row, column, 1] = dirtAmount;
            }
            data.SetAlphamaps(0, 0, paint);

            EditorUtility.SetDirty(data);
            return data;
        }

        static void BuildTerrain(TerrainData data)
        {
            var root = PrefabUtility.LoadPrefabContents(GroundPrefabPath);
            try
            {
                var ground = root.transform.Find("Chao");
                if (ground == null)
                {
                    ground = new GameObject("Chao", typeof(Terrain), typeof(TerrainCollider)).transform;
                    ground.SetParent(root.transform, false);
                    ground.SetAsFirstSibling();
                }

                ground.localPosition = new Vector3(-Size / 2f, -HeightBelowZero, -Size / 2f);
                ground.localRotation = Quaternion.identity;
                ground.localScale = Vector3.one;

                var terrain = ground.GetComponent<Terrain>();
                terrain.terrainData = data;
                terrain.materialTemplate = GraphicsSettings.defaultRenderPipeline.defaultTerrainMaterial;
                ground.GetComponent<TerrainCollider>().terrainData = data;

                FitBoundaryWalls(root.transform.Find("Limites"));

                PrefabUtility.SaveAsPrefabAsset(root, GroundPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static void FitBoundaryWalls(Transform walls)
        {
            foreach (Transform wall in walls)
            {
                var box = wall.GetComponent<BoxCollider>();
                var lowest = float.MaxValue;
                var highest = float.MinValue;
                for (var i = 0; i <= 8; i++)
                {
                    var point = wall.localPosition + wall.localRotation * Vector3.right * box.size.x * (i / 8f - 0.5f);
                    var ground = ClearingTerrain.HeightAt(point.x, point.z);
                    lowest = Mathf.Min(lowest, ground);
                    highest = Mathf.Max(highest, ground);
                }

                var bottom = lowest - WallDepth;
                var top = highest + WallHeight;
                var position = wall.localPosition;
                wall.localPosition = new Vector3(position.x, (bottom + top) / 2f, position.z);
                box.center = Vector3.zero;
                box.size = new Vector3(box.size.x, top - bottom, box.size.z);
            }
        }

        /// <summary>Rests the Vegetacao prefab's trees and rocks on the ground, keeping their spots.</summary>
        [MenuItem("Cabana/Assentar pinheiros e pedras no terreno")]
        public static void FitVegetation()
        {
            var root = PrefabUtility.LoadPrefabContents(VegetationPrefabPath);
            try
            {
                foreach (Transform tree in root.transform.Find("Pinheiros"))
                    SetHeight(tree, LowestGroundAround(tree.localPosition, TrunkRadius * tree.localScale.x) - TreeSink);
                foreach (Transform rock in root.transform.Find("Pedras"))
                    SetHeight(rock, LowestGroundAround(rock.localPosition, RockRadius * rock.localScale.x));

                PrefabUtility.SaveAsPrefabAsset(root, VegetationPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static void SetHeight(Transform target, float y)
        {
            var position = target.localPosition;
            target.localPosition = new Vector3(position.x, y, position.z);
        }

        static float LowestGroundAround(Vector3 center, float radius)
        {
            var lowest = ClearingTerrain.HeightAt(center.x, center.z);
            for (var i = 0; i < 8; i++)
            {
                var angle = i * Mathf.PI / 4f;
                lowest = Mathf.Min(lowest, ClearingTerrain.HeightAt(
                    center.x + Mathf.Cos(angle) * radius, center.z + Mathf.Sin(angle) * radius));
            }
            return lowest;
        }

        static TerrainLayer SaveLayer(string path, Texture2D texture)
        {
            var layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if (layer == null)
            {
                layer = new TerrainLayer();
                EnsureFolder(path);
                AssetDatabase.CreateAsset(layer, path);
            }

            layer.diffuseTexture = texture;
            layer.tileSize = new Vector2(LayerTileSize, LayerTileSize);
            layer.metallic = 0f;
            layer.smoothness = 0.1f;
            EditorUtility.SetDirty(layer);
            return layer;
        }

        /// <summary>A small seamless texture: the flat color with a faint mottling, in the low-poly style.</summary>
        static Texture2D SaveTexture(string path, Color color, int seed)
        {
            const int size = 64;
            var coarse = RandomGrid(8, seed);
            var fine = RandomGrid(16, seed + 1);
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var u = x / (float)size;
                var v = y / (float)size;
                var noise = 0.7f * SampleWrapped(coarse, u, v) + 0.3f * SampleWrapped(fine, u, v);
                var shade = 1f + (noise - 0.5f) * 0.16f;
                texture.SetPixel(x, y, color * shade);
            }

            EnsureFolder(path);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static float[,] RandomGrid(int cells, int seed)
        {
            var random = new System.Random(seed);
            var grid = new float[cells, cells];
            for (var y = 0; y < cells; y++)
            for (var x = 0; x < cells; x++)
                grid[x, y] = (float)random.NextDouble();
            return grid;
        }

        static float SampleWrapped(float[,] grid, float u, float v)
        {
            var cells = grid.GetLength(0);
            var gx = u * cells;
            var gy = v * cells;
            int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
            float tx = Mathf.SmoothStep(0f, 1f, gx - x0), ty = Mathf.SmoothStep(0f, 1f, gy - y0);
            float At(int x, int y) => grid[(x % cells + cells) % cells, (y % cells + cells) % cells];
            return Mathf.Lerp(Mathf.Lerp(At(x0, y0), At(x0 + 1, y0), tx),
                              Mathf.Lerp(At(x0, y0 + 1), At(x0 + 1, y0 + 1), tx), ty);
        }

        static void EnsureFolder(string assetPath)
        {
            var folder = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder))
                return;
            EnsureFolder(folder);
            AssetDatabase.CreateFolder(Path.GetDirectoryName(folder)?.Replace('\\', '/'), Path.GetFileName(folder));
        }
    }
}
