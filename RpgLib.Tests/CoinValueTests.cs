using RpgLib;
using Xunit;

namespace RpgLIb.Tests
{
    public class CoinValueTests
    {
        [Theory]
        [InlineData(CoinType.PP, 10)]
        [InlineData(CoinType.GP, 50)]
        [InlineData(CoinType.SP, 100)]
        [InlineData(CoinType.CP, 250)]
        [InlineData(CoinType.PP, 0)]
        public void Constructor_ValidValues_CreatesInstance(CoinType coinType, int value)
        {
            var coin = new CoinValue(coinType, value);

            Assert.Equal(coinType, coin.CoinType);
            Assert.Equal(value, coin.Value);
        }

        [Theory]
        [InlineData(CoinType.PP, -1)]
        [InlineData(CoinType.GP, -100)]
        [InlineData(CoinType.SP, -50)]
        [InlineData(CoinType.CP, -1)]
        public void Constructor_NegativeValue_ThrowsArgumentOutOfRangeException(CoinType coinType, int value)
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new CoinValue(coinType, value));
        }

        [Theory]
        [InlineData(CoinType.PP, 1000)]
        [InlineData(CoinType.GP, 100)]
        [InlineData(CoinType.SP, 10)]
        [InlineData(CoinType.CP, 1)]
        public void GetTotalValueInCP_ReturnsCorrectConversion(CoinType coinType, int expectedCP)
        {
            var coin = new CoinValue(coinType, 1);

            Assert.Equal(expectedCP, coin.GetTotalValueInCP());
        }

        [Fact]
        public void ToString_DefaultFormat_ReturnsAbbreviated()
        {
            var coin = new CoinValue(CoinType.GP, 50);

            string result = coin.ToString();

            Assert.Equal("50 gp", result);
        }

        [Theory]
        [InlineData("G")]
        [InlineData("g")]
        [InlineData("A")]
        [InlineData("a")]
        [InlineData(null)]
        [InlineData("")]
        public void ToString_GeneralOrAbbreviatedFormat_ReturnsAbbreviated(string format)
        {
            var coin = new CoinValue(CoinType.GP, 100);

            string result = coin.ToString(format);

            Assert.Equal("100 gp", result);
        }

        [Theory]
        [InlineData("F")]
        [InlineData("f")]
        public void ToString_FullFormat_ReturnsFullName(string format)
        {
            var coin = new CoinValue(CoinType.PP, 5);

            string result = coin.ToString(format);

            Assert.Equal("5 platinum", result);
        }

        [Theory]
        [InlineData("L")]
        [InlineData("l")]
        public void ToString_LongFormat_ReturnsFullNameWithPieces(string format)
        {
            var coin = new CoinValue(CoinType.SP, 10);

            string result = coin.ToString(format);

            Assert.Equal("10 silver pieces", result);
        }

        [Fact]
        public void ToString_LongFormat_SingleCoin_UsesSingularPiece()
        {
            var coin = new CoinValue(CoinType.GP, 1);

            string result = coin.ToString("L");

            Assert.Equal("1 gold piece", result);
        }

        [Theory]
        [InlineData("C")]
        [InlineData("c")]
        public void ToString_CompactFormat_ReturnsAbbreviatedWithoutSpace(string format)
        {
            var coin = new CoinValue(CoinType.CP, 250);

            string result = coin.ToString(format);

            Assert.Equal("250cp", result);
        }

        [Theory]
        [InlineData("S")]
        [InlineData("s")]
        public void ToString_SymbolsFormat_ReturnsChemicalSymbol(string format)
        {
            var coin = new CoinValue(CoinType.PP, 5);

            string result = coin.ToString(format);

            Assert.Equal("5 Pt", result);
        }

        [Fact]
        public void ToString_AllCoinTypes_AbbreviatedFormat()
        {
            Assert.Equal("10 pp", new CoinValue(CoinType.PP, 10).ToString());
            Assert.Equal("20 gp", new CoinValue(CoinType.GP, 20).ToString());
            Assert.Equal("30 sp", new CoinValue(CoinType.SP, 30).ToString());
            Assert.Equal("40 cp", new CoinValue(CoinType.CP, 40).ToString());
        }

        [Fact]
        public void ToString_AllCoinTypes_FullFormat()
        {
            Assert.Equal("10 platinum", new CoinValue(CoinType.PP, 10).ToString("F"));
            Assert.Equal("20 gold", new CoinValue(CoinType.GP, 20).ToString("F"));
            Assert.Equal("30 silver", new CoinValue(CoinType.SP, 30).ToString("F"));
            Assert.Equal("40 copper", new CoinValue(CoinType.CP, 40).ToString("F"));
        }

        [Fact]
        public void ToString_AllCoinTypes_SymbolsFormat()
        {
            Assert.Equal("10 Pt", new CoinValue(CoinType.PP, 10).ToString("S"));
            Assert.Equal("20 Au", new CoinValue(CoinType.GP, 20).ToString("S"));
            Assert.Equal("30 Ag", new CoinValue(CoinType.SP, 30).ToString("S"));
            Assert.Equal("40 Cu", new CoinValue(CoinType.CP, 40).ToString("S"));
        }

        [Fact]
        public void ToString_WithCulture_FormatsNumbersAccordingToCulture()
        {
            var coin = new CoinValue(CoinType.GP, 1000);
            var germanCulture = new System.Globalization.CultureInfo("de-DE");

            string result = coin.ToString("G", germanCulture);

            Assert.Equal("1.000 gp", result);
        }

        [Theory]
        [InlineData("X")]
        [InlineData("Z")]
        [InlineData("Invalid")]
        public void ToString_InvalidFormat_ThrowsFormatException(string format)
        {
            var coin = new CoinValue(CoinType.GP, 50);

            Assert.Throws<System.FormatException>(() => coin.ToString(format));
        }

        [Fact]
        public void Equals_SameCoinTypeAndValue_ReturnsTrue()
        {
            var coin1 = new CoinValue(CoinType.GP, 50);
            var coin2 = new CoinValue(CoinType.GP, 50);

            Assert.True(coin1.Equals(coin2));
            Assert.True(coin1.Equals((object)coin2));
            Assert.True(coin1 == coin2);
            Assert.False(coin1 != coin2);
        }

        [Fact]
        public void Equals_DifferentValue_ReturnsFalse()
        {
            var coin1 = new CoinValue(CoinType.GP, 50);
            var coin2 = new CoinValue(CoinType.GP, 100);

            Assert.False(coin1.Equals(coin2));
            Assert.False(coin1 == coin2);
            Assert.True(coin1 != coin2);
        }

        [Fact]
        public void Equals_DifferentCoinType_ReturnsFalse()
        {
            var coin1 = new CoinValue(CoinType.GP, 50);
            var coin2 = new CoinValue(CoinType.PP, 50);

            Assert.False(coin1.Equals(coin2));
        }

        [Fact]
        public void Equals_EqualValueDifferentCoinType_ReturnsFalse()
        {
            // Both worth 1000 CP, but different coin types
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1 PP = 1000 CP
            var coin2 = new CoinValue(CoinType.CP, 1000);  // 1000 CP

            Assert.False(coin1.Equals(coin2));
            Assert.False(coin1 == coin2);
        }

        [Fact]
        public void GetHashCode_SameValues_ReturnsSameHash()
        {
            var coin1 = new CoinValue(CoinType.GP, 50);
            var coin2 = new CoinValue(CoinType.GP, 50);

            Assert.Equal(coin1.GetHashCode(), coin2.GetHashCode());
        }

        [Fact]
        public void CompareTo_ComparesByTotalValue()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);  // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 5);  // 500 CP
            var coin3 = new CoinValue(CoinType.SP, 50); // 500 CP
            var coin4 = new CoinValue(CoinType.CP, 100); // 100 CP

            Assert.True(coin1.CompareTo(coin2) > 0);  // 1000 > 500
            Assert.True(coin2.CompareTo(coin4) > 0);  // 500 > 100
            // coin2 (GP) and coin3 (SP) both have 500 CP, but GP > SP so coin2 > coin3
            Assert.True(coin2.CompareTo(coin3) > 0);  // GP > SP (tiebreaker)
            Assert.True(coin4.CompareTo(coin1) < 0);  // 100 < 1000
        }

        [Fact]
        public void CompareTo_EqualValueDifferentType_UsesTypeAsTiebreaker()
        {
            // FIXED: CompareTo now uses coin type as tiebreaker
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1 PP = 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 10);    // 10 GP = 1000 CP  
            var coin3 = new CoinValue(CoinType.SP, 100);   // 100 SP = 1000 CP
            var coin4 = new CoinValue(CoinType.CP, 1000);  // 1000 CP

            // CompareTo now uses type as tiebreaker: PP > GP > SP > CP
            Assert.True(coin1.CompareTo(coin2) > 0);  // PP > GP
            Assert.True(coin2.CompareTo(coin3) > 0);  // GP > SP
            Assert.True(coin3.CompareTo(coin4) > 0);  // SP > CP
            Assert.True(coin4.CompareTo(coin1) < 0);  // CP < PP

            // Equals still correctly returns false
            Assert.False(coin1.Equals(coin2));
            Assert.False(coin1.Equals(coin3));
            Assert.False(coin1.Equals(coin4));
        }

        [Fact]
        public void CompareTo_Sorting_StableForEqualValues()
        {
            // All worth 1000 CP but different coin types
            var coins = new[]
            {
                new CoinValue(CoinType.SP, 100),   // 1000 CP
                new CoinValue(CoinType.PP, 1),     // 1000 CP
                new CoinValue(CoinType.GP, 10),    // 1000 CP
                new CoinValue(CoinType.CP, 1000),  // 1000 CP
            };

            System.Array.Sort(coins);

            // After sorting, stable order by coin type: CP < SP < GP < PP
            Assert.Equal(1000, coins[0].GetTotalValueInCP());
            Assert.Equal(1000, coins[1].GetTotalValueInCP());
            Assert.Equal(1000, coins[2].GetTotalValueInCP());
            Assert.Equal(1000, coins[3].GetTotalValueInCP());

            // Verify stable sort order
            Assert.Equal(CoinType.CP, coins[0].CoinType);  // 1000 CP
            Assert.Equal(CoinType.SP, coins[1].CoinType);  // 100 SP
            Assert.Equal(CoinType.GP, coins[2].CoinType);  // 10 GP
            Assert.Equal(CoinType.PP, coins[3].CoinType);  // 1 PP
        }

        [Fact]
        public void ComparisonOperators_WorkCorrectly()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);  // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 5);  // 500 CP
            var coin3 = new CoinValue(CoinType.SP, 50); // 500 CP

            Assert.True(coin1 > coin2);
            Assert.True(coin1 >= coin2);
            Assert.False(coin1 < coin2);
            Assert.False(coin1 <= coin2);

            // coin2 (GP) and coin3 (SP) both have 500 CP - they are equal in value
            Assert.False(coin2 > coin3);   // Equal value, not greater
            Assert.True(coin2 >= coin3);   // Equal value
            Assert.True(coin2 <= coin3);   // Equal value
            Assert.False(coin2 < coin3);   // Equal value, not less
        }

        [Fact]
        public void ComparisonOperators_EqualValue_DifferentCoinType()
        {
            // All equal 1000 CP but different coin types
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1 PP = 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 10);    // 10 GP = 1000 CP
            var coin3 = new CoinValue(CoinType.SP, 100);   // 100 SP = 1000 CP
            var coin4 = new CoinValue(CoinType.CP, 1000);  // 1000 CP

            // All have equal value, so relational operators should reflect that
            Assert.False(coin1 > coin2);   // Equal value
            Assert.True(coin1 >= coin2);   // Equal value
            Assert.True(coin1 <= coin2);   // Equal value
            Assert.False(coin1 < coin2);   // Equal value

            Assert.False(coin2 > coin3);   // Equal value
            Assert.True(coin2 >= coin3);   // Equal value
            Assert.True(coin2 <= coin3);   // Equal value
            Assert.False(coin2 < coin3);   // Equal value

            Assert.False(coin3 > coin4);   // Equal value
            Assert.True(coin3 >= coin4);   // Equal value
            Assert.True(coin3 <= coin4);   // Equal value
            Assert.False(coin3 < coin4);   // Equal value

            // But they are NOT equal (Equals checks both type and value)
            Assert.False(coin1.Equals(coin2));
            Assert.False(coin1 == coin2);
        }

        [Fact]
        public void AdditionOperator_AddsCorrectAmount()
        {
            var coin = new CoinValue(CoinType.GP, 10);

            var result = coin + 5;

            Assert.Equal(CoinType.GP, result.CoinType);
            Assert.Equal(15, result.Value);
        }

        [Fact]
        public void AdditionOperator_WithZero_ReturnsOriginal()
        {
            var coin = new CoinValue(CoinType.PP, 42);

            var result = coin + 0;

            Assert.Equal(CoinType.PP, result.CoinType);
            Assert.Equal(42, result.Value);
        }

        [Theory]
        [InlineData(CoinType.PP, 5, 3, 8)]
        [InlineData(CoinType.GP, 10, 20, 30)]
        [InlineData(CoinType.SP, 100, 50, 150)]
        [InlineData(CoinType.CP, 0, 10, 10)]
        public void AdditionOperator_VariousCoinTypes_AddsCorrectly(CoinType coinType, int initial, int toAdd, int expected)
        {
            var coin = new CoinValue(coinType, initial);

            var result = coin + toAdd;

            Assert.Equal(coinType, result.CoinType);
            Assert.Equal(expected, result.Value);
        }

        [Fact]
        public void AdditionOperator_NegativeAmount_ThrowsArgumentOutOfRangeException()
        {
            var coin = new CoinValue(CoinType.GP, 10);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => coin + (-15));
        }

        [Fact]
        public void SubtractionOperator_SubtractsCorrectAmount()
        {
            var coin = new CoinValue(CoinType.GP, 10);

            var result = coin - 3;

            Assert.Equal(CoinType.GP, result.CoinType);
            Assert.Equal(7, result.Value);
        }

        [Fact]
        public void SubtractionOperator_WithZero_ReturnsOriginal()
        {
            var coin = new CoinValue(CoinType.SP, 25);

            var result = coin - 0;

            Assert.Equal(CoinType.SP, result.CoinType);
            Assert.Equal(25, result.Value);
        }

        [Theory]
        [InlineData(CoinType.PP, 10, 3, 7)]
        [InlineData(CoinType.GP, 50, 20, 30)]
        [InlineData(CoinType.SP, 100, 99, 1)]
        [InlineData(CoinType.CP, 10, 10, 0)]
        public void SubtractionOperator_VariousCoinTypes_SubtractsCorrectly(CoinType coinType, int initial, int toSubtract, int expected)
        {
            var coin = new CoinValue(coinType, initial);

            var result = coin - toSubtract;

            Assert.Equal(coinType, result.CoinType);
            Assert.Equal(expected, result.Value);
        }

        [Fact]
        public void SubtractionOperator_ResultNegative_ThrowsArgumentOutOfRangeException()
        {
            var coin = new CoinValue(CoinType.GP, 10);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => coin - 15);
        }

        [Fact]
        public void SubtractionOperator_ExactAmount_ReturnsZero()
        {
            var coin = new CoinValue(CoinType.PP, 42);

            var result = coin - 42;

            Assert.Equal(CoinType.PP, result.CoinType);
            Assert.Equal(0, result.Value);
            Assert.True(result.IsZero);
        }

        [Fact]
        public void ArithmeticOperators_CanBeChained()
        {
            var coin = new CoinValue(CoinType.GP, 10);

            var result = coin + 5 - 3 + 2;

            Assert.Equal(CoinType.GP, result.CoinType);
            Assert.Equal(14, result.Value);
        }

        [Fact]
        public void ArithmeticOperators_WithFactoryMethods()
        {
            var result1 = CoinValue.PP(10) + 5;
            var result2 = CoinValue.GP(20) - 3;
            var result3 = CoinValue.SP(100) + 50 - 25;

            Assert.Equal(15, result1.Value);
            Assert.Equal(CoinType.PP, result1.CoinType);

            Assert.Equal(17, result2.Value);
            Assert.Equal(CoinType.GP, result2.CoinType);

            Assert.Equal(125, result3.Value);
            Assert.Equal(CoinType.SP, result3.CoinType);
        }

        [Fact]
        public void TotalValueComparer_EqualTotalValue_ReturnsZero()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 10);    // 1000 CP

            Assert.Equal(0, CoinValue.TotalValueComparer.Instance.Compare(coin1, coin2));
        }

        [Fact]
        public void TotalValueComparer_DifferentValues_ComparesCorrectly()
        {
            var coin1 = new CoinValue(CoinType.GP, 5);  // 500 CP
            var coin2 = new CoinValue(CoinType.PP, 1);  // 1000 CP

            Assert.True(CoinValue.TotalValueComparer.Instance.Compare(coin1, coin2) < 0);
            Assert.True(CoinValue.TotalValueComparer.Instance.Compare(coin2, coin1) > 0);
        }

        [Fact]
        public void TotalValueComparer_Equals_EqualValue_ReturnsTrue()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 10);    // 1000 CP

            Assert.True(CoinValue.TotalValueComparer.Instance.Equals(coin1, coin2));
        }

        [Fact]
        public void TotalValueComparer_Equals_DifferentValue_ReturnsFalse()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);  // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 5);  // 500 CP

            Assert.False(CoinValue.TotalValueComparer.Instance.Equals(coin1, coin2));
        }

        [Fact]
        public void TotalValueComparer_GetHashCode_EqualValues_ReturnsSameHash()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 10);    // 1000 CP

            Assert.Equal(
                CoinValue.TotalValueComparer.Instance.GetHashCode(coin1),
                CoinValue.TotalValueComparer.Instance.GetHashCode(coin2)
            );
        }

        [Fact]
        public void TotalValueComparer_Instance_IsSingleton()
        {
            var instance1 = CoinValue.TotalValueComparer.Instance;
            var instance2 = CoinValue.TotalValueComparer.Instance;

            Assert.Same(instance1, instance2);
        }

        [Fact]
        public void CoinageComparer_SameTypeAndValue_ReturnsZero()
        {
            var coin1 = new CoinValue(CoinType.GP, 50);
            var coin2 = new CoinValue(CoinType.GP, 50);

            Assert.Equal(0, CoinValue.CoinageComparer.Instance.Compare(coin1, coin2));
        }

        [Fact]
        public void CoinageComparer_EqualValue_DifferentType_UsesTypeTiebreaker()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 10);    // 1000 CP

            // PP > GP (tiebreaker)
            Assert.True(CoinValue.CoinageComparer.Instance.Compare(coin1, coin2) > 0);
            Assert.True(CoinValue.CoinageComparer.Instance.Compare(coin2, coin1) < 0);
        }

        [Fact]
        public void CoinageComparer_DifferentValues_ComparesByValue()
        {
            var coin1 = new CoinValue(CoinType.GP, 5);  // 500 CP
            var coin2 = new CoinValue(CoinType.PP, 1);  // 1000 CP

            Assert.True(CoinValue.CoinageComparer.Instance.Compare(coin1, coin2) < 0);
            Assert.True(CoinValue.CoinageComparer.Instance.Compare(coin2, coin1) > 0);
        }

        [Fact]
        public void CoinageComparer_Equals_SameTypeAndValue_ReturnsTrue()
        {
            var coin1 = new CoinValue(CoinType.GP, 50);
            var coin2 = new CoinValue(CoinType.GP, 50);

            Assert.True(CoinValue.CoinageComparer.Instance.Equals(coin1, coin2));
        }

        [Fact]
        public void CoinageComparer_Equals_DifferentType_ReturnsFalse()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);     // 1000 CP
            var coin2 = new CoinValue(CoinType.GP, 10);    // 1000 CP

            Assert.False(CoinValue.CoinageComparer.Instance.Equals(coin1, coin2));
        }

        [Fact]
        public void CoinageComparer_GetHashCode_SameTypeAndValue_ReturnsSameHash()
        {
            var coin1 = new CoinValue(CoinType.GP, 50);
            var coin2 = new CoinValue(CoinType.GP, 50);

            Assert.Equal(
                CoinValue.CoinageComparer.Instance.GetHashCode(coin1),
                CoinValue.CoinageComparer.Instance.GetHashCode(coin2)
            );
        }

        [Fact]
        public void CoinageComparer_GetHashCode_DifferentType_ReturnsDifferentHash()
        {
            var coin1 = new CoinValue(CoinType.PP, 1);
            var coin2 = new CoinValue(CoinType.GP, 10);

            Assert.NotEqual(
                CoinValue.CoinageComparer.Instance.GetHashCode(coin1),
                CoinValue.CoinageComparer.Instance.GetHashCode(coin2)
            );
        }

        [Fact]
        public void CoinageComparer_Instance_IsSingleton()
        {
            var instance1 = CoinValue.CoinageComparer.Instance;
            var instance2 = CoinValue.CoinageComparer.Instance;

            Assert.Same(instance1, instance2);
        }

        [Fact]
        public void CoinageComparer_Sorting_OrdersByCoinComposition()
        {
            var coins = new[]
            {
                CoinValue.SP(100),   // 100 SP
                CoinValue.CP(1000),  // 1000 CP
                CoinValue.PP(1),     // 1 PP
                CoinValue.GP(10),    // 10 GP
            };

            System.Array.Sort(coins, CoinValue.CoinageComparer.Instance);

            // Should be ordered by coin composition: CP < SP < GP < PP
            Assert.Equal(1000, coins[0].Value);  // 1000 CP first
            Assert.Equal(100, coins[1].Value);   // 100 SP second
            Assert.Equal(10, coins[2].Value);    // 10 GP third
            Assert.Equal(1, coins[3].Value);     // 1 PP last
        }
    }
}
