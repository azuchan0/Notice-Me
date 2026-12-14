using System;
using UnityEngine;
using UnityEngine.UI;

namespace Azuchan0.NoticeMe
{
    /// <summary>
    /// Tints a UI Graphic (Image, Text...), a SpriteRenderer or a Renderer towards a color, following a curve.
    /// </summary>
    [Serializable, FeedbackMenu("Visual/Color Flash")]
    public class ColorFlashFeedback : Feedback
    {
        /// <summary>A Graphic, SpriteRenderer or Renderer. Searched on the player's GameObject when empty.</summary>
        [Tooltip("A Graphic (Image, Text...), SpriteRenderer or Renderer. Searched on the player's GameObject when empty.")]
        public Component target;

        /// <summary>Color reached when the curve equals 1.</summary>
        [Tooltip("Color reached when the curve equals 1.")]
        public Color color = Color.white;

        /// <summary>Blend between the original color (0) and <see cref="color"/> (1) over time.</summary>
        [Tooltip("Blend between the original color (0) and the flash color (1) over time.")]
        public AnimationCurve curve = BumpCurve();

        /// <summary>Shader property used for Renderers (not SpriteRenderers).</summary>
        [Tooltip("Shader color property used for 3D Renderers. URP/HDRP Lit: _BaseColor. Built-in: _Color.")]
        public string colorProperty = "_BaseColor";

        Graphic graphic;
        SpriteRenderer sprite;
        Renderer meshRenderer;
        MaterialPropertyBlock block;
        int propertyId;
        Color original;

        /// <summary>Creates the feedback with a short duration.</summary>
        public ColorFlashFeedback() => duration = 0.2f;

        /// <inheritdoc/>
        protected override void OnPlay()
        {
            var source = target != null ? target : Owner;
            graphic = Find<Graphic>(source);
            sprite = graphic == null ? Find<SpriteRenderer>(source) : null;
            meshRenderer = graphic == null && sprite == null ? Find<Renderer>(source) : null;

            if (graphic != null) original = graphic.color;
            else if (sprite != null) original = sprite.color;
            else if (meshRenderer != null)
            {
                block ??= new MaterialPropertyBlock();
                propertyId = Shader.PropertyToID(colorProperty);
                var material = meshRenderer.sharedMaterial;
                if (material != null && !material.HasProperty(propertyId) && material.HasProperty("_Color"))
                    propertyId = Shader.PropertyToID("_Color");
                original = material != null && material.HasProperty(propertyId) ? material.GetColor(propertyId) : Color.white;
            }
        }

        /// <inheritdoc/>
        protected override void OnUpdate(float t) => Apply(Color.LerpUnclamped(original, color, Mathf.Clamp01(curve.Evaluate(t) * Intensity)));

        /// <inheritdoc/>
        protected override void OnComplete() { }

        /// <inheritdoc/>
        protected override void OnStop() => Apply(original);

        static T Find<T>(Component source) where T : Component
        {
            if (source is T direct) return direct;
            return source.TryGetComponent(out T found) ? found : null;
        }

        void Apply(Color value)
        {
            if (graphic != null) graphic.color = value;
            else if (sprite != null) sprite.color = value;
            else if (meshRenderer != null)
            {
                meshRenderer.GetPropertyBlock(block);
                block.SetColor(propertyId, value);
                meshRenderer.SetPropertyBlock(block);
            }
        }
    }
}
