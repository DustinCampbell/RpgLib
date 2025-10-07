using System;

namespace RpgLib
{
    /// <summary>
    /// Represents a value of a specific coin type in an RPG currency system.
    /// </summary>
    public partial struct CoinValue : IEquatable<CoinValue>, IComparable<CoinValue>, IFormattable
    {
        private readonly CoinType _coinType;
        private readonly int _value;

        /// <summary>
        /// Initializes a new instance of the <see cref="CoinValue"/> struct.
        /// </summary>
        /// <param name="coinType">The type of coin.</param>
        /// <param name="value">The number of coins. Must be non-negative.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when value is negative.</exception>
        public CoinValue(CoinType coinType, int value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException("value", value, "Coin value cannot be negative.");
            }

            _coinType = coinType;
            _value = value;
        }

        /// <summary>
        /// Gets the type of coin.
        /// </summary>
        public CoinType CoinType
        {
            get { return _coinType; }
        }

        /// <summary>
        /// Gets the number of coins.
        /// </summary>
        public int Value
        {
            get { return _value; }
        }

        /// <summary>
        /// Gets a value indicating whether this coin value is zero.
        /// </summary>
        public bool IsZero
        {
            get { return _value == 0; }
        }

        /// <summary>
        /// Creates a platinum coin value.
        /// </summary>
        /// <param name="value">The number of platinum pieces.</param>
        /// <returns>A CoinValue representing platinum pieces.</returns>
        public static CoinValue PP(int value)
        {
            return new CoinValue(CoinType.PP, value);
        }

        /// <summary>
        /// Creates a gold coin value.
        /// </summary>
        /// <param name="value">The number of gold pieces.</param>
        /// <returns>A CoinValue representing gold pieces.</returns>
        public static CoinValue GP(int value)
        {
            return new CoinValue(CoinType.GP, value);
        }

        /// <summary>
        /// Creates a silver coin value.
        /// </summary>
        /// <param name="value">The number of silver pieces.</param>
        /// <returns>A CoinValue representing silver pieces.</returns>
        public static CoinValue SP(int value)
        {
            return new CoinValue(CoinType.SP, value);
        }

        /// <summary>
        /// Creates a copper coin value.
        /// </summary>
        /// <param name="value">The number of copper pieces.</param>
        /// <returns>A CoinValue representing copper pieces.</returns>
        public static CoinValue CP(int value)
        {
            return new CoinValue(CoinType.CP, value);
        }

        public override bool Equals(object obj)
        {
            return obj is CoinValue && Equals((CoinValue)obj);
        }

        public bool Equals(CoinValue other)
        {
            return CoinageComparer.Instance.Equals(this, other);
        }

        public override int GetHashCode()
        {
            return CoinageComparer.Instance.GetHashCode(this);
        }

        /// <summary>
        /// Compares this coin value to another based on total copper piece value.
        /// For equal values, uses coin type as tiebreaker for stable sorting.
        /// </summary>
        /// <param name="other">The other coin value to compare to.</param>
        /// <returns>
        /// Less than zero if this value is less than other,
        /// zero if equal,
        /// greater than zero if this value is greater than other.
        /// </returns>
        public int CompareTo(CoinValue other)
        {
            // First compare by total CP value
            int valueComparison = TotalValueComparer.Instance.Compare(this, other);
            if (valueComparison != 0)
            {
                return valueComparison;
            }

            // For equal values, use coin type as tiebreaker for stable sorting
            // Order: CP < SP < GP < PP (lowest to highest denomination)
            return CoinageComparer.Instance.Compare(this, other);
        }

        /// <summary>
        /// Gets the value of this coin in copper pieces.
        /// </summary>
        /// <returns>The value in copper pieces.</returns>
        public int GetTotalValueInCP()
        {
            switch (_coinType)
            {
                case CoinType.PP: return _value * 1000;
                case CoinType.GP: return _value * 100;
                case CoinType.SP: return _value * 10;
                case CoinType.CP: return _value;
                default: return 0;
            }
        }

        /// <summary>
        /// Returns a string representation of the coin value using the default format.
        /// </summary>
        /// <returns>A string representation of the coin value.</returns>
        public override string ToString()
        {
            return ToString(null, null);
        }

        /// <summary>
        /// Returns a string representation of the coin value using the specified format.
        /// </summary>
        /// <param name="format">The format string. Supported formats:
        /// <list type="bullet">
        ///  <item>
        ///   <description>null, "", "G", or "A" (General/Abbreviated): Shows value with abbreviation (e.g., "5 pp")</description>
        ///  </item>
        ///  <item>
        ///   <description>"F" (Full): Shows value with full name (e.g., "5 platinum")</description>
        ///  </item>
        ///  <item>
        ///   <description>"L" (Long): Shows value with full name and "pieces" suffix (e.g., "5 platinum pieces")</description>
        ///  </item>
        ///  <item>
        ///   <description>"C" (Compact): Shows value with abbreviation, no space (e.g., "5pp")</description>
        ///  </item>
        ///  <item>
        ///   <description>"S" (Symbols): Shows value with chemical symbol (e.g., "5 Pt")</description>
        ///  </item>
        /// </list>
        /// </param>
        /// <returns>A string representation of the coin value.</returns>
        public string ToString(string format)
        {
            return ToString(format, null);
        }

        /// <summary>
        /// Returns a string representation of the coin value using the specified format and format provider.
        /// </summary>
        /// <param name="format">The format string.</param>
        /// <param name="formatProvider">An object that supplies culture-specific formatting information.</param>
        /// <returns>A string representation of the coin value.</returns>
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
                    return FormatAbbreviated(formatProvider, false);

                case "F":  // Full names
                    return FormatFullName(formatProvider, false);

                case "L":  // Long (full name with "pieces")
                    return FormatFullName(formatProvider, true);

                case "C":  // Compact (no space)
                    return FormatAbbreviated(formatProvider, true);

                case "S":  // Symbols (chemical symbols)
                    return FormatSymbol(formatProvider);

                default:
                    throw new FormatException(string.Format("The format string '{0}' is not supported.", format));
            }
        }

        private string FormatAbbreviated(IFormatProvider formatProvider, bool isCompact)
        {
            string formattedValue = _value.ToString("N0", formatProvider);
            string abbreviation = GetAbbreviation();

            if (isCompact)
            {
                return formattedValue + abbreviation;
            }
            else
            {
                return formattedValue + " " + abbreviation;
            }
        }

        private string FormatFullName(IFormatProvider formatProvider, bool includePieces)
        {
            string formattedValue = _value.ToString("N0", formatProvider);
            string name = GetFullName();

            if (includePieces)
            {
                string pieceSuffix = _value == 1 ? " piece" : " pieces";
                return formattedValue + " " + name + pieceSuffix;
            }
            else
            {
                return formattedValue + " " + name;
            }
        }

        private string FormatSymbol(IFormatProvider formatProvider)
        {
            string formattedValue = _value.ToString("N0", formatProvider);
            string symbol = GetChemicalSymbol();
            return formattedValue + " " + symbol;
        }

        private string GetAbbreviation()
        {
            switch (_coinType)
            {
                case CoinType.PP: return "pp";
                case CoinType.GP: return "gp";
                case CoinType.SP: return "sp";
                case CoinType.CP: return "cp";
                default: return "?";
            }
        }

        private string GetFullName()
        {
            switch (_coinType)
            {
                case CoinType.PP: return "platinum";
                case CoinType.GP: return "gold";
                case CoinType.SP: return "silver";
                case CoinType.CP: return "copper";
                default: return "unknown";
            }
        }

        private string GetChemicalSymbol()
        {
            switch (_coinType)
            {
                case CoinType.PP: return "Pt";
                case CoinType.GP: return "Au";
                case CoinType.SP: return "Ag";
                case CoinType.CP: return "Cu";
                default: return "?";
            }
        }

        /// <summary>
        /// Adds a specified number of coins to the current coin value.
        /// </summary>
        /// <param name="coinValue">The coin value to add to.</param>
        /// <param name="amount">The number of coins to add.</param>
        /// <returns>A new CoinValue with the added amount.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the result would be negative.</exception>
        public static CoinValue operator +(CoinValue coinValue, int amount)
        {
            return new CoinValue(coinValue._coinType, coinValue._value + amount);
        }

        /// <summary>
        /// Subtracts a specified number of coins from the current coin value.
        /// </summary>
        /// <param name="coinValue">The coin value to subtract from.</param>
        /// <param name="amount">The number of coins to subtract.</param>
        /// <returns>A new CoinValue with the subtracted amount.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the result would be negative.</exception>
        public static CoinValue operator -(CoinValue coinValue, int amount)
        {
            return new CoinValue(coinValue._coinType, coinValue._value - amount);
        }

        public static bool operator ==(CoinValue left, CoinValue right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(CoinValue left, CoinValue right)
        {
            return !(left == right);
        }

        public static bool operator <(CoinValue left, CoinValue right)
        {
            return TotalValueComparer.Instance.Compare(left, right) < 0;
        }

        public static bool operator <=(CoinValue left, CoinValue right)
        {
            return TotalValueComparer.Instance.Compare(left, right) <= 0;
        }

        public static bool operator >(CoinValue left, CoinValue right)
        {
            return TotalValueComparer.Instance.Compare(left, right) > 0;
        }

        public static bool operator >=(CoinValue left, CoinValue right)
        {
            return TotalValueComparer.Instance.Compare(left, right) >= 0;
        }
    }
}
