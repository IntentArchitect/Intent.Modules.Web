using System;
using System.Text.RegularExpressions;

namespace Intent.Modules.Angular.Api;

/// <summary>
/// Reads a method's body from an existing TypeScript file, so a template can write it back unchanged.
/// <para>
/// Needed because the TypeScript weaver keeps a method's decorator from the file on disk. A Component Operation whose
/// body was generated has <c>@IntentMerge()</c> there, so when the operation is later handed over, the template's
/// <c>@IntentIgnoreBody()</c> is ignored and its empty body would replace the generated one. Writing the existing body
/// back keeps it, as Intent.Blazor does when a body is handed over.
/// </para>
/// <para>
/// This is a scanner, not a parser: it finds the class, then the method declaration within it, and matches the body's
/// braces while skipping strings, template literals (including their <c>${...}</c> expressions) and comments. It
/// answers <c>false</c> rather than guessing when anything doesn't match.
/// </para>
/// </summary>
public static class TypescriptMethodBodyReader
{
    /// <summary>
    /// The text between the braces of <paramref name="methodName"/>'s body in class <paramref name="className"/>,
    /// without the braces.
    /// </summary>
    public static bool TryGetMethodBody(string fileContent, string className, string methodName, out string body)
    {
        body = null;
        if (string.IsNullOrEmpty(fileContent))
        {
            return false;
        }

        var classMatch = Regex.Match(fileContent, $@"\bclass\s+{Regex.Escape(className)}\b");
        if (!classMatch.Success)
        {
            return false;
        }

        var classOpen = FindCodeChar(fileContent, classMatch.Index + classMatch.Length, '{');
        if (classOpen < 0)
        {
            return false;
        }

        var classClose = FindClosingBrace(fileContent, classOpen);
        if (classClose < 0)
        {
            return false;
        }

        // A declaration starts its line (after any modifiers); a call is preceded by "this." or another expression.
        var declaration = new Regex($@"(?m)^[ \t]*(?:(?:public|private|protected|async|static|override)\s+)*{Regex.Escape(methodName)}\s*(?:<[^>]*>)?\s*\(");
        var match = declaration.Match(fileContent, classOpen + 1, classClose - classOpen - 1);
        if (!match.Success)
        {
            return false;
        }

        var paramsOpen = match.Index + match.Length - 1;
        var paramsClose = FindClosingParenthesis(fileContent, paramsOpen);
        if (paramsClose < 0)
        {
            return false;
        }

        var bodyOpen = FindBodyOpen(fileContent, paramsClose + 1, classClose);
        if (bodyOpen < 0)
        {
            return false;
        }

        var bodyClose = FindClosingBrace(fileContent, bodyOpen);
        if (bodyClose < 0 || bodyClose > classClose)
        {
            return false;
        }

        body = fileContent.Substring(bodyOpen + 1, bodyClose - bodyOpen - 1);
        return true;
    }

    /// <summary>
    /// The body's opening brace after the parameter list. A brace that follows <c>:</c>, <c>|</c>, <c>&amp;</c>,
    /// <c>&lt;</c> or <c>,</c> opens an object type in the return type, which is skipped.
    /// </summary>
    private static int FindBodyOpen(string text, int start, int end)
    {
        for (var i = start; i < end; i++)
        {
            var skipped = SkipNonCode(text, i);
            if (skipped != i)
            {
                i = skipped - 1;
                continue;
            }

            if (text[i] == ';')
            {
                return -1; // A declaration with no body (an overload or abstract signature).
            }

            if (text[i] != '{')
            {
                continue;
            }

            var previous = PreviousNonWhitespace(text, i);
            if (previous is ':' or '|' or '&' or '<' or ',')
            {
                var close = FindClosingBrace(text, i);
                if (close < 0)
                {
                    return -1;
                }

                i = close;
                continue;
            }

            return i;
        }

        return -1;
    }

    private static char PreviousNonWhitespace(string text, int index)
    {
        for (var i = index - 1; i >= 0; i--)
        {
            if (!char.IsWhiteSpace(text[i]))
            {
                return text[i];
            }
        }

        return '\0';
    }

    private static int FindCodeChar(string text, int start, char wanted)
    {
        for (var i = start; i < text.Length; i++)
        {
            var skipped = SkipNonCode(text, i);
            if (skipped != i)
            {
                i = skipped - 1;
                continue;
            }

            if (text[i] == wanted)
            {
                return i;
            }
        }

        return -1;
    }

    private static int FindClosingParenthesis(string text, int open) => FindClosing(text, open, '(', ')');

    private static int FindClosingBrace(string text, int open) => FindClosing(text, open, '{', '}');

    private static int FindClosing(string text, int open, char openChar, char closeChar)
    {
        var depth = 0;
        for (var i = open; i < text.Length; i++)
        {
            var skipped = SkipNonCode(text, i);
            if (skipped != i)
            {
                i = skipped - 1;
                continue;
            }

            if (text[i] == openChar)
            {
                depth++;
            }
            else if (text[i] == closeChar && --depth == 0)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// When a string, template literal or comment starts at <paramref name="i"/>, the index just past it; otherwise
    /// <paramref name="i"/>. An unterminated one runs to the end of the text.
    /// </summary>
    private static int SkipNonCode(string text, int i)
    {
        var c = text[i];
        if (c == '/' && i + 1 < text.Length)
        {
            if (text[i + 1] == '/')
            {
                var end = text.IndexOf('\n', i);
                return end < 0 ? text.Length : end + 1;
            }

            if (text[i + 1] == '*')
            {
                var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                return end < 0 ? text.Length : end + 2;
            }
        }

        if (c is '\'' or '"')
        {
            for (var j = i + 1; j < text.Length; j++)
            {
                if (text[j] == '\\')
                {
                    j++;
                }
                else if (text[j] == c || text[j] == '\n')
                {
                    return j + 1;
                }
            }

            return text.Length;
        }

        if (c == '`')
        {
            for (var j = i + 1; j < text.Length; j++)
            {
                if (text[j] == '\\')
                {
                    j++;
                }
                else if (text[j] == '`')
                {
                    return j + 1;
                }
                else if (text[j] == '$' && j + 1 < text.Length && text[j + 1] == '{')
                {
                    var close = FindClosingBrace(text, j + 1);
                    if (close < 0)
                    {
                        return text.Length;
                    }

                    j = close;
                }
            }

            return text.Length;
        }

        return i;
    }
}
