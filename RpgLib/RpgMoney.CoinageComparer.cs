using System.Collections.Generic;

namespace RpgLib
{
    public partial struct RpgMoney
    {
        /// <summary>
        /// Comparer that compares RpgMoney instances based on exact coin composition.
        /// Two RpgMoney instances are equal only if they have the same number of each coin type.
        /// Ordering is determined by comparing coin counts from highest to lowest denomination (PP, GP, SP, CP).
        /// </summary>
        public sealed class CoinageComparer : IEqualityComparer<RpgMoney>, IComparer<RpgMoney>
        {
            /// <summary>
            /// Gets the singleton instance of the CoinageComparer.
            /// </summary>
            public static readonly CoinageComparer Instance = new CoinageComparer();
            
            private CoinageComparer()
            {
            }

            /// <summary>
            /// Compares two RpgMoney instances based on exact coin composition.
            /// Comparison is done from highest to lowest denomination (PP, GP, SP, CP).
            /// </summary>
            /// <param name="x">The first RpgMoney to compare.</param>
            /// <param name="y">The second RpgMoney to compare.</param>
            /// <returns>
            /// Less than zero if x has fewer coins than y (considering denomination order),
            /// zero if x and y have identical coin composition,
            /// greater than zero if x has more coins than y (considering denomination order).
            /// </returns>
            public int Compare(RpgMoney x, RpgMoney y)
            {
                // Compare from highest to lowest denomination
                // Direct field access since we're a nested class
                if (x._pp != y._pp)
                {
                    return x._pp.CompareTo(y._pp);
                }

                if (x._gp != y._gp)
                {
                    return x._gp.CompareTo(y._gp);
                }

                if (x._sp != y._sp)
                {
                    return x._sp.CompareTo(y._sp);
                }

                return x._cp.CompareTo(y._cp);
            }

            /// <summary>
            /// Determines whether two RpgMoney instances have identical coin composition.
            /// </summary>
            /// <param name="x">The first RpgMoney to compare.</param>
            /// <param name="y">The second RpgMoney to compare.</param>
            /// <returns>True if x and y have the same number of each coin type; otherwise, false.</returns>
            public bool Equals(RpgMoney x, RpgMoney y)
            {
                // Direct field access since we're a nested class
                return x._pp == y._pp &&
                       x._gp == y._gp &&
                       x._sp == y._sp &&
                       x._cp == y._cp;
            }

            /// <summary>
            /// Returns a hash code for the specified RpgMoney based on its exact coin composition.
            /// </summary>
            /// <param name="obj">The RpgMoney for which to get a hash code.</param>
            /// <returns>A hash code for the specified RpgMoney.</returns>
            public int GetHashCode(RpgMoney obj)
            {
                // Direct field access since we're a nested class
                // Hash code based on exact coin composition
                int hashCode = -1646832991;

                hashCode = hashCode * -1521134295 + obj._pp.GetHashCode();
                hashCode = hashCode * -1521134295 + obj._gp.GetHashCode();
                hashCode = hashCode * -1521134295 + obj._sp.GetHashCode();
                hashCode = hashCode * -1521134295 + obj._cp.GetHashCode();

                return hashCode;
            }
        }
    }
}
