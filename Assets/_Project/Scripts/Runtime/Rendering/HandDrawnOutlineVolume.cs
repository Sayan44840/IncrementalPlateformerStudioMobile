using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Rendering
{
    /// <summary>Réglages du contour animé, pilotables depuis un Volume URP.</summary>
    [Serializable, VolumeComponentMenu("Game/Contours dessinés")]
    public sealed class HandDrawnOutlineVolume : VolumeComponent
    {
        [Tooltip("Active ou désactive le contour dessiné.")]
        public BoolParameter enabledEffect = new BoolParameter(false);

        [Tooltip("Couleur du trait. Noir par défaut.")]
        public ColorParameter outlineColor = new ColorParameter(Color.black);

        [Tooltip("Épaisseur du trait à l'intérieur du contour du sprite, en pixels de l'image source.")]
        public ClampedFloatParameter outlineThickness = new ClampedFloatParameter(1.5f, 0.5f, 8f);

        [Tooltip("Seuil d'alpha qui sépare le sprite de la transparence pour tracer son contour.")]
        public ClampedFloatParameter depthSensitivity = new ClampedFloatParameter(0.02f, 0.0001f, 1f);

        [Tooltip("Seuil de différence de couleur qui trace les détails intérieurs du sprite.")]
        public ClampedFloatParameter normalSensitivity = new ClampedFloatParameter(0.18f, 0.001f, 1f);

        [Tooltip("Nombre de changements de pose du tremblement par seconde. 8 à 12 donne un effet dessiné à la main.")]
        public ClampedFloatParameter jitterFPS = new ClampedFloatParameter(8f, 1f, 24f);

        [Tooltip("Déplacement du contour à chaque pose, en pixels de l'image source. Essaie 1,5 à 2 pour un tremblement visible.")]
        public ClampedFloatParameter jitterStrength = new ClampedFloatParameter(1.5f, 0f, 4f);

        [Tooltip("Échelle du bruit qui fait varier le tracé le long des contours.")]
        public ClampedFloatParameter noiseScale = new ClampedFloatParameter(14f, 1f, 64f);

        [Tooltip("Variation subtile de l'épaisseur du trait.")]
        public ClampedFloatParameter thicknessVariation = new ClampedFloatParameter(0.22f, 0f, 0.75f);

        public bool IsEffectActive() => active && enabledEffect.value && outlineThickness.value > 0f;
    }
}
