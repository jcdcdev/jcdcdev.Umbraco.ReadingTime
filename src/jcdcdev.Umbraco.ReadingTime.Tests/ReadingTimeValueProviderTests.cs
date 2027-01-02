using jcdcdev.Umbraco.ReadingTime.Core.PropertyEditors;
using jcdcdev.Umbraco.ReadingTime.Infrastructure.Indexing;
using Moq;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Search.Indexing;
using Umbraco.Cms.Core.Search.Indexing.Collection;

namespace jcdcdev.Umbraco.ReadingTime.Tests;

public class ReadingTimeValueProviderTests
{
    [Fact]
    public void ReadingTimeTextValueProvider_UsesUnpublishedValue()
    {
        var publishedText = Words(200);
        var unpublishedText = Words(400);
        var property = CreateProperty();
        property.Setup(x => x.GetValue("en-GB", null, true)).Returns(publishedText);
        property.Setup(x => x.GetValue("en-GB", null, false)).Returns(unpublishedText);

        var provider = new ReadingTimeTextValueProvider();
        var config = new ReadingTimeConfiguration { WordsPerMinute = 200 };

        var result = provider.GetReadingTime(property.Object, "en-GB", null, Mock.Of<IContentBase>(), config);

        Assert.Equal(TimeSpan.FromMinutes(2), result);
        property.Verify(x => x.GetValue("en-GB", null, false), Times.Once);
        property.Verify(x => x.GetValue("en-GB", null, true), Times.Never);
    }

    [Fact]
    public void ReadingTimeTextValueProvider_ReturnsNullWhenUnpublishedValueIsMissing()
    {
        var property = CreateProperty();
        property.Setup(x => x.GetValue("en-GB", null, true)).Returns(Words(200));
        property.Setup(x => x.GetValue("en-GB", null, false)).Returns((object?)null);

        var provider = new ReadingTimeTextValueProvider();
        var config = new ReadingTimeConfiguration { WordsPerMinute = 200 };

        var result = provider.GetReadingTime(property.Object, "en-GB", null, Mock.Of<IContentBase>(), config);

        Assert.Null(result);
        property.Verify(x => x.GetValue("en-GB", null, false), Times.Once);
        property.Verify(x => x.GetValue("en-GB", null, true), Times.Never);
    }

    [Fact]
    public void BlockReadingTimeValueProvider_UsesUnpublishedIndexFields()
    {
        var property = CreateProperty();
        var handler = new FakePropertyValueHandler();
        var handlers = new PropertyValueHandlerCollection(() => [handler]);
        var provider = new BlockReadingTimeValueProvider(handlers);
        var config = new ReadingTimeConfiguration { WordsPerMinute = 200 };

        var result = provider.GetReadingTime(property.Object, "en-GB", null, Mock.Of<IContentBase>(), config);

        Assert.Equal(TimeSpan.FromMinutes(2), result);
        Assert.Equal(1, handler.Calls);
        Assert.False(handler.Published);
    }

    private static Mock<IProperty> CreateProperty()
    {
        var propertyType = new Mock<IPropertyType>();
        propertyType.SetupGet(x => x.Variations).Returns(ContentVariation.Culture);

        var property = new Mock<IProperty>();
        property.SetupGet(x => x.PropertyType).Returns(propertyType.Object);
        return property;
    }

    private static string Words(int count) => string.Join(' ', Enumerable.Repeat("word", count));

    private sealed class FakePropertyValueHandler : IPropertyValueHandler
    {
        public int Calls { get; private set; }

        public bool Published { get; private set; }

        public bool CanHandle(IPropertyType propertyType) => true;

        public IEnumerable<IndexField> GetIndexFields(
            IProperty property,
            string? culture,
            string? segment,
            bool published,
            IContentBase contentContext)
        {
            Calls++;
            Published = published;
            return
            [
                new IndexField(
                    "richText",
                    new IndexValue { Texts = [Words(published ? 200 : 400)] },
                    culture,
                    segment)
            ];
        }
    }
}
