using System;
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

        public static void Build()
        {
            EnsureFolder(MaterialRoot);

            var environment = new GameObject("EnvironmentRoot");
            var wood = GetMaterial("Wood", new Color(.30f, .17f, .09f));
            var lightWood = GetMaterial("LightWood", new Color(.55f, .34f, .16f));
            var cream = GetMaterial("Cream", new Color(.83f, .76f, .58f));
            var slate = GetMaterial("Slate", new Color(.075f, .11f, .12f));
            var terracotta = GetMaterial("Terracotta", new Color(.57f, .23f, .12f));
            var sage = GetMaterial("Sage", new Color(.31f, .47f, .30f));
            var deepGreen = GetMaterial("DeepGreen", new Color(.08f, .27f, .17f));
            var brass = GetMaterial("Brass", new Color(.68f, .48f, .16f));

            CreateLight(environment.transform);
            CreateRoom(environment.transform, wood, lightWood, cream, deepGreen);
            CreateZones(environment.transform, sage, terracotta, brass, slate);
            CreateShelving(environment.transform, wood, lightWood, terracotta, sage, deepGreen, brass);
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
            var lightObject = new GameObject("Тёплый солнечный свет");
            lightObject.transform.SetParent(parent, false);
            lightObject.transform.rotation = Quaternion.Euler(46f, -28f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.color = new Color(1f, .91f, .75f);
            light.shadows = LightShadows.Soft;
        }

        private static void CreateRoom(Transform parent, Material wood, Material lightWood, Material cream, Material deepGreen)
        {
            CreateDecorPrimitive(parent, "Пол теплицы", PrimitiveType.Cube, new Vector3(0f, -.08f, .45f), new Vector3(6.2f, .16f, 7.1f), cream, keepCollider: true);
            CreateDecorPrimitive(parent, "Задняя стена", PrimitiveType.Cube, new Vector3(0f, 1.35f, 3.55f), new Vector3(6.2f, 2.7f, .12f), deepGreen);
            CreateDecorPrimitive(parent, "Левый цоколь", PrimitiveType.Cube, new Vector3(-3.02f, .45f, .45f), new Vector3(.12f, .9f, 7.1f), deepGreen);
            CreateDecorPrimitive(parent, "Правый цоколь", PrimitiveType.Cube, new Vector3(3.02f, .45f, .45f), new Vector3(.12f, .9f, 7.1f), deepGreen);

            foreach (var x in new[] { -2.85f, 2.85f })
            foreach (var z in new[] { -2.75f, .45f, 3.4f })
                CreateDecorPrimitive(parent, $"Стойка {x:0.00} {z:0.00}", PrimitiveType.Cube, new Vector3(x, 1.45f, z), new Vector3(.13f, 2.9f, .13f), wood);

            foreach (var z in new[] { -2.75f, .45f, 3.4f })
                CreateDecorPrimitive(parent, $"Поперечная балка {z:0.00}", PrimitiveType.Cube, new Vector3(0f, 2.82f, z), new Vector3(5.8f, .12f, .12f), lightWood);

            CreateDecorPrimitive(parent, "Конёк крыши", PrimitiveType.Cube, new Vector3(0f, 3.28f, .35f), new Vector3(.12f, .12f, 6.2f), lightWood);
            foreach (var z in new[] { -2.55f, -1.1f, .35f, 1.8f, 3.25f })
            {
                CreateDecorPrimitive(parent, $"Левое стропило {z:0.00}", PrimitiveType.Cube, new Vector3(-1.45f, 3.02f, z), new Vector3(3f, .09f, .09f), lightWood, Quaternion.Euler(0f, 0f, 10f));
                CreateDecorPrimitive(parent, $"Правое стропило {z:0.00}", PrimitiveType.Cube, new Vector3(1.45f, 3.02f, z), new Vector3(3f, .09f, .09f), lightWood, Quaternion.Euler(0f, 0f, -10f));
            }
        }

        private static void CreateZones(Transform parent, Material sage, Material terracotta, Material brass, Material slate)
        {
            CreateZone(parent, "Зона выращивания", "ВЫРАЩИВАНИЕ", new Vector3(-1.65f, .015f, .75f), new Vector3(2.45f, .03f, 3.3f), sage, new Vector3(-1.65f, 2.25f, 3.42f), slate);
            CreateZone(parent, "Зона изготовления", "МАСТЕРСКАЯ", new Vector3(1.65f, .015f, .35f), new Vector3(2.45f, .03f, 2.6f), terracotta, new Vector3(1.65f, 2.25f, 3.42f), slate);
            CreateZone(parent, "Зона доставки", "ДОСТАВКА", new Vector3(0f, .02f, 2.62f), new Vector3(1.1f, .04f, .7f), brass, new Vector3(0f, 1.15f, 3.42f), slate);
        }

        private static void CreateZone(Transform parent, string name, string label, Vector3 position, Vector3 scale, Material zoneMaterial, Vector3 signPosition, Material panel)
        {
            CreateDecorPrimitive(parent, name, PrimitiveType.Cube, position, scale, zoneMaterial);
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

        private static void CreateShelving(Transform parent, Material wood, Material lightWood, Material terracotta, Material sage, Material deepGreen, Material brass)
        {
            CreateShelf(parent, "Полка трав слева", new Vector3(-2.45f, 1.15f, 2.95f), wood, lightWood, terracotta, sage, deepGreen);
            CreateShelf(parent, "Аптечная полка справа", new Vector3(2.45f, 1.15f, 2.95f), wood, lightWood, terracotta, sage, brass);

            foreach (var x in new[] { -2.55f, 2.55f })
            {
                CreateDecorPrimitive(parent, $"Ящик {x:0.00}", PrimitiveType.Cube, new Vector3(x, .25f, -.55f), new Vector3(.55f, .45f, .55f), lightWood);
                CreateDecorPrimitive(parent, $"Тёмная вставка ящика {x:0.00}", PrimitiveType.Cube, new Vector3(x, .27f, -.27f), new Vector3(.36f, .22f, .025f), deepGreen);
            }
        }

        private static void CreateShelf(Transform parent, string name, Vector3 position, Material wood, Material lightWood, Material potMaterial, Material leafA, Material leafB)
        {
            var shelf = new GameObject(name);
            shelf.transform.SetParent(parent, false);
            shelf.transform.localPosition = position;
            CreateDecorPrimitive(shelf.transform, "Задник", PrimitiveType.Cube, Vector3.zero, new Vector3(.85f, 1.55f, .12f), wood);
            foreach (var y in new[] { -.62f, 0f, .62f })
                CreateDecorPrimitive(shelf.transform, $"Полка {y:0.00}", PrimitiveType.Cube, new Vector3(0f, y, -.18f), new Vector3(.95f, .09f, .42f), lightWood);

            for (var i = 0; i < 6; i++)
            {
                var column = i % 2;
                var row = i / 2;
                var itemPosition = new Vector3(column == 0 ? -.25f : .25f, -.48f + row * .62f, -.35f);
                CreateDecorPrimitive(shelf.transform, $"Горшок {i + 1}", PrimitiveType.Cylinder, itemPosition, new Vector3(.11f, .12f, .11f), potMaterial);
                CreateDecorPrimitive(shelf.transform, $"Трава {i + 1}", PrimitiveType.Sphere, itemPosition + new Vector3(0f, .2f, 0f), new Vector3(.15f, .18f, .08f), i % 2 == 0 ? leafA : leafB, Quaternion.Euler(0f, i * 37f, 18f));
            }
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
