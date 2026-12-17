using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeadsUp.EditorTools
{
    /// <summary>
    /// Merges static primitive geometry into one mesh per material, without changing how it looks:
    /// same geometry, same materials, same shadow settings. Colliders and scripted objects stay where they are.
    /// Transparent renderers are left alone (merging them would change their sort order).
    /// </summary>
    public static class MeshMerger
    {
        public const string MeshDir = "Assets/_Project/Art/Meshes";

        public static void ClearMeshAssets()
        {
            if (AssetDatabase.IsValidFolder(MeshDir)) AssetDatabase.DeleteAsset(MeshDir);
            AssetDatabase.CreateFolder("Assets/_Project/Art", "Meshes");
        }

        /// <summary>Merge every eligible MeshRenderer under <paramref name="root"/> into children of root, one per material.</summary>
        public static int Merge(Transform root, string name, System.Func<Renderer, bool> skip = null)
        {
            var groups = new Dictionary<(Material mat, ShadowCastingMode cast, bool receive), List<MeshRenderer>>();
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (skip != null && skip(r)) continue;
                if (!r.gameObject.activeInHierarchy || !r.enabled) continue;
                var mf = r.GetComponent<MeshFilter>();
                if (!mf || !mf.sharedMesh || r.sharedMaterials.Length != 1) continue;
                var mat = r.sharedMaterial;
                if (!mat || mat.renderQueue >= (int)RenderQueue.AlphaTest + 50) continue;   // keep transparents separate
                var key = (mat, r.shadowCastingMode, r.receiveShadows);
                if (!groups.TryGetValue(key, out var list)) groups[key] = list = new List<MeshRenderer>();
                list.Add(r);
            }

            var toLocal = root.worldToLocalMatrix;
            int n = 0;
            foreach (var kv in groups)
            {
                if (kv.Value.Count < 2) continue;   // a material used once gains nothing: leave it as it was
                var parts = new CombineInstance[kv.Value.Count];
                for (int i = 0; i < parts.Length; i++)
                {
                    var r = kv.Value[i];
                    parts[i] = new CombineInstance { mesh = r.GetComponent<MeshFilter>().sharedMesh, transform = toLocal * r.transform.localToWorldMatrix };
                }
                var mesh = new Mesh { name = $"{name}_{kv.Key.mat.name}", indexFormat = IndexFormat.UInt32 };
                mesh.CombineMeshes(parts, true, true);
                mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh, $"{MeshDir}/{name}_{n}_{kv.Key.mat.name}.asset");

                var go = new GameObject($"Merged_{kv.Key.mat.name}");
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = kv.Key.mat;
                mr.shadowCastingMode = kv.Key.cast;
                mr.receiveShadows = kv.Key.receive;
                n++;

                // Strip the merged renderers; keep any GameObject that still does something (collider, script, children).
                foreach (var r in kv.Value)
                {
                    var g = r.gameObject;
                    Object.DestroyImmediate(r.GetComponent<MeshFilter>());
                    Object.DestroyImmediate(r);
                    if (g.transform.childCount == 0 && g.GetComponents<Component>().Length == 1) Object.DestroyImmediate(g);
                }
            }
            return n;
        }

        /// <summary>
        /// Regroups the scrolling street into fixed-length chunks along Z (each chunk wraps as a unit),
        /// then merges each chunk per material.
        /// </summary>
        public static void ChunkAndMergeStreet(Transform moving, float loopLength, float chunkLength)
        {
            int count = Mathf.CeilToInt(loopLength / chunkLength);
            var chunks = new Transform[count];
            float start = -loopLength * 0.5f;
            for (int i = 0; i < count; i++)
            {
                chunks[i] = new GameObject($"Chunk{i}").transform;
                chunks[i].SetParent(moving, false);
                chunks[i].localPosition = new Vector3(0f, 0f, start + (i + 0.5f) * chunkLength);
            }
            var items = new List<Transform>();
            foreach (Transform c in moving) if (!c.name.StartsWith("Chunk")) items.Add(c);
            foreach (var t in items)
            {
                int i = Mathf.Clamp(Mathf.FloorToInt((t.localPosition.z - start) / chunkLength), 0, count - 1);
                t.SetParent(chunks[i], true);
            }
            for (int i = 0; i < count; i++) Merge(chunks[i], $"Street{i}");
        }
    }
}
