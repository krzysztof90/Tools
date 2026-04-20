using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ToolsNugetExtensionHtmlAgilityPack
{
    public static class HtmlDocumentExtension
    {
        public static bool ContainsClasses(this HtmlNode node, IEnumerable<string> classNames)
        {
            return classNames.All(c => node.HasClass(c));
        }

        public static IEnumerable<HtmlNode> Where(this HtmlNode node, string tag, Func<HtmlNode, bool> additionalCondition = null)
        {
            return node.ChildNodes.Where(n => n.Name == tag && (additionalCondition == null || additionalCondition(n)));
        }
        public static IEnumerable<HtmlNode> SelectMany(this HtmlNode node, string tag, Func<HtmlNode, bool> additionalCondition, string childTag, Func<HtmlNode, bool> childAdditionalCondition = null)
        {
            return node.Where(tag, additionalCondition).SelectMany(n => n.Where(childTag, childAdditionalCondition));
        }
        public static HtmlNode SingleChildNode(this HtmlNode node, string tag, Func<HtmlNode, bool> additionalCondition = null)
        {
            return node.ChildNodes.Single(n => n.Name == tag && (additionalCondition == null || additionalCondition(n)));
        }
        public static HtmlNode SingleOrDefaultChildNode(this HtmlNode node, string tag, Func<HtmlNode, bool> additionalCondition = null)
        {
            return node.ChildNodes.SingleOrDefault(n => n.Name == tag && (additionalCondition == null || additionalCondition(n)));
        }
        public static HtmlNode FirstChildNode(this HtmlNode node, string tag, Func<HtmlNode, bool> additionalCondition = null)
        {
            return node.ChildNodes.First(n => n.Name == tag && (additionalCondition == null || additionalCondition(n)));
        }
        public static bool Any(this HtmlNode node, string tag, Func<HtmlNode, bool> additionalCondition = null)
        {
            return node.ChildNodes.Any(n => n.Name == tag && (additionalCondition == null || additionalCondition(n)));
        }
    }
}
