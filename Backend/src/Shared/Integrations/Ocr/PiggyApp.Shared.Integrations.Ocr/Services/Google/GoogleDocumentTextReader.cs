using Google.Cloud.Vision.V1;

namespace PiggyApp.Shared.Integrations.Ocr.Services.Google;

/// <summary>Restores physical receipt rows when Vision returns names and prices in separate blocks.</summary>
public static class GoogleDocumentTextReader
{
    public static string Read(TextAnnotation annotation)
    {
        ArgumentNullException.ThrowIfNull(annotation);

        if (annotation.Pages.Count == 0)
            return annotation.Text;

        var pages = new List<string>(annotation.Pages.Count);
        foreach (var page in annotation.Pages)
        {
            var words = new List<LocatedWord>();
            foreach (var word in page.Blocks.SelectMany(block => block.Paragraphs).SelectMany(paragraph => paragraph.Words))
            {
                var text = string.Concat(word.Symbols.Select(symbol => symbol.Text));
                if (string.IsNullOrWhiteSpace(text) || !TryGetVertices(word.BoundingBox, page, out var vertices))
                    return annotation.Text;

                var topEdge = vertices[1] - vertices[0];
                var sideEdge = vertices[3] - vertices[0];
                if (topEdge.Length < 1 || sideEdge.Length < 1)
                    return annotation.Text;

                words.Add(new LocatedWord(text, vertices, Math.Atan2(topEdge.Y, topEdge.X)));
            }

            // An incomplete hierarchy must not silently drop text present in the full annotation.
            if (words.Count == 0)
                return annotation.Text;

            var angle = Median(words.Select(word => word.Angle));
            // The receipt parser expects horizontal text; keep Vision's reading order for other layouts.
            if (Math.Abs(angle) > Math.PI / 4)
                return annotation.Text;

            var cosine = Math.Cos(angle);
            var sine = Math.Sin(angle);
            var positioned = words.Select(word => Position(word, cosine, sine))
                .OrderBy(word => word.Baseline).ThenBy(word => word.Left);
            var rows = new List<Row>();
            foreach (var word in positioned)
            {
                var row = rows.LastOrDefault();
                if (row is null || Math.Abs(word.Baseline - row.Baseline) > Math.Min(word.Height, row.Height) * 0.5)
                {
                    row = new Row();
                    rows.Add(row);
                }

                row.Words.Add(word);
            }

            pages.Add(string.Join('\n', rows.Select(row => string.Join(' ',
                row.Words.OrderBy(word => word.Left).Select(word => word.Text)))));
        }

        return string.Join('\n', pages);
    }

    private static PositionedWord Position(LocatedWord word, double cosine, double sine)
    {
        // Remove the dominant page skew before grouping distant name and price columns.
        var vertices = word.Vertices.Select(vertex => new Point(
            vertex.X * cosine + vertex.Y * sine,
            -vertex.X * sine + vertex.Y * cosine)).ToArray();
        return new PositionedWord(word.Text,
            vertices.Min(vertex => vertex.X),
            (vertices[2].Y + vertices[3].Y) / 2,
            Math.Max(1, vertices.Max(vertex => vertex.Y) - vertices.Min(vertex => vertex.Y)));
    }

    private static bool TryGetVertices(BoundingPoly? box, Page page, out Point[] vertices)
    {
        vertices = [];
        if (box?.Vertices.Count == 4)
        {
            vertices = box.Vertices.Select(vertex => new Point(vertex.X, vertex.Y)).ToArray();
            return true;
        }

        if (box?.NormalizedVertices.Count == 4 && page.Width > 0 && page.Height > 0)
        {
            vertices = box.NormalizedVertices.Select(vertex => new Point(
                vertex.X * page.Width, vertex.Y * page.Height)).ToArray();
            return vertices.All(vertex => double.IsFinite(vertex.X) && double.IsFinite(vertex.Y));
        }

        return false;
    }

    private static double Median(IEnumerable<double> values)
    {
        var sorted = values.Order().ToArray();
        var middle = sorted.Length / 2;
        return sorted.Length % 2 == 0 ? (sorted[middle - 1] + sorted[middle]) / 2 : sorted[middle];
    }

    private readonly record struct Point(double X, double Y)
    {
        public double Length => Math.Sqrt(X * X + Y * Y);
        public static Point operator -(Point first, Point second) => new(first.X - second.X, first.Y - second.Y);
    }

    private sealed record LocatedWord(string Text, Point[] Vertices, double Angle);
    private sealed record PositionedWord(string Text, double Left, double Baseline, double Height);

    private sealed class Row
    {
        public List<PositionedWord> Words { get; } = [];
        public double Baseline => Words.Average(word => word.Baseline);
        public double Height => Median(Words.Select(word => word.Height));
    }
}
