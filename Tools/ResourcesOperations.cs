using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;

namespace Tools
{
    public static class ResourcesOperations
    {
        private static IEnumerable<DictionaryEntry> Resources(ResourceManager resourceManager)
        {
            return resourceManager.GetResourceSet(CultureInfo.CurrentCulture, true, true).Cast<DictionaryEntry>();
        }

        private static Func<DictionaryEntry, bool> DictionaryEntryPredicate(Func<string, bool> predicate)
        {
            return e => predicate((string)e.Key);
        }

        public static DictionaryEntry FindResourceSingle(ResourceManager resourceManager, Func<string, bool> predicate)
        {
            return Resources(resourceManager).Single(DictionaryEntryPredicate(predicate));
        }

        public static DictionaryEntry FindResourceSingleOrDefault(ResourceManager resourceManager, Func<string, bool> predicate)
        {
            return Resources(resourceManager).SingleOrDefault(DictionaryEntryPredicate(predicate));
        }

        public static DictionaryEntry FindResourceFirst(ResourceManager resourceManager, Func<string, bool> predicate)
        {
            return Resources(resourceManager).First(DictionaryEntryPredicate(predicate));
        }

        public static DictionaryEntry FindResourceFirstOrDefault(ResourceManager resourceManager, Func<string, bool> predicate)
        {
            return Resources(resourceManager).FirstOrDefault(DictionaryEntryPredicate(predicate));
        }
    }
}
