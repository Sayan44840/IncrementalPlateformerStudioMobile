using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering
{
    /// <summary>Applique le contour dessiné après les transparents et avant le post-traitement URP.</summary>
    public sealed class HandDrawnOutlineRendererFeature : ScriptableRendererFeature
    {
        [SerializeField, Tooltip("Matériau créé par Tools > Game > Installer les contours dessinés.")]
        private Material outlineMaterial;

        private OutlinePass pass;

        public void SetMaterial(Material material) => outlineMaterial = material;

        public override void Create()
        {
            pass = new OutlinePass
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing,
                requiresIntermediateTexture = true
            };
            pass.ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (outlineMaterial == null)
                return;

            var settings = VolumeManager.instance.stack.GetComponent<HandDrawnOutlineVolume>();
            if (settings == null || !settings.IsEffectActive())
                return;

            pass.Setup(outlineMaterial, settings);
            renderer.EnqueuePass(pass);
        }

        protected override void Dispose(bool disposing)
        {
            pass = null;
        }

        private sealed class OutlinePass : ScriptableRenderPass
        {
            private static readonly int ColorId = Shader.PropertyToID("_OutlineColor");
            private static readonly int ThicknessId = Shader.PropertyToID("_OutlineThickness");
            private static readonly int DepthSensitivityId = Shader.PropertyToID("_DepthSensitivity");
            private static readonly int NormalSensitivityId = Shader.PropertyToID("_NormalSensitivity");
            private static readonly int JitterTimeId = Shader.PropertyToID("_JitterTime");
            private static readonly int JitterStrengthId = Shader.PropertyToID("_JitterStrength");
            private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
            private static readonly int ThicknessVariationId = Shader.PropertyToID("_ThicknessVariation");

            private Material material;

            public void Setup(Material targetMaterial, HandDrawnOutlineVolume settings)
            {
                material = targetMaterial;
                material.SetColor(ColorId, settings.outlineColor.value);
                material.SetFloat(ThicknessId, settings.outlineThickness.value);
                material.SetFloat(DepthSensitivityId, settings.depthSensitivity.value);
                material.SetFloat(NormalSensitivityId, settings.normalSensitivity.value);
                material.SetFloat(JitterTimeId, Mathf.Floor(Time.unscaledTime * settings.jitterFPS.value));
                material.SetFloat(JitterStrengthId, settings.jitterStrength.value);
                material.SetFloat(NoiseScaleId, settings.noiseScale.value);
                material.SetFloat(ThicknessVariationId, settings.thicknessVariation.value);
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (material == null)
                    return;

                var resources = frameData.Get<UniversalResourceData>();
                if (resources.isActiveTargetBackBuffer)
                    return;

                var source = resources.activeColorTexture;
                var depth = resources.cameraDepthTexture;
                var normals = resources.cameraNormalsTexture;
                if (!depth.IsValid() || !normals.IsValid())
                    return;

                var destinationDesc = renderGraph.GetTextureDesc(source);
                destinationDesc.name = "Contours dessinés";
                destinationDesc.clearBuffer = false;
                destinationDesc.msaaSamples = MSAASamples.None;
                var destination = renderGraph.CreateTexture(destinationDesc);

                var properties = new MaterialPropertyBlock();
                // Les valeurs sont copiées pour que chaque passe/caméra conserve ses propres réglages.
                properties.SetColor(ColorId, material.GetColor(ColorId));
                properties.SetFloat(ThicknessId, material.GetFloat(ThicknessId));
                properties.SetFloat(DepthSensitivityId, material.GetFloat(DepthSensitivityId));
                properties.SetFloat(NormalSensitivityId, material.GetFloat(NormalSensitivityId));
                properties.SetFloat(JitterTimeId, material.GetFloat(JitterTimeId));
                properties.SetFloat(JitterStrengthId, material.GetFloat(JitterStrengthId));
                properties.SetFloat(NoiseScaleId, material.GetFloat(NoiseScaleId));
                properties.SetFloat(ThicknessVariationId, material.GetFloat(ThicknessVariationId));

                var parameters = new RenderGraphUtils.BlitMaterialParameters(source, destination, material, 0)
                {
                    propertyBlock = properties
                };
                // Déclare ces lectures au Render Graph : les shaders les lisent via les textures URP globales.
                var builder = renderGraph.AddBlitPass(parameters, "Contours dessinés", returnBuilder: true);
                builder.UseTexture(depth, AccessFlags.Read);
                builder.UseTexture(normals, AccessFlags.Read);
                resources.cameraColor = destination;
            }
        }
    }
}
