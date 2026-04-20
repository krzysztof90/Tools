using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Tools
{
    public static class XmlOperations
    {
        public static IEnumerable<XmlNode> GetChildNodes(this XmlNode node, string tagName)
        {
            return node.ChildNodes.Cast<XmlNode>().Where(n => n.Name == tagName);
        }

        public static XmlNode SingleChildNode(this XmlNode node, string tagName)
        {
            return node.ChildNodes.Cast<XmlNode>().Single(n => n.Name == tagName);
        }
        public static XmlNode SingleOrDefaultChildNode(this XmlNode node, string tagName)
        {
            return node.ChildNodes.Cast<XmlNode>().SingleOrDefault(n => n.Name == tagName);
        }
    }
}
