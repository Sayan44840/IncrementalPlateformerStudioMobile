using System.Linq;
using Game.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Editor
{
    /// <summary>Ajoute idempotemment la feature URP et crée un profil Volume prêt à l'emploi.</summary>
    internal static class HandDrawnOutlineInstaller
    {
        private const string RendererPath = "Assets/_Project/Settings/URP_Renderer.asset";
        private const string MaterialPath = "Assets/_Project/Art/Shaders/HandDrawnOutline.mat";
        private const string ProfilePath = "Assets/_Project/Data/Config/HandDrawnOutlineProfile.asset";
        private const string ShaderName = "Hidden/Game/HandDrawnOutline";

        [MenuItem("Tools/Game/Installer les contours dessinés")]
        private static void Install()
        {
            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (rendererData == null)
            {
                EditorUtility.DisplayDialog("Contours dessinés", $"Renderer URP introuvable : {RendererPath}", "OK");
                return;
            }

            var shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                EditorUtility.DisplayDialog("Contours dessinés", "Shader introuvable. Attends la fin de l'import Unity puis relance l'installation.", "OK");
                return;
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader) { name = "HandDrawnOutline" };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            var feature = rendererData.rendererFeatures.OfType<HandDrawnOutlineRendererFeature>().FirstOrDefault();
            if (feature == null)
            {
                feature = ScriptableObject.CreateInstance<HandDrawnOutlineRendererFeature>();
                feature.name = "Contours dessinés";
                feature.SetMaterial(material);
                AssetDatabase.AddObjectToAsset(feature, rendererData);
                rendererData.rendererFeatures.Add(feature);
            }
            else
            {
                feature.SetMaterial(material);
            }

            // Le contour animé est maintenant dessiné par les matériaux des sprites, pas sur l'image entière.
            feature.SetActive(false);

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name = "HandDrawnOutlineProfile";
                AssetDatabase.CreateAsset(profile, ProfilePath);
                var settings = profile.Add<HandDrawnOutlineVolume>(true);
                settings.enabledEffect.value = true;
            }

            EditorUtility.SetDirty(feature);
            EditorUtility.SetDirty(rendererData);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Contours dessinés installés", "Le profil Volume contrôle maintenant les contours animés du joueur et des clones. Le contour plein écran est désactivé.", "OK");
        }
    }
}
