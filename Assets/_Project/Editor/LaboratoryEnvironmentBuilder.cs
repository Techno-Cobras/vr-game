using UnityEngine;
using static VrGame.Editor.GreenhouseEnvironmentBuilder;

namespace VrGame.Editor
{
    internal static class LaboratoryEnvironmentBuilder
    {
        internal static void Build(Transform parent)
        {
            var lab = new GameObject("Лабораторный стеллаж").transform;
            lab.SetParent(parent, false);
            lab.localPosition = new Vector3(2.04f, 0f, 2.13f);
            lab.localRotation = Quaternion.Euler(0f, 12f, 0f);

            var enamel = GetMaterial("LaboratoryEnamel", new Color(.80f, .89f, .87f));
            var metal = GetMaterial("LaboratoryMetal", new Color(.13f, .24f, .28f));
            var teal = GetMaterial("LaboratoryAccent", new Color(.21f, .64f, .65f));
            var cobalt = GetMaterial("LaboratoryCobalt", new Color(.16f, .47f, .68f));
            var amber = GetMaterial("LaboratoryAmber", new Color(.77f, .42f, .15f));
            var oxygen = GetMaterial("LaboratoryOxygen", new Color(.79f, .22f, .17f));

            Part(lab, "Тумба", PrimitiveType.Cube, new Vector3(0f, .48f, 0f), new Vector3(1.11f, .76f, .49f), enamel);
            Part(lab, "Цоколь", PrimitiveType.Cube, new Vector3(0f, .06f, 0f), new Vector3(1.03f, .12f, .43f), metal);
            Part(lab, "Столешница", PrimitiveType.Cube, new Vector3(0f, .89f, 0f), new Vector3(1.22f, .065f, .58f), metal);
            Part(lab, "Полоса вдоль столешницы", PrimitiveType.Cube, new Vector3(0f, .89f, -.295f), new Vector3(1.20f, .026f, .015f), teal);
            for (var index = 0; index < 3; index++)
            {
                var drawer = new Vector3(0f, .25f + index * .22f, -.25f);
                Part(lab, "Панель ящика", PrimitiveType.Cube, drawer, new Vector3(1.03f, .19f, .026f), index == 2 ? teal : enamel);
                Part(lab, "Ручка ящика", PrimitiveType.Cube, drawer - Vector3.forward * .026f, new Vector3(.25f, .022f, .032f), metal);
            }

            var conical = BuildVessel("LabConicalFlask", new[]
            {
                new Vector2(0f, 0f), new Vector2(.090f, 0f), new Vector2(.095f, .017f),
                new Vector2(.045f, .126f), new Vector2(.034f, .156f), new Vector2(.034f, .198f),
                new Vector2(.040f, .198f), new Vector2(.040f, .213f), new Vector2(.028f, .213f),
                new Vector2(.028f, .163f), new Vector2(.060f, .072f), new Vector2(0f, .072f)
            });
            var vial = BuildVessel("LabVial", new[]
            {
                new Vector2(0f, 0f), new Vector2(.031f, 0f), new Vector2(.037f, .009f),
                new Vector2(.037f, .127f), new Vector2(.030f, .144f), new Vector2(.025f, .148f),
                new Vector2(.025f, .171f), new Vector2(.030f, .171f), new Vector2(.030f, .183f),
                new Vector2(.019f, .183f), new Vector2(.019f, .149f), new Vector2(0f, .149f)
            });
            MeshObject(lab, "Коническая колба", conical, cobalt, new Vector3(-.44f, .923f, -.07f), Vector3.one);
            MeshObject(lab, "Коническая колба малая", conical, teal, new Vector3(-.29f, .923f, .115f), Vector3.one * .72f);

            Part(lab, "Основание штатива", PrimitiveType.Cube, new Vector3(-.05f, .945f, .055f), new Vector3(.31f, .045f, .185f), enamel);
            Part(lab, "Планка штатива", PrimitiveType.Cube, new Vector3(-.05f, 1.06f, .055f), new Vector3(.29f, .021f, .125f), enamel);
            foreach (var side in new[] { -1f, 1f })
                Part(lab, "Стойка штатива", PrimitiveType.Cube, new Vector3(-.05f + side * .14f, 1f, .055f), new Vector3(.025f, .12f, .122f), metal);
            for (var index = 0; index < 3; index++)
            {
                var position = new Vector3(-.14f + index * .091f, .966f, .052f);
                MeshObject(lab, "Флакон в штативе", vial, index == 1 ? amber : cobalt, position, Vector3.one);
            }

            CreateWaterModel(lab, enamel, metal, oxygen);
        }

        private static void CreateWaterModel(Transform lab, Material enamel, Material metal, Material oxygen)
        {
            var center = new Vector3(.36f, 1.185f, .04f);
            Part(lab, "Подставка макета", PrimitiveType.Cylinder, new Vector3(.36f, .94f, .06f), new Vector3(.23f, .017f, .20f), metal);
            Part(lab, "Стойка макета", PrimitiveType.Cylinder, new Vector3(.36f, 1.055f, .06f), new Vector3(.025f, .1f, .025f), metal);
            foreach (var side in new[] { -1f, 1f })
            {
                var hydrogen = center + new Vector3(side * .128f, .105f, -.025f);
                var bond = hydrogen - center;
                Part(lab, "Связь O–H", PrimitiveType.Cylinder, center + bond * .5f,
                    new Vector3(.026f, bond.magnitude / 2f, .026f), enamel, Quaternion.FromToRotation(Vector3.up, bond));
                Part(lab, "Водород", PrimitiveType.Sphere, hydrogen, Vector3.one * .082f, enamel);
            }
            Part(lab, "Кислород", PrimitiveType.Sphere, center, Vector3.one * .128f, oxygen);
        }

        private static Mesh BuildVessel(string name, Vector2[] profile)
        {
            const int segments = 20;
            var vertices = new Vector3[segments * profile.Length];
            var triangles = new int[(profile.Length - 1) * segments * 6];
            var triangle = 0;
            for (var ring = 0; ring < profile.Length; ring++)
            for (var segment = 0; segment < segments; segment++)
            {
                var angle = segment * (2f * Mathf.PI / segments);
                var current = ring * segments + segment;
                vertices[current] = new Vector3(Mathf.Cos(angle) * profile[ring].x,
                    profile[ring].y, Mathf.Sin(angle) * profile[ring].x);
                if (ring == profile.Length - 1)
                    continue;

                var next = ring * segments + (segment + 1) % segments;
                triangles[triangle++] = current;
                triangles[triangle++] = current + segments;
                triangles[triangle++] = next;
                triangles[triangle++] = next;
                triangles[triangle++] = current + segments;
                triangles[triangle++] = next + segments;
            }
            var mesh = new Mesh { vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return SaveMesh(name, mesh);
        }

        private static void Part(Transform parent, string name, PrimitiveType shape, Vector3 position,
            Vector3 scale, Material material, Quaternion? rotation = null)
        {
            CreateDecorPrimitive(parent, name, shape, position, scale, material, rotation);
        }
    }
}
