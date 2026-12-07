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

        [Tooltip("Épaisseur du trait en pixels écran.")]
        public ClampedFloatParameter outlineThickness = new ClampedFloatParameter(1.5f, 0.5f, 8f);

        [Tooltip("Seuil de différence de profondeur qui crée un contour.")]
        public ClampedFloatParameter depthSensitivity = new ClampedFloatParameter(0.02f, 0.0001f, 1f);

        [Tooltip("Seuil de différence de normales qui crée un contour.")]
        public ClampedFloatParameter normalSensitivity = new ClampedFloatParameter(0.18f, 0.001f, 1f);

        [Tooltip("Nombre de changements de pose du tremblement par seconde. 8 à 12 donne un effet dessiné à la main.")]
        public ClampedFloatParameter jitterFPS = new ClampedFloatParameter(8f, 1f, 24f);

        [Tooltip("Amplitude du décalage des échantillons, en pixels.")]
        public ClampedFloatParameter jitterStrength = new ClampedFloatParameter(0.75f, 0f, 4f);

        [Tooltip("Échelle du bruit qui fait varier le tracé le long des contours.")]
        public ClampedFloatParameter noiseScale = new ClampedFloatParameter(14f, 1f, 64f);

        [Tooltip("Variation subtile de l'épaisseur du trait.")]
        public ClampedFloatParameter thicknessVariation = new ClampedFloatParameter(0.22f, 0f, 0.75f);

        public bool IsEffectActive() => active && enabledEffect.value && outlineThickness.value > 0f;
    }
}
