using System;
using System.Text.RegularExpressions;

namespace Azuchan0.NoticeMe
{
    /// <summary>
    /// Sets the path of a <see cref="Feedback"/> type in the inspector's "Add Feedback" menu,
    /// for example <c>[FeedbackMenu("Transform/Scale Punch")]</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class FeedbackMenuAttribute : Attribute
    {
        /// <summary>Menu path, using '/' to create sub-menus.</summary>
        public string Path { get; }

        /// <summary>Creates the attribute.</summary>
        /// <param name="path">Menu path, using '/' to create sub-menus.</param>
        public FeedbackMenuAttribute(string path) => Path = path;

        /// <summary>Returns the menu path of a feedback type, or "Custom/&lt;Name&gt;" when it has no attribute.</summary>
        public static string GetPath(Type type)
        {
            if (type == null)
                return string.Empty;
            var attribute = (FeedbackMenuAttribute)GetCustomAttribute(type, typeof(FeedbackMenuAttribute));
            return attribute != null && !string.IsNullOrEmpty(attribute.Path) ? attribute.Path : "Custom/" + Nicify(type.Name);
        }

        /// <summary>Returns the last part of the menu path of a feedback type.</summary>
        public static string GetName(Type type)
        {
            var path = GetPath(type);
            var slash = path.LastIndexOf('/');
            return slash >= 0 ? path.Substring(slash + 1) : path;
        }

        static string Nicify(string typeName)
        {
            if (typeName.EndsWith("Feedback") && typeName.Length > "Feedback".Length)
                typeName = typeName.Substring(0, typeName.Length - "Feedback".Length);
            return Regex.Replace(typeName, "(?<=[a-z0-9])([A-Z])", " $1");
        }
    }
}
