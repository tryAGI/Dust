
#nullable enable

namespace Dust
{
    /// <summary>
    /// The role to give, or `none` to remove access. `reader` requires explicit sharing of agents and skills to be enabled on the workspace.<br/>
    /// Example: editor
    /// </summary>
    public enum ResourceAccessChangeVariant1Role
    {
        /// <summary>
        ///
        /// </summary>
        Editor,
        /// <summary>
        ///
        /// </summary>
        None,
        /// <summary>
        ///
        /// </summary>
        Reader,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResourceAccessChangeVariant1RoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResourceAccessChangeVariant1Role value)
        {
            return value switch
            {
                ResourceAccessChangeVariant1Role.Editor => "editor",
                ResourceAccessChangeVariant1Role.None => "none",
                ResourceAccessChangeVariant1Role.Reader => "reader",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResourceAccessChangeVariant1Role? ToEnum(string value)
        {
            return value switch
            {
                "editor" => ResourceAccessChangeVariant1Role.Editor,
                "none" => ResourceAccessChangeVariant1Role.None,
                "reader" => ResourceAccessChangeVariant1Role.Reader,
                _ => null,
            };
        }
    }
}