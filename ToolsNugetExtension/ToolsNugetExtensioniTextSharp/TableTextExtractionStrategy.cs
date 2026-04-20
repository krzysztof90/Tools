using iTextSharp.text.pdf.parser;

namespace ToolsNugetExtensioniTextSharp
{
    class TableTextExtractionStrategy : SimpleTextExtractionStrategy
    {
        private readonly string linesSeparator;
        private readonly string wordsSeparator;

        public TableTextExtractionStrategy(string _linesSeparator, string _wordsSeparator)
        {
            linesSeparator = _linesSeparator;
            wordsSeparator = _wordsSeparator;
        }

        public override void BeginTextBlock()
        {
            base.BeginTextBlock();
        }

        public override void EndTextBlock()
        {
            AppendTextChunk(linesSeparator);
            base.EndTextBlock();
        }

        public override void RenderText(TextRenderInfo renderInfo)
        {
            base.RenderText(renderInfo);

            AppendTextChunk(wordsSeparator);
        }
    }
}
