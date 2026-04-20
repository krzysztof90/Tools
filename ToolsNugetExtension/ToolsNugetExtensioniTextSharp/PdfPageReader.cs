using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System;

namespace ToolsNugetExtensioniTextSharp
{
    public static class PdfPageReader
    {
        public static string GetPageText(this PdfReader reader, int pageNumber, string _linesSeparator = null, string _wordsSeparator = null)
        {
            return PdfTextExtractor.GetTextFromPage(reader, pageNumber, new TableTextExtractionStrategy(_linesSeparator ?? String.Empty, _wordsSeparator ?? String.Empty));
        }
    }
}
