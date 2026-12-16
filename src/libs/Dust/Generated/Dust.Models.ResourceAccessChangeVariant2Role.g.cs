
#nullable enable

namespace Dust
{
    /// <summary>
    /// The role to give, or `none` to remove access. `reader` requires explicit sharing of agents and skills to be enabled on the workspace.<br/>
    /// Example: reader
    /// </summary>
    public enum ResourceAccessChangeVariant2Role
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
    public static class ResourceAccessChangeVariant2RoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResourceAccessChangeVariant2Role value)
        {
            return value switch
            {
                ResourceAccessChangeVariant2Role.Editor => "editor",
                ResourceAccessChangeVariant2Role.None => "none",
                ResourceAccessChangeVariant2Role.Reader => "reader",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResourceAccessChangeVariant2Role? ToEnum(string value)
        {
            return value switch
            {
                "editor" => ResourceAccessChangeVariant2Role.Editor,
                "none" => ResourceAccessChangeVariant2Role.None,
                "reader" => ResourceAccessChangeVariant2Role.Reader,
                _ => null,
            };
        }
    }
}