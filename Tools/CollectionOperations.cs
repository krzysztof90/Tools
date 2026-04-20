using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tools.Enums;

namespace Tools
{
    public static class CollectionOperations
    {
        static readonly Random random = new Random();

        public static void PrepareRandom()
        {
            //initializes random if needed
        }

        public static string Display(this IDictionary dictionary, string elementsSeparator = ", ", string keyAndValueSeparator = ": ", DictionaryEntryDisplayType entryDisplayType = DictionaryEntryDisplayType.KeyValue)
        {
            List<string> resultList = new List<string>();

            //Cast<DictionaryEntry>() nie działa; Select jest niedostępny
            foreach (DictionaryEntry item in dictionary)
            {
                StringBuilder element = new StringBuilder();
                if (entryDisplayType != DictionaryEntryDisplayType.Value)
                    element.Append(item.Key);
                if (entryDisplayType == DictionaryEntryDisplayType.KeyValue)
                    element.Append(keyAndValueSeparator);
                if (entryDisplayType != DictionaryEntryDisplayType.Key)
                    element.Append(item.Value);
                resultList.Add(element.ToString());
            }

            return String.Join(elementsSeparator, resultList);
        }

        public static List<T> Insert<T>(List<T> list, int index, T item)
        {
            list.Insert(index, item);
            return list;
        }

        public static bool ContentsEqual<T>(IEnumerable<T> list1, IEnumerable<T> list2)
        {
            if (list1.Count() != list2.Count())
                return false;
            List<T> copyList2 = list2.ToList();
            foreach (T item in list1)
            {
                if (!copyList2.Contains(item))
                    return false;
                else
                    copyList2.Remove(item);
            }
            return true;
        }

        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
                if (seenKeys.Add(keySelector(element)))
                    yield return element;
        }
        //public static IEnumerable<TSource> distinct<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
        //{
        //    return source.GroupBy(selector).Select(group => group.First());
        //}
        //public static IEnumerable<TResult> SelectDistinct<TSource, T, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
        //{
        //    return source.Select(selector).distinct(selector);
        //}

        public static IEnumerable<T> SkipLastN<T>(this IEnumerable<T> source, int n)
        {
            if (n < 0)
                throw new ArgumentException();

            Queue<T> cache = new Queue<T>(n + 1);

            foreach (T element in source)
            {
                cache.Enqueue(element);
                if (cache.Count == n + 1)
                    yield return cache.Dequeue();
            }
        }

        public static void Remove<T>(this Queue<T> queue, Func<T, bool> predicate)
        {
            //if (queue.Any(predicate))
            {
                Queue<T> temp = new Queue<T>();
                while (queue.Count != 0)
                {
                    T item = queue.Dequeue();
                    if (!predicate(item))
                    {
                        temp.Enqueue(item);
                    }
                }

                while (temp.Count != 0)
                {
                    queue.Enqueue(temp.Dequeue());
                }
            }
        }

        public static IEnumerable<IEnumerable<T>> Combinations<T>(this IEnumerable<T> list)
        {
            return Enumerable.Range(0, 1 << list.Count()).Select(m => Enumerable.Range(0, list.Count()).Where(i => (m & (1 << i)) != 0).Select(i => list.ElementAt(i)));
        }

        public static List<int> GetMatrixSums(this List<int> list, int repeatNumber)
        {
            return GetMatrixSumsLocal(list, repeatNumber, 0, list.Count - 1);
        }

        private static List<int> GetMatrixSumsLocal(List<int> list, int repeatNumber, int c, int k)
        {
            if (c == repeatNumber - 1)
                return list.Take(k + 1).ToList();

            List<int> result = new List<int>();

            for (int i = 0; i <= k; i++)
            {
                foreach (int subElement in GetMatrixSumsLocal(list, repeatNumber, c + 1, i))
                    result.Add(list[i] + subElement);
            }

            return result;
        }

        public static List<T> Shuffle<T>(this IEnumerable<T> list)
        {
            List<T> listTmp = list.ToList();
            List<T> result = new List<T>();

            for (int n = list.Count(); n >= 1; n--)
            {
                int k = random.Next(n);
                result.Add(listTmp[k]);
                listTmp.RemoveAt(k);
            }
            return result;
        }

        public static void AddParameter(this List<KeyValuePair<string, string>> parameters, string key, string value)
        {
            parameters.Add(new KeyValuePair<string, string>(key, value));
        }

        public static byte[] SubArray(this byte[] data, int index, int length)
        {
            byte[] result = new byte[length];
            Array.Copy(data, index, result, 0, length);
            return result;
        }
    }
}
