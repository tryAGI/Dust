
#nullable enable

namespace Dust
{
    /// <summary>
    /// Delimiter of the csv format (defaults to comma). `semicolon` is meant for Excel in<br/>
    /// locales where the comma is the decimal separator: the file is delimited with `;`<br/>
    /// and starts with a UTF-8 byte order mark. Cells and columns are otherwise the same,<br/>
    /// and cells holding a `;`, such as the lists of `userGroupIds`, are quoted. Not<br/>
    /// accepted with the ndjson format.
    /// </summary>
    public enum CreateWAnalyticsConsumptionExportRequestCsvDelimiter
    {
        /// <summary>
        /// the file is delimited with `;`
        /// </summary>
        Comma,
        /// <summary>
        ///
        /// </summary>
        Semicolon,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateWAnalyticsConsumptionExportRequestCsvDelimiterExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateWAnalyticsConsumptionExportRequestCsvDelimiter value)
        {
            return value switch
            {
                CreateWAnalyticsConsumptionExportRequestCsvDelimiter.Comma => "comma",
                CreateWAnalyticsConsumptionExportRequestCsvDelimiter.Semicolon => "semicolon",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateWAnalyticsConsumptionExportRequestCsvDelimiter? ToEnum(string value)
        {
            return value switch
            {
                "comma" => CreateWAnalyticsConsumptionExportRequestCsvDelimiter.Comma,
                "semicolon" => CreateWAnalyticsConsumptionExportRequestCsvDelimiter.Semicolon,
                _ => null,
            };
        }
    }
}