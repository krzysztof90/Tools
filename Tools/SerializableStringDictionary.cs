using System;
using System.Collections;
using System.Collections.Specialized;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Tools
{
    public class SerializableStringDictionary : StringDictionary, IXmlSerializable
    {
        [Serializable]
        public class Node
        {
            public string Key;
            public string Value;

            public Node()
            { }

            public Node(string key, string value)
            {
                Key = key;
                Value = value;
            }
        }

        public XmlSchema GetSchema()
        {
            return null;
        }

        public void ReadXml(XmlReader reader)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(System.Collections.ArrayList), new System.Type[] {typeof(Node) });

            reader.Read();

            if (xmlSerializer.Deserialize(reader) is ArrayList list)
                foreach (Node node in list)
                    Add(node.Key, node.Value);
        }

        public void WriteXml(XmlWriter writer)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(System.Collections.ArrayList), new System.Type[] {typeof(Node) });
            ArrayList list = new ArrayList();
            foreach (string key in this.Keys)
                list.Add(new Node(key, this[key]));
            xmlSerializer.Serialize(writer, list);
        }
    }
}
