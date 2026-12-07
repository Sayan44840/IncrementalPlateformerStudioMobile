using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Rendering
{
    /// <summary>Transmet les réglages du Volume URP au matériau du sprite.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class HandDrawnBoilingSprite : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_OutlineColor");
        private static readonly int ThicknessId = Shader.PropertyToID("_OutlineThickness");
        private static readonly int DepthSensitivityId = Shader.PropertyToID("_DepthSensitivity");
        private static readonly int NormalSensitivityId = Shader.PropertyToID("_NormalSensitivity");
        private static readonly int JitterTimeId = Shader.PropertyToID("_JitterTime");
        private static readonly int JitterStrengthId = Shader.PropertyToID("_JitterStrength");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int ThicknessVariationId = Shader.PropertyToID("_ThicknessVariation");
        private static readonly int EffectActiveId = Shader.PropertyToID("_EffectActive");

        [SerializeField, Tooltip("Sprite Renderer qui reçoit le contour animé.")]
        private SpriteRenderer spriteRenderer;

        private MaterialPropertyBlock properties;

        private void Awake()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            properties = new MaterialPropertyBlock();
        }

        private void LateUpdate()
        {
            if (spriteRenderer == null || VolumeManager.instance == null)
                return;

            var settings = VolumeManager.instance.stack.GetComponent<HandDrawnOutlineVolume>();
            if (settings == null)
                return;

            spriteRenderer.GetPropertyBlock(properties);
            properties.SetColor(ColorId, settings.outlineColor.value);
            properties.SetFloat(ThicknessId, settings.outlineThickness.value);
            properties.SetFloat(DepthSensitivityId, settings.depthSensitivity.value);
            properties.SetFloat(NormalSensitivityId, settings.normalSensitivity.value);
            properties.SetFloat(JitterTimeId, Mathf.Floor(Time.unscaledTime * settings.jitterFPS.value));
            properties.SetFloat(JitterStrengthId, settings.jitterStrength.value);
            properties.SetFloat(NoiseScaleId, settings.noiseScale.value);
            properties.SetFloat(ThicknessVariationId, settings.thicknessVariation.value);
            properties.SetFloat(EffectActiveId, settings.IsEffectActive() ? 1f : 0f);
            spriteRenderer.SetPropertyBlock(properties);
        }
    }
}
