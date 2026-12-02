using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using VrGame.Bootstrap;

namespace VrGame.Tests.EditMode
{
    public sealed class ProjectSkeletonTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Startup.unity";
        private const string InputPath = "Assets/_Project/Input/VRControls.inputactions";

        [Test]
        public void Manifest_FixesRequiredPackageVersions()
        {
            var manifest = File.ReadAllText("Packages/manifest.json");
            StringAssert.Contains("\"com.unity.inputsystem\": \"1.20.1\"", manifest);
            StringAssert.Contains("\"com.unity.render-pipelines.universal\": \"17.3.0\"", manifest);
            StringAssert.Contains("\"com.unity.xr.interaction.toolkit\": \"3.6.1\"", manifest);
            StringAssert.Contains("\"com.unity.xr.management\": \"4.7.0\"", manifest);
            StringAssert.Contains("\"com.unity.xr.openxr\": \"1.18.0\"", manifest);
        }

        [Test]
        public void InputAsset_HasActionMapsAndBindings()
        {
            var input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
            Assert.That(input, Is.Not.Null);
            Assert.That(input.actionMaps.Count, Is.GreaterThan(0));
            Assert.That(input.bindings.Any(), Is.True);
        }

        [Test]
        public void StartupScene_HasSingleRigAndBasicInteractions()
        {
            EditorSceneManager.OpenScene(ScenePath);
            Assert.That(Object.FindObjectsByType<XROrigin>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<XRInteractionManager>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<XRGrabInteractable>(FindObjectsSortMode.None), Is.Not.Empty);
            var bootstrap = Object.FindFirstObjectByType<VrBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.InputActions, Is.Not.Null);
        }

        [Test]
        public void StartupScene_HasReadableGreenhouseVisualMvp()
        {
            EditorSceneManager.OpenScene(ScenePath);

            var transforms = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);
            var environment = transforms.Single(value => value.name == "EnvironmentRoot");
            var floor = environment.Find("Пол теплицы").GetComponent<BoxCollider>();
            Assert.That(floor.bounds.size.x, Is.GreaterThanOrEqualTo(8f));
            Assert.That(floor.bounds.size.z, Is.GreaterThanOrEqualTo(9f));
            Assert.That(transforms.Any(value => value.name == "Зона выращивания"), Is.True);
            Assert.That(transforms.Any(value => value.name == "Зона изготовления"), Is.True);
            Assert.That(transforms.Any(value => value.name == "Зона доставки"), Is.True);

            var text = Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Select(value => value.text).ToArray();
            Assert.That(text, Does.Contain("Травная аптека"));
            Assert.That(text.Any(value => value.Contains("Посади") && value.Contains("Доставь")), Is.True);

            var trainingBottle = transforms.Single(value => value.name == "Учебный аптечный флакон");
            var bottleCollider = trainingBottle.GetComponent<CapsuleCollider>();
            Assert.That(bottleCollider, Is.Not.Null);
            Assert.That(bottleCollider.center, Is.EqualTo(new Vector3(0f, .04f, 0f)));
            Assert.That(bottleCollider.radius, Is.EqualTo(.045f).Within(.0001f));
            Assert.That(bottleCollider.height, Is.EqualTo(.30f).Within(.0001f));

            foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(value => value.renderMode == RenderMode.WorldSpace))
            {
                var scale = canvas.transform.lossyScale;
                Assert.That(scale.x, Is.GreaterThan(0f), canvas.name);
                Assert.That(scale.y, Is.GreaterThan(0f), canvas.name);
                Assert.That(scale.z, Is.GreaterThan(0f), canvas.name);
            }
        }

        [TestCase("Assets/_Project/SeedStorage/Prefabs/BasilPlant.prefab")]
        [TestCase("Assets/_Project/SeedStorage/Prefabs/MintPlant.prefab")]
        public void MaturePlantPrefabs_UseAuthoredMeshWithStemAndLeafMaterials(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.That(prefab, Is.Not.Null);
            var mesh = prefab.GetComponent<MeshFilter>().sharedMesh;
            Assert.That(mesh, Is.Not.Null);
            Assert.That(AssetDatabase.GetAssetPath(mesh), Does.StartWith("Assets/_Project/"));
            Assert.That(mesh.subMeshCount, Is.EqualTo(3));
            Assert.That(prefab.GetComponent<MeshRenderer>().sharedMaterials.All(material => material != null), Is.True);
            Assert.That(mesh.bounds.min.y, Is.EqualTo(0f).Within(.0001f));
            Assert.That(prefab.GetComponentInChildren<Collider>(), Is.Null);
        }

        [Test]
        public void PlantingSlot_PotRimStaysBelowSoilSurface()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/SeedStorage/Prefabs/SeedPlantingSlot.prefab");
            Assert.That(prefab, Is.Not.Null);
            var soil = prefab.transform.Find("Почва");
            var pot = prefab.transform.Find("Терракотовый горшок");
            Assert.That(soil, Is.Not.Null);
            Assert.That(pot, Is.Not.Null);

            var soilTop = soil.localPosition.y + soil.localScale.y;
            var potTop = pot.localPosition.y + pot.localScale.y;
            Assert.That(potTop, Is.LessThan(soilTop));
        }
    }
}
