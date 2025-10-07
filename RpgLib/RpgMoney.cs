using System;
using System.Text;

namespace RpgLib
{
    public partial struct RpgMoney : IEquatable<RpgMoney>, IComparable<RpgMoney>, IFormattable
    {
        public static readonly RpgMoney Zero = new RpgMoney(0, 0, 0, 0);

        private readonly int _pp;
        private readonly int _gp;
        private readonly int _sp;
        private readonly int _cp;
        private readonly bool _autoBalance;

        /// <summary>
        /// Initializes a new instance of the <see cref="RpgMoney"/> struct with specified coin counts.
        /// </summary>
        /// <param name="pp">The number of platinum pieces.</param>
        /// <param name="gp">The number of gold pieces.</param>
        /// <param name="sp">The number of silver pieces.</param>
        /// <param name="cp">The number of copper pieces.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value is negative.</exception>
        public RpgMoney(int pp, int gp, int sp, int cp) : this(pp, gp, sp, cp, false)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RpgMoney"/> struct with specified coin counts and auto-balance setting.
        /// </summary>
        /// <param name="pp">The number of platinum pieces.</param>
        /// <param name="gp">The number of gold pieces.</param>
        /// <param name="sp">The number of silver pieces.</param>
        /// <param name="cp">The number of copper pieces.</param>
        /// <param name="autoBalance">If true, the money will be automatically balanced to the minimum number of coins, and all arithmetic operations will maintain this balance.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value is negative.</exception>
        /// <remarks>
        /// When autoBalance is true:
        /// - The coins are immediately converted to the smallest number of coins (e.g., 1000 CP becomes 1 PP)
        /// - All arithmetic operations maintain this balanced state
        /// - Subtraction operations can "make change" by converting higher denominations to lower ones as needed
        /// <para>
        /// Example: new RpgMoney(5, 0, 0, 0, true) allows you to subtract 1 GP, resulting in 4 PP + 9 GP.
        /// </para>
        /// </remarks>
        public RpgMoney(int pp, int gp, int sp, int cp, bool autoBalance)
        {
            ValidateNonNegative(pp, "pp");
            ValidateNonNegative(gp, "gp");
            ValidateNonNegative(sp, "sp");
            ValidateNonNegative(cp, "cp");

            _pp = pp;
            _gp = gp;
            _sp = sp;
            _cp = cp;
            _autoBalance = autoBalance;

            if (_autoBalance)
            {
                // Balance immediately upon construction
                RpgMoney balanced = BalanceInternal(_pp, _gp, _sp, _cp);
                _pp = balanced._pp;
                _gp = balanced._gp;
                _sp = balanced._sp;
                _cp = balanced._cp;
            }
        }

        private static void ValidateNonNegative(int value, string paramName)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, "Currency values cannot be negative.");
            }
        }

        public CoinValue PP { get { return CoinValue.PP(_pp); } }
        public CoinValue GP { get { return CoinValue.GP(_gp); } }
        public CoinValue SP { get { return CoinValue.SP(_sp); } }
        public CoinValue CP { get { return CoinValue.CP(_cp); } }

        /// <summary>
        /// Gets a value indicating whether this RpgMoney instance automatically balances to the smallest number of coins.
        /// </summary>
        public bool AutoBalance
        {
            get { return _autoBalance; }
        }

        public int GetTotalValueInCP()
        {
            return PP.GetTotalValueInCP() + GP.GetTotalValueInCP() + SP.GetTotalValueInCP() + CP.GetTotalValueInCP();
        }

        /// <summary>
        /// Converts the money to the smallest number of coins by exchanging lower denominations for higher ones.
        /// </summary>
        /// <returns>A new RpgMoney with the same total value but using the minimum number of coins.</returns>
        /// <remarks>
        /// This method converts all coins to copper pieces and then calculates the optimal denomination breakdown.
        /// The resulting RpgMoney will have the same AutoBalance setting as the original.
        /// <para>
        /// For example:
        /// - new RpgMoney(0, 0, 0, 2567).Balance() returns 2 PP, 5 GP, 6 SP, 7 CP
        /// - new RpgMoney(0, 15, 0, 0).Balance() returns 1 PP, 5 GP, 0 SP, 0 CP
        /// </para>
        /// </remarks>
        public RpgMoney Balance()
        {
            return BalanceInternal(_pp, _gp, _sp, _cp, _autoBalance);
        }

        private static RpgMoney BalanceInternal(int pp, int gp, int sp, int cp)
        {
            return BalanceInternal(pp, gp, sp, cp, false);
        }

        private static RpgMoney BalanceInternal(int pp, int gp, int sp, int cp, bool autoBalance)
        {
            // Convert everything to copper
            int totalCP = pp * 1000 + gp * 100 + sp * 10 + cp;

            // Calculate minimum coins
            int newPP = totalCP / 1000;
            totalCP %= 1000;

            int newGP = totalCP / 100;
            totalCP %= 100;

            int newSP = totalCP / 10;
            int newCP = totalCP % 10;

            return new RpgMoney(newPP, newGP, newSP, newCP, autoBalance);
        }

        public RpgMoney Add(RpgMoney value)
        {
            RpgMoney result = new RpgMoney(_pp + value._pp, _gp + value._gp, _sp + value._sp, _cp + value._cp, _autoBalance);
            return result;
        }

        public RpgMoney Add(CoinValue coinValue)
        {
            return With(new CoinValue(coinValue.CoinType, coinValue.Value + GetCoinValue(coinValue.CoinType)));
        }

        public RpgMoney Add(CoinType coinType, int value)
        {
            return Add(new CoinValue(coinType, value));
        }

        private int GetCoinValue(CoinType coinType)
        {
            switch (coinType)
            {
                case CoinType.PP: return _pp;
                case CoinType.GP: return _gp;
                case CoinType.SP: return _sp;
                case CoinType.CP: return _cp;
                default: throw new ArgumentOutOfRangeException("coinType", "Invalid coin type.");
            }
        }

        public bool TrySubtract(RpgMoney value, out RpgMoney result)
        {
            if (_autoBalance)
            {
                // With auto-balancing, we can make change
                int totalCP = GetTotalValueInCP();
                int valueCP = value.GetTotalValueInCP();

                if (valueCP > totalCP)
                {
                    result = default(RpgMoney);
                    return false;
                }

                int remainingCP = totalCP - valueCP;

                // Convert back to coins
                int pp = remainingCP / 1000;
                remainingCP %= 1000;
                int gp = remainingCP / 100;
                remainingCP %= 100;
                int sp = remainingCP / 10;
                int cp = remainingCP % 10;

                result = new RpgMoney(pp, gp, sp, cp, true);
                return true;
            }
            else
            {
                // Original behavior: exact coin matching required
                if (value._pp > _pp || value._gp > _gp || value._sp > _sp || value._cp > _cp)
                {
                    result = default(RpgMoney);
                    return false;
                }

                result = new RpgMoney(_pp - value._pp, _gp - value._gp, _sp - value._sp, _cp - value._cp);
                return true;
            }
        }

        public bool TrySubtract(CoinValue coinValue, out RpgMoney result)
        {
            if (_autoBalance)
            {
                // With auto-balancing, we can make change
                int totalCP = GetTotalValueInCP();
                int valueCP = coinValue.GetTotalValueInCP();

                if (valueCP > totalCP)
                {
                    result = default(RpgMoney);
                    return false;
                }

                int remainingCP = totalCP - valueCP;

                // Convert back to coins
                int pp = remainingCP / 1000;
                remainingCP %= 1000;
                int gp = remainingCP / 100;
                remainingCP %= 100;
                int sp = remainingCP / 10;
                int cp = remainingCP % 10;

                result = new RpgMoney(pp, gp, sp, cp, true);
                return true;
            }
            else
            {
                // Original behavior: exact coin matching required
                int currentCount = GetCoinValue(coinValue.CoinType);
                if (coinValue.Value > currentCount)
                {
                    result = default(RpgMoney);
                    return false;
                }

                result = With(new CoinValue(coinValue.CoinType, currentCount - coinValue.Value));
                return true;
            }
        }

        public bool TrySubtract(CoinType coinType, int value, out RpgMoney result)
        {
            return TrySubtract(new CoinValue(coinType, value), out result);
        }

        public RpgMoney With(CoinValue coinValue)
        {
            switch (coinValue.CoinType)
            {
                case CoinType.PP:
                    return new RpgMoney(coinValue.Value, _gp, _sp, _cp, _autoBalance);
                case CoinType.GP:
                    return new RpgMoney(_pp, coinValue.Value, _sp, _cp, _autoBalance);
                case CoinType.SP:
                    return new RpgMoney(_pp, _gp, coinValue.Value, _cp, _autoBalance);
                case CoinType.CP:
                    return new RpgMoney(_pp, _gp, _sp, coinValue.Value, _autoBalance);
                default:
                    throw new ArgumentOutOfRangeException("coinValue", "Invalid coin type.");
            }
        }

        /// <summary>
        /// Attempts to parse a string representation of RPG money into an <see cref="RpgMoney"/> value.
        /// </summary>
        /// <param name="text">The string to parse.</param>
        /// <param name="result">When this method returns, contains the parsed <see cref="RpgMoney"/> value if the conversion succeeded, or the default value if the conversion failed.</param>
        /// <returns>True if the parse operation was successful; otherwise, false.</returns>
        public static bool TryParse(string text, out RpgMoney result)
        {
            return TryParse(text, null, out result);
        }

        /// <summary>
        /// Attempts to parse a string representation of RPG money into an <see cref="RpgMoney"/> value using the specified format provider.
        /// </summary>
        /// <param name="text">The string to parse.</param>
        /// <param name="provider">An object that supplies culture-specific formatting information.</param>
        /// <param name="result">When this method returns, contains the parsed <see cref="RpgMoney"/> value if the conversion succeeded, or the default value if the conversion failed.</param>
        /// <returns>True if the parse operation was successful; otherwise, false.</returns>
        /// <remarks>
        /// The parser follows this grammar:
        /// <code>
        /// money: WS* coinEntry (separator coinEntry)* WS* EOF
        /// coinEntry: NUMBER WS* COINTYPE (WS+ 'piece' 's'?)?
        /// separator: (WS* (',' | ';') WS* ('and' WS*)?) | (WS+ 'and' WS+) | WS+
        /// </code>
        /// Valid examples: "5 pp", "10 gp, 5 sp", "100 gold and 50 silver pieces"
        /// </remarks>
        public static bool TryParse(string text, IFormatProvider provider, out RpgMoney result)
        {
            result = default(RpgMoney);

            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            // Grammar: money : WS* coinEntry (separator coinEntry)* WS* EOF ;
            
            // Track which coin types we've seen to detect duplicates using bit flags
            int seenCoinTypes = 0;

            int pp = 0;
            int gp = 0;
            int sp = 0;
            int cp = 0;

            Tokenizer tokenizer = new Tokenizer(text, provider);

            // Check if input was only whitespace
            if (tokenizer.AtEnd)
            {
                return false;
            }

            while (!tokenizer.IsAtEndOfInput())
            {
                int amount;
                CoinType coinType;

                // If this is not the first coin, we must see a separator before the next coin.
                if (seenCoinTypes > 0 && !tokenizer.TrySkipSeparator())
                {
                    return false;
                }

                if (!tokenizer.TryReadNumber(out amount) || amount < 0)
                {
                    return false;
                }

                if (!tokenizer.TryReadCoinType(out coinType))
                {
                    return false;
                }

                // Have we seen this coin type already? If so, invalid input.
                int coinTypeBit = 1 << (int)coinType;
                if ((seenCoinTypes & coinTypeBit) != 0)
                {
                    return false;
                }

                // Mark this coin type as seen.
                seenCoinTypes |= coinTypeBit;

                switch (coinType)
                {
                    case CoinType.PP: pp = amount; break;
                    case CoinType.GP: gp = amount; break;
                    case CoinType.SP: sp = amount; break;
                    case CoinType.CP: cp = amount; break;
                }
            }

            // If we didn't see any coin types, it's not valid input.
            if (seenCoinTypes == 0)
            {
                return false;
            }

            result = new RpgMoney(pp, gp, sp, cp);
            return true;
        }

        public override bool Equals(object obj)
        {
            return obj is RpgMoney && Equals((RpgMoney)obj);
        }

        public bool Equals(RpgMoney other)
        {
            return CoinageComparer.Instance.Equals(this, other);
        }

        public override int GetHashCode()
        {
            return CoinageComparer.Instance.GetHashCode(this);
        }

        public int CompareTo(RpgMoney other)
        {
            // First compare by total value
            int valueComparison = TotalValueComparer.Instance.Compare(this, other);
            if (valueComparison != 0)
            {
                return valueComparison;
            }

            // For equal values, use coin breakdown as tiebreaker for stable sorting
            return CoinageComparer.Instance.Compare(this, other);
        }

        /// <summary>
        /// Returns a string representation of the RpgMoney value using the default format.
        /// </summary>
        /// <returns>A string representation of the money value.</returns>
        public override string ToString()
        {
            return ToString(null, null);
        }

        /// <summary>
        /// Returns a string representation of the RpgMoney value using the specified format.
        /// </summary>
        /// <param name="format">
        /// The format string. Supported formats:
        /// <list type="bullet">
        ///  <item>
        ///   <description>null, "", "G", or "A" (General/Abbreviated): Shows all non-zero denominations with abbreviations (e.g., "5 pp", "10 gp, 5 sp")</description>
        ///  </item>
        ///  <item>
        ///   <description>"F" (Full): Shows all non-zero denominations with full names (e.g., "5 platinum, 10 gold, 3 silver")</description>
        ///  </item>
        ///  <item>
        ///   <description>"L" (Long): Shows all non-zero denominations with full names and "pieces" suffix (e.g., "5 platinum pieces, 10 gold pieces")</description>
        ///  </item>
        ///  <item>
        ///   <description>"C" (Compact): Shows all non-zero values without commas between entries (e.g., "5pp 10gp 3sp")</description>
        ///  </item>
        ///  <item>
        ///   <description>"S" (Symbols): Shows all non-zero values using chemical symbols (e.g., "5 Pt, 10 Au, 3 Ag")</description>
        ///  </item>
        ///  <item>
        ///   <description>"V" (Value): Shows total value in copper pieces (e.g., "5,130 cp")</description>
        ///  </item>
        /// </list>
        /// </param>
        /// <returns>A string representation of the money value.</returns>
        public string ToString(string format)
        {
            return ToString(format, null);
        }

        /// <summary>
        /// Returns a string representation of the RpgMoney value using the specified format and format provider.
        /// </summary>
        /// <param name="format">
        /// The format string. Supported formats:
        /// <list type="bullet">
        ///  <item>
        ///   <description>null, "", "G", or "A" (General/Abbreviated): Shows all non-zero denominations with abbreviations (e.g., "5 pp", "10 gp, 5 sp")</description>
        ///  </item>
        ///  <item>
        ///   <description>"F" (Full): Shows all non-zero denominations with full names (e.g., "5 platinum, 10 gold, 3 silver")</description>
        ///  </item>
        ///  <item>
        ///   <description>"L" (Long): Shows all non-zero denominations with full names and "pieces" suffix (e.g., "5 platinum pieces, 10 gold pieces")</description>
        ///  </item>
        ///  <item>
        ///   <description>"C" (Compact): Shows all non-zero values without commas between entries (e.g., "5pp 10gp 3sp")</description>
        ///  </item>
        ///  <item>
        ///   <description>"S" (Symbols): Shows all non-zero values using chemical symbols (e.g., "5 Pt, 10 Au, 3 Ag")</description>
        ///  </item>
        ///  <item>
        ///   <description>"V" (Value): Shows total value in copper pieces (e.g., "5,130 cp")</description>
        ///  </item>
        /// </list>
        /// </param>
        /// <param name="formatProvider">An object that supplies culture-specific formatting information.</param>
        /// <returns>A string representation of the money value.</returns>
        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (string.IsNullOrEmpty(format))
            {
                format = "G";
            }

            format = format.ToUpperInvariant();

            switch (format)
            {
                case "G":  // General (default)
                case "A":  // Abbreviated
                    return FormatAbbreviated(formatProvider, ", ", false);

                case "F":  // Full names
                    return FormatFullNames(formatProvider, ", ", false);

                case "L":  // Long (full names with "pieces")
                    return FormatFullNames(formatProvider, ", ", true);

                case "C":  // Compact (no commas)
                    return FormatAbbreviated(formatProvider, " ", true);

                case "S":  // Symbols (chemical symbols)
                    return FormatSymbols(formatProvider, ", ");

                case "V":  // Value in CP
                    return GetTotalValueInCP().ToString("N0", formatProvider) + " cp";

                default:
                    throw new FormatException(string.Format("The format string '{0}' is not supported.", format));
            }
        }

        private string FormatAbbreviated(IFormatProvider formatProvider, string separator, bool isCompact)
        {
            if (this == Zero)
            {
                return "0 cp";
            }

            StringBuilder sb = new StringBuilder();
            string format = isCompact ? "C" : "A";

            if (_pp > 0)
            {
                sb.Append(PP.ToString(format, formatProvider));
            }

            if (_gp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(GP.ToString(format, formatProvider));
            }

            if (_sp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(SP.ToString(format, formatProvider));
            }

            if (_cp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(CP.ToString(format, formatProvider));
            }

            return sb.ToString();
        }

        private string FormatFullNames(IFormatProvider formatProvider, string separator, bool includePieces)
        {
            if (this == Zero)
            {
                return includePieces ? "0 copper pieces" : "0 copper";
            }

            StringBuilder sb = new StringBuilder();
            string format = includePieces ? "L" : "F";

            if (_pp > 0)
            {
                sb.Append(PP.ToString(format, formatProvider));
            }

            if (_gp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(GP.ToString(format, formatProvider));
            }

            if (_sp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(SP.ToString(format, formatProvider));
            }

            if (_cp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(CP.ToString(format, formatProvider));
            }

            return sb.ToString();
        }

        private string FormatSymbols(IFormatProvider formatProvider, string separator)
        {
            if (this == Zero)
            {
                return "0 Cu";
            }

            StringBuilder sb = new StringBuilder();

            if (_pp > 0)
            {
                sb.Append(PP.ToString("S", formatProvider));
            }

            if (_gp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(GP.ToString("S", formatProvider));
            }

            if (_sp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(SP.ToString("S", formatProvider));
            }

            if (_cp > 0)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(CP.ToString("S", formatProvider));
            }

            return sb.ToString();
        }

        public static bool operator ==(RpgMoney left, RpgMoney right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(RpgMoney left, RpgMoney right)
        {
            return !(left == right);
        }

        public static bool operator <(RpgMoney left, RpgMoney right)
        {
            return TotalValueComparer.Instance.Compare(left, right) < 0;
        }

        public static bool operator <=(RpgMoney left, RpgMoney right)
        {
            return TotalValueComparer.Instance.Compare(left, right) <= 0;
        }

        public static bool operator >(RpgMoney left, RpgMoney right)
        {
            return TotalValueComparer.Instance.Compare(left, right) > 0;
        }

        public static bool operator >=(RpgMoney left, RpgMoney right)
        {
            return TotalValueComparer.Instance.Compare(left, right) >= 0;
        }

        /// <summary>
        /// Adds a coin value to the RpgMoney instance.
        /// </summary>
        /// <param name="money">The RpgMoney to add to.</param>
        /// <param name="coinValue">The coin value to add.</param>
        /// <returns>A new RpgMoney with the coin value added.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the coin value is negative.</exception>
        public static RpgMoney operator +(RpgMoney money, CoinValue coinValue)
        {
            return money.Add(coinValue);
        }

        /// <summary>
        /// Adds two RpgMoney instances together.
        /// </summary>
        /// <param name="left">The first RpgMoney to add.</param>
        /// <param name="right">The second RpgMoney to add.</param>
        /// <returns>A new RpgMoney with the sum of both instances.</returns>
        public static RpgMoney operator +(RpgMoney left, RpgMoney right)
        {
            return left.Add(right);
        }

        /// <summary>
        /// Subtracts a coin value from the RpgMoney instance.
        /// </summary>
        /// <param name="money">The RpgMoney to subtract from.</param>
        /// <param name="coinValue">The coin value to subtract.</param>
        /// <returns>A new RpgMoney with the coin value subtracted.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when there are insufficient funds or the coin value is negative.</exception>
        public static RpgMoney operator -(RpgMoney money, CoinValue coinValue)
        {
            RpgMoney result;
            if (!money.TrySubtract(coinValue, out result))
            {
                throw new ArgumentOutOfRangeException("coinValue", "Insufficient funds to subtract the specified coin value.");
            }
            return result;
        }

        /// <summary>
        /// Subtracts one RpgMoney instance from another.
        /// </summary>
        /// <param name="left">The RpgMoney to subtract from.</param>
        /// <param name="right">The RpgMoney to subtract.</param>
        /// <returns>A new RpgMoney with the difference.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when there are insufficient funds.</exception>
        public static RpgMoney operator -(RpgMoney left, RpgMoney right)
        {
            RpgMoney result;
            if (!left.TrySubtract(right, out result))
            {
                throw new ArgumentOutOfRangeException("right", "Insufficient funds to subtract the specified amount.");
            }
            return result;
        }
    }
}
