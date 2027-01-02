using jcdcdev.Umbraco.ReadingTime.Core.PropertyEditors;
using jcdcdev.Umbraco.ReadingTime.Infrastructure.Indexing;
using Moq;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Services;

namespace jcdcdev.Umbraco.ReadingTime.Tests;

public class ReadingTimeValueProviderTests
{
    [Fact]
    public void ReadingTimeTextValueProvider_UsesUnpublishedValue()
    {
        var publishedText = Words(200);
        var unpublishedText = Words(400);
        var property = new Mock<IProperty>();
        property.Setup(x => x.GetValue("en-GB", null, true)).Returns(publishedText);
        property.Setup(x => x.GetValue("en-GB", null, false)).Returns(unpublishedText);

        var provider = new ReadingTimeTextValueProvider();
        var config = new ReadingTimeConfiguration { WordsPerMinute = 200 };

        var result = provider.GetReadingTime(property.Object, "en-GB", null, ["en-GB"], config);

        Assert.Equal(TimeSpan.FromMinutes(2), result);
        property.Verify(x => x.GetValue("en-GB", null, false), Times.Once);
        property.Verify(x => x.GetValue("en-GB", null, true), Times.Never);
    }

    [Fact]
    public void ReadingTimeTextValueProvider_ReturnsNullWhenUnpublishedValueIsMissing()
    {
        var property = new Mock<IProperty>();
        property.Setup(x => x.GetValue("en-GB", null, true)).Returns(Words(200));
        property.Setup(x => x.GetValue("en-GB", null, false)).Returns((object?)null);

        var provider = new ReadingTimeTextValueProvider();
        var config = new ReadingTimeConfiguration { WordsPerMinute = 200 };

        var result = provider.GetReadingTime(property.Object, "en-GB", null, ["en-GB"], config);

        Assert.Null(result);
        property.Verify(x => x.GetValue("en-GB", null, false), Times.Once);
        property.Verify(x => x.GetValue("en-GB", null, true), Times.Never);
    }

    [Fact]
    public void BlockReadingTimeValueProvider_UsesUnpublishedIndexValues()
    {
        var publishedValues = new[]
        {
            new IndexValue
            {
                Culture = "en-GB",
                FieldName = "richText",
                Values = new object?[] { Words(200) }
            }
        };
        var unpublishedValues = new[]
        {
            new IndexValue
            {
                Culture = "en-GB",
                FieldName = "richText",
                Values = new object?[] { Words(400) }
            }
        };

        var property = new Mock<IProperty>();
        var converter = new Mock<IBlockValuePropertyIndexValueFactory>();
        converter
            .Setup(x => x.GetIndexValues(
                property.Object,
                "en-GB",
                null,
                true,
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<IDictionary<Guid, IContentType>>()))
            .Returns(publishedValues);
        converter
            .Setup(x => x.GetIndexValues(
                property.Object,
                "en-GB",
                null,
                false,
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<IDictionary<Guid, IContentType>>()))
            .Returns(unpublishedValues);

        var contentTypeService = new Mock<IContentTypeService>();
        contentTypeService.Setup(x => x.GetAll()).Returns(Array.Empty<IContentType>());

        var provider = new BlockReadingTimeValueProvider(converter.Object, contentTypeService.Object);
        var config = new ReadingTimeConfiguration { WordsPerMinute = 200 };

        var result = provider.GetReadingTime(property.Object, "en-GB", null, ["en-GB"], config);

        Assert.Equal(TimeSpan.FromMinutes(2), result);
        converter.Verify(
            x => x.GetIndexValues(
                property.Object,
                "en-GB",
                null,
                false,
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<IDictionary<Guid, IContentType>>()),
            Times.Once);
        converter.Verify(
            x => x.GetIndexValues(
                property.Object,
                "en-GB",
                null,
                true,
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<IDictionary<Guid, IContentType>>()),
            Times.Never);
    }

    private static string Words(int count) => string.Join(' ', Enumerable.Repeat("word", count));
}
