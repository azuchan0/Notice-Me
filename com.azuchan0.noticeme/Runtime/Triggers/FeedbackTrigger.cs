using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Azuchan0.NoticeMe
{
    /// <summary>
    /// Plays <see cref="FeedbackPlayer"/>s in response to UI events: hover, press, release, click,
    /// selection and submit. Add it next to a Button (or any UI element receiving raycasts).
    /// </summary>
    /// <remarks>Requires an EventSystem in the scene, like any uGUI interaction.</remarks>
    [AddComponentMenu("Notice Me!/Feedback Trigger")]
    [DisallowMultipleComponent]
    public class FeedbackTrigger : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, IPointerClickHandler,
        ISelectHandler, IDeselectHandler, ISubmitHandler
    {
        [Tooltip("Ignore events while the Selectable (Button, Toggle...) on this GameObject is not interactable.")]
        [SerializeField] bool respectInteractable = true;

        [Tooltip("Played when the pointer enters the element.")]
        [SerializeField] FeedbackPlayer onPointerEnter;
        [Tooltip("Played when the pointer leaves the element.")]
        [SerializeField] FeedbackPlayer onPointerExit;
        [Tooltip("Played when the element is pressed.")]
        [SerializeField] FeedbackPlayer onPointerDown;
        [Tooltip("Played when the element is released.")]
        [SerializeField] FeedbackPlayer onPointerUp;
        [Tooltip("Played on a complete click (press and release on the element).")]
        [SerializeField] FeedbackPlayer onClick;
        [Tooltip("Played when the element is selected (keyboard / gamepad navigation).")]
        [SerializeField] FeedbackPlayer onSelect;
        [Tooltip("Played when the element is deselected.")]
        [SerializeField] FeedbackPlayer onDeselect;
        [Tooltip("Played when the element is submitted (Enter / gamepad A).")]
        [SerializeField] FeedbackPlayer onSubmit;

        Selectable selectable;

        /// <summary>Player used for <see cref="IPointerEnterHandler"/>.</summary>
        public FeedbackPlayer PointerEnter { get => onPointerEnter; set => onPointerEnter = value; }
        /// <summary>Player used for <see cref="IPointerExitHandler"/>.</summary>
        public FeedbackPlayer PointerExit { get => onPointerExit; set => onPointerExit = value; }
        /// <summary>Player used for <see cref="IPointerDownHandler"/>.</summary>
        public FeedbackPlayer PointerDown { get => onPointerDown; set => onPointerDown = value; }
        /// <summary>Player used for <see cref="IPointerUpHandler"/>.</summary>
        public FeedbackPlayer PointerUp { get => onPointerUp; set => onPointerUp = value; }
        /// <summary>Player used for <see cref="IPointerClickHandler"/>.</summary>
        public FeedbackPlayer Click { get => onClick; set => onClick = value; }
        /// <summary>Player used for <see cref="ISelectHandler"/>.</summary>
        public FeedbackPlayer Select { get => onSelect; set => onSelect = value; }
        /// <summary>Player used for <see cref="IDeselectHandler"/>.</summary>
        public FeedbackPlayer Deselect { get => onDeselect; set => onDeselect = value; }
        /// <summary>Player used for <see cref="ISubmitHandler"/>.</summary>
        public FeedbackPlayer Submit { get => onSubmit; set => onSubmit = value; }

        void Awake() => selectable = GetComponent<Selectable>();

        void Trigger(FeedbackPlayer player)
        {
            if (player == null)
                return;
            if (respectInteractable && selectable != null && !selectable.IsInteractable())
                return;
            player.Play();
        }

        /// <inheritdoc/>
        public void OnPointerEnter(PointerEventData eventData) => Trigger(onPointerEnter);
        /// <inheritdoc/>
        public void OnPointerExit(PointerEventData eventData) => Trigger(onPointerExit);
        /// <inheritdoc/>
        public void OnPointerDown(PointerEventData eventData) => Trigger(onPointerDown);
        /// <inheritdoc/>
        public void OnPointerUp(PointerEventData eventData) => Trigger(onPointerUp);
        /// <inheritdoc/>
        public void OnPointerClick(PointerEventData eventData) => Trigger(onClick);
        /// <inheritdoc/>
        public void OnSelect(BaseEventData eventData) => Trigger(onSelect);
        /// <inheritdoc/>
        public void OnDeselect(BaseEventData eventData) => Trigger(onDeselect);
        /// <inheritdoc/>
        public void OnSubmit(BaseEventData eventData) => Trigger(onSubmit);
    }
}
