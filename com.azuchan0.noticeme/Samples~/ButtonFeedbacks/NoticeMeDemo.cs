using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Azuchan0.NoticeMe.Samples
{
    /// <summary>
    /// Builds a small UI at runtime that showcases every built-in feedback.
    /// Add this component to an empty GameObject in an empty scene and press Play.
    /// </summary>
    [AddComponentMenu("Notice Me!/Samples/Notice Me Demo")]
    public class NoticeMeDemo : MonoBehaviour
    {
        [Tooltip("Optional click sound used by the 'Sound' button.")]
        [SerializeField] AudioClip clickSound;

        static readonly Color Background = new Color(0.11f, 0.12f, 0.16f);
        static readonly Color ButtonColor = new Color(0.25f, 0.47f, 0.95f);
        static readonly Color Accent = new Color(1f, 0.82f, 0.3f);

        Font font;
        RectTransform panel;
        ParticleSystem sparkles;

        void Start()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureEventSystem();
            EnsureCamera();
            BuildBackdrop();
            BuildCanvas();
            BuildSparkles();

            AddButton("Scale Punch", player =>
            {
                player.Add<ScalePunchFeedback>().punch = new Vector3(0.25f, 0.25f, 0f);
            });

            AddButton("Shake", player =>
            {
                var shake = player.Add<PositionShakeFeedback>();
                shake.amplitude = new Vector3(14f, 6f, 0f);
                shake.duration = 0.35f;
            });

            AddButton("Wobble", player =>
            {
                var wobble = player.Add<RotationShakeFeedback>();
                wobble.amplitude = new Vector3(0f, 0f, 18f);
                wobble.frequency = 12f;
                wobble.duration = 0.4f;
            });

            AddButton("Color Flash", player =>
            {
                player.Add<ColorFlashFeedback>().color = Accent;
            });

            AddButton("Panel Fade", player =>
            {
                var fade = player.Add<CanvasGroupFadeFeedback>();
                fade.target = panel.GetComponent<CanvasGroup>();
                fade.alpha = 0.25f;
                fade.duration = 0.5f;
            });

            AddButton("Camera Shake", player =>
            {
                var shake = player.Add<CameraShakeFeedback>();
                shake.amplitude = new Vector3(0.3f, 0.3f, 0f);
                shake.duration = 0.4f;
            });

            AddButton("Particles", player =>
            {
                var particles = player.Add<ParticlesFeedback>();
                particles.particles = sparkles;
                particles.burst = 40;
            });

            AddButton("Sound", player =>
            {
                var audio = player.Add<AudioFeedback>();
                audio.clips = clickSound != null ? new[] { clickSound } : new[] { CreateBeep() };
            });

            AddButton("Combo (sequence)", player =>
            {
                player.PlayMode = FeedbackPlayMode.Sequential;
                var squash = player.Add<ScalePunchFeedback>();
                squash.punch = new Vector3(0.3f, -0.2f, 0f);
                squash.duration = 0.2f;
                player.Add<ColorFlashFeedback>().color = Accent;
                var shake = player.Add<CameraShakeFeedback>();
                shake.duration = 0.25f;
                var particles = player.Add<ParticlesFeedback>();
                particles.particles = sparkles;
                particles.burst = 80;
            });
        }

        delegate void Configure(FeedbackPlayer player);

        void AddButton(string text, Configure configure)
        {
            var go = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panel, false);
            ((RectTransform)go.transform).sizeDelta = new Vector2(260f, 60f);
            go.GetComponent<Image>().color = ButtonColor;

            var label = new GameObject("Label", typeof(RectTransform), typeof(Text));
            label.transform.SetParent(go.transform, false);
            var rect = (RectTransform)label.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var textComponent = label.GetComponent<Text>();
            textComponent.text = text;
            textComponent.font = font;
            textComponent.fontSize = 22;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.color = Color.white;
            textComponent.raycastTarget = false;

            // The click player lives on the button itself, so feedbacks without a target animate the button.
            var clickPlayer = go.AddComponent<FeedbackPlayer>();
            configure(clickPlayer);

            // A subtle hover feedback on a child object (only one FeedbackPlayer per GameObject).
            var hoverGo = new GameObject("Hover Feedback", typeof(RectTransform));
            hoverGo.transform.SetParent(go.transform, false);
            var hoverPlayer = hoverGo.AddComponent<FeedbackPlayer>();
            var hover = hoverPlayer.Add<ScalePunchFeedback>();
            hover.target = go.transform;
            hover.punch = new Vector3(0.06f, 0.06f, 0f);
            hover.duration = 0.2f;

            var trigger = go.AddComponent<FeedbackTrigger>();
            trigger.PointerEnter = hoverPlayer;
            trigger.Click = clickPlayer;
            trigger.Submit = clickPlayer;
        }

        void BuildCanvas()
        {
            var canvasGo = new GameObject("Notice Me! Demo Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = Camera.main;
            canvas.planeDistance = 5f;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            var title = new GameObject("Title", typeof(RectTransform), typeof(Text));
            title.transform.SetParent(canvasGo.transform, false);
            var titleRect = (RectTransform)title.transform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.sizeDelta = new Vector2(0f, 110f);
            var titleText = title.GetComponent<Text>();
            titleText.text = "Notice Me!  —  click the buttons";
            titleText.font = font;
            titleText.fontSize = 40;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = Color.white;

            var panelGo = new GameObject("Buttons", typeof(RectTransform), typeof(CanvasGroup), typeof(GridLayoutGroup));
            panelGo.transform.SetParent(canvasGo.transform, false);
            panel = (RectTransform)panelGo.transform;
            panel.sizeDelta = new Vector2(860f, 300f);
            panel.anchoredPosition = new Vector2(0f, -40f);
            var grid = panelGo.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(260f, 60f);
            grid.spacing = new Vector2(24f, 24f);
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
        }

        // World-space dots behind the UI, so the camera shake is visible (the canvas follows the camera).
        void BuildBackdrop()
        {
            var camera = Camera.main.transform;
            var root = new GameObject("Backdrop").transform;
            root.SetPositionAndRotation(camera.position + camera.forward * 8f, camera.rotation);
            var material = new Material(Shader.Find("Sprites/Default")) { color = new Color(1f, 1f, 1f, 0.08f) };
            for (int x = -9; x <= 9; x++)
            for (int y = -5; y <= 5; y++)
            {
                var dot = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(dot.GetComponent<Collider>());
                dot.transform.SetParent(root, false);
                dot.transform.localPosition = new Vector3(x * 0.9f, y * 0.9f, 0f);
                dot.transform.localScale = Vector3.one * 0.12f;
                dot.GetComponent<MeshRenderer>().sharedMaterial = material;
            }
        }

        void BuildSparkles()
        {
            var go = new GameObject("Sparkles", typeof(ParticleSystem));
            go.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 4f;
            sparkles = go.GetComponent<ParticleSystem>();
            sparkles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = sparkles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
            main.startColor = new ParticleSystem.MinMaxGradient(Accent, Color.white);
            main.gravityModifier = 0.8f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.useUnscaledTime = true;

            var emission = sparkles.emission;
            emission.rateOverTime = 0f;

            var shape = sparkles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.sortingOrder = 100;
        }

        static AudioClip CreateBeep()
        {
            const int sampleRate = 44100;
            const float length = 0.08f;
            var samples = new float[(int)(sampleRate * length)];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = 1f - i / (float)samples.Length;
                samples[i] = Mathf.Sin(2f * Mathf.PI * 880f * t) * envelope * 0.4f;
            }
            var clip = AudioClip.Create("Beep", samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
                return;
#if ENABLE_INPUT_SYSTEM
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
#else
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
#endif
        }

        static void EnsureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                go.tag = "MainCamera";
                go.transform.position = new Vector3(0f, 0f, -10f);
                camera = go.GetComponent<Camera>();
            }
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Background;
        }
    }
}
