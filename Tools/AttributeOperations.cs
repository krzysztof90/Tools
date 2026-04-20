using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Tools
{
    public static class AttributeOperations
    {
        public static T GetClassAttribute<A, T>(Type type, Func<A, T> predicate) where A : Attribute
        {
            A[] attributes = (A[])type.GetCustomAttributes(typeof(A), false);

            if (attributes != null && attributes.Length != 0)
                return predicate(attributes[0]);
            return default;
        }

        //TODO GetClassAttribute
        public static string GetEnumClassDescription(Type type)
        {
            DescriptionAttribute[] attributes = (DescriptionAttribute[])type.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length != 0)
                return attributes[0].Description;
            return type.Name;
        }

        public static string GetEnumDescription<EnumType>(this EnumType value, Translator translator = null) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            return GetEnumAttribute(value, (DescriptionAttribute description) => Translator.Translate(translator, description.Description, description.Description), value.ToString());
        }

        public static EnumType? GetEnumByDescription<EnumType>(this string description) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            return Enum.GetValues(typeof(EnumType)).Cast<EnumType>().SingleOrDefault(e => e.GetEnumAttribute<EnumType, DescriptionAttribute>()?.Description == description);
        }

        public static EnumType GetEnumByDescriptionNoEmpty<EnumType>(this string description) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            return Enum.GetValues(typeof(EnumType)).Cast<EnumType>().Single(e => e.GetEnumAttribute<EnumType, DescriptionAttribute>()?.Description == description);
        }

        public static EnumType? GetEnumByAttribute<EnumType, AttributeType, Y>(Y attributeValue, Func<AttributeType, Y> getAttributeValueMethod) where EnumType : struct, IConvertible, IComparable, IFormattable where AttributeType : Attribute
        {
            return Enum.GetValues(typeof(EnumType)).Cast<EnumType>().SingleOrDefault(e => attributeValue.Equals(GetEnumAttribute<EnumType, AttributeType, Y>(e, getAttributeValueMethod)));
        }

        public static EnumType GetEnumByAttributeNoEmpty<EnumType, AttributeType, Y>(Y attributeValue, Func<AttributeType, Y> getAttributeValueMethod) where EnumType : struct, IConvertible, IComparable, IFormattable where AttributeType : Attribute
        {
            return Enum.GetValues(typeof(EnumType)).Cast<EnumType>().Single(e => attributeValue.Equals(GetEnumAttribute<EnumType, AttributeType, Y>(e, getAttributeValueMethod)));
        }

        public static T GetEnumAttribute<EnumType, AttributeType, T>(EnumType value, Func<AttributeType, T> getAttributeValueMethod, T defaultValue = default) where EnumType : struct, IConvertible, IComparable, IFormattable where AttributeType : Attribute
        {
            FieldInfo fieldInfo = value.GetType().GetField(value.ToString());

            return GetFieldAttribute(fieldInfo, getAttributeValueMethod, defaultValue);
        }

        public static T GetEnumAttribute<EnumType, T>(this EnumType value, T defaultValue = default) where EnumType : struct, IConvertible, IComparable, IFormattable
        {
            FieldInfo fieldInfo = value.GetType().GetField(value.ToString());

            return GetFieldAttribute(fieldInfo, defaultValue);
        }

        public static T GetFieldAttribute<AttributeType, T>(MemberInfo memberInfo, Func<AttributeType, T> getAttributeValueMethod, T defaultValue = default) where AttributeType : Attribute
        {
            AttributeType[] attributes = (AttributeType[])memberInfo.GetCustomAttributes(typeof(AttributeType), false);

            if (attributes != null && attributes.Length != 0)
                return getAttributeValueMethod(attributes[0]);
            return defaultValue;
        }

        public static T GetFieldAttribute<T>(MemberInfo memberInfo, T defaultValue = default)
        {
            IEnumerable<T> attributes = (T[])memberInfo.GetCustomAttributes(typeof(T), false).Cast<T>();

            if (attributes != null && attributes.Any())
                return attributes.Cast<T>().Single();

            return defaultValue;
        }

        /// <param name="deepSearch">true - Znajduje atrybuty z pól bazowych w przypadku użycia 'new' modifier</param>
        public static bool HasDefinedAttribute(this MemberInfo memberInfo, Type attributeType, bool deepSearch)
        {
            if (!deepSearch)
                //TODO możliowść ustawienia inherit
                return memberInfo.IsDefined(attributeType, true);

            ICustomTypeDescriptor typeDescriptor = GetTypeDescriptor(memberInfo.DeclaringType);
            PropertyDescriptorCollection propertyCollection = typeDescriptor.GetProperties();
            PropertyDescriptor propertyDescriptor = propertyCollection[memberInfo.Name];

            IEnumerable<Attribute> propertyAttributes = propertyDescriptor.Attributes.Cast<Attribute>();

            return propertyAttributes.Any(a => a.GetType() == attributeType);
        }

        private static ICustomTypeDescriptor GetTypeDescriptor(Type type)
        {
            return new AssociatedMetadataTypeTypeDescriptionProvider(type).GetTypeDescriptor(type);
        }

        public static T GetInstanceByAttribute<T, A>(Func<A, bool> predicate) where T : class where A : Attribute
        {
            Type type = GetTypeByAttribute<T, A>(predicate);
            if (type == null)
                return null;
            return (T)Activator.CreateInstance(type);
        }

        public static Type GetTypeByAttribute<T, A>(Func<A, bool> predicate) where A : Attribute
        {
            return Assembly.GetAssembly(typeof(T)).GetTypes().Where(t => !t.IsAbstract && typeof(T).IsAssignableFrom(t))
                .SingleOrDefault(r => predicate(r.GetCustomAttributes(typeof(A), false).SingleOrDefault() as A));
        }
    }
}
