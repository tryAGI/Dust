
#nullable enable

namespace Dust
{
    /// <summary>
    /// Scope of the agent configuration. With explicit sharing of agents and skills, visible when the agent is shared with everyone in the workspace, hidden otherwise.<br/>
    /// Example: visible
    /// </summary>
    public enum AgentConfigurationScope
    {
        /// <summary>
        ///
        /// </summary>
        Global,
        /// <summary>
        ///
        /// </summary>
        Hidden,
        /// <summary>
        ///
        /// </summary>
        Visible,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentConfigurationScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentConfigurationScope value)
        {
            return value switch
            {
                AgentConfigurationScope.Global => "global",
                AgentConfigurationScope.Hidden => "hidden",
                AgentConfigurationScope.Visible => "visible",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentConfigurationScope? ToEnum(string value)
        {
            return value switch
            {
                "global" => AgentConfigurationScope.Global,
                "hidden" => AgentConfigurationScope.Hidden,
                "visible" => AgentConfigurationScope.Visible,
                _ => null,
            };
        }
    }
}