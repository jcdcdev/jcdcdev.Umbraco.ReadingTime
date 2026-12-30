using jcdcdev.Umbraco.ReadingTime.Core;
using jcdcdev.Umbraco.ReadingTime.Core.Extensions;
using jcdcdev.Umbraco.ReadingTime.Core.PropertyEditors;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Search.Indexing;
using Umbraco.Extensions;

namespace jcdcdev.Umbraco.ReadingTime.Infrastructure.Indexing;

public abstract class ReadingTimeValueProviderBase : IReadingTimeValueProvider
{
    public abstract bool CanConvert(IPropertyType type);

    public abstract TimeSpan? GetReadingTime(
        IProperty property,
        string? culture,
        string? segment,
        IContentBase content,
        ReadingTimeConfiguration config);

    /// <summary>
    /// The culture to read a property's value in: the requested culture if the property varies by culture, otherwise invariant.
    /// </summary>
    protected static string? PropertyCulture(IProperty property, string? culture) =>
        property.PropertyType.VariesByCulture() ? culture : null;

    /// <summary>
    /// The segment to read a property's value in: the requested segment if the property varies by segment, otherwise none.
    /// </summary>
    protected static string? PropertySegment(IProperty property, string? segment) =>
        property.PropertyType.VariesBySegment() ? segment : null;

    /// <summary>
    /// Adds up the reading time of the text in index fields: headings and body text, not keywords or numbers.
    /// </summary>
    protected TimeSpan ProcessIndexFields(IEnumerable<IndexField> indexFields, int wpm)
    {
        var time = TimeSpan.Zero;
        foreach (var indexField in indexFields)
        {
            var value = indexField.Value;
            var texts = (value.TextsR1 ?? [])
                .Concat(value.TextsR2 ?? [])
                .Concat(value.TextsR3 ?? [])
                .Concat(value.Texts ?? []);

            foreach (var text in texts)
            {
                time += text.GetReadingTime(wpm);
            }
        }

        return time;
    }
}
