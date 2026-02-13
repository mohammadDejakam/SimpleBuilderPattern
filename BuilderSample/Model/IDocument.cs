using System.Text;

namespace BuilderSample.Model;

public interface IDocument
{
}

public class PDF : IDocument
{
}

public class Html : IDocument
{
    private readonly string _html;

    public Html(string html)
    {
        _html = html;
    }
}

public class Director
{
    private readonly IBuilder _builder;

    public Director(IBuilder builder)
    {
        _builder = builder;
    }
    public IDocument FromRtf(string path)
    {
        //var content = ReadContent(rtf);
        //_builder.AddTitle("x");
        //_builder.AddParagraph("xjghkj");
        return _builder.Build();
    }
}

public interface IBuilder
{
    void AddTitle(string title);
    void AddParagraph(string paragraph);
    IDocument Build();
}

public class HtmlBuilder : IBuilder
{
    StringBuilder _html = new StringBuilder();

    public void AddTitle(string title)
    {
        _html.Append($"<h1>{title}</h1>");
    }

    public void AddParagraph(string paragraph)
    {
        _html.Append($"<p>{paragraph}</p>");
    }

    public IDocument Build()
    {
        return new Html(_html.ToString());
    }
}