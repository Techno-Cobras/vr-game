using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace VrGame.Editor
{
    internal static class GreenhouseEnvironmentBuilder
    {
        private const string VisualRoot = "Assets/_Project/Visuals";
        private const string MaterialRoot = VisualRoot + "/Materials";
        private const string MeshRoot = VisualRoot + "/Meshes";
        private const float HalfWidth = 4.4f;
        private const float Front = -4.25f;
        private const float Back = 5.85f;
        private const float Eaves = 3.2f;
        private const float Ridge = 4.55f;

        public static void Build()
        {
            EnsureFolder(MaterialRoot);

            var environment = new GameObject("EnvironmentRoot");
            var frame = GetMaterial("GreenhouseFrame", new Color(.16f, .32f, .26f));
            var rail = GetMaterial("GreenhouseRailWood", new Color(.49f, .33f, .20f));
            var plaster = GetMaterial("GreenhousePlaster", new Color(.77f, .72f, .55f));
            var slate = GetMaterial("Slate", new Color(.075f, .11f, .12f));
            var sage = GetMaterial("Sage", new Color(.31f, .47f, .30f));
            var deepGreen = GetMaterial("DeepGreen", new Color(.08f, .27f, .17f));
            var brass = GetMaterial("Brass", new Color(.68f, .48f, .16f));
            var soil = GetMaterial("GreenhouseSoil", new Color(.24f, .15f, .095f));
            var clay = GetMaterial("GreenhouseClay", new Color(.69f, .34f, .22f));
            var foliageDark = FoliageMaterial("GreenhouseLeafDark", new Color(.19f, .39f, .18f));
            var foliageLight = FoliageMaterial("GreenhouseLeafLight", new Color(.42f, .61f, .29f));

            CreateLight(environment.transform);
            CreateRoom(environment.transform, frame, rail, plaster);
            CreateZones(environment.transform, sage, brass, slate);
            var foliage = CreateBotanicalMesh();
            var pot = CreatePotMesh();
            CreatePlantNursery(environment.transform, rail, frame, soil, clay, foliageDark, foliageLight, foliage, pot);
            CreateGarden(environment.transform, foliage, foliageDark, foliageLight, soil);
            CreateFixtures(environment.transform, frame, rail, brass);
            LaboratoryEnvironmentBuilder.Build(environment.transform);
            CreateTrainingBottle(environment.transform, deepGreen, brass);
        }

        internal static Material GetMaterial(string name, Color color)
        {
            EnsureFolder(MaterialRoot);
            var path = $"{MaterialRoot}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    throw new InvalidOperationException("URP Lit shader не найден.");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", .18f);
            EditorUtility.SetDirty(material);
            return material;
        }

        internal static GameObject CreateDecorPrimitive(
            Transform parent,
            string name,
            PrimitiveType type,
            Vector3 position,
            Vector3 scale,
            Material material,
            Quaternion? rotation = null,
            bool keepCollider = false)
        {
            var gameObject = GameObject.CreatePrimitive(type);
            gameObject.name = name;
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = position;
            gameObject.transform.localRotation = rotation ?? Quaternion.identity;
            gameObject.transform.localScale = scale;
            gameObject.GetComponent<Renderer>().sharedMaterial = material;
            gameObject.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            if (!keepCollider)
                UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Collider>());
            GameObjectUtility.SetStaticEditorFlags(gameObject, StaticEditorFlags.BatchingStatic);
            return gameObject;
        }

        private static void CreateLight(Transform parent)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.51f, .61f, .66f);
            RenderSettings.ambientEquatorColor = new Color(.43f, .48f, .37f);
            RenderSettings.ambientGroundColor = new Color(.35f, .28f, .19f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.67f, .77f, .72f);
            RenderSettings.fogStartDistance = 11f;
            RenderSettings.fogEndDistance = 34f;
            var lightObject = new GameObject("Тёплый солнечный свет");
            lightObject.transform.SetParent(parent, false);
            lightObject.transform.rotation = Quaternion.Euler(47f, -34f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            light.color = new Color(1f, .91f, .77f);
            light.shadows = LightShadows.Soft;
            RenderSettings.sun = light;
        }

        private static void CreateRoom(Transform parent, Material frame, Material rail, Material plaster)
        {
            var center = (Back + Front) * .5f;
            var depth = Back - Front;
            var mortar = GetMaterial("GreenhouseMortar", new Color(.35f, .32f, .27f));
            Box(parent, "Пол теплицы", new Vector3(0f, -.08f, center), new Vector3(9f, .16f, depth + .2f), mortar, true);
            CreatePaving(parent);
            foreach (var x in new[] { -HalfWidth, HalfWidth })
            {
                Box(parent, "Боковой цоколь", new Vector3(x, .37f, center), new Vector3(.17f, .74f, depth), plaster, true);
                foreach (var y in new[] { .77f, 1.85f, Eaves })
                    Box(parent, "Горизонталь остекления", new Vector3(x, y, center), new Vector3(.15f, .075f, depth), frame);
            }
            Box(parent, "Задний цоколь", new Vector3(0f, .37f, Back), new Vector3(HalfWidth * 2f, .74f, .17f), plaster, true);
            foreach (var y in new[] { .77f, 1.85f, Eaves })
                Box(parent, "Горизонталь задней стены", new Vector3(0f, y, Back), new Vector3(HalfWidth * 2f, .075f, .15f), frame);
            for (var bay = 0; bay <= 6; bay++)
            {
                var z = Mathf.Lerp(Front, Back, bay / 6f);
                foreach (var x in new[] { -HalfWidth, HalfWidth })
                {
                    Box(parent, "Опора оранжереи", new Vector3(x, Eaves / 2f, z), new Vector3(.16f, Eaves, .16f), frame);
                    Beam(parent, "Кровельное стропило", new Vector3(x, Eaves, z), new Vector3(0f, Ridge, z),
                        bay % 2 == 0 ? .14f : .07f, bay % 2 == 0 ? rail : frame, bay % 2 == 0);
                }
                if (bay % 2 == 0)
                    Beam(parent, "Стяжка фермы", new Vector3(-HalfWidth, Eaves, z), new Vector3(HalfWidth, Eaves, z), .115f, rail);
            }

            for (var bay = 1; bay <= 5; bay++)
            {
                var x = Mathf.Lerp(-HalfWidth, HalfWidth, bay / 6f);
                Box(parent, "Муллион задней стены", new Vector3(x, (Eaves + .74f) * .5f, Back),
                    new Vector3(.07f, Eaves - .74f, .10f), frame);
            }
            foreach (var fraction in new[] { -.75f, -.50f, -.25f, 0f, .25f, .50f, .75f })
                Box(parent, "Продольная линия кровли", new Vector3(fraction * HalfWidth, Mathf.Lerp(Ridge, Eaves, Mathf.Abs(fraction)), center),
                    new Vector3(.065f, .065f, depth), frame);

            foreach (var side in new[] { -1f, 1f })
            {
                var x = side * 2.72f;
                Box(parent, "Цоколь у входа", new Vector3(x, .36f, Front), new Vector3(3.36f, .72f, .16f), plaster, true);
                Box(parent, "Входная стойка", new Vector3(side * 1.04f, 1.4f, Front), new Vector3(.17f, 2.8f, .17f), frame);
                Box(parent, "Подоконник у входа", new Vector3(x, .77f, Front), new Vector3(3.36f, .10f, .22f), rail);
            }
            Box(parent, "Перемычка над дверью", new Vector3(0f, 2.78f, Front), new Vector3(2.2f, .16f, .17f), frame);
        }

        private static GameObject Box(Transform parent, string name, Vector3 position, Vector3 size, Material material, bool collider = false) =>
            CreateDecorPrimitive(parent, name, PrimitiveType.Cube, position, size, material, keepCollider: collider);

        private static void Beam(Transform parent, string name, Vector3 start, Vector3 end, float width, Material material, bool castShadow = false)
        {
            var direction = end - start;
            var beam = CreateDecorPrimitive(parent, name, PrimitiveType.Cube, (start + end) / 2f,
                new Vector3(width, width, direction.magnitude + width * .4f), material, Quaternion.FromToRotation(Vector3.forward, direction.normalized));
            if (castShadow)
                beam.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
        }

        private static void CreatePaving(Transform parent)
        {
            var cool = GetMaterial("GreenhousePaver", new Color(.67f, .65f, .54f));
            var warm = GetMaterial("GreenhousePaverWarm", new Color(.73f, .66f, .52f));
            var sections = new[] { new List<CombineInstance>(), new List<CombineInstance>() };
            const int columns = 10;
            const int rows = 12;
            var cellWidth = 8.78f / columns;
            var cellDepth = (Back - Front) / rows;
            var source = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var cube = source.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(source);
            for (var row = 0; row < rows; row++)
            for (var column = 0; column < columns; column++)
            {
                var variant = (row * 17 + column * 11 + row * column) % 7 < 3 ? 1 : 0;
                sections[variant].Add(new CombineInstance
                {
                    mesh = cube,
                    transform = Matrix4x4.TRS(new Vector3(-4.39f + cellWidth * (column + .5f), -.008f, Front + cellDepth * (row + .5f)),
                        Quaternion.identity, new Vector3(cellWidth - .014f, .024f, cellDepth - .014f))
                });
            }
            for (var variant = 0; variant < sections.Length; variant++)
            {
                var mesh = new Mesh();
                mesh.CombineMeshes(sections[variant].ToArray());
                MeshObject(parent, "Каменные плиты", SaveMesh("Paving" + variant, mesh), variant == 0 ? cool : warm, Vector3.zero, Vector3.one);
            }
        }

        private static void CreateZones(Transform parent, Material sage, Material brass, Material slate)
        {
            CreateZone(parent, "Зона выращивания", "ВЫРАЩИВАНИЕ", new Vector3(-1.45f, .008f, .75f), new Vector3(1.92f, .01f, 2.88f), sage, new Vector3(-2.01f, 2.12f, 3.42f), slate);
            var laboratory = GetMaterial("LaboratoryAccent", new Color(.21f, .64f, .65f));
            CreateZone(parent, "Зона изготовления", "ЛАБОРАТОРИЯ", new Vector3(1.45f, .008f, .20f), new Vector3(1.92f, .01f, 2.65f), laboratory, new Vector3(2.01f, 2.12f, 3.42f), slate);
            CreateZone(parent, "Зона доставки", "ДОСТАВКА", new Vector3(0f, .008f, 2.62f), new Vector3(1.1f, .01f, .74f), brass, new Vector3(0f, 1.15f, 3.42f), slate);
        }

        private static void CreateZone(Transform parent, string name, string label, Vector3 position, Vector3 scale, Material zoneMaterial, Vector3 signPosition, Material panel)
        {
            var zone = new GameObject(name).transform;
            zone.SetParent(parent, false);
            zone.localPosition = position;
            foreach (var side in new[] { -1f, 1f })
            {
                Box(zone, "Боковая инкрустация", Vector3.right * (side * scale.x * .5f),
                    new Vector3(.045f, scale.y, scale.z), zoneMaterial);
                Box(zone, "Торцевая инкрустация", Vector3.forward * (side * scale.z * .5f),
                    new Vector3(scale.x + .045f, scale.y, .045f), zoneMaterial);
            }
            CreateSign(parent, $"Вывеска {name}", label, signPosition, panel);
        }

        private static void CreateSign(Transform parent, string name, string label, Vector3 position, Material panelMaterial)
        {
            var canvasObject = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(parent, false);
            canvasObject.transform.localPosition = position;
            canvasObject.transform.localRotation = Quaternion.identity;
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var rect = canvasObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(500f, 100f);
            rect.localScale = Vector3.one * .0014f;

            var background = new GameObject("Фон", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            background.transform.SetParent(canvasObject.transform, false);
            var backgroundRect = background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;
            background.GetComponent<Image>().color = panelMaterial.color;

            var textObject = new GameObject("Название", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(background.transform, false);
            var textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            var text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = label;
            text.fontSize = 32;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(.96f, .91f, .75f);
        }

        private static void CreatePlantNursery(Transform parent, Material rail, Material frame, Material soil, Material clay,
            Material dark, Material light, Mesh foliage, Mesh pot)
        {
            var boxes = GetMaterial("GreenhousePlantBox", new Color(.40f, .28f, .17f));
            foreach (var side in new[] { -1f, 1f })
            {
                var x = side * 3.38f;
                var z = 2.36f;
                foreach (var dx in new[] { -.38f, .38f })
                foreach (var dz in new[] { -1.26f, 1.26f })
                    Box(parent, "Ножка приподнятой грядки", new Vector3(x + dx, .32f, z + dz), new Vector3(.09f, .64f, .10f), frame);
                Box(parent, "Ящик приподнятой грядки", new Vector3(x, .72f, z), new Vector3(1f, .31f, 3.0f), boxes);
                Box(parent, "Земля в грядке", new Vector3(x, .88f, z), new Vector3(.84f, .045f, 2.82f), soil);
                foreach (var dx in new[] { -.47f, .47f })
                    Box(parent, "Кромка длинной стороны", new Vector3(x + dx, .89f, z), new Vector3(.09f, .07f, 3.03f), rail);
                foreach (var dz in new[] { -1.46f, 1.46f })
                    Box(parent, "Кромка торца", new Vector3(x, .89f, z + dz), new Vector3(1.04f, .07f, .09f), rail);
                for (var index = 0; index < 8; index++)
                {
                    var position = new Vector3(x + (index % 2 == 0 ? -.21f : .21f), .905f, z - 1.08f + index * .30f);
                    var scale = .65f + (index * 17 % 7) * .075f;
                    MeshObject(parent, "Пряные травы в грядке", foliage, index % 3 == 0 ? light : dark, position,
                        new Vector3(scale, scale * (index % 2 == 0 ? 1f : .8f), scale), index * 137f);
                }

                var shelfCenter = new Vector3(side * 2.12f, 0f, 4.77f);
                foreach (var dx in new[] { -.74f, .74f })
                foreach (var dz in new[] { -.26f, .26f })
                    Box(parent, "Стойка стеллажа", shelfCenter + new Vector3(dx, .87f, dz), new Vector3(.09f, 1.74f, .09f), frame);
                foreach (var shelfHeight in new[] { .27f, .88f, 1.49f })
                {
                    Box(parent, "Доска стеллажа", shelfCenter + Vector3.up * shelfHeight, new Vector3(1.64f, .068f, .67f), rail);
                    for (var index = 0; index < 3; index++)
                    {
                        var position = shelfCenter + new Vector3((index - 1) * .48f, shelfHeight + .034f, -.04f);
                        var scale = .78f + index * .12f;
                        MeshObject(parent, "Терракотовая плошка", pot, clay, position, Vector3.one * scale);
                        CreateDecorPrimitive(parent, "Почва в плошке", PrimitiveType.Cylinder, position + Vector3.up * (.125f * scale),
                            new Vector3(.216f, .008f, .216f) * scale, soil);
                        MeshObject(parent, "Трава на стеллаже", foliage, index % 2 == 0 ? light : dark,
                            position + Vector3.up * (.125f * scale), Vector3.one * (.443f * scale), index * 113f + shelfHeight * 40f);
                    }
                }
            }
        }

        private static void CreateGarden(Transform parent, Mesh foliage, Material dark, Material light, Material soil)
        {
            var grass = GetMaterial("GreenhouseGardenGround", new Color(.38f, .45f, .25f));
            var distant = FoliageMaterial("GreenhouseGardenDistant", new Color(.33f, .49f, .38f));
            Box(parent, "Сад вокруг теплицы", new Vector3(0f, -.27f, 4f), new Vector3(39f, .30f, 35f), grass, true);
            for (var index = 0; index < 10; index++)
            {
                var x = (index - 4.5f) * 1.36f;
                var z = Back + 1.1f + (index * 7 % 4) * .29f;
                MeshObject(parent, "Низкая зелень за стеной", foliage, index % 2 == 0 ? dark : light,
                    new Vector3(x, -.12f, z), new Vector3(2.25f, 2.55f, 2.25f), 91f * index);
                var tree = new Vector3(x * 1.75f + .3f, 0f, z + 4f + index % 3);
                var height = 3.25f + index % 4 * .42f;
                CreateDecorPrimitive(parent, "Ствол в саду", PrimitiveType.Cylinder, tree + Vector3.up * (height * .38f),
                    new Vector3(.28f, height * .38f, .28f), soil);
                MeshObject(parent, "Крона сада", foliage, distant, tree + Vector3.up * (height * .54f),
                    new Vector3(5.3f, height * 3.6f, 4.8f), 87f * index);
            }
            foreach (var side in new[] { -1f, 1f })
            for (var index = 0; index < 4; index++)
                MeshObject(parent, "Кусты вдоль теплицы", foliage, index % 2 == 0 ? light : dark,
                    new Vector3(side * (5.16f + .15f * index), -.12f, -2.6f + index * 2.7f),
                    new Vector3(2.6f, 2.75f, 2.35f), index * 57f);
        }

        private static void CreateFixtures(Transform parent, Material frame, Material rail, Material brass)
        {
            var warmGlass = GetMaterial("GreenhouseLampGlass", new Color(.95f, .81f, .47f));
            warmGlass.EnableKeyword("_EMISSION");
            warmGlass.SetColor("_EmissionColor", new Color(.54f, .35f, .15f));
            EditorUtility.SetDirty(warmGlass);
            for (var row = 0; row < 3; row++)
            foreach (var x in new[] { -1.9f, 1.9f })
            {
                var z = Mathf.Lerp(Front, Back, row / 3f) + (Back - Front) / 3f;
                var y = row == 0 ? 2.72f : 2.88f;
                Box(parent, "Подвес светильника", new Vector3(x, (y + Eaves) * .5f, z), new Vector3(.026f, Eaves - y, .026f), frame);
                CreateDecorPrimitive(parent, "Латунный корпус светильника", PrimitiveType.Cylinder, new Vector3(x, y, z), new Vector3(.31f, .064f, .31f), brass);
                CreateDecorPrimitive(parent, "Рассеиватель светильника", PrimitiveType.Sphere,
                    new Vector3(x, y - .08f, z), new Vector3(.23f, .12f, .23f), warmGlass);
            }

            var boardBack = new Vector3(0f, 2.15f, 3.40f);
            Box(parent, "Деревянная основа вывески", boardBack, new Vector3(1.31f, .48f, .062f), rail);
            foreach (var x in new[] { -.49f, .49f })
                Beam(parent, "Тяга центральной вывески", new Vector3(x, 2.38f, 3.41f), new Vector3(x, Eaves, 2.48f), .024f, frame);
            foreach (var x in new[] { -2.01f, 2.01f })
            {
                Box(parent, "Деревянная основа указателя", new Vector3(x, 2.12f, 3.47f), new Vector3(.76f, .18f, .065f), rail);
                foreach (var dx in new[] { -.24f, .24f })
                    Beam(parent, "Тяга указателя", new Vector3(x + dx, 2.20f, 3.45f), new Vector3(x + dx, Eaves, 2.48f), .018f, frame);
            }
        }

        private static Material FoliageMaterial(string name, Color color)
        {
            var material = GetMaterial(name, color);
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_Smoothness", .34f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Mesh CreateBotanicalMesh()
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var uv = new List<Vector2>();
            for (var stalk = 0; stalk < 5; stalk++)
            {
                var bearing = stalk * 137.5f * Mathf.Deg2Rad;
                var branch = new Vector3(Mathf.Cos(bearing), 0f, Mathf.Sin(bearing));
                var height = .51f + (stalk * 7 % 5) * .069f;
                for (var tier = 0; tier < 3; tier++)
                {
                    var tierFraction = (tier + 1) / 3f;
                    var node = branch * (.07f * tierFraction) + Vector3.up * (height * tierFraction);
                    for (var pair = 0; pair < 2; pair++)
                    {
                        var angle = bearing + (pair == 0 ? -1f : 1f) * (1f + tier * .38f);
                        var direction = new Vector3(Mathf.Cos(angle), .31f, Mathf.Sin(angle)).normalized;
                        var length = (.34f - tier * .035f) * (1f + stalk * .025f);
                        AppendLeaf(vertices, triangles, uv, node, direction, length, length * .35f);
                    }
                }
                AppendLeaf(vertices, triangles, uv, Vector3.zero, (Vector3.up + branch * .136f).normalized, height, .025f);
            }
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.SetUVs(0, uv);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return SaveMesh("NurseryHerb", mesh);
        }

        private static void AppendLeaf(List<Vector3> vertices, List<int> triangles, List<Vector2> uv,
            Vector3 start, Vector3 direction, float length, float halfWidth)
        {
            var across = Vector3.Cross(direction, Vector3.up).normalized;
            var normal = Vector3.Cross(across, direction);
            var offset = vertices.Count;
            for (var section = 0; section <= 5; section++)
            {
                var u = section / 5f;
                var belly = Mathf.Sin(u * Mathf.PI);
                var spine = start + direction * (u * length) + Vector3.up * (.13f * length * belly - .14f * length * u * u);
                vertices.Add(spine - across * (halfWidth * belly));
                vertices.Add(spine + normal * (halfWidth * .28f * belly));
                vertices.Add(spine + across * (halfWidth * belly));
                uv.Add(new Vector2(0f, u));
                uv.Add(new Vector2(.5f, u));
                uv.Add(new Vector2(1f, u));
                if (section == 0)
                    continue;

                for (var edge = 0; edge < 2; edge++)
                {
                    var previous = offset + (section - 1) * 3 + edge;
                    var current = previous + 3;
                    triangles.Add(previous);
                    triangles.Add(previous + 1);
                    triangles.Add(current);
                    triangles.Add(current);
                    triangles.Add(previous + 1);
                    triangles.Add(current + 1);
                }
            }
        }

        private static Mesh CreatePotMesh()
        {
            var profile = new[]
            {
                new Vector2(.072f, 0f), new Vector2(.081f, .009f), new Vector2(.106f, .119f),
                new Vector2(.123f, .124f), new Vector2(.126f, .14f), new Vector2(.112f, .146f),
                new Vector2(.103f, .137f), new Vector2(.09f, .070f), new Vector2(0f, .058f)
            };
            const int sides = 16;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var uv = new List<Vector2>();
            for (var ring = 0; ring < profile.Length; ring++)
            for (var side = 0; side <= sides; side++)
            {
                var u = side / (float)sides;
                var angle = u * Mathf.PI * 2f;
                vertices.Add(new Vector3(profile[ring].x * Mathf.Cos(angle), profile[ring].y, profile[ring].x * Mathf.Sin(angle)));
                uv.Add(new Vector2(u, profile[ring].y / .146f));
                if (ring == 0 || side == 0)
                    continue;
                var current = vertices.Count - 1;
                var below = current - sides - 1;
                triangles.Add(below - 1);
                triangles.Add(current - 1);
                triangles.Add(below);
                triangles.Add(below);
                triangles.Add(current - 1);
                triangles.Add(current);
            }
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.SetUVs(0, uv);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return SaveMesh("NurseryPot", mesh);
        }

        internal static Mesh SaveMesh(string name, Mesh mesh)
        {
            EnsureFolder(MeshRoot);
            mesh.name = name;
            var path = $"{MeshRoot}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        internal static void MeshObject(Transform parent, string name, Mesh mesh, Material material,
            Vector3 position, Vector3 scale, float yaw = 0f)
        {
            var item = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            item.transform.localScale = scale;
            item.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = item.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            GameObjectUtility.SetStaticEditorFlags(item, StaticEditorFlags.BatchingStatic);
        }

        private static void CreateTrainingBottle(Transform parent, Material green, Material brass)
        {
            var bottle = new GameObject("Учебный аптечный флакон");
            bottle.transform.SetParent(parent, false);
            bottle.transform.localPosition = new Vector3(0f, 1.05f, .35f);
            var rigidbody = bottle.AddComponent<Rigidbody>();
            rigidbody.mass = .25f;
            var collider = bottle.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, .04f, 0f);
            collider.radius = .045f;
            collider.height = .30f;
            bottle.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            var body = CreateDecorPrimitive(bottle.transform, "Флакон", PrimitiveType.Cylinder, Vector3.zero, new Vector3(.075f, .11f, .075f), green);
            var cork = CreateDecorPrimitive(bottle.transform, "Пробка", PrimitiveType.Cylinder, new Vector3(0f, .15f, 0f), new Vector3(.048f, .04f, .048f), brass);
            GameObjectUtility.SetStaticEditorFlags(body, 0);
            GameObjectUtility.SetStaticEditorFlags(cork, 0);
        }

        private static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            var current = parts[0];
            for (var index = 1; index < parts.Length; index++)
            {
                var next = current + "/" + parts[index];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[index]);
                current = next;
            }
        }
    }
}
