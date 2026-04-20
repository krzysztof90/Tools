using System;
using System.Globalization;
using System.Resources;

namespace Tools
{
    public class Translator
    {
        public ResourceManager ResourceManager { get; set; }
        public CultureInfo CultureInfo { get; set; }

        public static string Translate(Translator translator, string name, string defaultValue)
        {
            return translator == null ? defaultValue : translator.Translate(name);
        }

        public Translator(string resourceName, Type resourceType)
        {
            ResourceManager = new ResourceManager(resourceName, resourceType.Assembly);
        }

        public string Translate(string name)
        {
            return ResourceManager.GetString(name, CultureInfo);
        }
    }
}
