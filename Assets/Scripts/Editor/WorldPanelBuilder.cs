using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Etru.EditorTools
{
    /// <summary>
    /// A display that stands in the room instead of lying on the screen: a UI document drawn into a texture, and a
    /// panel in the scene that shows the texture. It only shows numbers, so it takes no clicks.
    /// </summary>
    internal static class WorldPanelBuilder
    {
        private const string Folder = "Assets/UI/Generated";
        private static readonly Color Background = new(0.08f, 0.09f, 0.12f, 1f);

        /// <param name="panelParent">The panel in the room goes here, so it shows only while this is active.</param>
        /// <param name="documentParent">The document goes here; null keeps it at the top of the scene.</param>
        /// <param name="metres">Width and height of the panel in the room.</param>
        /// <param name="pixelsWide">Width of its texture; the height follows the shape of the panel.</param>
        public static UIDocument Build(string name, Transform panelParent, Transform documentParent, Vector3 position,
            Vector3 turn, Vector2 metres, int pixelsWide, string layoutPath)
        {
            Directory.CreateDirectory(Folder);
            int pixelsHigh = Mathf.RoundToInt(pixelsWide * metres.y / metres.x);
            RenderTexture texture = LoadOrCreate($"{Folder}/{name}.renderTexture",
                () => new RenderTexture(pixelsWide, pixelsHigh, 0, RenderTextureFormat.ARGB32));

            PanelSettings panel = LoadOrCreate($"{Folder}/{name}Panel.asset", ScriptableObject.CreateInstance<PanelSettings>);
            panel.themeStyleSheet = SceneParts.Load<ThemeStyleSheet>("Assets/UI/RuntimeTheme.tss");
            panel.targetTexture = texture;
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            panel.scale = 1f;
            panel.clearColor = true;
            panel.colorClearValue = Background;
            EditorUtility.SetDirty(panel);

            Material material = LoadOrCreate($"{Folder}/{name}.mat",
                () => new Material(Shader.Find("Universal Render Pipeline/Unlit")));
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(material);

            GameObject quad = SceneParts.Decoration(PrimitiveType.Quad, name, panelParent, position,
                new Vector3(metres.x, metres.y, 1f), material);
            quad.transform.localRotation = Quaternion.Euler(turn);
            quad.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            GameObject holder = SceneParts.Child(name + " Document", documentParent, Vector3.zero);
            holder.SetActive(false);
            var document = holder.AddComponent<UIDocument>();
            document.panelSettings = panel;
            document.visualTreeAsset = SceneParts.Load<VisualTreeAsset>(layoutPath);
            holder.SetActive(true);
            return document;
        }

        private static T LoadOrCreate<T>(string path, System.Func<T> create) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
