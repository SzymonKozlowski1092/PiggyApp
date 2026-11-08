using Google.Cloud.Vision.V1;
using PiggyApp.Shared.Integrations.Ocr.Services.Google;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class GoogleDocumentTextReaderTests
{
    [Fact]
    public void SeparateNameAndPriceBlocks_AreJoinedIntoPhysicalRows()
    {
        var annotation = Annotation(
            Block(Word("Chleb", 10, 30), Word("Mleko", 10, 60)),
            Block(Word("4,99A", 260, 30), Word("3,50B", 260, 60)));
        annotation.Text = "Chleb\nMleko\n4,99A\n3,50B";

        Assert.Equal("Chleb 4,99A\nMleko 3,50B", GoogleDocumentTextReader.Read(annotation));
    }

    [Fact]
    public void WrappedNameAndQuantityRows_RemainSeparateAndWordsFollowHorizontalOrder()
    {
        var annotation = Annotation(Block(
            Word("2,99B", 260, 60), Word("Mleko", 10, 30), Word("3,2%", 80, 30),
            Word("1", 10, 60), Word("x", 50, 60), Word("2,99", 90, 60),
            Word("SUMA", 10, 95), Word("2,99", 260, 95)));

        Assert.Equal("Mleko 3,2%\n1 x 2,99 2,99B\nSUMA 2,99", GoogleDocumentTextReader.Read(annotation));
    }

    [Theory]
    [InlineData(-12)]
    [InlineData(14)]
    public void SkewedReceipt_RejoinsDistantColumns(int degrees)
    {
        var annotation = Annotation(
            Block(Word("Chleb", 10, 30, degrees), Word("Mleko", 10, 60, degrees)),
            Block(Word("4,99A", 400, 30, degrees), Word("3,50B", 400, 60, degrees)));

        Assert.Equal("Chleb 4,99A\nMleko 3,50B", GoogleDocumentTextReader.Read(annotation));
    }

    [Fact]
    public void DifferentFontHeightsOnSameBaseline_StayInOneRow()
    {
        var largeTotal = Word("SUMA", 10, 25, height: 25);
        var smallAmount = Word("7,99", 260, 35, height: 15);

        Assert.Equal("SUMA 7,99", GoogleDocumentTextReader.Read(Annotation(Block(largeTotal, smallAmount))));
    }

    [Fact]
    public void MissingGeometryForAnyWord_FallsBackToFullTextWithoutLosingThatWord()
    {
        var unlocated = Word("4,99A", 260, 30);
        unlocated.BoundingBox = null;
        var annotation = Annotation(Block(Word("Chleb", 10, 30), unlocated));
        annotation.Text = "Chleb\n4,99A";

        Assert.Equal(annotation.Text, GoogleDocumentTextReader.Read(annotation));
    }

    [Fact]
    public void DegenerateGeometry_FallsBackToFullText()
    {
        var word = Word("Chleb", 10, 30);
        word.BoundingBox = new BoundingPoly { Vertices = { new Vertex(), new Vertex(), new Vertex(), new Vertex() } };
        var annotation = Annotation(Block(word));
        annotation.Text = "Chleb 4,99A";

        Assert.Equal(annotation.Text, GoogleDocumentTextReader.Read(annotation));
    }

    [Fact]
    public void TextOnlyAnnotation_IsPreserved()
    {
        var annotation = new TextAnnotation { Text = "Chleb\n1 x 4,99 4,99A\nSUMA 4,99" };

        Assert.Equal(annotation.Text, GoogleDocumentTextReader.Read(annotation));
    }

    [Fact]
    public void NormalizedVertices_AreScaledUsingPageDimensions()
    {
        var name = Word("Chleb", 10, 30);
        var price = Word("4,99A", 260, 30);
        foreach (var word in new[] { name, price })
        {
            var normalized = word.BoundingBox.Vertices.Select(vertex =>
                new NormalizedVertex { X = vertex.X / 500f, Y = vertex.Y / 1000f }).ToArray();
            word.BoundingBox.Vertices.Clear();
            word.BoundingBox.NormalizedVertices.Add(normalized);
        }

        Assert.Equal("Chleb 4,99A", GoogleDocumentTextReader.Read(Annotation(Block(name), Block(price))));
    }

    private static TextAnnotation Annotation(params Block[] blocks) => new()
    {
        Pages = { new Page { Width = 500, Height = 1000, Blocks = { blocks } } }
    };

    private static Block Block(params Word[] words) => new()
    {
        Paragraphs = { new Paragraph { Words = { words } } }
    };

    private static Word Word(string text, int x, int y, int degrees = 0, int height = 15)
    {
        var angle = degrees * Math.PI / 180;
        var word = new Word();
        word.Symbols.Add(text.Select(character => new Symbol { Text = character.ToString() }));
        word.BoundingBox = new BoundingPoly();
        foreach (var (vertexX, vertexY) in new[] { (x, y), (x + 40, y), (x + 40, y + height), (x, y + height) })
        {
            word.BoundingBox.Vertices.Add(new Vertex
            {
                X = (int)Math.Round(vertexX * Math.Cos(angle) - vertexY * Math.Sin(angle)) + 100,
                Y = (int)Math.Round(vertexX * Math.Sin(angle) + vertexY * Math.Cos(angle)) + 100
            });
        }

        return word;
    }
}
