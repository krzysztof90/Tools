using System;

namespace ToolsNugetExtensionNewtonsoft
{
    public class JsonConvertException : Exception
    {
        public string ResponseStr { get; private set; }

        public JsonConvertException(string responseStr)
        {
            ResponseStr = responseStr;
        }
    }
}
