using System.Collections.Generic;

namespace RpgLib
{
    public partial struct RpgMoney
    {
        public sealed class TotalValueComparer : IEqualityComparer<RpgMoney>, IComparer<RpgMoney>
        {
            public static readonly TotalValueComparer Instance = new TotalValueComparer();
            
            private TotalValueComparer()
            {
            }

            public int Compare(RpgMoney x, RpgMoney y)
            {
                return x.GetTotalValueInCP().CompareTo(y.GetTotalValueInCP());
            }

            public bool Equals(RpgMoney x, RpgMoney y)
            {
                return x.GetTotalValueInCP() == y.GetTotalValueInCP();
            }

            public int GetHashCode(RpgMoney obj)
            {
                return obj.GetTotalValueInCP().GetHashCode();
            }
        }
    }
}
