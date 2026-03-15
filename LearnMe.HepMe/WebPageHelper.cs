using LearnMe.DefineMe;
using System;
using System.Collections.Generic;

namespace LearnMe.HepMe
{
    public class WebPageHelper
    {

        protected const char CONST_ElementStartChar = '<';
        protected const char CONST_ElementEndChar = '>';
        protected const char CONST_WhiteSpace = ' ';
        protected const char CONST_AttributeValueEnclosingChar = '"';
        protected const char CONST_Equal = '=';
        protected const char CONST_ForwardSlash = '/';
        private static SortedDictionary<int, string> _UnwantedClosedTags = null;
        private static SortedDictionary<int, string> _UnwantedUnClosedTags = null;


        private static SortedDictionary<int, string> UnwantedClosedTags
        {
            get
            {
                if (_UnwantedClosedTags == null)
                {
                    _UnwantedClosedTags = new SortedDictionary<int, string>();
                    _UnwantedClosedTags.Add(1, "<head>;<head ,</head>");
                    _UnwantedClosedTags.Add(3, "<script>;<script ,</script>");
                    _UnwantedClosedTags.Add(5, "<style>;<style ,</style>");
                }
                return _UnwantedClosedTags;
            }
        }
        private static SortedDictionary<int, string> UnwantedUnClosedTags
        {
            get
            {
                if (_UnwantedUnClosedTags == null)
                {
                    _UnwantedUnClosedTags = new SortedDictionary<int, string>();
                    _UnwantedUnClosedTags.Add(1, "meta");
                    _UnwantedUnClosedTags.Add(2, "link");
                }
                return _UnwantedUnClosedTags;
            }
        }


        private static string PrepareMarkupForProcessing(string p_text)
        {
            string r_text = null;
            if (!string.IsNullOrEmpty(p_text))
            {
                r_text = RemoveUnwantedClosedTags(p_text);
                r_text = RemoveUnwantedUnClosedTags(r_text);
                r_text = RemoveComments(r_text);
                r_text = RemoveFormattingCharacters(r_text);
            }
            return r_text;
        }

        private static string RemoveFormattingCharacters(string p_text)
        {
            string r_text = p_text.Replace("\r", string.Empty).Replace("\n", string.Empty).Replace("<br>", string.Empty)
                .Replace("</br>", string.Empty).Replace("<b>", string.Empty).Replace("</b>", string.Empty)
                .Replace("<i>", string.Empty).Replace("</i>", string.Empty);

            return r_text;
        }

        private static string RemoveUnwantedClosedTags(string p_text)
        {
            foreach (var tagName in UnwantedClosedTags.Values)
            {
                var tagArr = tagName.Split(',');
                p_text = RemoveClosedTagFromText(p_text, string.Format("{0}", tagArr[0]), string.Format("{0}", tagArr[1]));
            }
            return p_text;
        }


        private static string RemoveUnwantedUnClosedTags(string p_text)
        {
            foreach (var tagName in UnwantedUnClosedTags.Values)
            {
                p_text = RemoveUnClosedTagFromText(p_text, string.Format("<{0}", tagName), string.Format(">"));
            }
            return p_text;
        }

        private static string RemoveClosedTagFromText(string p_text, string p_TagStartText, string p_TagEndText)
        {
            var tagBoundaries = GetBoundariesForTag(p_text, p_TagStartText.Split(';'), p_TagEndText.Split(';'));

            while(tagBoundaries != null)
            {
                string tempText = p_text.Substring(tagBoundaries.StartPosition,
                    (tagBoundaries.TerminatingEndPosition + tagBoundaries.TerminatorLength) - tagBoundaries.StartPosition);
                p_text = string.Format("{0}{1}", p_text.Substring(0, tagBoundaries.StartPosition), 
                    p_text.Substring(tagBoundaries.TerminatingEndPosition + tagBoundaries.TerminatorLength));

                tagBoundaries = GetBoundariesForTag(p_text, p_TagStartText.Split(';'), p_TagEndText.Split(';'));
            }

            return p_text;
        }

        private static ItemBoundaries GetBoundariesForTag(string p_searchText, string[] p_startingTagOptions, string[] p_endingTagOptions)
        {
            ItemBoundaries r_boundaries = null;

            string startingTagUsed = string.Empty;
            string endingTagUsed = string.Empty;

            int startTagPos = GetFirstIndexOfAny(p_searchText,0, p_startingTagOptions, ref startingTagUsed);
            if (startTagPos > 0)
            {
                string searchText = p_searchText.Substring(startTagPos + startingTagUsed.Length);
                r_boundaries = new ItemBoundaries()
                {
                    StartPosition = startTagPos,
                    StartTagLength = startingTagUsed.Length
                };
                int balanceMe = 1;
                int index = 0;
                while (balanceMe != 0)
                {
                    startTagPos = GetFirstIndexOfAny(searchText, index, p_startingTagOptions, ref startingTagUsed);
                    int terminatorPos = GetFirstIndexOfAny(searchText, index, p_endingTagOptions, ref endingTagUsed);
                    if (startTagPos < 0)
                    {
                        if (terminatorPos >= 0)
                        {
                            if (--balanceMe == 0)
                            {
                                r_boundaries.TerminatingEndPosition = terminatorPos + r_boundaries.StartPosition + r_boundaries.StartTagLength;
                                r_boundaries.TerminatorLength = endingTagUsed.Length;
                                break;
                            }
                            else
                            {
                                index = terminatorPos + endingTagUsed.Length;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        if (terminatorPos < 0)
                        {
                            break;
                        }
                        else
                        {
                            if (terminatorPos < startTagPos)
                            {
                                if (--balanceMe == 0)
                                {
                                    r_boundaries.TerminatingEndPosition = terminatorPos + r_boundaries.StartPosition + r_boundaries.StartTagLength;
                                    r_boundaries.TerminatorLength = endingTagUsed.Length;
                                    break;
                                }
                                else
                                {
                                    index = terminatorPos + endingTagUsed.Length;
                                }
                            }
                            else
                            {
                                ++balanceMe;
                                index = startTagPos + startingTagUsed.Length;
                            }
                        }

                    }

                }
            }
            return r_boundaries;
        }


        private static int GetFirstIndexOfAny(string p_text, int p_startIndex, string[] p_itemsToFind, ref string o_itemUsed)
        {
            int maxIndex = -1;
            if (!string.IsNullOrEmpty(p_text) && p_itemsToFind != null && p_itemsToFind.Length > 0)
            {
                foreach (var myItem in p_itemsToFind)
                {
                    var itemLastIndex = p_text.IndexOf(myItem, p_startIndex);
                    if (itemLastIndex > maxIndex)
                    {
                        maxIndex = itemLastIndex;
                        o_itemUsed = myItem;
                    }
                }
            }
            return maxIndex;
        }

        private static string RemoveUnClosedTagFromText(string p_text, string p_TagStartText, string p_TagEndText)
        {
            var tagStartIndex = p_text.IndexOf(p_TagStartText);
            while (tagStartIndex >= 0)
            {
                var endIndex = p_text.IndexOf(p_TagEndText, tagStartIndex);
                if (endIndex >= 0)
                {
                    p_text = string.Format("{0}{1}", p_text.Substring(0, tagStartIndex), p_text.Substring(endIndex + p_TagEndText.Length));
                    tagStartIndex = p_text.IndexOf(p_TagStartText);
                }
                else
                {
                    break;
                }
            }
            return p_text;
        }

        private static string RemoveComments(string p_text)
        {
            var r_text = RemoveClosedTagFromText(p_text, string.Format("<!"), string.Format("-->"));

            return r_text;
        }

        public static ElementBranch GetNodeFromSourceText(string p_text)
        {
            ElementBranch r_Doc = null;

            p_text = PrepareMarkupForProcessing(p_text.ToLower());

            if (!string.IsNullOrEmpty(p_text))
            {
                string x = null;
                ItemBoundaries elementBoundary = FindElementBoundary(p_text, ref x);
                if (elementBoundary != null)
                {
                    int elementId = 1;
                    r_Doc = GetElementByBoundary(elementBoundary, p_text, ref elementId);
                    if (r_Doc != null)
                    {
                        r_Doc.ElementName = elementBoundary.ElementName;
                    }
                }
            }
            return r_Doc;
        }

        private static SortedDictionary<int, ElementBranch> GetNodeList(string p_nodetext, ref int elementId, ref string o_innerText)
        {
            SortedDictionary<int, ElementBranch> r_nodeList = null;
            if (!string.IsNullOrEmpty(p_nodetext))
            {
                ItemBoundaries elementBoundary = FindElementBoundary(p_nodetext, ref o_innerText);
                int elementNumber = 1;
                while (elementBoundary != null)
                {
                    if (r_nodeList == null)
                    {
                        r_nodeList = new SortedDictionary<int, ElementBranch>();
                    }
                    var myElement = GetElementByBoundary(elementBoundary, p_nodetext, ref elementId);
                    if (myElement != null)
                    {
                        r_nodeList.Add(elementNumber++, myElement);
                    }
                    elementBoundary = FindElementBoundary(p_nodetext, ref o_innerText, elementBoundary.TerminatingEndPosition + elementBoundary.TerminatorLength);
                }
            }

            return r_nodeList;
        }


        private static ItemBoundaries FindElementBoundary(string p_text, ref string o_innerText, int? p_startPosition = null)
        {
            ItemBoundaries r_elementBoundary = null;
            var searchString = p_text.Substring(p_startPosition.HasValue ? p_startPosition.Value : 0);
            var startPos = searchString.IndexOf(CONST_ElementStartChar);
            if (startPos >= 0)
            {
                if (o_innerText != null)
                {
                    string myPreceedingText = searchString.Substring(0, startPos).Trim();
                    if (myPreceedingText.Length > 0)
                    {
                        o_innerText = myPreceedingText;
                    }
                }
                startPos += p_startPosition.HasValue ? p_startPosition.Value : 0;
                r_elementBoundary = new ItemBoundaries();
                r_elementBoundary.ElementName = GetElementName(p_text.Substring(startPos));
                if (!string.IsNullOrEmpty(r_elementBoundary.ElementName))
                {
                    var startingTag = string.Format("{0}{1}", CONST_ElementStartChar, r_elementBoundary.ElementName);
                    var terminatingTag = string.Format("{0}{1}{2}{3}", CONST_ElementStartChar, CONST_ForwardSlash, r_elementBoundary.ElementName, CONST_ElementEndChar);

                    var startTerminatorPos = GetTagTerminatorStartPosition(p_text, startPos + startingTag.Length, startingTag, terminatingTag);
                    if (startTerminatorPos.HasValue)
                    {
                        r_elementBoundary.StartPosition = startPos;
                        r_elementBoundary.TerminatingEndPosition = startTerminatorPos.Value;
                        r_elementBoundary.TerminatorLength = terminatingTag.Length;
                        var endPos = FindElementEndPos(p_text.Substring(startPos, r_elementBoundary.TerminatingEndPosition - startPos), 0);
                        if (endPos.HasValue)
                        {
                            endPos += startPos;
                            r_elementBoundary.InitialEndPosition = endPos.Value;
                            if (p_text[endPos.Value - 1] == CONST_ForwardSlash)
                            {
                                r_elementBoundary.TerminatingEndPosition = r_elementBoundary.InitialEndPosition;
                            }
                        }
                        else
                        {
                            r_elementBoundary.InitialEndPosition = r_elementBoundary.TerminatingEndPosition;
                        }
                    }
                    else
                    {
                        var endPos = FindElementEndPos(p_text, startPos);
                        if (endPos.HasValue)
                        {
                            r_elementBoundary.StartPosition = startPos;
                            r_elementBoundary.InitialEndPosition = endPos.Value;
                            r_elementBoundary.ElementName = GetElementName(p_text.Substring(startPos, endPos.Value - startPos));
                            r_elementBoundary.TerminatingEndPosition = r_elementBoundary.InitialEndPosition;
                            r_elementBoundary.TerminatorLength = 1;
                        }
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(o_innerText))
                {
                    o_innerText = searchString.Trim();
                }
            }
            return r_elementBoundary;
        }

        private static int? GetTagTerminatorStartPosition(string p_text, int p_startPos, string p_startingTag, string p_terminatingTag)
        {
            int? r_tagTerminatorStartPos = null;

            string searchText = p_text.Substring(p_startPos);
            int balanceMe = 1;
            int index = 0;
            while (balanceMe != 0)
            {
                int startTagPos = searchText.IndexOf(p_startingTag, index);
                int terminatorPos = searchText.IndexOf(p_terminatingTag, index);
                if (startTagPos < 0)
                {
                    if (terminatorPos >= 0)
                    {
                        if (--balanceMe == 0)
                        {
                            r_tagTerminatorStartPos = terminatorPos + p_startPos;
                            break;
                        }
                        else
                        {
                            index = terminatorPos + p_terminatingTag.Length;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    if (terminatorPos < 0)
                    {
                        break;
                    }
                    else
                    {
                        if (terminatorPos < startTagPos)
                        {
                            if (--balanceMe == 0)
                            {
                                r_tagTerminatorStartPos = terminatorPos + p_startPos;
                                break;
                            }
                            else
                            {
                                index = terminatorPos + p_terminatingTag.Length;
                            }
                        }
                        else
                        {
                            ++balanceMe;
                            index = startTagPos + p_startingTag.Length;
                        }
                    }

                }

            }

            return r_tagTerminatorStartPos;
        }


        private static string GetElementName(string p_searchString)
        {
            string r_name = string.Empty;
            int index = 0;
            while (index < p_searchString.Length)
            {
                if (p_searchString[index] == CONST_WhiteSpace || p_searchString[index] == CONST_ElementEndChar)
                {
                    break;
                }
                ++index;
            }
            if (index < p_searchString.Length)
            {
                r_name = p_searchString.Substring(1, index - 1).Trim();
            }
            return r_name;
        }


        private static ElementBranch GetElementByBoundary(ItemBoundaries p_elementBoundary, string p_text, ref int p_elementId)
        {
            ElementBranch r_node = null;
            Dictionary<string, ElementAttribute> myAttributes = GetElementAttributeList(p_text.Substring(p_elementBoundary.StartPosition + p_elementBoundary.ElementName.Length + 1,
                p_elementBoundary.InitialEndPosition - (p_elementBoundary.StartPosition + p_elementBoundary.ElementName.Length + 1)));
            if (myAttributes != null)
            {
                if (r_node == null)
                {
                    r_node = new ElementBranch(p_elementId++);
                }
                r_node.AttributeList = myAttributes;
            }
            if (p_elementBoundary.InitialEndPosition < p_elementBoundary.TerminatingEndPosition)
            {
                p_text = p_text.Substring(p_elementBoundary.InitialEndPosition + 1, p_elementBoundary.TerminatingEndPosition - p_elementBoundary.InitialEndPosition - 1);
                string myInnerText = string.Empty;
                SortedDictionary<int, ElementBranch> nodeList = GetNodeList(p_text, ref p_elementId, ref myInnerText);

                if (r_node == null)
                {
                    r_node = new ElementBranch(p_elementId++);
                }
                if (nodeList != null)
                {
                    if (myInnerText.Length > 0)
                    {
                        r_node.InnerText = myInnerText;
                    }
                    r_node.ChildElementList = nodeList;
                    foreach (var childElement in r_node.ChildElementList.Values)
                    {
                        childElement.ParentElement = r_node;
                    }
                }
                else
                {
                    r_node.InnerText = p_text;
                }
            }
            if (r_node != null && p_elementBoundary != null)
            {
                r_node.ElementName = p_elementBoundary.ElementName;
            }
            return r_node;
        }


        private static int? FindElementEndPos(string p_searchString, int p_startPos)
        {
            int? r_endPos = null;

            if (!string.IsNullOrEmpty(p_searchString) && p_startPos >= 0 && p_startPos < p_searchString.Length)
            {
                var found = false;
                var index = p_startPos;
                int balanceCharCount = 0;
                while (!found && index < p_searchString.Length)
                {
                    if (p_searchString[index] == CONST_ElementStartChar)
                    {
                        ++balanceCharCount;
                    }
                    if (p_searchString[index] == CONST_ElementEndChar)
                    {
                        if (--balanceCharCount == 0)
                        {
                            r_endPos = index;
                            found = true;
                        }
                    }
                    ++index;
                }

            }
            return r_endPos;
        }


        private static Dictionary<string, ElementAttribute> GetElementAttributeList(string p_text)
        {
            Dictionary<string, ElementAttribute> r_AttributeList = null;

            if (!string.IsNullOrEmpty(p_text))
            {
                ItemBoundaries AttributeBoundary = FindAttributeBoundary(p_text);
                while (AttributeBoundary != null)
                {
                    if (r_AttributeList == null)
                    {
                        r_AttributeList = new Dictionary<string, ElementAttribute>();
                    }
                    ElementAttribute myAttribute = GetAttribute(p_text.Substring(AttributeBoundary.StartPosition,
                        (AttributeBoundary.TerminatingEndPosition - AttributeBoundary.StartPosition) + 1));
                    if (myAttribute != null)
                    {
                        if (r_AttributeList.ContainsKey(myAttribute.Name))
                        {
                            if (string.IsNullOrEmpty(r_AttributeList[myAttribute.Name].Value))
                            {



                                r_AttributeList[myAttribute.Name].Value = myAttribute.Value;
                            }
                            else
                            {
                                r_AttributeList[myAttribute.Name].Value = string.Format("{0}; {1}", r_AttributeList[myAttribute.Name].Value, myAttribute.Value);
                            }
                        }
                        else
                        {
                            r_AttributeList.Add(myAttribute.Name, myAttribute);
                        }
                    }
                    if (AttributeBoundary.TerminatingEndPosition < (p_text.Length - 1))
                    {
                        AttributeBoundary = FindAttributeBoundary(p_text, AttributeBoundary.TerminatingEndPosition + 1);
                    }
                    else
                    {
                        break;
                    }
                }
            }

            return r_AttributeList;
        }


        private static ElementAttribute GetAttribute(string p_text)
        {
            ElementAttribute r_Attribute = null;
            var searchString = p_text;

            int index = 0;
            while (index < searchString.Length)
            {
                if (searchString[index] == CONST_WhiteSpace || searchString[index] == CONST_Equal || searchString[index] == CONST_ElementEndChar)
                {
                    break;
                }
                ++index;
            }
            if (index < searchString.Length)
            {
                r_Attribute = new ElementAttribute();
                r_Attribute.Name = searchString.Substring(0, index).Trim();

                if (searchString[index] == CONST_Equal)
                {
                    searchString = searchString.Substring(index + 1);
                    int posOf1stValueEnclosingChar = searchString.IndexOf(CONST_AttributeValueEnclosingChar);

                    //ex name="x"
                    if (posOf1stValueEnclosingChar >= 0)
                    {
                        int endPos = searchString.IndexOf(CONST_AttributeValueEnclosingChar, posOf1stValueEnclosingChar + 1);
                        if (endPos >= 0)
                        {
                            if (endPos == 0)
                            {
                                r_Attribute.Value = string.Empty;
                            }
                            else
                            {
                                r_Attribute.Value = searchString.Substring(posOf1stValueEnclosingChar + 1, endPos - posOf1stValueEnclosingChar - 1);
                            }
                        }
                    }
                }
            }
            return r_Attribute;
        }

        private static ItemBoundaries FindAttributeBoundary(string p_text, int? p_startPos = null)
        {
            ItemBoundaries r_Boundary = null;

            var searchString = p_text.Substring(p_startPos.HasValue ? p_startPos.Value : 0);
            int? startPos = FindAttributeStartPosition(searchString);
            if (startPos.HasValue)
            {
                int? endPos = FindAttributeEndPosition(searchString.Substring(startPos.Value));
                if (endPos.HasValue)
                {
                    startPos += p_startPos.HasValue ? p_startPos.Value : 0;
                    r_Boundary = new ItemBoundaries() { StartPosition = startPos.Value, TerminatingEndPosition = endPos.Value + startPos.Value };
                }
            }
            return r_Boundary;
        }

        private static int? FindAttributeStartPosition(string searchString)
        {
            int? r_startPosition = null;

            int index = 0;
            while (index < searchString.Length)
            {
                if (searchString[index] != CONST_WhiteSpace)
                {
                    break;
                }
                ++index;
            }
            if (index < searchString.Length)
            {
                r_startPosition = index;
            }
            return r_startPosition;
        }


        private static int? FindAttributeEndPosition(string searchString)
        {
            int? r_endPosition = null;


            int posOf1stValueEnclosingChar = searchString.IndexOf(CONST_AttributeValueEnclosingChar);

            if (posOf1stValueEnclosingChar >= 0)
            {
                int endPos = searchString.IndexOf(CONST_AttributeValueEnclosingChar, posOf1stValueEnclosingChar + 1);
                if (endPos >= 0)
                {
                    r_endPosition = endPos;
                }
            }
            else
            {
                int index = 0;
                while (index < searchString.Length)
                {
                    if (searchString[index] == CONST_WhiteSpace || searchString[index] == CONST_ElementEndChar)
                    {
                        break;
                    }
                    ++index;
                }
                if (index < searchString.Length)
                {
                    r_endPosition = index;
                }

            }
            return r_endPosition;
        }


        internal class ItemBoundaries
        {
            public int StartPosition { get; set; }
            public int InitialEndPosition { get; set; }

            public int TerminatingEndPosition { get; set; }
            public int TerminatorLength { get; set; }
            public int StartTagLength { get; set; }

            public string ElementName { get; set; }

            public string IgnoredText { get; set; }
        }
    }
}
