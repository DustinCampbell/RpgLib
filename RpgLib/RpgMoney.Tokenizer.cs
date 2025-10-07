using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Globalization;

namespace RpgLib
{
    public partial struct RpgMoney
    {
        /* ANTLR Grammar for RpgMoney parsing:
         * 
         * grammar RpgMoney;
         * 
         * // Parser Rules
         * money           : WS* coinEntry (separator coinEntry)* WS* EOF ;
         * 
         * coinEntry       : NUMBER WS* COINTYPE (WS+ 'piece' 's'?)? ;
         * 
         * separator       : (WS* (',' | ';') WS* ('and' WS*)?) | (WS+ 'and' WS+) | WS+ ;
         * 
         * // Lexer Rules
         * NUMBER          : '-'? DIGIT+ (GROUPSEP DIGIT+)* ;
         * GROUPSEP        : ',' ;  // Culture-specific at runtime
         * 
         * COINTYPE        : 'PP' | 'GP' | 'SP' | 'CP'
         *                 | 'P' | 'G' | 'S' | 'C'
         *                 | 'Pt' | 'Au' | 'Ag' | 'Cu'
         *                 | 'PLAT'
         *                 | 'PLATINUM' | 'GOLD' | 'SILVER' | 'COPPER'
         *                 | ('platinum' | 'gold' | 'silver' | 'copper' | 'plat' | 'pt' | 'au' | 'ag' | 'cu' | 'pp' | 'gp' | 'sp' | 'cp' | 'p' | 'g' | 's' | 'c') '.'?
         *                 ;  // Case-insensitive
         * 
         * WS              : [ \t\r\n]+ ;
         * DIGIT           : [0-9] ;
         * 
         * Key Rules:
         * 1. Whitespace between NUMBER and COINTYPE is OPTIONAL
         * 2. At least one separator (whitespace, comma, semicolon, or "and") is REQUIRED between coinEntry elements
         * 3. Trailing whitespace is allowed, but trailing separators (comma, semicolon, "and") are NOT
         * 4. Group separators (commas) within numbers are culture-specific and only valid if followed by digits
         * 5. The word "and" may appear after a comma or semicolon (e.g., ", and" or "; and")
         */

        private struct Tokenizer
        {
            // Constants for magic numbers
            private const int MinPieceSuffixLength = 5;  // "piece"
            private const int MaxPieceSuffixLength = 6;  // "pieces"

            // Frozen dictionary for coin type lookup (initialized once, thread-safe)
            private static readonly FrozenDictionary<string, CoinType> CoinTypeMap = CreateCoinTypeMap();

            private static FrozenDictionary<string, CoinType> CreateCoinTypeMap()
            {
                Dictionary<string, CoinType> map = new Dictionary<string, CoinType>(StringComparer.OrdinalIgnoreCase);

                // Single letter abbreviations
                map.Add("P", CoinType.PP);
                map.Add("G", CoinType.GP);
                map.Add("S", CoinType.SP);
                map.Add("C", CoinType.CP);

                // Two letter codes
                map.Add("PP", CoinType.PP);
                map.Add("GP", CoinType.GP);
                map.Add("SP", CoinType.SP);
                map.Add("CP", CoinType.CP);

                // Chemical symbols
                map.Add("PT", CoinType.PP);  // Platinum
                map.Add("AU", CoinType.GP);  // Gold (Aurum)
                map.Add("AG", CoinType.SP);  // Silver (Argentum)
                map.Add("CU", CoinType.CP);  // Copper (Cuprum)

                // Abbreviations
                map.Add("PLAT", CoinType.PP);

                // Full names
                map.Add("PLATINUM", CoinType.PP);
                map.Add("GOLD", CoinType.GP);
                map.Add("SILVER", CoinType.SP);
                map.Add("COPPER", CoinType.CP);

                return map.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
            }

            private readonly string _text;
            private readonly int _textLength;
            private int _position;
            private readonly IFormatProvider _formatProvider;
            private readonly string _groupSeparator;

            public Tokenizer(string text, IFormatProvider formatProvider)
            {
                _text = text;
                _textLength = text.Length;
                _position = 0;
                _formatProvider = formatProvider;

                // Use NumberFormatInfo.GetInstance for proper culture handling
                NumberFormatInfo numberFormat = NumberFormatInfo.GetInstance(formatProvider);
                _groupSeparator = numberFormat.NumberGroupSeparator;

                // Skip any leading whitespace.
                SkipWhitespace();
            }

            private char CurrentChar
            {
                get { return _text[_position]; }
            }

            private bool IsAtEnd
            {
                get { return _position >= _textLength; }
            }

            /// <summary>
            /// Gets whether the tokenizer is at the end of the input text.
            /// </summary>
            public bool AtEnd
            {
                get { return IsAtEnd; }
            }

            /// <summary>
            /// Gets the current position in the input text.
            /// </summary>
            public int Position
            {
                get { return _position; }
            }

            private char PeekChar(int offset)
            {
                int index = _position + offset;
                return index < _textLength ? _text[index] : '\0';
            }

            private bool CanLookAhead(int count)
            {
                return _position + count <= _textLength;
            }

            /// <summary>
            /// Skips whitespace characters at the current position.
            /// Does not skip separator characters like comma or semicolon.
            /// </summary>
            private void SkipWhitespace()
            {
                while (!IsAtEnd && char.IsWhiteSpace(CurrentChar))
                {
                    _position++;
                }
            }

            /// <summary>
            /// Attempts to read a number from the current position.
            /// Grammar: NUMBER : '-'? DIGIT+ (GROUPSEP DIGIT+)* ;
            /// </summary>
            /// <param name="value">The parsed number value.</param>
            /// <returns>True if a valid number was read; otherwise, false.</returns>
            public bool TryReadNumber(out int value)
            {
                value = 0;

                if (IsAtEnd)
                {
                    return false;
                }

                int start = _position;
                bool foundDigit = false;
                bool hasGroupSeparator = false;

                // Check for negative sign
                if (CurrentChar == '-')
                {
                    _position++;
                }

                // Read digits and optional group separators (thousand separators)
                while (!IsAtEnd)
                {
                    char c = CurrentChar;
                    if (char.IsDigit(c))
                    {
                        foundDigit = true;
                        _position++;
                    }
                    else if (_groupSeparator.Length > 0 && IsGroupSeparatorFollowedByDigit())
                    {
                        // Only accept group separator if it's followed by a digit
                        hasGroupSeparator = true;
                        _position += _groupSeparator.Length;
                    }
                    else
                    {
                        break;
                    }
                }

                if (!foundDigit)
                {
                    _position = start;
                    return false;
                }

                // Extract the number string
                string numberStr = _text.Substring(start, _position - start);

                // Parse the number with appropriate NumberStyles
                NumberStyles styles = NumberStyles.Integer;
                if (hasGroupSeparator)
                {
                    styles |= NumberStyles.AllowThousands;
                }

                if (!int.TryParse(numberStr, styles, _formatProvider, out value))
                {
                    _position = start;
                    return false;
                }

                return true;
            }

            private bool IsGroupSeparatorFollowedByDigit()
            {
                if (_position + _groupSeparator.Length >= _textLength)
                {
                    return false;
                }

                // Check if the group separator matches at current position
                for (int i = 0; i < _groupSeparator.Length; i++)
                {
                    if (_text[_position + i] != _groupSeparator[i])
                    {
                        return false;
                    }
                }

                // Check if followed by a digit
                return char.IsDigit(_text[_position + _groupSeparator.Length]);
            }

            /// <summary>
            /// Attempts to read a coin type from the current position.
            /// Grammar: coinEntry : NUMBER WS* COINTYPE (WS+ 'piece' 's'?)? ;
            /// </summary>
            /// <param name="coinType">The parsed coin type.</param>
            /// <returns>True if a valid coin type was read; otherwise, false.</returns>
            public bool TryReadCoinType(out CoinType coinType)
            {
                coinType = CoinType.CP;

                // Skip optional whitespace between NUMBER and COINTYPE (WS*)
                SkipWhitespace();

                if (IsAtEnd || !char.IsLetter(CurrentChar))
                {
                    return false;
                }

                int start = _position;

                // Read the coin type word
                while (!IsAtEnd && char.IsLetter(CurrentChar))
                {
                    _position++;
                }

                int length = _position - start;

                // Check for optional trailing period
                if (!IsAtEnd && CurrentChar == '.')
                {
                    _position++;
                }

                // Extract the coin type string and look it up in the dictionary
                string coinTypeStr = _text.Substring(start, length);

                if (!CoinTypeMap.TryGetValue(coinTypeStr, out coinType))
                {
                    _position = start;
                    return false;
                }

                // Check for optional "piece" or "pieces" suffix: (WS+ 'piece' 's'?)?
                TryReadPiecesSuffix();
                return true;
            }

            private bool MatchesWord(int start, string word)
            {
                if (start + word.Length > _textLength)
                {
                    return false;
                }

                for (int i = 0; i < word.Length; i++)
                {
                    if (char.ToUpperInvariant(_text[start + i]) != word[i])
                    {
                        return false;
                    }
                }

                return true;
            }

            /// <summary>
            /// Attempts to read optional "piece" or "pieces" suffix.
            /// Grammar: (WS+ 'piece' 's'?)?
            /// If valid suffix is found, position is advanced past it.
            /// If whitespace is found but no valid suffix, position is rewound.
            /// </summary>
            private void TryReadPiecesSuffix()
            {
                int savedPosition = _position;

                // Require at least one whitespace before "piece"/"pieces"
                if (!IsAtEnd && char.IsWhiteSpace(CurrentChar))
                {
                    // Skip the whitespace
                    do
                    {
                        _position++;
                    }
                    while (!IsAtEnd && char.IsWhiteSpace(CurrentChar));

                    if (!IsAtEnd && char.IsLetter(CurrentChar))
                    {
                        int start = _position;

                        while (!IsAtEnd && char.IsLetter(CurrentChar))
                        {
                            _position++;
                        }

                        int length = _position - start;

                        // Check if it's exactly "piece" (5 letters) or "pieces" (6 letters)
                        if ((length == MinPieceSuffixLength && MatchesWord(start, "PIECE")) ||
                            (length == MaxPieceSuffixLength && MatchesWord(start, "PIECES")))
                        {
                            // Valid suffix, keep position advanced
                            return;
                        }
                    }

                    // Whitespace found but not valid piece/pieces, rewind
                    _position = savedPosition;
                }
            }

            /// <summary>
            /// Attempts to skip a separator at the current position.
            /// Grammar: separator : (WS* (',' | ';') WS* ('and' WS*)?) | (WS+ 'and' WS+) | WS+ ;
            /// </summary>
            /// <returns>True if a separator was found and consumed; false if at end with only trailing whitespace or no separator found.</returns>
            public bool TrySkipSeparator()
            {
                int start = _position;

                // Skip leading whitespace
                SkipWhitespace();

                bool hadWhitespace = (_position > start);

                if (IsAtEnd)
                {
                    // Only trailing whitespace - valid end
                    return false;
                }

                // Check for comma or semicolon
                if (CurrentChar == ',' || CurrentChar == ';')
                {
                    _position++;
                    SkipWhitespace();

                    // After comma/semicolon, we might have "and"
                    TrySkipOptionalAnd();

                    return true;
                }

                // Check for "and" (without comma/semicolon before it)
                if (TrySkipAndKeyword())
                {
                    // "and" must have whitespace before it
                    if (!hadWhitespace)
                    {
                        return false;
                    }

                    SkipWhitespace();
                    return true;
                }

                // If we had whitespace and there's more content, that's a valid separator
                if (hadWhitespace)
                {
                    return true;
                }

                // No separator found
                return false;
            }

            /// <summary>
            /// Attempts to skip the "and" keyword if present at current position.
            /// Does not skip surrounding whitespace.
            /// </summary>
            /// <returns>True if "and" was found and position advanced; otherwise false.</returns>
            private bool TrySkipAndKeyword()
            {
                if (CanLookAhead(3) &&
                    MatchesWord(_position, "AND") &&
                    (!CanLookAhead(4) || !char.IsLetter(PeekChar(3))))
                {
                    _position += 3;
                    return true;
                }

                return false;
            }

            /// <summary>
            /// Attempts to skip optional "and" keyword at current position.
            /// If found, also skips trailing whitespace.
            /// </summary>
            private void TrySkipOptionalAnd()
            {
                if (TrySkipAndKeyword())
                {
                    SkipWhitespace();
                }
            }

            /// <summary>
            /// Checks if we're at the end of input (only whitespace remaining).
            /// Does not modify position.
            /// </summary>
            /// <returns>True if only whitespace remains; otherwise, false.</returns>
            public bool IsAtEndOfInput()
            {
                int savedPosition = _position;
                SkipWhitespace();
                bool atEnd = IsAtEnd;
                _position = savedPosition;
                return atEnd;
            }
        }
    }
}
