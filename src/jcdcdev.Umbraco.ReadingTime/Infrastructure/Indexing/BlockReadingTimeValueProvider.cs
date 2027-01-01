using jcdcdev.Umbraco.ReadingTime.Core.PropertyEditors;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Search.Indexing;
using Umbraco.Cms.Core.Search.Indexing.Collection;
using Umbraco.Extensions;

namespace jcdcdev.Umbraco.ReadingTime.Infrastructure.Indexing;

/// <summary>
/// Reads the text in a block list or block grid, nested blocks included, through the property value handlers
/// Umbraco uses to index it.
/// </summary>
public class BlockReadingTimeValueProvider(PropertyValueHandlerCollection propertyValueHandlers) : ReadingTimeValueProviderBase
{
    public override bool CanConvert(IPropertyType type) =>
        type.PropertyEditorAlias is Constants.PropertyEditors.Aliases.BlockGrid or Constants.PropertyEditors.Aliases.BlockList;

    public override TimeSpan? GetReadingTime(IProperty property, string? culture, string? segment, IContentBase content, ReadingTimeConfiguration config)
    {
        var handler = propertyValueHandlers.GetPropertyValueHandler(property.PropertyType);
        if (handler is null)
        {
            return null;
        }

        // A block editor that doesn't vary by culture can hold blocks that do: on a page that varies by culture its
        // fields come back once for each culture as well as invariant, so keep the ones for this culture.
        var fields = handler
            .GetIndexFields(property, PropertyCulture(property, culture), PropertySegment(property, segment), false, content)
            .Where(field => field.Culture is null || field.Culture.InvariantEquals(culture))
            .Where(field => field.Segment is null || field.Segment.InvariantEquals(segment));

        return ProcessIndexFields(fields, config.WordsPerMinute);
    }
}
