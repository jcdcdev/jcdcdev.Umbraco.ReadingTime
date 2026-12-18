using jcdcdev.Umbraco.ReadingTime.Core.PropertyEditors;
using Umbraco.Cms.Core.Models;

namespace jcdcdev.Umbraco.ReadingTime.Core;

public interface IReadingTimeValueProvider
{
    bool CanConvert(IPropertyType type);

    /// <summary>
    /// Gets the reading time of a property's value.
    /// </summary>
    /// <param name="property">The property to read.</param>
    /// <param name="culture">The culture the reading time is calculated for, or null when it doesn't vary by culture. A property that doesn't vary by culture is read invariant.</param>
    /// <param name="segment">The segment the reading time is calculated for, or null. A property that doesn't vary by segment is read without one.</param>
    /// <param name="content">The content the property belongs to.</param>
    /// <param name="config">The reading time data type's configuration.</param>
    TimeSpan? GetReadingTime(IProperty property, string? culture, string? segment, IContentBase content, ReadingTimeConfiguration config);
}
