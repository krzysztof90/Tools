using System;
using System.Linq;

namespace Tools
{
    //TODO C#11 attribute with generic type
    //TODO nazwa bardziej ogólna - to nie ma nic wspólnego z jsonem. Użyć zamiast BankService.Bank_Santander.HtmlLabel
    public class JsonValue : Attribute
    {
        public string Value { get; set; }

        public JsonValue(string value)
        {
            Value = value;
        }
    }

    public class JsonValueInt : Attribute
    {
        public int Value { get; set; }

        public JsonValueInt(int value)
        {
            Value = value;
        }
    }

    public static class JsonValueManager
    {
        //TODO przy deserializacji używać JsonConverter(typeof(StringEnumConverter)) i EnumMember(Value = ")
        public static EnumType? GetEnumByJsonValue<EnumType>(this string value) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            if (String.IsNullOrEmpty(value))
                return null;

            return Enum.GetValues(typeof(EnumType)).Cast<EnumType>().Single(e => e.GetEnumAttribute<EnumType, JsonValue>()?.Value == value);
        }

        public static EnumType GetEnumByJsonValueNoEmpty<EnumType>(this string value) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            EnumType? result = GetEnumByJsonValue<EnumType>(value);
            if (result == null)
                throw new ArgumentException();

            return (EnumType)result;
        }

        public static EnumType GetEnumByJsonValue<EnumType>(this int value) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            return Enum.GetValues(typeof(EnumType)).Cast<EnumType>().Single(e => e.GetEnumAttribute<EnumType, JsonValueInt>()?.Value == value);
        }

        public static string GetEnumJsonValue<EnumType>(this EnumType? value) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            if (value == null)
                return null;

            return ((EnumType)value).GetEnumAttribute<EnumType, JsonValue>().Value;
        }

        public static int GetEnumJsonValueInt<EnumType>(this EnumType? value) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            if (value == null)
                return -1;

            return ((EnumType)value).GetEnumAttribute<EnumType, JsonValueInt>().Value;
        }
    }
}
