using System.Collections.Generic;

namespace RpgLib
{
    public partial struct CoinValue
    {
        /// <summary>
        /// Comparer that compares CoinValue instances based only on their total value in copper pieces.
        /// Two CoinValue instances are considered equal if they have the same total value, regardless of coin type.
        /// This matches the behavior of the relational operators (&lt;, &lt;=, &gt;, &gt;=).
        /// </summary>
        public sealed class TotalValueComparer : IEqualityComparer<CoinValue>, IComparer<CoinValue>
        {
            /// <summary>
            /// Gets the singleton instance of the ValueComparer.
            /// </summary>
            public static readonly TotalValueComparer Instance = new TotalValueComparer();
            
            private TotalValueComparer()
            {
            }

            /// <summary>
            /// Compares two CoinValue instances based on their total value in copper pieces.
            /// </summary>
            /// <param name="x">The first CoinValue to compare.</param>
            /// <param name="y">The second CoinValue to compare.</param>
            /// <returns>
            /// Less than zero if x has less total value than y,
            /// zero if x and y have equal total value,
            /// greater than zero if x has more total value than y.
            /// </returns>
            public int Compare(CoinValue x, CoinValue y)
            {
                return x.GetTotalValueInCP().CompareTo(y.GetTotalValueInCP());
            }

            /// <summary>
            /// Determines whether two CoinValue instances have the same total value in copper pieces.
            /// </summary>
            /// <param name="x">The first CoinValue to compare.</param>
            /// <param name="y">The second CoinValue to compare.</param>
            /// <returns>True if x and y have the same total value; otherwise, false.</returns>
            public bool Equals(CoinValue x, CoinValue y)
            {
                // Direct field access since we're a nested class
                return x.GetTotalValueInCP() == y.GetTotalValueInCP();
            }

            /// <summary>
            /// Returns a hash code for the specified CoinValue based on its total value in copper pieces.
            /// </summary>
            /// <param name="obj">The CoinValue for which to get a hash code.</param>
            /// <returns>A hash code for the specified CoinValue.</returns>
            public int GetHashCode(CoinValue obj)
            {
                return obj.GetTotalValueInCP().GetHashCode();
            }
        }
    }
}
