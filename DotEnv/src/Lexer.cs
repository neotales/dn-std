using System.Globalization;
using System.Text;

namespace Neotales.DotEnv;

/// <summary>Scans dotenv text without evaluating its values.</summary>
internal static class Lexer
{
    /// <summary>Returns ordered tokens or throws on malformed input.</summary>
    /// <param name="input">The dotenv text.</param>
    /// <param name="stripBom">Whether the input may begin with a byte-order mark.</param>
    /// <returns>The ordered tokens.</returns>
    public static List<Token> Lex(ReadOnlySpan<char> input, bool stripBom = true)
    {
        if (stripBom && !input.IsEmpty && input[0] == '\uFEFF')
            input = input[1..];

        var tokens = new List<Token>();
        var position = 0;
        var line = 1;
        var column = 1;
        while (position < input.Length)
        {
            SkipSpace(input, ref position, ref column);
            if (position >= input.Length)
                break;
            if (IsNewline(input[position]))
            {
                tokens.Add(new Token { Kind = TokenKind.Newline });
                ReadNewline(input, ref position, ref line, ref column);
                continue;
            }

            if (input[position] == '#')
            {
                tokens.Add(ReadComment(input, ref position, ref column, line, false));
                if (position < input.Length)
                    ReadNewline(input, ref position, ref line, ref column);
                continue;
            }

            var exported = input[position..].StartsWith("export".AsSpan(), StringComparison.Ordinal) &&
                position + 6 < input.Length && char.IsWhiteSpace(input[position + 6]) && !IsNewline(input[position + 6]);
            if (exported)
            {
                position += 6;
                column += 6;
                SkipSpace(input, ref position, ref column);
            }

            var mark = new Mark { Line = line, Column = column };
            var keyStart = position;
            while (position < input.Length && (char.IsLetterOrDigit(input[position]) || input[position] == '_'))
            {
                position++;
                column++;
            }

            if (position == keyStart)
                throw new DotEnvParseException("Invalid syntax: variable name expected", line, column);
            var key = input[keyStart..position].ToString();
            SkipSpace(input, ref position, ref column);
            if (position >= input.Length || input[position] != '=')
                throw new DotEnvParseException("Invalid syntax: expected '=' after variable name", line, column);
            position++;
            column++;
            tokens.Add(new Token { Kind = TokenKind.Name, RawValue = key, Start = mark, IsExported = exported });
            SkipSpace(input, ref position, ref column);

            var value = new StringBuilder();
            var quote = QuoteState.None;
            if (position < input.Length && input[position] is '\'' or '"' or '`')
            {
                var delimiter = input[position++];
                column++;
                quote = delimiter switch
                {
                    '\'' => QuoteState.Single,
                    '"' => QuoteState.Double,
                    _ => QuoteState.Backtick,
                };
                var closed = false;
                while (position < input.Length)
                {
                    var c = input[position++];
                    column++;
                    if (c == delimiter)
                    {
                        closed = true;
                        break;
                    }

                    if (c == '\r' && position < input.Length && input[position] == '\n')
                    {
                        position++;
                        value.Append('\n');
                        line++;
                        column = 1;
                    }
                    else if (c == '\n')
                    {
                        value.Append(c);
                        line++;
                        column = 1;
                    }
                    else if (c == '\\' && quote != QuoteState.Single && position < input.Length)
                    {
                        DecodeEscape(input, value, ref position, ref column);
                    }
                    else
                    {
                        value.Append(c);
                    }
                }

                if (!closed)
                    throw new DotEnvParseException("Invalid syntax: unterminated quoted value", mark.Line, mark.Column);
                SkipSpace(input, ref position, ref column);
                if (position < input.Length && !IsNewline(input[position]) && input[position] != '#')
                    throw new DotEnvParseException("Invalid syntax: unexpected character after quoted value", line, column);
            }
            else
            {
                while (position < input.Length && !IsNewline(input[position]) && input[position] != '#')
                {
                    value.Append(input[position++]);
                    column++;
                }
            }

            tokens.Add(new Token { Kind = TokenKind.Value, RawValue = quote == QuoteState.None ? value.ToString().TrimEnd() : value.ToString(), Quote = quote, Start = mark });
            if (position < input.Length && input[position] == '#')
                tokens.Add(ReadComment(input, ref position, ref column, line, true));
            if (position < input.Length)
                ReadNewline(input, ref position, ref line, ref column);
        }

        return tokens;
    }

    private static void DecodeEscape(ReadOnlySpan<char> input, StringBuilder value, ref int position, ref int column)
    {
        var c = input[position];
        var decoded = c switch
        {
            'n' => '\n',
            'r' => '\r',
            't' => '\t',
            'b' => '\b',
            '\\' => '\\',
            '"' => '"',
            '\'' => '\'',
            '`' => '`',
            _ => '\0',
        };
        if (decoded != '\0')
        {
            value.Append(decoded);
            position++;
            column++;
        }
        else if (c == 'u' && position + 4 < input.Length && ushort.TryParse(input.Slice(position + 1, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var code) && Rune.IsValid(code))
        {
            value.Append((char)code);
            position += 5;
            column += 5;
        }
        else if (c == 'U' && position + 8 < input.Length && int.TryParse(input.Slice(position + 1, 8), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var scalar) && Rune.IsValid(scalar))
        {
            value.Append(char.ConvertFromUtf32(scalar));
            position += 9;
            column += 9;
        }
        else
        {
            value.Append('\\');
        }
    }

    private static Token ReadComment(ReadOnlySpan<char> input, ref int position, ref int column, int line, bool inline)
    {
        position++;
        column++;
        var start = position;
        while (position < input.Length && !IsNewline(input[position]))
        {
            position++;
            column++;
        }

        return new Token { Kind = TokenKind.Comment, RawValue = input[start..position].Trim().ToString(), IsInline = inline, Start = new Mark { Line = line, Column = column } };
    }

    private static bool IsNewline(char c) => c is '\r' or '\n';

    private static void SkipSpace(ReadOnlySpan<char> input, ref int position, ref int column)
    {
        while (position < input.Length && char.IsWhiteSpace(input[position]) && !IsNewline(input[position]))
        {
            position++;
            column++;
        }
    }

    private static void ReadNewline(ReadOnlySpan<char> input, ref int position, ref int line, ref int column)
    {
        if (input[position++] == '\r' && position < input.Length && input[position] == '\n')
            position++;
        line++;
        column = 1;
    }
}
