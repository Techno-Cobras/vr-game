using System;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.UI;
using VrGame.Bootstrap;
using VrGame.Data.Items;
using VrGame.Data.Fertilizers;
using VrGame.DataAssets;
using VrGame.DataAssets.Crafting;
using VrGame.DataAssets.Fertilizers;
using VrGame.DataAssets.Orders;
using VrGame.DataAssets.Plants;
using VrGame.DataAssets.Shop;
using VrGame.Presentation.Indicators;
using VrGame.Presentation.Crafting;
using VrGame.Presentation.Fertilizers;
using VrGame.Presentation.Orders;
using VrGame.Presentation.SeedStorage;
using VrGame.VRInteraction.Plants;
using VrGame.VRInteraction.Fertilizers;
using VrGame.VRInteraction.Harvesting;
using VrGame.VRInteraction.Orders;
using VrGame.VRInteraction.SeedStorage;
using VrGame.VRInteraction.Watering;

namespace VrGame.Editor
{
    internal static class SeedStorageAssetBuilder
    {
        private const string Root = "Assets/_Project/SeedStorage";
        private const string DataRoot = Root + "/Data";
        private const string PrefabRoot = Root + "/Prefabs";

        public static void BuildAndWire(Scene scene)
        {
            EnsureFolder(DataRoot);
            EnsureFolder(PrefabRoot);

            var basilSeedPrefab = CreateItemPrefab("Саженец базилика", PrefabRoot + "/BasilSeed.prefab", new Color(.3f, .8f, .25f));
            var mintSeedPrefab = CreateItemPrefab("Саженец мяты", PrefabRoot + "/MintSeed.prefab", new Color(.2f, .75f, .65f));
            var cheapFertilizerPrefab = CreateFertilizerPrefab("Обычное удобрение", PrefabRoot + "/CheapFertilizer.prefab", new Color(.65f, .48f, .22f));
            var mediumFertilizerPrefab = CreateFertilizerPrefab("Улучшенное удобрение", PrefabRoot + "/MediumFertilizer.prefab", new Color(.3f, .55f, .9f));
            var expensiveFertilizerPrefab = CreateFertilizerPrefab("Премиальное удобрение", PrefabRoot + "/ExpensiveFertilizer.prefab", new Color(.8f, .55f, .12f));
            var basilSproutPrefab = CreatePlantPrefab("Росток базилика", PrefabRoot + "/BasilSprout.prefab", new Color(.37f, .62f, .19f), false, .35f);
            var basilYoungPrefab = CreatePlantPrefab("Молодой базилик", PrefabRoot + "/BasilYoung.prefab", new Color(.26f, .56f, .17f), false, .65f);
            var basilPlantPrefab = CreatePlantPrefab("Базилик", PrefabRoot + "/BasilPlant.prefab", new Color(.24f, .49f, .15f), false, 1f);
            var mintSproutPrefab = CreatePlantPrefab("Росток мяты", PrefabRoot + "/MintSprout.prefab", new Color(.37f, .69f, .47f), true, .35f);
            var mintYoungPrefab = CreatePlantPrefab("Молодая мята", PrefabRoot + "/MintYoung.prefab", new Color(.29f, .59f, .40f), true, .65f);
            var mintPlantPrefab = CreatePlantPrefab("Мята", PrefabRoot + "/MintPlant.prefab", new Color(.24f, .54f, .37f), true, 1f);

            var basilSeedRepresentation = CreateItemRepresentation("representation.seed.basil", basilSeedPrefab, DataRoot + "/BasilSeedRepresentation.asset");
            var mintSeedRepresentation = CreateItemRepresentation("representation.seed.mint", mintSeedPrefab, DataRoot + "/MintSeedRepresentation.asset");
            var basilHarvestRepresentation = CreateItemRepresentation("representation.harvest.basil", basilPlantPrefab, DataRoot + "/BasilHarvestRepresentation.asset");
            var mintHarvestRepresentation = CreateItemRepresentation("representation.harvest.mint", mintPlantPrefab, DataRoot + "/MintHarvestRepresentation.asset");
            var cheapFertilizerRepresentation = CreateItemRepresentation("representation.fertilizer.cheap", cheapFertilizerPrefab, DataRoot + "/CheapFertilizerRepresentation.asset");
            var mediumFertilizerRepresentation = CreateItemRepresentation("representation.fertilizer.medium", mediumFertilizerPrefab, DataRoot + "/MediumFertilizerRepresentation.asset");
            var expensiveFertilizerRepresentation = CreateItemRepresentation("representation.fertilizer.expensive", expensiveFertilizerPrefab, DataRoot + "/ExpensiveFertilizerRepresentation.asset");

            var basilSeed = CreateItem("item.seed.basil", "Саженец базилика", ItemCategory.Seed, basilSeedRepresentation, DataRoot + "/BasilSeed.asset");
            var mintSeed = CreateItem("item.seed.mint", "Саженец мяты", ItemCategory.Seed, mintSeedRepresentation, DataRoot + "/MintSeed.asset");
            var basilHarvest = CreateItem("item.harvest.basil", "Урожай базилика", ItemCategory.HarvestedPlant, basilHarvestRepresentation, DataRoot + "/BasilHarvest.asset");
            var mintHarvest = CreateItem("item.harvest.mint", "Урожай мяты", ItemCategory.HarvestedPlant, mintHarvestRepresentation, DataRoot + "/MintHarvest.asset");
            var cheapFertilizer = CreateItem("item.fertilizer.cheap", "Обычное удобрение", ItemCategory.Fertilizer, cheapFertilizerRepresentation, DataRoot + "/CheapFertilizer.asset");
            var mediumFertilizer = CreateItem("item.fertilizer.medium", "Улучшенное удобрение", ItemCategory.Fertilizer, mediumFertilizerRepresentation, DataRoot + "/MediumFertilizer.asset");
            var expensiveFertilizer = CreateItem("item.fertilizer.expensive", "Премиальное удобрение", ItemCategory.Fertilizer, expensiveFertilizerRepresentation, DataRoot + "/ExpensiveFertilizer.asset");
            var basilMedicine = LoadRequiredAsset<ItemDefinitionAsset>(
                "Assets/_Project/Crafting/Samples/BasilMedicine.asset");
            var herbalMedicine = LoadRequiredAsset<ItemDefinitionAsset>(
                "Assets/_Project/Crafting/Samples/HerbalMedicine.asset");
            var recipeCatalog = LoadRequiredAsset<RecipeCatalogAsset>(
                "Assets/_Project/Crafting/Samples/RecipeCatalog.asset");
            var orderTemplateCatalog = LoadRequiredAsset<OrderTemplateCatalogAsset>(
                "Assets/_Project/Orders/Data/OrderTemplateCatalog.asset");
            var shopCatalog = LoadRequiredAsset<ShopCatalogAsset>(
                "Assets/_Project/Shop/Samples/ShopCatalog.asset");
            var lab = EducationalLabAssets.Build(mintHarvest, recipeCatalog, orderTemplateCatalog, shopCatalog);
            var itemCatalog = CreateAsset<ItemCatalogAsset>(DataRoot + "/SeedStorageItemCatalog.asset");
            var items = new System.Collections.Generic.List<UnityEngine.Object>
            {
                basilSeed, mintSeed, basilHarvest, mintHarvest,
                cheapFertilizer, mediumFertilizer, expensiveFertilizer,
                basilMedicine, herbalMedicine
            };
            items.AddRange(lab.Items);
            SetObjectArray(itemCatalog, "definitions", items.ToArray());
            var cheapFertilizerDefinition = CreateFertilizer(FertilizerGrade.Cheap, cheapFertilizer, 1.25f, DataRoot + "/CheapFertilizerDefinition.asset");
            var mediumFertilizerDefinition = CreateFertilizer(FertilizerGrade.Medium, mediumFertilizer, 1.5f, DataRoot + "/MediumFertilizerDefinition.asset");
            var expensiveFertilizerDefinition = CreateFertilizer(FertilizerGrade.Expensive, expensiveFertilizer, 2f, DataRoot + "/ExpensiveFertilizerDefinition.asset");
            var fertilizerCatalog = CreateAsset<FertilizerCatalogAsset>(DataRoot + "/FertilizerCatalog.asset");
            SetObjectArray(fertilizerCatalog, "definitions", new UnityEngine.Object[] { cheapFertilizerDefinition, mediumFertilizerDefinition, expensiveFertilizerDefinition });

            var basilSproutRepresentation = CreatePlantRepresentation("representation.plant.basil.sprout", basilSproutPrefab, DataRoot + "/BasilSproutRepresentation.asset");
            var basilYoungRepresentation = CreatePlantRepresentation("representation.plant.basil.young", basilYoungPrefab, DataRoot + "/BasilYoungRepresentation.asset");
            var basilPlantRepresentation = CreatePlantRepresentation("representation.plant.basil", basilPlantPrefab, DataRoot + "/BasilPlantRepresentation.asset");
            var mintSproutRepresentation = CreatePlantRepresentation("representation.plant.mint.sprout", mintSproutPrefab, DataRoot + "/MintSproutRepresentation.asset");
            var mintYoungRepresentation = CreatePlantRepresentation("representation.plant.mint.young", mintYoungPrefab, DataRoot + "/MintYoungRepresentation.asset");
            var mintPlantRepresentation = CreatePlantRepresentation("representation.plant.mint", mintPlantPrefab, DataRoot + "/MintPlantRepresentation.asset");
            var basilPlant = CreatePlant(
                "plant.basil",
                60f,
                basilSeed,
                basilHarvest,
                3,
                new[] { basilSproutRepresentation, basilYoungRepresentation, basilPlantRepresentation },
                DataRoot + "/BasilPlant.asset");
            var mintPlant = CreatePlant(
                "plant.mint",
                75f,
                mintSeed,
                mintHarvest,
                2,
                new[] { mintSproutRepresentation, mintYoungRepresentation, mintPlantRepresentation },
                DataRoot + "/MintPlant.asset");
            var plantCatalog = CreateAsset<PlantCatalogAsset>(DataRoot + "/SeedStoragePlantCatalog.asset");
            SetObjectArray(plantCatalog, "definitions", new UnityEngine.Object[] { basilPlant, mintPlant });

            var stationPrefab = CreateStationPrefab();
            var slotPrefab = CreatePlantingSlotPrefab();
            var wateringCanPrefab = CreateWateringCanPrefab();
            var fertilizerContainerPrefab = CreateFertilizerContainerPrefab();
            var craftingTablePrefab = CreateCraftingTablePrefab();
            var orderBoardPrefab = CreateOrderBoardPrefab();
            var deliveryPointPrefab = CreateOrderDeliveryPointPrefab();
            var station = (GameObject)PrefabUtility.InstantiatePrefab(stationPrefab, scene);
            station.name = "Станция саженцев";
            station.transform.SetPositionAndRotation(new Vector3(-1.1f, 1.05f, 1.4f), Quaternion.Euler(0f, 25f, 0f));
            var slot = (GameObject)PrefabUtility.InstantiatePrefab(slotPrefab, scene);
            slot.name = "Гнездо посадки";
            slot.transform.position = new Vector3(.8f, .85f, 1.35f);
            var wateringCan = (GameObject)PrefabUtility.InstantiatePrefab(wateringCanPrefab, scene);
            wateringCan.name = "Лейка";
            wateringCan.transform.SetPositionAndRotation(new Vector3(.15f, 1.05f, 1.15f), Quaternion.Euler(0f, 25f, 0f));
            var fertilizerContainer = (GameObject)PrefabUtility.InstantiatePrefab(fertilizerContainerPrefab, scene);
            fertilizerContainer.name = "Ящик удобрений";
            fertilizerContainer.transform.SetPositionAndRotation(new Vector3(-1.1f, .9f, .55f), Quaternion.Euler(0f, 25f, 0f));
            var craftingTable = (GameObject)PrefabUtility.InstantiatePrefab(craftingTablePrefab, scene);
            craftingTable.name = "Crafting Table";
            craftingTable.transform.SetPositionAndRotation(new Vector3(1.15f, .9f, .45f), Quaternion.Euler(0f, -25f, 0f));
            var orderBoard = (GameObject)PrefabUtility.InstantiatePrefab(orderBoardPrefab, scene);
            orderBoard.name = "Доска заказов";
            orderBoard.transform.SetPositionAndRotation(new Vector3(1.15f, 1.05f, -.65f), Quaternion.Euler(0f, -25f, 0f));
            var deliveryPoint = (GameObject)PrefabUtility.InstantiatePrefab(deliveryPointPrefab, scene);
            deliveryPoint.name = "Точка доставки заказов";
            deliveryPoint.transform.SetPositionAndRotation(new Vector3(0f, .05f, 2.6f), Quaternion.identity);

            var presenterPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Presentation/Indicators/Assets/WorldSpaceIndicatorPresenter.prefab");
            if (presenterPrefab == null)
                throw new InvalidOperationException("Prefab presenter индикаторов не найден.");
            var presenterObject = (GameObject)PrefabUtility.InstantiatePrefab(presenterPrefab, scene);
            presenterObject.name = "Индикаторы planting slot";
            var indicatorPresenter = presenterObject.GetComponent<WorldSpaceIndicatorPresenter>();
            var xrOrigin = UnityEngine.Object.FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>();
            var viewer = xrOrigin == null ? null : xrOrigin.Camera?.transform;
            if (viewer == null)
                throw new InvalidOperationException("XR camera для индикатора не найдена.");
            var presenterSerialized = new SerializedObject(indicatorPresenter);
            presenterSerialized.FindProperty("viewer").objectReferenceValue = viewer;
            presenterSerialized.ApplyModifiedPropertiesWithoutUndo();

            var issuedRoot = new GameObject("Выданные саженцы");
            issuedRoot.transform.SetPositionAndRotation(
                station.transform.TransformPoint(new Vector3(-.30f, .04f, .10f)),
                station.transform.rotation);
            var issuedFertilizersRoot = new GameObject("Выданные удобрения");
            issuedFertilizersRoot.transform.position = new Vector3(-.55f, 1.05f, .65f);
            var compositionObject = new GameObject("Композиция станции саженцев");
            var composition = compositionObject.AddComponent<SeedStorageCompositionRoot>();
            var shopTabletAnchor = xrOrigin.transform.Find("Camera Offset/Left Controller");
            if (shopTabletAnchor == null)
                throw new InvalidOperationException("Якорь планшета на левом контроллере XR Origin не найден.");
            var serialized = new SerializedObject(composition);
            serialized.FindProperty("shopCatalog").objectReferenceValue = lab.Shop;
            var kits = serialized.FindProperty("educationalStarterKits");
            kits.arraySize = lab.StarterKits.Length;
            for (var index = 0; index < lab.StarterKits.Length; index++)
                kits.GetArrayElementAtIndex(index).objectReferenceValue = lab.StarterKits[index];
            serialized.FindProperty("shopTabletAnchor").objectReferenceValue = shopTabletAnchor;
            serialized.FindProperty("startingBalance").intValue = 100;
            serialized.FindProperty("itemCatalog").objectReferenceValue = itemCatalog;
            serialized.FindProperty("plantCatalog").objectReferenceValue = plantCatalog;
            serialized.FindProperty("fertilizerCatalog").objectReferenceValue = fertilizerCatalog;
            serialized.FindProperty("materializer").objectReferenceValue = station.GetComponent<SeedBatchMaterializer>();
            serialized.FindProperty("stationController").objectReferenceValue = station.GetComponent<SeedStorageStationController>();
            serialized.FindProperty("stationView").objectReferenceValue = station.GetComponentInChildren<SeedStorageStationTextView>(true);
            serialized.FindProperty("issuedSeedsRoot").objectReferenceValue = issuedRoot.transform;
            serialized.FindProperty("plantingReceiver").objectReferenceValue = slot.GetComponent<SeedPlantingReceiver>();
            serialized.FindProperty("plantingSocket").objectReferenceValue = slot.GetComponent<XRSocketInteractor>();
            serialized.FindProperty("wateringReceiver").objectReferenceValue = slot.GetComponentInChildren<WateringReceiver>(true);
            serialized.FindProperty("wateringSource").objectReferenceValue = wateringCan.GetComponent<WateringSource>();
            serialized.FindProperty("indicatorSource").objectReferenceValue = slot.GetComponent<PlantingSlotIndicatorProjectionSource>();
            serialized.FindProperty("indicatorPresenter").objectReferenceValue = indicatorPresenter;
            serialized.FindProperty("fertilizerMaterializer").objectReferenceValue = fertilizerContainer.GetComponent<FertilizerItemMaterializer>();
            serialized.FindProperty("fertilizerController").objectReferenceValue = fertilizerContainer.GetComponent<FertilizerContainerController>();
            serialized.FindProperty("fertilizerView").objectReferenceValue = fertilizerContainer.GetComponentInChildren<FertilizerContainerTextView>(true);
            serialized.FindProperty("issuedFertilizersRoot").objectReferenceValue = issuedFertilizersRoot.transform;
            serialized.FindProperty("fertilizerReceiver").objectReferenceValue = slot.GetComponentInChildren<FertilizerApplicationReceiver>(true);
            serialized.FindProperty("harvestInteractable").objectReferenceValue = slot.GetComponentInChildren<XRSimpleInteractable>(true);
            serialized.FindProperty("harvestController").objectReferenceValue = slot.GetComponentInChildren<HarvestInteractionController>(true);
            serialized.FindProperty("recipeCatalog").objectReferenceValue = lab.Recipes;
            serialized.FindProperty("craftingController").objectReferenceValue = craftingTable.GetComponent<CraftingTableController>();
            serialized.FindProperty("craftingView").objectReferenceValue = craftingTable.GetComponentInChildren<CraftingTableTextView>(true);
            serialized.FindProperty("orderTemplateCatalog").objectReferenceValue = lab.Orders;
            serialized.FindProperty("orderBoardController").objectReferenceValue = orderBoard.GetComponent<OrderBoardController>();
            serialized.FindProperty("orderBoardView").objectReferenceValue = orderBoard.GetComponentInChildren<OrderBoardTextView>(true);
            serialized.FindProperty("deliveryIndicatorSource").objectReferenceValue =
                deliveryPoint.GetComponent<OrderDeliveryIndicatorProjectionSource>();
            var initialStock = serialized.FindProperty("initialStock");
            initialStock.arraySize = 2;
            SetStock(initialStock.GetArrayElementAtIndex(0), "plant.basil", 5);
            SetStock(initialStock.GetArrayElementAtIndex(1), "plant.mint", 5);
            var fertilizerStock = serialized.FindProperty("initialFertilizerStock");
            fertilizerStock.arraySize = 3;
            SetFertilizerStock(fertilizerStock.GetArrayElementAtIndex(0), FertilizerGrade.Cheap, 5);
            SetFertilizerStock(fertilizerStock.GetArrayElementAtIndex(1), FertilizerGrade.Medium, 5);
            SetFertilizerStock(fertilizerStock.GetArrayElementAtIndex(2), FertilizerGrade.Expensive, 5);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var refill = craftingTable.transform.Find("Экран Crafting Table/Пополнить комплекты").GetComponent<Button>();
            UnityEventTools.AddPersistentListener(refill.onClick, composition.RefillEducationalKits);
            PrefabUtility.RecordPrefabInstancePropertyModifications(refill);
        }

        private static GameObject CreateStationPrefab()
        {
            var root = new GameObject("Станция саженцев");
            root.AddComponent<SeedBatchMaterializer>();
            var controller = root.AddComponent<SeedStorageStationController>();
            CreateCabinetVisual(root.transform, new Vector3(.72f, .68f, .42f));
            var canvasObject = new GameObject(
                "Экран",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(TrackedDeviceGraphicRaycaster));
            canvasObject.transform.SetParent(root.transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(520f, 420f);
            canvasRect.localPosition = new Vector3(0f, .29f, -.16f);
            canvasRect.localScale = Vector3.one * .0015f;
            CreateCanvasPanel(canvasObject.transform, new Color(.055f, .09f, .085f, .97f));

            var stock = CreateText(canvasObject.transform, "Остатки", new Vector2(0f, 95f), new Vector2(480f, 150f), 26);
            var selection = CreateText(canvasObject.transform, "Выбор", new Vector2(0f, 5f), new Vector2(480f, 75f), 24);
            var status = CreateText(canvasObject.transform, "Статус", new Vector2(0f, -65f), new Vector2(480f, 55f), 22);
            var view = canvasObject.AddComponent<SeedStorageStationTextView>();
            var viewSerialized = new SerializedObject(view);
            viewSerialized.FindProperty("stockText").objectReferenceValue = stock;
            viewSerialized.FindProperty("selectionText").objectReferenceValue = selection;
            viewSerialized.FindProperty("statusText").objectReferenceValue = status;
            var labels = viewSerialized.FindProperty("plantLabels");
            labels.arraySize = 2;
            SetLabel(labels.GetArrayElementAtIndex(0), "plant.basil", "Базилик");
            SetLabel(labels.GetArrayElementAtIndex(1), "plant.mint", "Мята");
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();

            var previous = CreateButton(canvasObject.transform, "Предыдущее", "◀", -190f);
            var next = CreateButton(canvasObject.transform, "Следующее", "▶", -95f);
            var less = CreateButton(canvasObject.transform, "Уменьшить", "−", 0f);
            var more = CreateButton(canvasObject.transform, "Увеличить", "+", 95f);
            var dispense = CreateButton(canvasObject.transform, "Выдать", "ВЫДАТЬ", 190f);
            UnityEventTools.AddPersistentListener(previous.onClick, controller.SelectPreviousPlant);
            UnityEventTools.AddPersistentListener(next.onClick, controller.SelectNextPlant);
            UnityEventTools.AddPersistentListener(less.onClick, controller.DecreaseQuantity);
            UnityEventTools.AddPersistentListener(more.onClick, controller.IncreaseQuantity);
            UnityEventTools.AddPersistentListener(dispense.onClick, controller.RequestDispenseSelected);

            var path = PrefabRoot + "/SeedStorageStation.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateCraftingTablePrefab()
        {
            var root = new GameObject("Crafting Table");
            var controller = root.AddComponent<CraftingTableController>();

            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Стол";
            table.transform.SetParent(root.transform, false);
            table.transform.localPosition = new Vector3(0f, -.22f, 0f);
            table.transform.localScale = new Vector3(.85f, .08f, .55f);
            table.GetComponent<Renderer>().sharedMaterial = CreateMaterial(
                PrefabRoot + "/CraftingTable.mat",
                new Color(.42f, .23f, .10f));
            AddTableLegs(root.transform);

            var canvasObject = new GameObject(
                "Экран Crafting Table",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(TrackedDeviceGraphicRaycaster));
            canvasObject.transform.SetParent(root.transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, .14f, 0f);
            canvasObject.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(720f, 500f);
            canvasRect.localScale = Vector3.one * .00125f;
            CreateCanvasPanel(canvasObject.transform, new Color(.06f, .085f, .08f, .98f));

            var recipes = CreateText(
                canvasObject.transform,
                "Список рецептов",
                new Vector2(-176f, 155f),
                new Vector2(328f, 142f),
                21);
            recipes.alignment = TextAnchor.UpperLeft;
            var selection = CreateText(
                canvasObject.transform,
                "Выбранный рецепт",
                new Vector2(165f, 135f),
                new Vector2(350f, 145f),
                24);
            var requirements = CreateText(
                canvasObject.transform,
                "Ингредиенты",
                new Vector2(165f, -10f),
                new Vector2(350f, 150f),
                22);
            requirements.alignment = TextAnchor.UpperLeft;
            var status = CreateText(
                canvasObject.transform,
                "Результат",
                new Vector2(169f, -148f),
                new Vector2(345f, 56f),
                23);
            var laboratory = CreateText(canvasObject.transform, "Карточка вещества",
                new Vector2(-176f, 0f), new Vector2(328f, 144f), 21);
            laboratory.alignment = TextAnchor.UpperLeft;
            laboratory.color = new Color(.71f, .98f, .93f);
            laboratory.raycastTarget = false;

            var previous = CreateButton(canvasObject.transform, "Предыдущий рецепт", "◀", -220f);
            var next = CreateButton(canvasObject.transform, "Следующий рецепт", "▶", -105f);
            var craft = CreateButton(canvasObject.transform, "Создать лекарство", "СОЗДАТЬ", 145f);
            SetButtonLayout(previous, new Vector2(-220f, -210f), new Vector2(95f, 62f));
            SetButtonLayout(next, new Vector2(-105f, -210f), new Vector2(95f, 62f));
            SetButtonLayout(craft, new Vector2(145f, -210f), new Vector2(230f, 62f));
            var firstFormula = CreateButton(canvasObject.transform, "Первая формула", "", -254f);
            var secondFormula = CreateButton(canvasObject.transform, "Вторая формула", "", -95f);
            var refill = CreateButton(canvasObject.transform, "Пополнить комплекты", "ПОПОЛНИТЬ КОМПЛЕКТЫ", -176f);
            SetButtonLayout(firstFormula, new Vector2(-254f, -95f), new Vector2(145f, 42f));
            SetButtonLayout(secondFormula, new Vector2(-95f, -95f), new Vector2(145f, 42f));
            SetButtonLayout(refill, new Vector2(-176f, -148f), new Vector2(300f, 45f));
            firstFormula.gameObject.SetActive(false);
            secondFormula.gameObject.SetActive(false);

            var view = canvasObject.AddComponent<CraftingTableTextView>();
            var viewSerialized = new SerializedObject(view);
            viewSerialized.FindProperty("recipesText").objectReferenceValue = recipes;
            viewSerialized.FindProperty("selectionText").objectReferenceValue = selection;
            viewSerialized.FindProperty("requirementsText").objectReferenceValue = requirements;
            viewSerialized.FindProperty("statusText").objectReferenceValue = status;
            viewSerialized.FindProperty("confirmButton").objectReferenceValue = craft;
            viewSerialized.FindProperty("laboratoryText").objectReferenceValue = laboratory;
            viewSerialized.FindProperty("firstFormula").objectReferenceValue = firstFormula;
            viewSerialized.FindProperty("secondFormula").objectReferenceValue = secondFormula;
            viewSerialized.FindProperty("controller").objectReferenceValue = controller;
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();

            var controllerSerialized = new SerializedObject(controller);
            controllerSerialized.FindProperty("viewBehaviour").objectReferenceValue = view;
            controllerSerialized.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddPersistentListener(previous.onClick, controller.SelectPreviousRecipe);
            UnityEventTools.AddPersistentListener(next.onClick, controller.SelectNextRecipe);
            UnityEventTools.AddPersistentListener(craft.onClick, controller.RequestCraftSelected);
            UnityEventTools.AddPersistentListener(firstFormula.onClick, controller.SelectFirstFormula);
            UnityEventTools.AddPersistentListener(secondFormula.onClick, controller.SelectSecondFormula);

            var path = PrefabRoot + "/CraftingTable.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateOrderBoardPrefab()
        {
            var root = new GameObject("Доска заказов");
            var controller = root.AddComponent<OrderBoardController>();

            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Корпус доски";
            board.transform.SetParent(root.transform, false);
            board.transform.localPosition = new Vector3(0f, 0f, .045f);
            board.transform.localScale = new Vector3(.95f, .72f, .08f);
            board.GetComponent<Renderer>().sharedMaterial = CreateMaterial(
                PrefabRoot + "/OrderBoard.mat",
                new Color(.08f, .14f, .12f));
            AddBoardFrame(root.transform);

            var canvasObject = new GameObject(
                "Экран Order Board",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(TrackedDeviceGraphicRaycaster));
            canvasObject.transform.SetParent(root.transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, 0f, -.01f);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(760f, 560f);
            canvasRect.localScale = Vector3.one * .0012f;
            CreateCanvasPanel(canvasObject.transform, new Color(.055f, .085f, .075f, .98f));

            var orders = CreateText(
                canvasObject.transform,
                "Список заказов",
                new Vector2(-205f, 105f),
                new Vector2(310f, 280f),
                24);
            orders.alignment = TextAnchor.UpperLeft;
            var selection = CreateText(
                canvasObject.transform,
                "Детали заказа",
                new Vector2(170f, 145f),
                new Vector2(360f, 150f),
                24);
            var active = CreateText(
                canvasObject.transform,
                "Активный заказ",
                new Vector2(170f, -10f),
                new Vector2(360f, 145f),
                23);
            var status = CreateText(
                canvasObject.transform,
                "Статус заказа",
                new Vector2(0f, -175f),
                new Vector2(690f, 65f),
                22);

            var previous = CreateButton(canvasObject.transform, "Предыдущий заказ", "◀", -225f);
            var next = CreateButton(canvasObject.transform, "Следующий заказ", "▶", -105f);
            var accept = CreateButton(canvasObject.transform, "Принять заказ", "ПРИНЯТЬ", 155f);
            SetButtonLayout(previous, new Vector2(-225f, -235f), new Vector2(100f, 65f));
            SetButtonLayout(next, new Vector2(-105f, -235f), new Vector2(100f, 65f));
            SetButtonLayout(accept, new Vector2(155f, -235f), new Vector2(240f, 65f));

            var view = canvasObject.AddComponent<OrderBoardTextView>();
            var viewSerialized = new SerializedObject(view);
            viewSerialized.FindProperty("ordersText").objectReferenceValue = orders;
            viewSerialized.FindProperty("selectionText").objectReferenceValue = selection;
            viewSerialized.FindProperty("activeOrderText").objectReferenceValue = active;
            viewSerialized.FindProperty("statusText").objectReferenceValue = status;
            viewSerialized.FindProperty("acceptButton").objectReferenceValue = accept;
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();

            var controllerSerialized = new SerializedObject(controller);
            controllerSerialized.FindProperty("viewBehaviour").objectReferenceValue = view;
            controllerSerialized.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddPersistentListener(previous.onClick, controller.SelectPreviousOrder);
            UnityEventTools.AddPersistentListener(next.onClick, controller.SelectNextOrder);
            UnityEventTools.AddPersistentListener(accept.onClick, controller.RequestAcceptSelected);

            var path = PrefabRoot + "/OrderBoard.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateOrderDeliveryPointPrefab()
        {
            var root = new GameObject("Точка доставки заказов");
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            platform.name = "Площадка доставки";
            platform.transform.SetParent(root.transform, false);
            platform.transform.localScale = new Vector3(.55f, .06f, .55f);
            platform.GetComponent<Renderer>().sharedMaterial = CreateMaterial(
                PrefabRoot + "/OrderDeliveryPoint.mat",
                new Color(.68f, .48f, .16f));
            CreateVisualPrimitive(root.transform, "Кольцо доставки", PrimitiveType.Cylinder, new Vector3(0f, .09f, 0f), new Vector3(.42f, .025f, .42f), GreenhouseEnvironmentBuilder.GetMaterial("Cream", new Color(.83f, .76f, .58f)));
            CreateVisualPrimitive(root.transform, "Центр доставки", PrimitiveType.Cylinder, new Vector3(0f, .125f, 0f), new Vector3(.28f, .02f, .28f), GreenhouseEnvironmentBuilder.GetMaterial("DeepGreen", new Color(.08f, .27f, .17f)));
            var interactable = platform.AddComponent<XRSimpleInteractable>();
            var controller = platform.AddComponent<OrderDeliveryInteractionController>();
            var controllerSerialized = new SerializedObject(controller);
            controllerSerialized.FindProperty("interactable").objectReferenceValue = interactable;
            controllerSerialized.ApplyModifiedPropertiesWithoutUndo();

            var anchor = new GameObject("Якорь delivery waypoint");
            anchor.transform.SetParent(root.transform, false);
            anchor.transform.localPosition = new Vector3(0f, .35f, 0f);
            var target = anchor.AddComponent<IndicatorTarget>();
            var source = root.AddComponent<OrderDeliveryIndicatorProjectionSource>();
            var sourceSerialized = new SerializedObject(source);
            sourceSerialized.FindProperty("target").objectReferenceValue = target;
            sourceSerialized.ApplyModifiedPropertiesWithoutUndo();

            var path = PrefabRoot + "/OrderDeliveryPoint.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreatePlantingSlotPrefab()
        {
            var root = new GameObject("Гнездо посадки");
            var soil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            soil.name = "Почва";
            soil.transform.SetParent(root.transform, false);
            soil.transform.localScale = new Vector3(.35f, .08f, .35f);
            soil.GetComponent<Renderer>().sharedMaterial = GreenhouseEnvironmentBuilder.GetMaterial("Soil", new Color(.12f, .065f, .035f));
            UnityEngine.Object.DestroyImmediate(soil.GetComponent<Collider>());
            CreateVisualPrimitive(
                root.transform,
                "Терракотовый горшок",
                PrimitiveType.Cylinder,
                new Vector3(0f, -.055f, 0f),
                new Vector3(.43f, .12f, .43f),
                GreenhouseEnvironmentBuilder.GetMaterial("Terracotta", new Color(.57f, .23f, .12f)));
            var collider = root.AddComponent<CapsuleCollider>();
            collider.isTrigger = true;
            collider.radius = .175f;
            collider.height = .16f;
            root.name = "Гнездо посадки";
            root.AddComponent<Rigidbody>().isKinematic = true;
            root.AddComponent<XRSocketInteractor>();
            root.AddComponent<SeedPlantingReceiver>();
            var visualRoot = new GameObject("Визуальные стадии").transform;
            visualRoot.SetParent(root.transform, false);
            visualRoot.localPosition = new Vector3(0f, .08f, 0f);
            var growthController = root.AddComponent<PlantGrowthController>();
            var growthSerialized = new SerializedObject(growthController);
            growthSerialized.FindProperty("visualRoot").objectReferenceValue = visualRoot;
            growthSerialized.ApplyModifiedPropertiesWithoutUndo();

            var wateringZone = new GameObject("Зона полива");
            wateringZone.transform.SetParent(root.transform, false);
            wateringZone.transform.localPosition = new Vector3(0f, .2f, 0f);
            var wateringZoneCollider = wateringZone.AddComponent<BoxCollider>();
            wateringZoneCollider.isTrigger = true;
            wateringZoneCollider.size = new Vector3(.55f, .32f, .55f);
            var wateringReceiver = wateringZone.AddComponent<WateringReceiver>();
            var receiverSerialized = new SerializedObject(wateringReceiver);
            receiverSerialized.FindProperty("triggerZone").objectReferenceValue = wateringZoneCollider;
            receiverSerialized.ApplyModifiedPropertiesWithoutUndo();

            var fertilizerZone = new GameObject("Зона применения удобрения");
            fertilizerZone.transform.SetParent(root.transform, false);
            fertilizerZone.transform.localPosition = new Vector3(0f, .28f, 0f);
            var fertilizerCollider = fertilizerZone.AddComponent<SphereCollider>();
            fertilizerCollider.isTrigger = true;
            fertilizerCollider.radius = .32f;
            var fertilizerReceiver = fertilizerZone.AddComponent<FertilizerApplicationReceiver>();
            var fertilizerReceiverSerialized = new SerializedObject(fertilizerReceiver);
            fertilizerReceiverSerialized.FindProperty("triggerZone").objectReferenceValue = fertilizerCollider;
            fertilizerReceiverSerialized.ApplyModifiedPropertiesWithoutUndo();

            var harvestZone = new GameObject("Зона сбора урожая");
            harvestZone.transform.SetParent(root.transform, false);
            harvestZone.transform.localPosition = new Vector3(0f, .42f, 0f);
            var harvestCollider = harvestZone.AddComponent<SphereCollider>();
            harvestCollider.isTrigger = true;
            harvestCollider.radius = .28f;
            var harvestInteractable = harvestZone.AddComponent<XRSimpleInteractable>();
            var harvestController = harvestZone.AddComponent<HarvestInteractionController>();
            var successParticles = CreateFeedbackParticles(
                harvestZone.transform,
                "Успешный сбор",
                new Color(.3f, 1f, .35f, .95f));
            var rejectionParticles = CreateFeedbackParticles(
                harvestZone.transform,
                "Сбор отклонён",
                new Color(1f, .25f, .2f, .95f));
            var harvestSerialized = new SerializedObject(harvestController);
            harvestSerialized.FindProperty("interactable").objectReferenceValue = harvestInteractable;
            harvestSerialized.FindProperty("successParticles").objectReferenceValue = successParticles;
            harvestSerialized.FindProperty("rejectionParticles").objectReferenceValue = rejectionParticles;
            harvestSerialized.ApplyModifiedPropertiesWithoutUndo();

            var indicatorAnchor = new GameObject("Якорь индикатора полива");
            indicatorAnchor.transform.SetParent(root.transform, false);
            indicatorAnchor.transform.localPosition = new Vector3(0f, .65f, 0f);
            var indicatorTarget = indicatorAnchor.AddComponent<IndicatorTarget>();
            var indicatorSource = root.AddComponent<PlantingSlotIndicatorProjectionSource>();
            var sourceSerialized = new SerializedObject(indicatorSource);
            sourceSerialized.FindProperty("target").objectReferenceValue = indicatorTarget;
            sourceSerialized.ApplyModifiedPropertiesWithoutUndo();
            var path = PrefabRoot + "/SeedPlantingSlot.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateWateringCanPrefab()
        {
            var root = new GameObject("Лейка");
            var rigidbody = root.AddComponent<Rigidbody>();
            rigidbody.mass = .65f;
            var grab = root.AddComponent<XRGrabInteractable>();

            var body = new GameObject("Корпус");
            body.transform.SetParent(root.transform, false);
            body.AddComponent<BoxCollider>().size = new Vector3(.205f, .28f, .19f);
            var enamel = CreateMaterial(PrefabRoot + "/WateringCan.mat", new Color(.12f, .41f, .36f));
            enamel.SetFloat("_Smoothness", .56f);
            EditorUtility.SetDirty(enamel);
            GreenhousePropMeshes.Attach(body, GreenhousePropMeshes.BuildWateringBody(), enamel);
            var fittings = new GameObject("Рукоять и носик");
            fittings.transform.SetParent(root.transform, false);
            var brass = GreenhouseEnvironmentBuilder.GetMaterial("Brass", new Color(.68f, .48f, .16f));
            var openings = GreenhouseEnvironmentBuilder.GetMaterial("WateringRoseOpenings", new Color(.075f, .060f, .032f));
            GreenhousePropMeshes.Attach(fittings, GreenhousePropMeshes.BuildWateringFittings(), enamel, brass, openings);

            var outletObject = new GameObject("Носик — выход воды");
            outletObject.transform.SetParent(root.transform, false);
            outletObject.transform.localPosition = new Vector3(0f, .08f, .28f);
            outletObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var outletCollider = outletObject.AddComponent<CapsuleCollider>();
            outletCollider.radius = .045f;
            outletCollider.height = .22f;
            var outlet = outletObject.AddComponent<WateringOutlet>();

            var particlesObject = new GameObject("Струя успешного полива");
            particlesObject.transform.SetParent(outletObject.transform, false);
            particlesObject.transform.localPosition = new Vector3(0f, .11f, 0f);
            var particles = particlesObject.AddComponent<ParticleSystem>();
            particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = GetFeedbackParticleMaterial();
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = .35f;
            main.startLifetime = .3f;
            main.startSpeed = 1.2f;
            main.startSize = .035f;
            main.maxParticles = 24;
            main.startColor = new Color(.3f, .75f, 1f, .9f);
            var emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });

            var source = root.AddComponent<WateringSource>();
            var outletSerialized = new SerializedObject(outlet);
            outletSerialized.FindProperty("source").objectReferenceValue = source;
            outletSerialized.FindProperty("outletCollider").objectReferenceValue = outletCollider;
            outletSerialized.ApplyModifiedPropertiesWithoutUndo();
            var sourceSerialized = new SerializedObject(source);
            sourceSerialized.FindProperty("interactable").objectReferenceValue = grab;
            sourceSerialized.FindProperty("outlet").objectReferenceValue = outlet;
            sourceSerialized.FindProperty("successParticles").objectReferenceValue = particles;
            sourceSerialized.ApplyModifiedPropertiesWithoutUndo();

            var path = PrefabRoot + "/WateringCan.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static ParticleSystem CreateFeedbackParticles(
            Transform parent,
            string name,
            Color color)
        {
            var particlesObject = new GameObject(name);
            particlesObject.transform.SetParent(parent, false);
            var particles = particlesObject.AddComponent<ParticleSystem>();
            particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = GetFeedbackParticleMaterial();
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = .3f;
            main.startLifetime = .35f;
            main.startSpeed = .8f;
            main.startSize = .045f;
            main.startColor = color;
            main.maxParticles = 18;
            var emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });
            return particles;
        }

        private static GameObject CreateFertilizerContainerPrefab()
        {
            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "Ящик удобрений";
            root.transform.localScale = new Vector3(.65f, .45f, .35f);
            root.GetComponent<Renderer>().sharedMaterial = CreateMaterial(PrefabRoot + "/FertilizerContainer.mat", new Color(.39f, .22f, .09f));
            root.AddComponent<FertilizerItemMaterializer>();
            var controller = root.AddComponent<FertilizerContainerController>();
            var canvasObject = new GameObject("Экран удобрений", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(TrackedDeviceGraphicRaycaster));
            canvasObject.transform.SetParent(root.transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, .62f, 0f);
            canvasObject.transform.localScale = new Vector3(1f / .65f, 1f / .45f, 1f / .35f);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(520f, 300f);
            canvasRect.localScale = Vector3.one * .0015f;
            CreateCanvasPanel(canvasObject.transform, new Color(.055f, .09f, .085f, .97f));
            var stock = CreateText(canvasObject.transform, "Остатки удобрений", new Vector2(0f, 55f), new Vector2(480f, 150f), 24);
            var status = CreateText(canvasObject.transform, "Статус", new Vector2(0f, -45f), new Vector2(480f, 55f), 21);
            var view = canvasObject.AddComponent<FertilizerContainerTextView>();
            var viewSerialized = new SerializedObject(view);
            viewSerialized.FindProperty("stockText").objectReferenceValue = stock;
            viewSerialized.FindProperty("statusText").objectReferenceValue = status;
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();
            var previous = CreateButton(canvasObject.transform, "Предыдущий grade", "◀", -130f);
            var next = CreateButton(canvasObject.transform, "Следующий grade", "▶", 0f);
            var dispense = CreateButton(canvasObject.transform, "Выдать удобрение", "ВЫДАТЬ", 130f);
            UnityEventTools.AddPersistentListener(previous.onClick, controller.SelectPreviousGrade);
            UnityEventTools.AddPersistentListener(next.onClick, controller.SelectNextGrade);
            UnityEventTools.AddPersistentListener(dispense.onClick, controller.RequestDispenseSelected);
            var path = PrefabRoot + "/FertilizerContainer.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateFertilizerPrefab(string name, string path, Color color)
        {
            var root = new GameObject(name);
            root.name = name;
            var collider = root.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, .1f, 0f);
            collider.radius = .075f;
            collider.height = .22f;
            root.AddComponent<Rigidbody>();
            root.AddComponent<XRGrabInteractable>();
            root.AddComponent<FertilizerItemInstance>();
            CreateVisualPrimitive(root.transform, "Банка", PrimitiveType.Cylinder, new Vector3(0f, .085f, 0f), new Vector3(.075f, .085f, .075f), CreateMaterial(path.Replace(".prefab", ".mat"), color));
            CreateVisualPrimitive(root.transform, "Крышка", PrimitiveType.Cylinder, new Vector3(0f, .185f, 0f), new Vector3(.082f, .025f, .082f), GreenhouseEnvironmentBuilder.GetMaterial("Brass", new Color(.68f, .48f, .16f)));
            CreateVisualPrimitive(root.transform, "Этикетка", PrimitiveType.Cube, new Vector3(0f, .095f, -.074f), new Vector3(.09f, .065f, .008f), GreenhouseEnvironmentBuilder.GetMaterial("Cream", new Color(.83f, .76f, .58f)));
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateItemPrefab(string name, string path, Color color)
        {
            var root = new GameObject(name);
            root.name = name;
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, .1f, 0f);
            collider.size = new Vector3(.16f, .2f, .06f);
            root.AddComponent<Rigidbody>();
            root.AddComponent<XRGrabInteractable>();
            CreateVisualPrimitive(root.transform, "Пакет семян", PrimitiveType.Cube, new Vector3(0f, .1f, 0f), new Vector3(.16f, .2f, .055f), CreateMaterial(path.Replace(".prefab", ".mat"), color), Quaternion.Euler(0f, 0f, -4f));
            CreateVisualPrimitive(root.transform, "Кремовая этикетка", PrimitiveType.Cube, new Vector3(0f, .1f, -.032f), new Vector3(.105f, .09f, .008f), GreenhouseEnvironmentBuilder.GetMaterial("Cream", new Color(.83f, .76f, .58f)));
            CreateVisualPrimitive(root.transform, "Значок листа", PrimitiveType.Sphere, new Vector3(0f, .105f, -.043f), new Vector3(.032f, .055f, .008f), GreenhouseEnvironmentBuilder.GetMaterial("DeepGreen", new Color(.08f, .27f, .17f)), Quaternion.Euler(0f, 0f, -30f));
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreatePlantPrefab(string name, string path, Color color, bool mint, float maturity)
        {
            var root = new GameObject(name);
            var leafMaterial = CreateMaterial(path.Replace(".prefab", ".mat"), color);
            var stem = GreenhouseEnvironmentBuilder.GetMaterial(
                mint ? "MintStem" : "Stem", mint ? new Color(.22f, .39f, .25f) : new Color(.37f, .48f, .16f));
            var variation = GreenhouseEnvironmentBuilder.GetMaterial(
                mint ? "MintLeafVariation" : "BasilLeafVariation",
                mint ? new Color(.34f, .60f, .37f) : new Color(.32f, .54f, .162f));
            var assetName = System.IO.Path.GetFileNameWithoutExtension(path);
            GreenhousePropMeshes.Attach(root, GreenhousePropMeshes.BuildHerb(assetName, mint, maturity),
                stem, leafMaterial, variation);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static void CreateCabinetVisual(Transform root, Vector3 size)
        {
            var wood = GreenhouseEnvironmentBuilder.GetMaterial("Wood", new Color(.30f, .17f, .09f));
            var lightWood = GreenhouseEnvironmentBuilder.GetMaterial("LightWood", new Color(.55f, .34f, .16f));
            var brass = GreenhouseEnvironmentBuilder.GetMaterial("Brass", new Color(.68f, .48f, .16f));
            CreateVisualPrimitive(root, "Body", PrimitiveType.Cube, new Vector3(0f, -.48f, .12f), size, wood);
            var countertop = CreateVisualPrimitive(root, "Countertop", PrimitiveType.Cube,
                new Vector3(0f, -.12f, .08f), new Vector3(size.x + .08f, .09f, size.z + .08f), lightWood);
            countertop.AddComponent<BoxCollider>();
            CreateVisualPrimitive(root, "Trim", PrimitiveType.Cube, new Vector3(0f, -.48f, -.105f), new Vector3(size.x * .78f, .32f, .025f), GreenhouseEnvironmentBuilder.GetMaterial("DeepGreen", new Color(.08f, .27f, .17f)));
            CreateVisualPrimitive(root, "Ручка", PrimitiveType.Cylinder, new Vector3(0f, -.48f, -.14f), new Vector3(.025f, .09f, .025f), brass, Quaternion.Euler(0f, 0f, 90f));
        }

        private static void AddTableLegs(Transform root)
        {
            var wood = GreenhouseEnvironmentBuilder.GetMaterial("Wood", new Color(.30f, .17f, .09f));
            var brass = GreenhouseEnvironmentBuilder.GetMaterial("Brass", new Color(.68f, .48f, .16f));
            foreach (var x in new[] { -.34f, .34f })
            foreach (var z in new[] { -.2f, .2f })
                CreateVisualPrimitive(root, $"Ножка {x:0.00} {z:0.00}", PrimitiveType.Cube, new Vector3(x, -.65f, z), new Vector3(.08f, .82f, .08f), wood);
            CreateVisualPrimitive(root, "Латунная кромка", PrimitiveType.Cube, new Vector3(0f, -.16f, -.285f), new Vector3(.88f, .035f, .025f), brass);
        }

        private static void AddBoardFrame(Transform root)
        {
            var wood = GreenhouseEnvironmentBuilder.GetMaterial("LightWood", new Color(.55f, .34f, .16f));
            CreateVisualPrimitive(root, "Рамка верх", PrimitiveType.Cube, new Vector3(0f, .39f, -.01f), new Vector3(1.05f, .07f, .07f), wood);
            CreateVisualPrimitive(root, "Рамка низ", PrimitiveType.Cube, new Vector3(0f, -.39f, -.01f), new Vector3(1.05f, .07f, .07f), wood);
            CreateVisualPrimitive(root, "Рамка слева", PrimitiveType.Cube, new Vector3(-.51f, 0f, -.01f), new Vector3(.07f, .84f, .07f), wood);
            CreateVisualPrimitive(root, "Рамка справа", PrimitiveType.Cube, new Vector3(.51f, 0f, -.01f), new Vector3(.07f, .84f, .07f), wood);
        }

        private static void CreateCanvasPanel(Transform parent, Color color)
        {
            var panel = new GameObject("Фон панели", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            panel.transform.SetAsFirstSibling();
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-14f, -14f);
            rect.offsetMax = new Vector2(14f, 14f);
            var image = panel.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        private static GameObject CreateVisualPrimitive(
            Transform parent,
            string name,
            PrimitiveType type,
            Vector3 position,
            Vector3 scale,
            Material material,
            Quaternion? rotation = null)
        {
            var visual = GameObject.CreatePrimitive(type);
            visual.name = name;
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = position;
            visual.transform.localRotation = rotation ?? Quaternion.identity;
            visual.transform.localScale = scale;
            visual.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
            return visual;
        }

        private static Material CreateMaterial(string path, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material GetFeedbackParticleMaterial()
        {
            const string path = PrefabRoot + "/InteractionParticles.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null)
                throw new InvalidOperationException("URP Particles Unlit shader не найден.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static ItemRepresentationAsset CreateItemRepresentation(string key, GameObject prefab, string path)
        {
            var asset = CreateAsset<ItemRepresentationAsset>(path);
            SetStringAndObject(asset, "key", key, "prefab", prefab);
            return asset;
        }

        private static PlantRepresentationAsset CreatePlantRepresentation(string key, GameObject prefab, string path)
        {
            var asset = CreateAsset<PlantRepresentationAsset>(path);
            SetStringAndObject(asset, "key", key, "prefab", prefab);
            return asset;
        }

        private static ItemDefinitionAsset CreateItem(string id, string displayName, ItemCategory category, ItemRepresentationAsset representation, string path)
        {
            var asset = CreateAsset<ItemDefinitionAsset>(path);
            var serialized = new SerializedObject(asset);
            serialized.FindProperty("id").stringValue = id;
            serialized.FindProperty("displayName").stringValue = displayName;
            serialized.FindProperty("category").intValue = (int)category;
            serialized.FindProperty("representation").objectReferenceValue = representation;
            serialized.FindProperty("maxStackSize").intValue = 16;
            serialized.FindProperty("allowsStackRepresentation").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        private static FertilizerDefinitionAsset CreateFertilizer(
            FertilizerGrade grade,
            ItemDefinitionAsset item,
            float multiplier,
            string path)
        {
            var asset = CreateAsset<FertilizerDefinitionAsset>(path);
            var serialized = new SerializedObject(asset);
            serialized.FindProperty("grade").intValue = (int)grade;
            serialized.FindProperty("item").objectReferenceValue = item;
            serialized.FindProperty("growthMultiplier").floatValue = multiplier;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        private static PlantDefinitionAsset CreatePlant(
            string id,
            float duration,
            ItemDefinitionAsset seed,
            ItemDefinitionAsset harvest,
            int harvestQuantity,
            PlantRepresentationAsset[] representations,
            string path)
        {
            var asset = CreateAsset<PlantDefinitionAsset>(path);
            var serialized = new SerializedObject(asset);
            serialized.FindProperty("id").stringValue = id;
            serialized.FindProperty("growthDurationSeconds").floatValue = duration;
            serialized.FindProperty("waterRequestMinNormalized").floatValue = .3f;
            serialized.FindProperty("waterRequestMaxNormalized").floatValue = .7f;
            serialized.FindProperty("seedItem").objectReferenceValue = seed;
            serialized.FindProperty("harvestItem").objectReferenceValue = harvest;
            serialized.FindProperty("harvestQuantity").intValue = harvestQuantity;
            var stages = serialized.FindProperty("stages");
            stages.arraySize = representations.Length;
            for (var index = 0; index < representations.Length; index++)
            {
                var stage = stages.GetArrayElementAtIndex(index);
                stage.FindPropertyRelative("startsAtNormalized").floatValue = index * .5f;
                stage.FindPropertyRelative("representation").objectReferenceValue = representations[index];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        private static Text CreateText(Transform parent, string name, Vector2 position, Vector2 size, int fontSize)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            gameObject.transform.SetParent(parent, false);
            var text = gameObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            var rect = gameObject.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, float x)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            gameObject.transform.SetParent(parent, false);
            var rect = gameObject.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(x, -155f);
            rect.sizeDelta = new Vector2(85f, 65f);
            gameObject.GetComponent<Image>().color = new Color(.12f, .3f, .42f, .95f);
            var text = CreateText(gameObject.transform, "Надпись", Vector2.zero, rect.sizeDelta, 18);
            text.text = label;
            return gameObject.GetComponent<Button>();
        }

        private static void SetButtonLayout(Button button, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)button.transform;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var label = button.GetComponentInChildren<Text>(true);
            if (label != null)
                ((RectTransform)label.transform).sizeDelta = size;
        }

        private static T LoadRequiredAsset<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
                throw new InvalidOperationException($"Обязательный asset '{path}' не найден.");
            return asset;
        }

        private static T CreateAsset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void SetStringAndObject(UnityEngine.Object target, string stringName, string value, string objectName, UnityEngine.Object reference)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(stringName).stringValue = value;
            serialized.FindProperty(objectName).objectReferenceValue = reference;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetObjectArray(UnityEngine.Object target, string propertyName, UnityEngine.Object[] values)
        {
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(propertyName);
            property.arraySize = values.Length;
            for (var index = 0; index < values.Length; index++)
                property.GetArrayElementAtIndex(index).objectReferenceValue = values[index];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetStock(SerializedProperty property, string plantTypeId, int quantity)
        {
            property.FindPropertyRelative("plantTypeId").stringValue = plantTypeId;
            property.FindPropertyRelative("quantity").intValue = quantity;
        }

        private static void SetFertilizerStock(SerializedProperty property, FertilizerGrade grade, int quantity)
        {
            property.FindPropertyRelative("grade").intValue = (int)grade;
            property.FindPropertyRelative("quantity").intValue = quantity;
        }

        private static void SetLabel(SerializedProperty property, string plantTypeId, string label)
        {
            property.FindPropertyRelative("plantTypeId").stringValue = plantTypeId;
            property.FindPropertyRelative("label").stringValue = label;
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
