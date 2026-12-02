using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VrGame.Data.Items;
using VrGame.DataAssets;
using VrGame.DataAssets.Crafting;
using VrGame.DataAssets.Orders;
using VrGame.DataAssets.Shop;
using Object = UnityEngine.Object;

namespace VrGame.Editor
{
    internal static class EducationalLabAssets
    {
        private const string Parent = "Assets/_Project/SeedStorage/Data";
        private const string Root = Parent + "/EducationalLab";

        internal static (ItemDefinitionAsset[] Items, RecipeCatalogAsset Recipes,
            OrderTemplateCatalogAsset Orders, ShopCatalogAsset Shop, ItemDefinitionAsset[] StarterKits) Build(
            ItemDefinitionAsset mintHarvest, RecipeCatalogAsset recipes, OrderTemplateCatalogAsset orders,
            ShopCatalogAsset shop)
        {
            if (!AssetDatabase.IsValidFolder(Root))
                AssetDatabase.CreateFolder(Parent, "EducationalLab");

            var bottle = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Crafting/Samples/MedicineBottle.prefab");
            if (bottle == null)
                throw new InvalidOperationException("Отсутствует модель аптечного образца.");

            var paracetamolKit = Item("ParacetamolKit", "item.lab.kit.paracetamol",
                "Готовый образец парацетамола", ItemCategory.LaboratoryKit, bottle);
            var calciumKit = Item("CalciumCarbonateKit", "item.lab.kit.calcium-carbonate",
                "Готовый образец карбоната кальция", ItemCategory.LaboratoryKit, bottle);
            var paracetamol = Item("Paracetamol", "item.medicine.lab.paracetamol",
                "Парацетамол", ItemCategory.Medicine, bottle);
            var calcium = Item("CalciumCarbonate", "item.medicine.lab.calcium-carbonate",
                "Антацид с карбонатом кальция", ItemCategory.Medicine, bottle);
            var herbarium = Item("MintHerbarium", "item.medicine.lab.mint-herbarium",
                "Гербарий мяты", ItemCategory.Medicine, mintHarvest.Representation.Prefab);

            var runtimeRecipes = ExpandedCatalog(recipes, "RecipeCatalog", "definitions",
                Recipe("Paracetamol", "paracetamol", "Упаковка парацетамола", paracetamolKit, paracetamol),
                Recipe("CalciumCarbonate", "calcium-carbonate", "Упаковка антацида", calciumKit, calcium),
                Recipe("MintHerbarium", "mint-herbarium", "Гербарий мяты", mintHarvest, herbarium));

            var runtimeOrders = ExpandedCatalog(orders, "OrderTemplateCatalog", "definitions",
                Order("Paracetamol", "paracetamol", "Образец парацетамола", paracetamol, 30),
                Order("CalciumCarbonate", "calcium-carbonate", "Образец антацида", calcium, 35),
                Order("MintHerbarium", "mint-herbarium", "Мята для гербария", herbarium, 28));

            return (new[] { paracetamolKit, calciumKit, paracetamol, calcium, herbarium },
                runtimeRecipes, runtimeOrders, shop, new[] { paracetamolKit, calciumKit });
        }

        private static ItemDefinitionAsset Item(string fileName, string id, string displayName,
            ItemCategory category, GameObject prefab)
        {
            var representation = OpenAsset<ItemRepresentationAsset>(fileName + "Representation");
            var fields = new SerializedObject(representation);
            fields.FindProperty("key").stringValue = "representation." + id.Substring("item.".Length);
            fields.FindProperty("prefab").objectReferenceValue = prefab;
            fields.ApplyModifiedPropertiesWithoutUndo();

            var item = OpenAsset<ItemDefinitionAsset>(fileName);
            fields = new SerializedObject(item);
            fields.FindProperty("id").stringValue = id;
            fields.FindProperty("displayName").stringValue = displayName;
            fields.FindProperty("category").intValue = (int)category;
            fields.FindProperty("representation").objectReferenceValue = representation;
            fields.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }

        private static RecipeDefinitionAsset Recipe(string fileName, string idSuffix, string displayName,
            ItemDefinitionAsset ingredient, ItemDefinitionAsset output)
        {
            var asset = OpenAsset<RecipeDefinitionAsset>(fileName + "Recipe");
            var fields = new SerializedObject(asset);
            fields.FindProperty("id").stringValue = "recipe.lab." + idSuffix;
            fields.FindProperty("displayName").stringValue = displayName;
            fields.FindProperty("outputItem").objectReferenceValue = output;
            fields.FindProperty("outputQuantity").intValue = 1;
            var ingredients = fields.FindProperty("ingredients");
            ingredients.arraySize = 1;
            var entry = ingredients.GetArrayElementAtIndex(0);
            entry.FindPropertyRelative("item").objectReferenceValue = ingredient;
            entry.FindPropertyRelative("quantity").intValue = 1;
            fields.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        private static OrderTemplateDefinitionAsset Order(string fileName, string idSuffix, string displayName,
            ItemDefinitionAsset output, int reward)
        {
            var asset = OpenAsset<OrderTemplateDefinitionAsset>(fileName + "Order");
            var fields = new SerializedObject(asset);
            fields.FindProperty("id").stringValue = "order-template.lab." + idSuffix;
            fields.FindProperty("displayName").stringValue = displayName;
            fields.FindProperty("medicineItem").objectReferenceValue = output;
            fields.FindProperty("quantity").intValue = 1;
            fields.FindProperty("reward").intValue = reward;
            fields.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        private static T ExpandedCatalog<T>(T baseline, string fileName, string field, params Object[] additions)
            where T : ScriptableObject
        {
            var original = new SerializedObject(baseline).FindProperty(field);
            var definitions = Enumerable.Range(0, original.arraySize)
                .Select(index => original.GetArrayElementAtIndex(index).objectReferenceValue)
                .Concat(additions)
                .ToArray();

            var asset = OpenAsset<T>(fileName);
            var fields = new SerializedObject(asset);
            var array = fields.FindProperty(field);
            array.arraySize = definitions.Length;
            for (var index = 0; index < definitions.Length; index++)
                array.GetArrayElementAtIndex(index).objectReferenceValue = definitions[index];
            fields.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        private static T OpenAsset<T>(string fileName) where T : ScriptableObject
        {
            var path = $"{Root}/{fileName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
