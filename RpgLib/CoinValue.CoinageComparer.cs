using System.Collections.Generic;

namespace RpgLib
{
    public partial struct CoinValue
    {
        /// <summary>
        /// Comparer that compares CoinValue instances based on both their total value and coin type.
        /// Two CoinValue instances are equal only if they have the same coin type and value.
        /// This matches the behavior of the Equals method and CompareTo for sorting stability.
        /// </summary>
        public sealed class CoinageComparer : IEqualityComparer<CoinValue>, IComparer<CoinValue>
        {
            /// <summary>
            /// Gets the singleton instance of the CoinageComparer.
            /// </summary>
            public static readonly CoinageComparer Instance = new CoinageComparer();
            
            private CoinageComparer()
            {
            }

            /// <summary>
            /// Compares two CoinValue instances based on their total value in copper pieces,
            /// using coin type as a tiebreaker for equal values.
            /// Order: CP &lt; SP &lt; GP &lt; PP (lowest to highest denomination).
            /// </summary>
            /// <param name="x">The first CoinValue to compare.</param>
            /// <param name="y">The second CoinValue to compare.</param>
            /// <returns>
            /// Less than zero if x is less than y,
            /// zero if x and y are equal in both value and type,
            /// greater than zero if x is greater than y.
            /// </returns>
            public int Compare(CoinValue x, CoinValue y)
            {
                if (x._coinType != y._coinType)
                {
                    return x._coinType.CompareTo(y._coinType);
                }

                return x._value.CompareTo(y._value);
            }

            /// <summary>
            /// Determines whether two CoinValue instances have the same coin type and value.
            /// </summary>
            /// <param name="x">The first CoinValue to compare.</param>
            /// <param name="y">The second CoinValue to compare.</param>
            /// <returns>True if x and y have the same coin type and value; otherwise, false.</returns>
            public bool Equals(CoinValue x, CoinValue y)
            {
                return x._coinType == y._coinType &&
                       x._value == y._value;
            }

            /// <summary>
            /// Returns a hash code for the specified CoinValue based on both its coin type and value.
            /// </summary>
            /// <param name="obj">The CoinValue for which to get a hash code.</param>
            /// <returns>A hash code for the specified CoinValue.</returns>
            public int GetHashCode(CoinValue obj)
            {
                int hashCode = -846833745;

                hashCode = hashCode * -1521134295 + obj._coinType.GetHashCode();
                hashCode = hashCode * -1521134295 + obj._value.GetHashCode();

                return hashCode;
            }
        }
    }
}
