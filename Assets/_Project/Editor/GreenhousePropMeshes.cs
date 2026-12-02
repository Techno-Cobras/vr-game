using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VrGame.Editor
{
    internal static class GreenhousePropMeshes
    {
        private const string PrefabFolder = "Assets/_Project/SeedStorage/Prefabs";
        private const string MeshFolder = PrefabFolder + "/Meshes";

        internal static void Attach(GameObject target, Mesh mesh, params Material[] materials)
        {
            target.AddComponent<MeshFilter>().sharedMesh = mesh;
            target.AddComponent<MeshRenderer>().sharedMaterials = materials;
        }

        internal static Mesh BuildHerb(string assetName, bool mint, float maturity)
        {
            var geometry = new Geometry(3);
            var stalks = maturity < .5f ? 1 : maturity < .8f ? 2 : mint ? 5 : 4;
            var baseHeight = Mathf.Lerp(.17f, mint ? .57f : .45f, maturity);
            var tiers = maturity < .5f ? 2 : maturity < .8f ? 3 : 4;

            for (var stalk = 0; stalk < stalks; stalk++)
            {
                var heading = stalk * 137.5f + (mint ? 21f : 5f);
                var radial = Direction(heading);
                var lean = stalk == 0 ? .026f : (mint ? .052f : .103f) * maturity;
                var height = stalk == 0 ? baseHeight : baseHeight * (.69f + .07f * stalk);
                var root = stalk == 0 ? Vector3.zero : radial * .014f;
                Vector3 At(float t) => root + Vector3.up * (height * t) + radial * (lean * t * t);

                geometry.Tube(new[] { At(0f), At(.27f), At(.56f), At(.8f), At(1f) },
                    new[] { .008f, .007f, .0057f, .0043f, .002f }, 7, 0);

                for (var tier = 0; tier < tiers; tier++)
                {
                    var t = Mathf.Lerp(stalk == 0 ? .34f : .45f, .93f, (float)tier / (tiers - 1));
                    var node = At(t);
                    var azimuth = heading + 90f * tier + 12f * Mathf.Sin(stalk * 2f + tier);
                    for (var side = 0; side < 2; side++)
                    {
                        var outward = Direction(azimuth + side * 180f);
                        var leafLength = (mint ? .118f : .172f) * Mathf.Lerp(.54f, 1f, maturity) *
                                         Mathf.Lerp(1f, .55f, (float)tier / (tiers - 1)) * (side == 0 ? .94f : 1f);
                        var petioleEnd = node + outward * leafLength * .19f + Vector3.up * .01f;
                        geometry.Tube(new[] { node, petioleEnd }, new[] { .0035f, .0019f }, 5, 0);
                        geometry.Leaf(petioleEnd, outward, leafLength, leafLength * (mint ? .56f : .72f),
                            mint, side == (tier + stalk) % 2 ? 1 : 2);
                    }
                }
            }

            var mesh = geometry.ToMesh(assetName);
            // Stages attach at the soil surface using the first Renderer bounds.
            var vertices = mesh.vertices;
            var minY = mesh.bounds.min.y;
            for (var i = 0; i < vertices.Length; i++)
                vertices[i].y -= minY;
            mesh.vertices = vertices;
            mesh.RecalculateBounds();
            return Save(mesh);
        }

        internal static Mesh BuildWateringBody()
        {
            var geometry = new Geometry(1);
            // Turned vessel with a rolled foot, rounded shoulder, and an inset fill opening.
            var profile = new[]
            {
                new Vector2(0f, -.140f), new Vector2(.093f, -.140f), new Vector2(.109f, -.130f),
                new Vector2(.110f, -.117f), new Vector2(.130f, -.092f), new Vector2(.137f, -.062f),
                new Vector2(.140f, .037f), new Vector2(.130f, .076f), new Vector2(.105f, .103f),
                new Vector2(.077f, .118f), new Vector2(.071f, .142f), new Vector2(.066f, .152f),
                new Vector2(.057f, .151f), new Vector2(.052f, .143f), new Vector2(.046f, .110f),
                new Vector2(.038f, .084f), new Vector2(0f, .077f)
            };
            geometry.Revolve(profile, .87f, 24, 0);
            return Save(geometry.ToMesh("WateringCanVessel"));
        }

        internal static Mesh BuildWateringFittings()
        {
            var geometry = new Geometry(3);
            var handle = new[]
            {
                new Vector3(0f, -.065f, -.107f), new Vector3(0f, -.057f, -.169f),
                new Vector3(0f, -.025f, -.197f), new Vector3(0f, .032f, -.208f),
                new Vector3(0f, .094f, -.205f), new Vector3(0f, .141f, -.188f),
                new Vector3(0f, .169f, -.153f), new Vector3(0f, .173f, -.112f),
                new Vector3(0f, .157f, -.077f), new Vector3(0f, .124f, -.062f)
            };
            geometry.Tube(handle, new[] { .020f, .018f, .016f, .015f, .015f, .015f, .015f, .015f, .017f, .020f }, 9, 0);
            geometry.Tube(new[]
            {
                new Vector3(0f, -.069f, .101f), new Vector3(0f, -.055f, .142f),
                new Vector3(0f, -.026f, .190f), new Vector3(0f, .014f, .235f),
                new Vector3(0f, .051f, .282f), new Vector3(0f, .072f, .323f),
                new Vector3(0f, .080f, .356f)
            }, new[] { .035f, .028f, .021f, .017f, .014f, .013f, .013f }, 12, 0);

            // The face terminates at the particle emitter (+Z .39, Y .08).
            geometry.Tube(new[]
            {
                new Vector3(0f,.08f,.341f), new Vector3(0f,.08f,.355f),
                new Vector3(0f,.08f,.374f), new Vector3(0f,.08f,.388f),
                new Vector3(0f,.08f,.389f)
            }, new[] { .021f, .031f, .049f, .050f, 0f }, 20, 1);
            for (var ring = 0; ring < 3; ring++)
            {
                var count = ring == 0 ? 1 : ring * 7;
                for (var i = 0; i < count; i++)
                {
                    var angle = (i / (float)count + ring * .039f) * 2f * Mathf.PI;
                    var distance = ring * .0145f;
                    var point = new Vector3(Mathf.Cos(angle) * distance, .08f + Mathf.Sin(angle) * distance, .3895f);
                    geometry.Tube(new[] { point, point + Vector3.forward * .0005f, point + Vector3.forward * .001f },
                        new[] { .0022f, .0022f, 0f }, 5, 2);
                }
            }

            return Save(geometry.ToMesh("WateringCanFittings"));
        }

        private static Vector3 Direction(float degrees)
        {
            var angle = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        private static Mesh Save(Mesh mesh)
        {
            if (!AssetDatabase.IsValidFolder(MeshFolder))
                AssetDatabase.CreateFolder(PrefabFolder, "Meshes");
            var path = $"{MeshFolder}/{mesh.name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }

            EditorUtility.CopySerialized(mesh, existing);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
            return existing;
        }

        private sealed class Geometry
        {
            private readonly List<Vector3> vertices = new();
            private readonly List<int>[] triangles;

            internal Geometry(int materialCount)
            {
                triangles = new List<int>[materialCount];
                for (var i = 0; i < materialCount; i++)
                    triangles[i] = new List<int>();
            }

            internal void Tube(Vector3[] path, float[] radius, int sides, int material)
            {
                var start = vertices.Count;
                // Choose one cross-section axis for the whole curve to avoid twisting.
                var reference = (path[^1] - path[0]).normalized;
                var auxiliary = Mathf.Abs(Vector3.Dot(reference, Vector3.up)) < .8f ? Vector3.up : Vector3.right;
                for (var ring = 0; ring < path.Length; ring++)
                {
                    var direction = (path[Mathf.Min(path.Length - 1, ring + 1)] - path[Mathf.Max(0, ring - 1)]).normalized;
                    // These tubes run in the YZ plane (or are nearly straight), so the
                    // fallback axis is also stable for steep can handles.
                    var right = Vector3.Cross(auxiliary, direction).normalized;
                    if (right.sqrMagnitude < .01f)
                        right = Vector3.Cross(Vector3.right, direction).normalized;
                    var up = Vector3.Cross(direction, right);
                    for (var i = 0; i < sides; i++)
                    {
                        var angle = 2f * Mathf.PI * i / sides;
                        vertices.Add(path[ring] + (right * Mathf.Cos(angle) + up * Mathf.Sin(angle)) * radius[ring]);
                    }
                }
                JoinRings(start, path.Length, sides, material);
            }

            internal void Revolve(Vector2[] profile, float depthScale, int sides, int material)
            {
                var start = vertices.Count;
                foreach (var point in profile)
                {
                    for (var i = 0; i < sides; i++)
                    {
                        var angle = 2f * Mathf.PI * i / sides;
                        vertices.Add(new Vector3(point.x * Mathf.Cos(angle), point.y, -point.x * depthScale * Mathf.Sin(angle)));
                    }
                }
                JoinRings(start, profile.Length, sides, material);
            }

            internal void Leaf(Vector3 origin, Vector3 direction, float length, float width, bool mint, int material)
            {
                const int rows = 12;
                const int columns = 5;
                var side = Vector3.Cross(Vector3.up, direction);
                for (var face = 0; face < 2; face++)
                {
                    var start = vertices.Count;
                    for (var row = 0; row <= rows; row++)
                    {
                        var t = row / (float)rows;
                        var silhouette = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * t)), mint ? .90f : .73f);
                        silhouette *= mint ? (row % 2 == 0 ? 1f : .80f) : 1f;
                        var halfWidth = Mathf.Max(.0005f, width * .5f * silhouette);
                        for (var column = 0; column < columns; column++)
                        {
                            var across = column * .5f - 1f;
                            var arch = Mathf.Sin(t * Mathf.PI) * .17f - t * t * (mint ? .12f : .23f);
                            var rib = .1f * silhouette * (1f - across * across);
                            var twist = across * t * .065f;
                            var thickness = (face == 0 ? 1f : -1f) * .004f * silhouette * (1f - Mathf.Abs(across));
                            vertices.Add(origin + direction * (length * t) + side * (halfWidth * across) +
                                         Vector3.up * (length * (arch + rib + twist + thickness)));
                        }
                    }
                    for (var row = 0; row < rows; row++)
                    for (var column = 0; column < columns - 1; column++)
                    {
                        var first = start + row * columns + column;
                        var faceMaterial = face == 0 && column == 2 ? (material == 1 ? 2 : 1) : material;
                        if (face == 0)
                            Quad(first, first + columns, first + columns + 1, first + 1, faceMaterial);
                        else
                            Quad(first, first + 1, first + columns + 1, first + columns, faceMaterial);
                    }
                }
            }

            private void JoinRings(int start, int ringCount, int sides, int material)
            {
                for (var ring = 0; ring < ringCount - 1; ring++)
                for (var i = 0; i < sides; i++)
                {
                    var current = start + ring * sides;
                    var next = (i + 1) % sides;
                    Quad(current + i, current + next, current + sides + next, current + sides + i, material);
                }
            }

            private void Quad(int a, int b, int c, int d, int material)
            {
                triangles[material].Add(a);
                triangles[material].Add(b);
                triangles[material].Add(c);
                triangles[material].Add(a);
                triangles[material].Add(c);
                triangles[material].Add(d);
            }

            internal Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name, subMeshCount = triangles.Length };
                mesh.SetVertices(vertices);
                for (var i = 0; i < triangles.Length; i++)
                    mesh.SetTriangles(triangles[i], i, false);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
