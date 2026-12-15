using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Azuchan0.NoticeMe.Editor
{
    /// <summary>Editor shortcuts that set up common feedbacks in one click.</summary>
    public static class NoticeMeMenus
    {
        const string ContextPath = "CONTEXT/Selectable/Notice Me!/";

        /// <summary>Adds hover, press and click feedbacks to a Button, Toggle or any Selectable.</summary>
        [MenuItem(ContextPath + "Add Button Feedbacks")]
        static void AddButtonFeedbacks(MenuCommand command)
        {
            var selectable = (Selectable)command.context;
            SetupButton(selectable.gameObject);
        }

        /// <summary>Adds button feedbacks to every selected GameObject that has a Selectable.</summary>
        [MenuItem("GameObject/Notice Me!/Add Button Feedbacks", false, 20)]
        static void AddButtonFeedbacksToSelection()
        {
            foreach (var go in Selection.gameObjects)
                if (go.GetComponent<Selectable>() != null)
                    SetupButton(go);
        }

        [MenuItem("GameObject/Notice Me!/Add Button Feedbacks", true)]
        static bool ValidateSelection()
        {
            foreach (var go in Selection.gameObjects)
                if (go.GetComponent<Selectable>() != null)
                    return true;
            return false;
        }

        /// <summary>
        /// Creates three child players ("Hover", "Press", "Click") on <paramref name="target"/> with sensible
        /// defaults and wires them to a <see cref="FeedbackTrigger"/>.
        /// </summary>
        public static FeedbackTrigger SetupButton(GameObject target)
        {
            Undo.SetCurrentGroupName("Add Button Feedbacks");
            int group = Undo.GetCurrentGroup();

            var trigger = target.GetComponent<FeedbackTrigger>();
            if (trigger == null)
                trigger = Undo.AddComponent<FeedbackTrigger>(target);

            var hover = CreatePlayer(target, "Feedback - Hover");
            var scale = hover.Add<ScalePunchFeedback>();
            scale.target = target.transform;
            scale.punch = new Vector3(0.08f, 0.08f, 0f);
            scale.duration = 0.25f;

            var press = CreatePlayer(target, "Feedback - Press");
            var squash = press.Add<ScalePunchFeedback>();
            squash.target = target.transform;
            squash.punch = new Vector3(-0.1f, -0.1f, 0f);
            squash.duration = 0.15f;

            var click = CreatePlayer(target, "Feedback - Click");
            var flash = click.Add<ColorFlashFeedback>();
            flash.target = target.GetComponent<Graphic>();
            var wobble = click.Add<RotationShakeFeedback>();
            wobble.target = target.transform;
            wobble.duration = 0.3f;

            Undo.RecordObject(trigger, "Wire Feedback Trigger");
            trigger.PointerEnter = hover;
            trigger.PointerDown = press;
            trigger.Click = click;
            trigger.Submit = click;
            EditorUtility.SetDirty(trigger);
            EditorUtility.SetDirty(hover);
            EditorUtility.SetDirty(press);
            EditorUtility.SetDirty(click);

            Undo.CollapseUndoOperations(group);
            return trigger;
        }

        static FeedbackPlayer CreatePlayer(GameObject parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(go, "Create Feedback Player");
            go.transform.SetParent(parent.transform, false);
            return go.AddComponent<FeedbackPlayer>();
        }
    }
}
