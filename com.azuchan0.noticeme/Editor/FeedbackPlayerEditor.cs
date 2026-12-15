using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Azuchan0.NoticeMe.Editor
{
    /// <summary>Inspector of <see cref="FeedbackPlayer"/>: reorderable feedback list, "Add Feedback" menu and play controls.</summary>
    [CustomEditor(typeof(FeedbackPlayer))]
    public class FeedbackPlayerEditor : UnityEditor.Editor
    {
        SerializedProperty playMode, timeMode, intensity, playOnEnable, cooldown, feedbacks, onPlay, onComplete;
        static bool eventsFoldout;
        Action pending;

        static GUIStyle headerStyle;
        static readonly Color ActiveBar = new Color(0.35f, 0.75f, 1f);
        static readonly Color InactiveBar = new Color(0.4f, 0.4f, 0.4f);

        void OnEnable()
        {
            playMode = serializedObject.FindProperty("playMode");
            timeMode = serializedObject.FindProperty("timeMode");
            intensity = serializedObject.FindProperty("intensity");
            playOnEnable = serializedObject.FindProperty("playOnEnable");
            cooldown = serializedObject.FindProperty("cooldown");
            feedbacks = serializedObject.FindProperty("feedbacks");
            onPlay = serializedObject.FindProperty("onPlay");
            onComplete = serializedObject.FindProperty("onComplete");
        }

        /// <inheritdoc/>
        public override bool RequiresConstantRepaint() => Application.isPlaying && ((FeedbackPlayer)target).IsPlaying;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            headerStyle ??= new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleLeft };
            serializedObject.Update();

            EditorGUILayout.PropertyField(playMode);
            EditorGUILayout.PropertyField(timeMode);
            EditorGUILayout.PropertyField(intensity);
            EditorGUILayout.PropertyField(cooldown);
            EditorGUILayout.PropertyField(playOnEnable);

            eventsFoldout = EditorGUILayout.Foldout(eventsFoldout, "Events", true);
            if (eventsFoldout)
            {
                EditorGUILayout.PropertyField(onPlay);
                EditorGUILayout.PropertyField(onComplete);
            }

            EditorGUILayout.Space(6);
            DrawFeedbacks();
            EditorGUILayout.Space(4);
            DrawAddButton();
            EditorGUILayout.Space(6);
            DrawPlayControls();

            if (pending != null)
            {
                pending();
                pending = null;
                serializedObject.ApplyModifiedProperties();
                GUIUtility.ExitGUI();
            }
            serializedObject.ApplyModifiedProperties();
        }

        void DrawFeedbacks()
        {
            var player = (FeedbackPlayer)target;
            EditorGUILayout.LabelField($"Feedbacks ({feedbacks.arraySize})   —   total {player.TotalDuration:0.00}s", EditorStyles.boldLabel);

            if (feedbacks.arraySize == 0)
                EditorGUILayout.HelpBox("No feedback yet. Click \"Add Feedback\" below.", MessageType.Info);

            for (int i = 0; i < feedbacks.arraySize; i++)
            {
                var element = feedbacks.GetArrayElementAtIndex(i);
                if (element.managedReferenceValue == null)
                {
                    using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
                    {
                        EditorGUILayout.LabelField("Missing feedback type (renamed or deleted script)");
                        if (GUILayout.Button("Remove", GUILayout.Width(70))) { int removed = i; pending = () => feedbacks.DeleteArrayElementAtIndex(removed); }
                    }
                    continue;
                }

                DrawFeedback(element, i);
            }
        }

        void DrawFeedback(SerializedProperty element, int index)
        {
            var feedback = (Feedback)element.managedReferenceValue;
            var active = element.FindPropertyRelative("active");

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                var header = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight + 2);
                EditorGUI.DrawRect(new Rect(header.x - 3, header.y, 3, header.height), active.boolValue ? ActiveBar : InactiveBar);

                var toggleRect = new Rect(header.x + 14, header.y + 1, 18, header.height);
                var labelRect = new Rect(header.x + 34, header.y, header.width - 34 - 155, header.height);
                var timeRect = new Rect(header.xMax - 150, header.y, 70, header.height);
                var buttonsRect = new Rect(header.xMax - 78, header.y, 78, header.height);

                element.isExpanded = EditorGUI.Foldout(new Rect(header.x, header.y, 12, header.height), element.isExpanded, GUIContent.none, true);
                active.boolValue = EditorGUI.Toggle(toggleRect, active.boolValue);
                if (GUI.Button(labelRect, feedback.DisplayName, headerStyle))
                    element.isExpanded = !element.isExpanded;

                var timing = feedback.delay > 0f ? $"+{feedback.delay:0.##}s  {feedback.Duration:0.##}s" : $"{feedback.Duration:0.##}s";
                EditorGUI.LabelField(timeRect, timing, EditorStyles.miniLabel);

                if (feedback.IsRunning)
                    EditorGUI.DrawRect(new Rect(header.x, header.yMax - 2, header.width, 2), ActiveBar);

                var third = buttonsRect.width / 3f;
                using (new EditorGUI.DisabledScope(index == 0))
                    if (GUI.Button(new Rect(buttonsRect.x, buttonsRect.y, third, buttonsRect.height), "▲", EditorStyles.miniButtonLeft))
                        pending = () => feedbacks.MoveArrayElement(index, index - 1);
                using (new EditorGUI.DisabledScope(index == feedbacks.arraySize - 1))
                    if (GUI.Button(new Rect(buttonsRect.x + third, buttonsRect.y, third, buttonsRect.height), "▼", EditorStyles.miniButtonMid))
                        pending = () => feedbacks.MoveArrayElement(index, index + 1);
                if (GUI.Button(new Rect(buttonsRect.x + 2 * third, buttonsRect.y, third, buttonsRect.height), "✕", EditorStyles.miniButtonRight))
                    pending = () => feedbacks.DeleteArrayElementAtIndex(index);

                if (element.isExpanded)
                {
                    EditorGUILayout.Space(2);
                    using (new EditorGUI.IndentLevelScope())
                    {
                        var child = element.Copy();
                        var end = element.GetEndProperty();
                        bool enterChildren = true;
                        while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
                        {
                            enterChildren = false;
                            if (child.name == "active") continue;
                            EditorGUILayout.PropertyField(child, true);
                        }
                    }

                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.FlexibleSpace();
                        if (GUILayout.Button("Duplicate", EditorStyles.miniButton, GUILayout.Width(80)))
                            pending = () => Duplicate(feedback, index);
                    }
                }
            }
        }

        void Duplicate(Feedback source, int index)
        {
            var copy = (Feedback)Activator.CreateInstance(source.GetType());
            EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(source), copy);
            feedbacks.InsertArrayElementAtIndex(index);
            var element = feedbacks.GetArrayElementAtIndex(index + 1);
            element.managedReferenceValue = copy;
            element.isExpanded = true;
        }

        void DrawAddButton()
        {
            var rect = GUILayoutUtility.GetRect(new GUIContent("Add Feedback"), GUI.skin.button, GUILayout.Height(24));
            if (!GUI.Button(rect, "+  Add Feedback"))
                return;

            var menu = new GenericMenu();
            var types = TypeCache.GetTypesDerivedFrom<Feedback>()
                .Where(t => !t.IsAbstract && !t.IsGenericType && t.GetConstructor(Type.EmptyTypes) != null)
                .OrderBy(FeedbackMenuAttribute.GetPath);

            foreach (var type in types)
            {
                var captured = type;
                menu.AddItem(new GUIContent(FeedbackMenuAttribute.GetPath(type)), false, () => AddFeedback(captured));
            }
            menu.DropDown(rect);
        }

        void AddFeedback(Type type)
        {
            serializedObject.Update();
            feedbacks.arraySize++;
            var element = feedbacks.GetArrayElementAtIndex(feedbacks.arraySize - 1);
            element.managedReferenceValue = Activator.CreateInstance(type);
            element.isExpanded = true;
            serializedObject.ApplyModifiedProperties();
        }

        void DrawPlayControls()
        {
            var player = (FeedbackPlayer)target;
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter Play Mode to preview the feedbacks.", MessageType.None);
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("▶  Play", GUILayout.Height(26))) player.Play();
                using (new EditorGUI.DisabledScope(!player.IsPlaying))
                    if (GUILayout.Button("■  Stop", GUILayout.Height(26))) player.Stop();
            }
        }
    }
}
