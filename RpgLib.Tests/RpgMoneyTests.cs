using RpgLib;
using Xunit;

namespace RpgLIb.Tests
{
    public class RpgMoneyTests
    {
        [Theory]
        [InlineData("50 PP, 12 GP", 50, 12, 0, 0)]
        [InlineData("32 silver", 0, 0, 32, 0)]
        [InlineData("10 platinum and 5000 copper pieces", 10, 0, 0, 5000)]
        [InlineData("5 PP, 10 GP, 15 SP, 20 CP", 5, 10, 15, 20)]
        [InlineData("5 platinum, 10 GP and 20 silver", 5, 10, 20, 0)]
        [InlineData("100 gold", 0, 100, 0, 0)]
        [InlineData("250 copper", 0, 0, 0, 250)]
        [InlineData("50 gold pieces", 0, 50, 0, 0)]
        [InlineData("1 gold piece", 0, 1, 0, 0)]
        [InlineData("1 silver piece", 0, 0, 1, 0)]
        [InlineData("  50  PP  ,  12  GP  ", 50, 12, 0, 0)]
        [InlineData("50 PP; 12 GP", 50, 12, 0, 0)]
        [InlineData("42 GP", 0, 42, 0, 0)]
        [InlineData("0 GP", 0, 0, 0, 0)]
        [InlineData("999999 PP, 888888 GP, 777777 SP, 666666 CP", 999999, 888888, 777777, 666666)]
        [InlineData("10 PP and 20 GP, 30 SP", 10, 20, 30, 0)]
        [InlineData("50 GP, 5 SP, and 1000 CP", 0, 50, 5, 1000)]
        [InlineData("100 PP, 200 GP, 300 SP, and 400 CP", 100, 200, 300, 400)]
        [InlineData("25 platinum, 75 gold, and 150 silver", 25, 75, 150, 0)]
        [InlineData("50 pt, 100 au", 50, 100, 0, 0)]
        [InlineData("75 ag, 200 cu", 0, 0, 75, 200)]
        [InlineData("10 pt., 20 au., 30 ag., 40 cu.", 10, 20, 30, 40)]
        [InlineData("100 plat, 50 gold", 100, 50, 0, 0)]
        [InlineData("25 plat.", 25, 0, 0, 0)]
        [InlineData("5 Pt, 10 Au, 15 Ag, 20 Cu", 5, 10, 15, 20)]
        [InlineData("100 p, 200 g, 300 s, 400 c", 100, 200, 300, 400)]
        [InlineData("50 P, 75 G", 50, 75, 0, 0)]
        [InlineData("10 p., 20 g., 30 s., 40 c.", 10, 20, 30, 40)]
        [InlineData("5 P and 10 G", 5, 10, 0, 0)]
        [InlineData("1,000 GP", 0, 1000, 0, 0)]
        [InlineData("10,000 platinum", 10000, 0, 0, 0)]
        [InlineData("1,234,567 gold pieces", 0, 1234567, 0, 0)]
        [InlineData("5,000 PP, 10,000 GP, 15,000 SP, 20,000 CP", 5000, 10000, 15000, 20000)]
        [InlineData("999,999 PP and 888,888 GP", 999999, 888888, 0, 0)]
        [InlineData("1,000,000 copper", 0, 0, 0, 1000000)]
        [InlineData("5pp", 5, 0, 0, 0)]
        [InlineData("10gp", 0, 10, 0, 0)]
        [InlineData("50pp,25gp", 50, 25, 0, 0)]
        [InlineData("100platinum", 100, 0, 0, 0)]
        [InlineData("5pp;10gp", 5, 10, 0, 0)]
        [InlineData("20pp and 30gp", 20, 30, 0, 0)]
        [InlineData("5 PP   ", 5, 0, 0, 0)]
        [InlineData("10 GP\t\t", 0, 10, 0, 0)]
        [InlineData("50 gold  \t  ", 0, 50, 0, 0)]
        [InlineData("5 PP, 10 GP   ", 5, 10, 0, 0)]
        public void TryParse_ValidFormats_ReturnsExpectedValues(string input, int expectedPP, int expectedGP, int expectedSP, int expectedCP)
        {
            RpgMoney result;
            bool success = RpgMoney.TryParse(input, out result);

            Assert.True(success);
            Assert.Equal(expectedPP, result.PP.Value);
            Assert.Equal(expectedGP, result.GP.Value);
            Assert.Equal(expectedSP, result.SP.Value);
            Assert.Equal(expectedCP, result.CP.Value);
        }

        [Theory]
        [InlineData("50 PP; 12 GP", 50, 12, 0, 0)]
        [InlineData("5 PP; 10 GP; 15 SP; 20 CP", 5, 10, 15, 20)]
        [InlineData("100 platinum; 50 gold; 25 silver; 10 copper", 100, 50, 25, 10)]
        [InlineData("  25  PP  ;  75  GP  ", 25, 75, 0, 0)]
        [InlineData("30 PP; 40 GP and 50 SP", 30, 40, 50, 0)]
        [InlineData("10 PP, 20 GP; 30 SP", 10, 20, 30, 0)]
        public void TryParse_SemicolonSeparator_ReturnsExpectedValues(string input, int expectedPP, int expectedGP, int expectedSP, int expectedCP)
        {
            RpgMoney result;
            bool success = RpgMoney.TryParse(input, out result);

            Assert.True(success);
            Assert.Equal(expectedPP, result.PP.Value);
            Assert.Equal(expectedGP, result.GP.Value);
            Assert.Equal(expectedSP, result.SP.Value);
            Assert.Equal(expectedCP, result.CP.Value);
        }

        [Theory]
        [InlineData("50 PP, 12 PP")]
        [InlineData("50 PP, 12 platinum")]
        public void TryParse_DuplicateCoinTypes_ReturnsFalse(string input)
        {
            RpgMoney result;
            bool success = RpgMoney.TryParse(input, out result);

            Assert.False(success);
        }

        [Theory]
        [InlineData("-50 PP")]
        [InlineData("50 PP, -12 GP")]
        public void TryParse_NegativeValues_ReturnsFalse(string input)
        {
            RpgMoney result;
            bool success = RpgMoney.TryParse(input, out result);

            Assert.False(success);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("   ")]
        public void TryParse_EmptyOrWhitespaceStrings_ReturnsFalse(string input)
        {
            RpgMoney result;
            bool success = RpgMoney.TryParse(input, out result);

            Assert.False(success);
        }

        [Theory]
        [InlineData("50 XP")]
        [InlineData("PP")]
        [InlineData("50")]
        [InlineData("fifty gold")]
        [InlineData("50 GP, invalid")]
        [InlineData("100 pieces")]
        [InlineData("50 piece")]
        [InlineData("15 gold; 200 pieces")]
        [InlineData("50PP2GP5AG")]
        [InlineData("100p200g")]
        [InlineData("1platinum2gold3silver4copper")]
        [InlineData("50,GP")]
        [InlineData("100;PP")]
        [InlineData("25,gold")]
        [InlineData("75;silver")]
        [InlineData("5,platinum,10,gold")]
        [InlineData("50, GP")]
        [InlineData("100 ,PP")]
        [InlineData("25 , gold")]
        [InlineData("1, gold")]
        [InlineData("10, PP")]
        [InlineData("50 gold piecex")]
        [InlineData("100 silver piecez")]
        [InlineData("25 copper pieceabc")]
        [InlineData("5pp5gp")]
        [InlineData("10gp20sp")]
        [InlineData("5PP10GP")]
        [InlineData("100platinum50gold")]
        [InlineData("5,pp")]
        [InlineData("10;gp")]
        [InlineData("5, pp")]
        [InlineData("10 ;gp")]
        [InlineData("5 PP,")]
        [InlineData("10 GP;")]
        [InlineData("50 gold,")]
        [InlineData("100 platinum;")]
        [InlineData("5 PP and")]
        [InlineData("10 GP, 20 SP and")]
        [InlineData("50 gold and ")]
        public void TryParse_InvalidFormats_ReturnsFalse(string input)
        {
            RpgMoney result;
            bool success = RpgMoney.TryParse(input, out result);

            Assert.False(success);
        }

        [Fact]
        public void TryParse_ResultIsDefaultOnFailure()
        {
            RpgMoney result;
            bool success = RpgMoney.TryParse("invalid", out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void TryParse_WithGermanCulture_UsesDotAsGroupSeparator()
        {
            // German uses dot as group separator
            var germanCulture = new System.Globalization.CultureInfo("de-DE");
            RpgMoney result;
            bool success = RpgMoney.TryParse("1.000 GP", germanCulture, out result);

            Assert.True(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(1000, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void TryParse_WithInvariantCulture_UsesCommaAsGroupSeparator()
        {
            var invariantCulture = System.Globalization.CultureInfo.InvariantCulture;
            RpgMoney result;
            bool success = RpgMoney.TryParse("1,000 GP", invariantCulture, out result);

            Assert.True(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(1000, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void TryParse_WithUSCulture_UsesCommaAsGroupSeparator()
        {
            var usCulture = new System.Globalization.CultureInfo("en-US");
            RpgMoney result;
            bool success = RpgMoney.TryParse("1,234,567 GP", usCulture, out result);

            Assert.True(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(1234567, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void Constructor_ValidValues_CreatesInstance()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.Equal(10, money.PP.Value);
            Assert.Equal(20, money.GP.Value);
            Assert.Equal(30, money.SP.Value);
            Assert.Equal(40, money.CP.Value);
        }

        [Fact]
        public void Constructor_AllZeros_CreatesInstance()
        {
            var money = new RpgMoney(0, 0, 0, 0);

            Assert.Equal(0, money.PP.Value);
            Assert.Equal(0, money.GP.Value);
            Assert.Equal(0, money.SP.Value);
            Assert.Equal(0, money.CP.Value);
        }

        [Theory]
        [InlineData(-1, 0, 0, 0)]
        [InlineData(0, -1, 0, 0)]
        [InlineData(0, 0, -1, 0)]
        [InlineData(0, 0, 0, -1)]
        [InlineData(-5, -10, -15, -20)]
        public void Constructor_NegativeValues_ThrowsArgumentOutOfRangeException(int pp, int gp, int sp, int cp)
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new RpgMoney(pp, gp, sp, cp));
        }

        [Theory]
        [InlineData(0, 0, 0, 0, 0)]
        [InlineData(1, 0, 0, 0, 1000)]
        [InlineData(0, 1, 0, 0, 100)]
        [InlineData(0, 0, 1, 0, 10)]
        [InlineData(0, 0, 0, 1, 1)]
        [InlineData(1, 1, 1, 1, 1111)]
        [InlineData(5, 10, 15, 20, 6170)]
        [InlineData(10, 0, 0, 0, 10000)]
        [InlineData(0, 100, 0, 0, 10000)]
        [InlineData(0, 0, 1000, 0, 10000)]
        [InlineData(0, 0, 0, 10000, 10000)]
        public void TotalValueInCP_ReturnsCorrectTotal(int pp, int gp, int sp, int cp, int expectedTotal)
        {
            var money = new RpgMoney(pp, gp, sp, cp);

            Assert.Equal(expectedTotal, money.GetTotalValueInCP());
        }

        [Fact]
        public void Add_TwoRpgMoneyInstances_ReturnsSum()
        {
            var money1 = new RpgMoney(5, 10, 15, 20);
            var money2 = new RpgMoney(3, 7, 11, 13);

            var result = money1.Add(money2);

            Assert.Equal(8, result.PP.Value);
            Assert.Equal(17, result.GP.Value);
            Assert.Equal(26, result.SP.Value);
            Assert.Equal(33, result.CP.Value);
        }

        [Fact]
        public void Add_WithZeroMoney_ReturnsOriginal()
        {
            var money = new RpgMoney(5, 10, 15, 20);
            var zero = new RpgMoney(0, 0, 0, 0);

            var result = money.Add(zero);

            Assert.Equal(5, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Theory]
        [InlineData(CoinType.PP, 5)]
        [InlineData(CoinType.GP, 10)]
        [InlineData(CoinType.SP, 15)]
        [InlineData(CoinType.CP, 20)]
        public void Add_ByCoinType_AddsCorrectAmount(CoinType coinType, int amount)
        {
            var money = new RpgMoney(1, 2, 3, 4);

            var result = money.Add(coinType, amount);

            switch (coinType)
            {
                case CoinType.PP:
                    Assert.Equal(6, result.PP.Value);
                    Assert.Equal(2, result.GP.Value);
                    Assert.Equal(3, result.SP.Value);
                    Assert.Equal(4, result.CP.Value);
                    break;
                case CoinType.GP:
                    Assert.Equal(1, result.PP.Value);
                    Assert.Equal(12, result.GP.Value);
                    Assert.Equal(3, result.SP.Value);
                    Assert.Equal(4, result.CP.Value);
                    break;
                case CoinType.SP:
                    Assert.Equal(1, result.PP.Value);
                    Assert.Equal(2, result.GP.Value);
                    Assert.Equal(18, result.SP.Value);
                    Assert.Equal(4, result.CP.Value);
                    break;
                case CoinType.CP:
                    Assert.Equal(1, result.PP.Value);
                    Assert.Equal(2, result.GP.Value);
                    Assert.Equal(3, result.SP.Value);
                    Assert.Equal(24, result.CP.Value);
                    break;
            }
        }

        [Theory]
        [InlineData(CoinType.PP)]
        [InlineData(CoinType.GP)]
        [InlineData(CoinType.SP)]
        [InlineData(CoinType.CP)]
        public void Add_ByCoinTypeWithNegativeValue_ThrowsArgumentOutOfRangeException(CoinType coinType)
        {
            var money = new RpgMoney(1, 2, 3, 4);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.Add(coinType, -1));
        }

        [Fact]
        public void Add_UsingCoinValue_AddsCorrectAmount_Platinum()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            var result = money.Add(CoinValue.PP(3));

            Assert.Equal(8, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void Add_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Platinum()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.Add(CoinValue.PP(-1)));
        }

        [Fact]
        public void Add_UsingCoinValue_AddsCorrectAmount_Gold()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            var result = money.Add(CoinValue.GP(7));

            Assert.Equal(5, result.PP.Value);
            Assert.Equal(17, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void Add_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Gold()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.Add(CoinValue.GP(-1)));
        }

        [Fact]
        public void Add_UsingCoinValue_AddsCorrectAmount_Silver()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            var result = money.Add(CoinValue.SP(11));

            Assert.Equal(5, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(26, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void Add_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Silver()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.Add(CoinValue.SP(-1)));
        }

        [Fact]
        public void Add_UsingCoinValue_AddsCorrectAmount_Copper()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            var result = money.Add(CoinValue.CP(13));

            Assert.Equal(5, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(33, result.CP.Value);
        }

        [Fact]
        public void Add_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Copper()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.Add(CoinValue.CP(-1)));
        }

        [Fact]
        public void TrySubtract_SufficientFunds_ReturnsTrue()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            var toSubtract = new RpgMoney(5, 10, 15, 20);
            RpgMoney result;

            bool success = money.TrySubtract(toSubtract, out result);

            Assert.True(success);
            Assert.Equal(5, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_ExactAmount_ReturnsTrue()
        {
            var money = new RpgMoney(5, 10, 15, 20);
            var toSubtract = new RpgMoney(5, 10, 15, 20);
            RpgMoney result;

            bool success = money.TrySubtract(toSubtract, out result);

            Assert.True(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Theory]
        [InlineData(11, 10, 10, 10)]
        [InlineData(10, 11, 10, 10)]
        [InlineData(10, 10, 11, 10)]
        [InlineData(10, 10, 10, 11)]
        public void TrySubtract_InsufficientFunds_ReturnsFalse(int ppToSubtract, int gpToSubtract, int spToSubtract, int cpToSubtract)
        {
            var money = new RpgMoney(10, 10, 10, 10);
            var toSubtract = new RpgMoney(ppToSubtract, gpToSubtract, spToSubtract, cpToSubtract);
            RpgMoney result;

            bool success = money.TrySubtract(toSubtract, out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Theory]
        [InlineData(CoinType.PP, 5)]
        [InlineData(CoinType.GP, 10)]
        [InlineData(CoinType.SP, 15)]
        [InlineData(CoinType.CP, 20)]
        public void TrySubtract_ByCoinTypeSufficientFunds_ReturnsTrue(CoinType coinType, int amount)
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(coinType, amount, out result);

            Assert.True(success);
            switch (coinType)
            {
                case CoinType.PP:
                    Assert.Equal(5, result.PP.Value);
                    Assert.Equal(20, result.GP.Value);
                    Assert.Equal(30, result.SP.Value);
                    Assert.Equal(40, result.CP.Value);
                    break;
                case CoinType.GP:
                    Assert.Equal(10, result.PP.Value);
                    Assert.Equal(10, result.GP.Value);
                    Assert.Equal(30, result.SP.Value);
                    Assert.Equal(40, result.CP.Value);
                    break;
                case CoinType.SP:
                    Assert.Equal(10, result.PP.Value);
                    Assert.Equal(20, result.GP.Value);
                    Assert.Equal(15, result.SP.Value);
                    Assert.Equal(40, result.CP.Value);
                    break;
                case CoinType.CP:
                    Assert.Equal(10, result.PP.Value);
                    Assert.Equal(20, result.GP.Value);
                    Assert.Equal(30, result.SP.Value);
                    Assert.Equal(20, result.CP.Value);
                    break;
            }
        }

        [Theory]
        [InlineData(CoinType.PP, 11)]
        [InlineData(CoinType.GP, 11)]
        [InlineData(CoinType.SP, 11)]
        [InlineData(CoinType.CP, 11)]
        public void TrySubtract_ByCoinTypeInsufficientFunds_ReturnsFalse(CoinType coinType, int amount)
        {
            var money = new RpgMoney(10, 10, 10, 10);
            RpgMoney result;

            bool success = money.TrySubtract(coinType, amount, out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Theory]
        [InlineData(CoinType.PP)]
        [InlineData(CoinType.GP)]
        [InlineData(CoinType.SP)]
        [InlineData(CoinType.CP)]
        public void TrySubtract_ByCoinTypeNegativeValue_ThrowsArgumentOutOfRangeException(CoinType coinType)
        {
            var money = new RpgMoney(10, 10, 10, 10);
            RpgMoney result;

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.TrySubtract(coinType, -1, out result));
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_SufficientFunds_ReturnsTrue_Platinum()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.PP(5), out result);

            Assert.True(success);
            Assert.Equal(5, result.PP.Value);
            Assert.Equal(20, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_InsufficientFunds_ReturnsFalse_Platinum()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.PP(11), out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Platinum()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.TrySubtract(CoinValue.PP(-1), out result));
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_SufficientFunds_ReturnsTrue_Gold()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.GP(10), out result);

            Assert.True(success);
            Assert.Equal(10, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_InsufficientFunds_ReturnsFalse_Gold()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.GP(21), out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Gold()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.TrySubtract(CoinValue.GP(-1), out result));
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_SufficientFunds_ReturnsTrue_Silver()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.SP(15), out result);

            Assert.True(success);
            Assert.Equal(10, result.PP.Value);
            Assert.Equal(20, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_InsufficientFunds_ReturnsFalse_Silver()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.SP(31), out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Silver()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.TrySubtract(CoinValue.SP(-1), out result));
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_SufficientFunds_ReturnsTrue_Copper()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.CP(20), out result);

            Assert.True(success);
            Assert.Equal(10, result.PP.Value);
            Assert.Equal(20, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_InsufficientFunds_ReturnsFalse_Copper()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.CP(41), out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void TrySubtract_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Copper()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            RpgMoney result;

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.TrySubtract(CoinValue.CP(-1), out result));
        }

        [Fact]
        public void With_UsingCoinValue_ReplacesValue_Platinum()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            var result = money.With(CoinValue.PP(99));

            Assert.Equal(99, result.PP.Value);
            Assert.Equal(20, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Fact]
        public void With_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Platinum()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.With(CoinValue.PP(-1)));
        }

        [Fact]
        public void With_UsingCoinValue_ReplacesValue_Gold()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            var result = money.With(CoinValue.GP(99));

            Assert.Equal(10, result.PP.Value);
            Assert.Equal(99, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Fact]
        public void With_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Gold()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.With(CoinValue.GP(-1)));
        }

        [Fact]
        public void With_UsingCoinValue_ReplacesValue_Silver()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            var result = money.With(CoinValue.SP(99));

            Assert.Equal(10, result.PP.Value);
            Assert.Equal(20, result.GP.Value);
            Assert.Equal(99, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Fact]
        public void With_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Silver()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.With(CoinValue.SP(-1)));
        }

        [Fact]
        public void With_UsingCoinValue_ReplacesValue_Copper()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            var result = money.With(CoinValue.CP(99));

            Assert.Equal(10, result.PP.Value);
            Assert.Equal(20, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(99, result.CP.Value);
        }

        [Fact]
        public void With_UsingCoinValue_NegativeValue_ThrowsArgumentOutOfRangeException_Copper()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money.With(CoinValue.CP(-1)));
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.True(money1.Equals(money2));
            Assert.True(money1.Equals((object)money2));
        }

        [Fact]
        public void Equals_DifferentValues_ReturnsFalse()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(11, 20, 30, 40);

            Assert.False(money1.Equals(money2));
            Assert.False(money1.Equals((object)money2));
        }

        [Fact]
        public void Equals_ComparedToNull_ReturnsFalse()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.False(money.Equals(null));
        }

        [Fact]
        public void Equals_ComparedToDifferentType_ReturnsFalse()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.False(money.Equals("not a money"));
        }

        [Fact]
        public void GetHashCode_SameValues_ReturnsSameHashCode()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.Equal(money1.GetHashCode(), money2.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentValues_ReturnsDifferentHashCode()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(11, 20, 30, 40);

            // Hash codes should be different (though technically not guaranteed)
            Assert.NotEqual(money1.GetHashCode(), money2.GetHashCode());
        }

        [Fact]
        public void CompareTo_EqualValues_ReturnsZero()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.Equal(0, money1.CompareTo(money2));
        }

        [Fact]
        public void CompareTo_EqualTotalValue_DifferentCoins_UsesCoinTiebreaker()
        {
            // Both equal 1000 CP
            var money1 = new RpgMoney(1, 0, 0, 0);  // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0); // 10 GP = 1000 CP

            // Should NOT return 0 - uses coin tiebreaker
            Assert.True(money1.CompareTo(money2) > 0);  // 1 PP > 0 PP
        }

        [Fact]
        public void CompareTo_EqualTotalValue_UsesCoinTiebreaker()
        {
            // All equal 1000 CP, but different coin compositions
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP
            var money3 = new RpgMoney(0, 0, 100, 0);  // 100 SP = 1000 CP

            // money1 (1 PP) > money2 (0 PP, 10 GP) because more platinum
            Assert.True(money1.CompareTo(money2) > 0);

            // money2 (10 GP) > money3 (0 GP, 100 SP) because more gold
            Assert.True(money2.CompareTo(money3) > 0);

            // Transitive: money1 > money3
            Assert.True(money1.CompareTo(money3) > 0);
        }

        [Fact]
        public void CompareTo_StableSorting_MaintainsOrder()
        {
            // Create array of equal-value money with different compositions
            var moneys = new[]
            {
                new RpgMoney(0, 0, 100, 0),  // 100 SP = 1000 CP
                new RpgMoney(1, 0, 0, 0),    // 1 PP = 1000 CP
                new RpgMoney(0, 10, 0, 0),   // 10 GP = 1000 CP
                new RpgMoney(0, 0, 0, 1000), // 1000 CP
            };

            System.Array.Sort(moneys);

            // After sorting (ascending), should be ordered by coin composition (CP < SP < GP < PP)
            Assert.Equal(1000, moneys[0].CP.Value);  // 1000 CP first
            Assert.Equal(100, moneys[1].SP.Value);   // 100 SP second
            Assert.Equal(10, moneys[2].GP.Value);    // 10 GP third
            Assert.Equal(1, moneys[3].PP.Value);     // 1 PP last
        }

        [Fact]
        public void GreaterThanOrEqualOperator_GreaterValue_ReturnsTrue()
        {
            // 1000 CP >= 10 CP
            var money1 = new RpgMoney(0, 10, 0, 0);  // 1000 CP
            var money2 = new RpgMoney(0, 0, 1, 0);   // 10 CP

            Assert.True(money1 >= money2);
        }

        [Fact]
        public void GreaterThanOrEqualOperator_EqualValue_ReturnsTrue()
        {
            // Both are 1000 CP
            var money1 = new RpgMoney(1, 0, 0, 0);   // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);  // 10 GP = 1000 CP

            Assert.True(money1 >= money2);
        }

        [Fact]
        public void GreaterThanOrEqualOperator_LesserValue_ReturnsFalse()
        {
            // 100 CP not >= 1000 CP
            var money1 = new RpgMoney(0, 1, 0, 0);   // 100 CP
            var money2 = new RpgMoney(1, 0, 0, 0);   // 1000 CP

            Assert.False(money1 >= money2);
        }

        [Fact]
        public void CoinageComparer_SameCoins_ReturnsZero()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.Equal(0, RpgMoney.CoinageComparer.Instance.Compare(money1, money2));
        }

        [Fact]
        public void CoinageComparer_EqualValue_DifferentCoins_ReturnsNonZero()
        {
            // Both equal 1000 CP but different coin composition
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP

            // money1 has more PP, so it should be greater
            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money1, money2) > 0);
        }

        [Fact]
        public void CoinageComparer_ComparesByPPFirst()
        {
            var money1 = new RpgMoney(5, 0, 0, 0);
            var money2 = new RpgMoney(10, 0, 0, 0);

            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money1, money2) < 0);
            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money2, money1) > 0);
        }

        [Fact]
        public void CoinageComparer_ComparesByGPWhenPPEqual()
        {
            var money1 = new RpgMoney(5, 10, 0, 0);
            var money2 = new RpgMoney(5, 20, 0, 0);

            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money1, money2) < 0);
            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money2, money1) > 0);
        }

        [Fact]
        public void CoinageComparer_ComparesBySPWhenPPAndGPEqual()
        {
            var money1 = new RpgMoney(5, 10, 15, 0);
            var money2 = new RpgMoney(5, 10, 25, 0);

            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money1, money2) < 0);
            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money2, money1) > 0);
        }

        [Fact]
        public void CoinageComparer_ComparesByCPWhenOthersEqual()
        {
            var money1 = new RpgMoney(5, 10, 15, 20);
            var money2 = new RpgMoney(5, 10, 15, 30);

            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money1, money2) < 0);
            Assert.True(RpgMoney.CoinageComparer.Instance.Compare(money2, money1) > 0);
        }

        [Fact]
        public void CoinageComparer_Equals_SameCoins_ReturnsTrue()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.True(RpgMoney.CoinageComparer.Instance.Equals(money1, money2));
        }

        [Fact]
        public void CoinageComparer_Equals_DifferentCoins_ReturnsFalse()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.False(RpgMoney.CoinageComparer.Instance.Equals(money1, money2));
        }

        [Fact]
        public void CoinageComparer_GetHashCode_SameCoins_ReturnsSameHash()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.Equal(
                RpgMoney.CoinageComparer.Instance.GetHashCode(money1),
                RpgMoney.CoinageComparer.Instance.GetHashCode(money2)
            );
        }

        [Fact]
        public void CoinageComparer_GetHashCode_DifferentCoins_ReturnsDifferentHash()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(11, 20, 30, 40);

            Assert.NotEqual(
                RpgMoney.CoinageComparer.Instance.GetHashCode(money1),
                RpgMoney.CoinageComparer.Instance.GetHashCode(money2)
            );
        }

        [Fact]
        public void CoinageComparer_Sorting_OrdersByCoinComposition()
        {
            var moneys = new[]
            {
                new RpgMoney(0, 0, 100, 0),   // 100 SP
                new RpgMoney(0, 0, 0, 1000),  // 1000 CP
                new RpgMoney(1, 0, 0, 0),     // 1 PP
                new RpgMoney(0, 10, 0, 0),    // 10 GP
            };

            System.Array.Sort(moneys, RpgMoney.CoinageComparer.Instance);

            // Should be ordered by coin composition: CP < SP < GP < PP
            Assert.Equal(1000, moneys[0].CP.Value);  // 1000 CP first
            Assert.Equal(100, moneys[1].SP.Value);   // 100 SP second
            Assert.Equal(10, moneys[2].GP.Value);    // 10 GP third
            Assert.Equal(1, moneys[3].PP.Value);     // 1 PP last
        }

        [Fact]
        public void CoinageComparer_Instance_IsSingleton()
        {
            var instance1 = RpgMoney.CoinageComparer.Instance;
            var instance2 = RpgMoney.CoinageComparer.Instance;

            Assert.Same(instance1, instance2);
        }

        [Fact]
        public void TotalValueComparer_SameValue_ReturnsZero()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.Equal(0, RpgMoney.TotalValueComparer.Instance.Compare(money1, money2));
        }

        [Fact]
        public void TotalValueComparer_LesserValue_ReturnsNegative()
        {
            var money1 = new RpgMoney(0, 1, 0, 0);    // 100 CP
            var money2 = new RpgMoney(1, 0, 0, 0);    // 1000 CP

            Assert.True(RpgMoney.TotalValueComparer.Instance.Compare(money1, money2) < 0);
        }

        [Fact]
        public void TotalValueComparer_GreaterValue_ReturnsPositive()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1000 CP
            var money2 = new RpgMoney(0, 1, 0, 0);    // 100 CP

            Assert.True(RpgMoney.TotalValueComparer.Instance.Compare(money1, money2) > 0);
        }

        [Fact]
        public void TotalValueComparer_Equals_SameValue_ReturnsTrue()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.True(RpgMoney.TotalValueComparer.Instance.Equals(money1, money2));
        }

        [Fact]
        public void TotalValueComparer_Equals_DifferentValue_ReturnsFalse()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1000 CP
            var money2 = new RpgMoney(0, 1, 0, 0);    // 100 CP

            Assert.False(RpgMoney.TotalValueComparer.Instance.Equals(money1, money2));
        }

        [Fact]
        public void TotalValueComparer_GetHashCode_SameValue_ReturnsSameHash()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.Equal(
                RpgMoney.TotalValueComparer.Instance.GetHashCode(money1),
                RpgMoney.TotalValueComparer.Instance.GetHashCode(money2)
            );
        }

        [Fact]
        public void TotalValueComparer_Sorting_OrdersByTotalValue()
        {
            var moneys = new[]
            {
                new RpgMoney(0, 0, 100, 0),   // 1000 CP
                new RpgMoney(0, 0, 0, 500),   // 500 CP
                new RpgMoney(1, 0, 0, 0),     // 1000 CP (same as first)
                new RpgMoney(0, 20, 0, 0),    // 2000 CP
            };

            System.Array.Sort(moneys, RpgMoney.TotalValueComparer.Instance);

            // Should be ordered by total value
            Assert.Equal(500, moneys[0].GetTotalValueInCP());
            Assert.Equal(1000, moneys[1].GetTotalValueInCP());
            Assert.Equal(1000, moneys[2].GetTotalValueInCP());
            Assert.Equal(2000, moneys[3].GetTotalValueInCP());
        }

        [Fact]
        public void TotalValueComparer_Instance_IsSingleton()
        {
            var instance1 = RpgMoney.TotalValueComparer.Instance;
            var instance2 = RpgMoney.TotalValueComparer.Instance;

            Assert.Same(instance1, instance2);
        }

        [Fact]
        public void ToString_DefaultFormat_ReturnsAbbreviatedFormat()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString();

            Assert.Equal("5 pp, 10 gp, 15 sp, 20 cp", result);
        }

        [Fact]
        public void ToString_AllZeros_ReturnsZeroCP()
        {
            var money = new RpgMoney(0, 0, 0, 0);

            string result = money.ToString();

            Assert.Equal("0 cp", result);
        }

        [Fact]
        public void ToString_OnlyPlatinum_ShowsOnlyPP()
        {
            var money = new RpgMoney(42, 0, 0, 0);

            string result = money.ToString();

            Assert.Equal("42 pp", result);
        }

        [Fact]
        public void ToString_OnlyGold_ShowsOnlyGP()
        {
            var money = new RpgMoney(0, 100, 0, 0);

            string result = money.ToString();

            Assert.Equal("100 gp", result);
        }

        [Fact]
        public void ToString_OnlySilver_ShowsOnlySP()
        {
            var money = new RpgMoney(0, 0, 50, 0);

            string result = money.ToString();

            Assert.Equal("50 sp", result);
        }

        [Fact]
        public void ToString_OnlyCopper_ShowsOnlyCP()
        {
            var money = new RpgMoney(0, 0, 0, 25);

            string result = money.ToString();

            Assert.Equal("25 cp", result);
        }

        [Fact]
        public void ToString_MixedCoins_ShowsAllNonZero()
        {
            var money = new RpgMoney(1, 0, 3, 0);

            string result = money.ToString();

            Assert.Equal("1 pp, 3 sp", result);
        }

        [Theory]
        [InlineData("G")]
        [InlineData("g")]
        [InlineData(null)]
        [InlineData("")]
        public void ToString_GeneralFormat_ReturnsAbbreviatedWithCommas(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString(format);

            Assert.Equal("5 pp, 10 gp, 15 sp, 20 cp", result);
        }

        [Theory]
        [InlineData("A")]
        [InlineData("a")]
        public void ToString_AbbreviatedFormat_ReturnsAbbreviatedWithCommas(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString(format);

            Assert.Equal("5 pp, 10 gp, 15 sp, 20 cp", result);
        }

        [Theory]
        [InlineData("F")]
        [InlineData("f")]
        public void ToString_FullFormat_ReturnsFullNames(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString(format);

            Assert.Equal("5 platinum, 10 gold, 15 silver, 20 copper", result);
        }

        [Fact]
        public void ToString_FullFormat_AllZeros_ReturnsZeroCopper()
        {
            var money = new RpgMoney(0, 0, 0, 0);

            string result = money.ToString("F");

            Assert.Equal("0 copper", result);
        }

        [Theory]
        [InlineData("L")]
        [InlineData("l")]
        public void ToString_LongFormat_ReturnsFullNamesWithPieces(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString(format);

            Assert.Equal("5 platinum pieces, 10 gold pieces, 15 silver pieces, 20 copper pieces", result);
        }

        [Fact]
        public void ToString_LongFormat_SingleCoin_UsesSingularPiece()
        {
            var money = new RpgMoney(1, 0, 0, 0);

            string result = money.ToString("L");

            Assert.Equal("1 platinum piece", result);
        }

        [Fact]
        public void ToString_LongFormat_MultipleSingleCoins_UsesSingularForEach()
        {
            var money = new RpgMoney(1, 1, 1, 1);

            string result = money.ToString("L");

            Assert.Equal("1 platinum piece, 1 gold piece, 1 silver piece, 1 copper piece", result);
        }

        [Fact]
        public void ToString_LongFormat_AllZeros_ReturnsZeroCopperPieces()
        {
            var money = new RpgMoney(0, 0, 0, 0);

            string result = money.ToString("L");

            Assert.Equal("0 copper pieces", result);
        }

        [Theory]
        [InlineData("C")]
        [InlineData("c")]
        public void ToString_CompactFormat_ReturnsAbbreviatedWithSpaces(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString(format);

            Assert.Equal("5pp 10gp 15sp 20cp", result);
        }

        [Fact]
        public void ToString_CompactFormat_AllZeros_ReturnsZeroCP()
        {
            var money = new RpgMoney(0, 0, 0, 0);

            string result = money.ToString("C");

            Assert.Equal("0 cp", result);
        }

        [Theory]
        [InlineData("V")]
        [InlineData("v")]
        public void ToString_ValueFormat_ReturnsTotalValueInCP(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString(format);

            Assert.Equal("6,170 cp", result);
        }

        [Fact]
        public void ToString_ValueFormat_AllZeros_ReturnsZeroCP()
        {
            var money = new RpgMoney(0, 0, 0, 0);

            string result = money.ToString("V");

            Assert.Equal("0 cp", result);
        }

        [Theory]
        [InlineData("S")]
        [InlineData("s")]
        public void ToString_SymbolsFormat_ReturnsChemicalSymbols(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            string result = money.ToString(format);

            Assert.Equal("5 Pt, 10 Au, 15 Ag, 20 Cu", result);
        }

        [Fact]
        public void ToString_SymbolsFormat_AllZeros_ReturnsZeroCu()
        {
            var money = new RpgMoney(0, 0, 0, 0);

            string result = money.ToString("S");

            Assert.Equal("0 Cu", result);
        }

        [Fact]
        public void ToString_SymbolsFormat_OnlyPlatinum_ShowsOnlyPt()
        {
            var money = new RpgMoney(42, 0, 0, 0);

            string result = money.ToString("S");

            Assert.Equal("42 Pt", result);
        }

        [Fact]
        public void ToString_SymbolsFormat_MixedCoins_ShowsAllNonZero()
        {
            var money = new RpgMoney(1, 0, 3, 0);

            string result = money.ToString("S");

            Assert.Equal("1 Pt, 3 Ag", result);
        }

        [Fact]
        public void ToString_SymbolsFormat_WithCulture_FormatsNumbersAccordingToCulture()
        {
            var money = new RpgMoney(0, 1000, 0, 0);
            var germanCulture = new System.Globalization.CultureInfo("de-DE");

            string result = money.ToString("S", germanCulture);

            Assert.Equal("1.000 Au", result);
        }

        [Theory]
        [InlineData("X")]
        [InlineData("Z")]
        [InlineData("Invalid")]
        public void ToString_InvalidFormat_ThrowsFormatException(string format)
        {
            var money = new RpgMoney(5, 10, 15, 20);

            Assert.Throws<System.FormatException>(() => money.ToString(format));
        }

        [Fact]
        public void AdditionOperator_WithCoinValue_AddsCorrectly()
        {
            var money = new RpgMoney(5, 10, 15, 20);
            var coinValue = CoinValue.GP(7);

            var result = money + coinValue;

            Assert.Equal(5, result.PP.Value);
            Assert.Equal(17, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Theory]
        [InlineData(CoinType.PP, 3, 8, 10, 15, 20)]
        [InlineData(CoinType.GP, 7, 5, 17, 15, 20)]
        [InlineData(CoinType.SP, 11, 5, 10, 26, 20)]
        [InlineData(CoinType.CP, 13, 5, 10, 15, 33)]
        public void AdditionOperator_WithVariousCoinValues_AddsCorrectly(CoinType coinType, int amount, int expectedPP, int expectedGP, int expectedSP, int expectedCP)
        {
            var money = new RpgMoney(5, 10, 15, 20);
            var coinValue = new CoinValue(coinType, amount);

            var result = money + coinValue;

            Assert.Equal(expectedPP, result.PP.Value);
            Assert.Equal(expectedGP, result.GP.Value);
            Assert.Equal(expectedSP, result.SP.Value);
            Assert.Equal(expectedCP, result.CP.Value);
        }

        [Fact]
        public void AdditionOperator_WithZeroCoinValue_ReturnsOriginal()
        {
            var money = new RpgMoney(5, 10, 15, 20);
            var coinValue = CoinValue.GP(0);

            var result = money + coinValue;

            Assert.Equal(5, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void AdditionOperator_WithNegativeCoinValue_ThrowsArgumentOutOfRangeException()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money + CoinValue.GP(-5));
        }

        [Fact]
        public void AdditionOperator_CanBeChainedWithCoinValues()
        {
            var money = new RpgMoney(5, 10, 15, 20);

            var result = money + CoinValue.PP(2) + CoinValue.GP(3) + CoinValue.SP(5);

            Assert.Equal(7, result.PP.Value);
            Assert.Equal(13, result.GP.Value);
            Assert.Equal(20, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void SubtractionOperator_WithCoinValue_SubtractsCorrectly()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            var coinValue = CoinValue.GP(10);

            var result = money - coinValue;

            Assert.Equal(10, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Theory]
        [InlineData(CoinType.PP, 5, 5, 20, 30, 40)]
        [InlineData(CoinType.GP, 10, 10, 10, 30, 40)]
        [InlineData(CoinType.SP, 15, 10, 20, 15, 40)]
        [InlineData(CoinType.CP, 20, 10, 20, 30, 20)]
        public void SubtractionOperator_WithVariousCoinValues_SubtractsCorrectly(CoinType coinType, int amount, int expectedPP, int expectedGP, int expectedSP, int expectedCP)
        {
            var money = new RpgMoney(10, 20, 30, 40);
            var coinValue = new CoinValue(coinType, amount);

            var result = money - coinValue;

            Assert.Equal(expectedPP, result.PP.Value);
            Assert.Equal(expectedGP, result.GP.Value);
            Assert.Equal(expectedSP, result.SP.Value);
            Assert.Equal(expectedCP, result.CP.Value);
        }

        [Fact]
        public void SubtractionOperator_WithZeroCoinValue_ReturnsOriginal()
        {
            var money = new RpgMoney(10, 20, 30, 40);
            var coinValue = CoinValue.SP(0);

            var result = money - coinValue;

            Assert.Equal(10, result.PP.Value);
            Assert.Equal(20, result.GP.Value);
            Assert.Equal(30, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        [Fact]
        public void SubtractionOperator_WithExactAmount_ReturnsZero()
        {
            var money = new RpgMoney(10, 0, 0, 0);
            var coinValue = CoinValue.PP(10);

            var result = money - coinValue;

            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void SubtractionOperator_WithInsufficientFunds_ThrowsArgumentOutOfRangeException()
        {
            var money = new RpgMoney(5, 10, 15, 20);
            var coinValue = CoinValue.PP(15);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money - coinValue);
        }

        [Fact]
        public void SubtractionOperator_WithNegativeCoinValue_ThrowsArgumentOutOfRangeException()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money - CoinValue.GP(-5));
        }

        [Fact]
        public void SubtractionOperator_CanBeChainedWithCoinValues()
        {
            var money = new RpgMoney(10, 20, 30, 40);

            var result = money - CoinValue.PP(2) - CoinValue.GP(5) - CoinValue.SP(10);

            Assert.Equal(8, result.PP.Value);
            Assert.Equal(15, result.GP.Value);
            Assert.Equal(20, result.SP.Value);
            Assert.Equal(40, result.CP.Value);
        }

        // New tests for missing coverage

        [Fact]
        public void Zero_StaticField_HasAllZeroValues()
        {
            Assert.Equal(0, RpgMoney.Zero.PP.Value);
            Assert.Equal(0, RpgMoney.Zero.GP.Value);
            Assert.Equal(0, RpgMoney.Zero.SP.Value);
            Assert.Equal(0, RpgMoney.Zero.CP.Value);
            Assert.False(RpgMoney.Zero.AutoBalance);
        }

        [Fact]
        public void Constructor_WithAutoBalanceFalse_DoesNotBalance()
        {
            var money = new RpgMoney(0, 0, 0, 1000, false);

            Assert.Equal(0, money.PP.Value);
            Assert.Equal(0, money.GP.Value);
            Assert.Equal(0, money.SP.Value);
            Assert.Equal(1000, money.CP.Value);
            Assert.False(money.AutoBalance);
        }

        [Fact]
        public void Constructor_WithAutoBalanceTrue_AutomaticallyBalances()
        {
            var money = new RpgMoney(0, 0, 0, 1000, true);

            Assert.Equal(1, money.PP.Value);
            Assert.Equal(0, money.GP.Value);
            Assert.Equal(0, money.SP.Value);
            Assert.Equal(0, money.CP.Value);
            Assert.True(money.AutoBalance);
        }

        [Theory]
        [InlineData(0, 0, 0, 2567, 2, 5, 6, 7)]
        [InlineData(0, 15, 0, 0, 1, 5, 0, 0)]
        [InlineData(0, 0, 25, 0, 0, 2, 5, 0)]
        [InlineData(1, 2, 3, 4, 1, 2, 3, 4)]
        [InlineData(0, 0, 0, 0, 0, 0, 0, 0)]
        public void Constructor_WithAutoBalanceTrue_BalancesToMinimumCoins(int pp, int gp, int sp, int cp, int expectedPP, int expectedGP, int expectedSP, int expectedCP)
        {
            var money = new RpgMoney(pp, gp, sp, cp, true);

            Assert.Equal(expectedPP, money.PP.Value);
            Assert.Equal(expectedGP, money.GP.Value);
            Assert.Equal(expectedSP, money.SP.Value);
            Assert.Equal(expectedCP, money.CP.Value);
            Assert.True(money.AutoBalance);
        }

        [Theory]
        [InlineData(-1, 0, 0, 0, true)]
        [InlineData(0, -1, 0, 0, true)]
        [InlineData(0, 0, -1, 0, true)]
        [InlineData(0, 0, 0, -1, true)]
        public void Constructor_WithAutoBalanceAndNegativeValues_ThrowsArgumentOutOfRangeException(int pp, int gp, int sp, int cp, bool autoBalance)
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new RpgMoney(pp, gp, sp, cp, autoBalance));
        }

        [Theory]
        [InlineData(0, 0, 0, 2567, 2, 5, 6, 7)]
        [InlineData(0, 15, 0, 0, 1, 5, 0, 0)]
        [InlineData(0, 0, 25, 0, 0, 2, 5, 0)]
        [InlineData(1, 2, 3, 4, 1, 2, 3, 4)]
        [InlineData(0, 0, 0, 0, 0, 0, 0, 0)]
        [InlineData(0, 0, 0, 10000, 10, 0, 0, 0)]
        [InlineData(0, 0, 1000, 0, 10, 0, 0, 0)]
        [InlineData(0, 100, 0, 0, 10, 0, 0, 0)]
        public void Balance_ConvertsToMinimumCoins(int pp, int gp, int sp, int cp, int expectedPP, int expectedGP, int expectedSP, int expectedCP)
        {
            var money = new RpgMoney(pp, gp, sp, cp);

            var balanced = money.Balance();

            Assert.Equal(expectedPP, balanced.PP.Value);
            Assert.Equal(expectedGP, balanced.GP.Value);
            Assert.Equal(expectedSP, balanced.SP.Value);
            Assert.Equal(expectedCP, balanced.CP.Value);
        }

        [Fact]
        public void Balance_PreservesAutoBalanceFlag_WhenFalse()
        {
            var money = new RpgMoney(0, 0, 0, 1000, false);

            var balanced = money.Balance();

            Assert.False(balanced.AutoBalance);
        }

        [Fact]
        public void Balance_PreservesAutoBalanceFlag_WhenTrue()
        {
            var money = new RpgMoney(0, 0, 0, 2000, true);

            var balanced = money.Balance();

            Assert.True(balanced.AutoBalance);
            Assert.Equal(2, balanced.PP.Value);
        }

        [Fact]
        public void Balance_PreservesTotalValue()
        {
            var money = new RpgMoney(1, 25, 37, 123);
            int originalTotal = money.GetTotalValueInCP();

            var balanced = money.Balance();

            Assert.Equal(originalTotal, balanced.GetTotalValueInCP());
        }

        [Fact]
        public void AutoBalanceFlag_Add_MaintainsBalance()
        {
            var money1 = new RpgMoney(0, 0, 0, 600, true);
            var money2 = new RpgMoney(0, 0, 0, 500, false);

            var result = money1 + money2;

            // 1100 CP = 1 PP + 1 GP
            Assert.Equal(1, result.PP.Value);
            Assert.Equal(1, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
            Assert.True(result.AutoBalance);
        }

        [Fact]
        public void AutoBalance_Subtract_MaintainsBalance()
        {
            var money = new RpgMoney(1, 0, 0, 0, true);  // 1 PP

            RpgMoney result;
            bool success = money.TrySubtract(CoinValue.CP(123), out result);

            Assert.True(success);
            // 877 CP = 0 PP + 8 GP + 7 SP + 7 CP
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(8, result.GP.Value);
            Assert.Equal(7, result.SP.Value);
            Assert.Equal(7, result.CP.Value);
            Assert.True(result.AutoBalance);
        }

        [Fact]
        public void AdditionOperator_WithTwoRpgMoney_WithAutoBalance_Balances()
        {
            var money1 = new RpgMoney(0, 0, 0, 500, true);  // Balanced to 0 PP + 5 GP
            var money2 = new RpgMoney(0, 0, 0, 500, false);

            var result = money1 + money2;

            // money1 after balancing: 0 PP + 5 GP (500 CP)
            // money1 + money2: 0 PP + 5 GP + (0 PP + 0 GP + 0 SP + 500 CP) = 0 PP + 5 GP + 0 SP + 500 CP
            // With autoBalance=true, this gets rebalanced: 1000 CP total = 1 PP + 0 GP + 0 SP + 0 CP
            Assert.Equal(1, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal( 0, result.CP.Value);
        }

        // Comparison Operators Tests

        [Fact]
        public void EqualityOperator_SameValues_ReturnsTrue()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.True(money1 == money2);
        }

        [Fact]
        public void EqualityOperator_DifferentValues_ReturnsFalse()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(11, 20, 30, 40);

            Assert.False(money1 == money2);
        }

        [Fact]
        public void EqualityOperator_EqualTotalValue_DifferentCoins_ReturnsFalse()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.False(money1 == money2);
        }

        [Fact]
        public void InequalityOperator_SameValues_ReturnsFalse()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.False(money1 != money2);
        }

        [Fact]
        public void InequalityOperator_DifferentValues_ReturnsTrue()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(11, 20, 30, 40);

            Assert.True(money1 != money2);
        }

        [Fact]
        public void InequalityOperator_EqualTotalValue_DifferentCoins_ReturnsTrue()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.True(money1 != money2);
        }

        [Fact]
        public void LessThanOperator_LesserValue_ReturnsTrue()
        {
            var money1 = new RpgMoney(0, 1, 0, 0);    // 100 CP
            var money2 = new RpgMoney(1, 0, 0, 0);    // 1000 CP

            Assert.True(money1 < money2);
        }

        [Fact]
        public void LessThanOperator_GreaterValue_ReturnsFalse()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1000 CP
            var money2 = new RpgMoney(0, 1, 0, 0);    // 100 CP

            Assert.False(money1 < money2);
        }

        [Fact]
        public void LessThanOperator_EqualValue_ReturnsFalse()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.False(money1 < money2);
        }

        [Fact]
        public void LessThanOrEqualOperator_LesserValue_ReturnsTrue()
        {
            var money1 = new RpgMoney(0, 1, 0, 0);    // 100 CP
            var money2 = new RpgMoney(1, 0, 0, 0);    // 1000 CP

            Assert.True(money1 <= money2);
        }

        [Fact]
        public void LessThanOrEqualOperator_EqualValue_ReturnsTrue()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.True(money1 <= money2);
        }

        [Fact]
        public void LessThanOrEqualOperator_GreaterValue_ReturnsFalse()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1000 CP
            var money2 = new RpgMoney(0, 1, 0, 0);    // 100 CP

            Assert.False(money1 <= money2);
        }

        [Fact]
        public void GreaterThanOperator_GreaterValue_ReturnsTrue()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1000 CP
            var money2 = new RpgMoney(0, 1, 0, 0);    // 100 CP

            Assert.True(money1 > money2);
        }

        [Fact]
        public void GreaterThanOperator_LesserValue_ReturnsFalse()
        {
            var money1 = new RpgMoney(0, 1, 0, 0);    // 100 CP
            var money2 = new RpgMoney(1, 0, 0, 0);    // 1000 CP

            Assert.False(money1 > money2);
        }

        [Fact]
        public void GreaterThanOperator_EqualValue_ReturnsFalse()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 10, 0, 0);   // 10 GP = 1000 CP

            Assert.False(money1 > money2);
        }

        [Fact]
        public void GreaterThanOrEqualOperator_LesserValue_ReturnsFalse_Additional()
        {
            var money1 = new RpgMoney(0, 1, 0, 0);    // 100 CP
            var money2 = new RpgMoney(1, 0, 0, 0);    // 1000 CP

            Assert.False(money1 >= money2);
        }

        // RpgMoney to RpgMoney operator tests

        [Fact]
        public void AdditionOperator_WithTwoRpgMoney_AddsCorrectly()
        {
            var money1 = new RpgMoney(5, 10, 15, 20);
            var money2 = new RpgMoney(3, 7, 11, 13);

            var result = money1 + money2;

            Assert.Equal(8, result.PP.Value);
            Assert.Equal(17, result.GP.Value);
            Assert.Equal(26, result.SP.Value);
            Assert.Equal(33, result.CP.Value);
        }

        [Fact]
        public void AdditionOperator_WithTwoRpgMoney_PreservesAutoBalance()
        {
            var money1 = new RpgMoney(5, 10, 15, 20, false);
            var money2 = new RpgMoney(3, 7, 11, 13, false);

            var result = money1 + money2;

            Assert.False(result.AutoBalance);
        }

        [Fact]
        public void SubtractionOperator_WithTwoRpgMoney_SubtractsCorrectly()
        {
            var money1 = new RpgMoney(10, 20, 30, 40);
            var money2 = new RpgMoney(5, 10, 15, 20);

            var result = money1 - money2;

            Assert.Equal(5, result.PP.Value);
            Assert.Equal(10, result.GP.Value);
            Assert.Equal(15, result.SP.Value);
            Assert.Equal(20, result.CP.Value);
        }

        [Fact]
        public void SubtractionOperator_WithTwoRpgMoney_InsufficientFunds_ThrowsArgumentOutOfRangeException()
        {
            var money1 = new RpgMoney(5, 10, 15, 20);
            var money2 = new RpgMoney(10, 20, 30, 40);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => money1 - money2);
        }

        [Fact]
        public void SubtractionOperator_WithTwoRpgMoney_ExactAmount_ReturnsZero()
        {
            var money1 = new RpgMoney(5, 10, 15, 20);
            var money2 = new RpgMoney(5, 10, 15, 20);

            var result = money1 - money2;

            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        // AutoBalance edge cases

        [Fact]
        public void AutoBalance_SubtractRpgMoney_MaintainsBalance()
        {
            var money1 = new RpgMoney(1, 0, 0, 0, true);  // 1 PP = 1000 CP
            var money2 = new RpgMoney(0, 0, 0, 123, false);

            var result = money1 - money2;

            // 877 CP = 0 PP + 8 GP + 7 SP + 7 CP
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(8, result.GP.Value);
            Assert.Equal(7, result.SP.Value);
            Assert.Equal(7, result.CP.Value);
            Assert.True(result.AutoBalance);
        }

        [Fact]
        public void AutoBalance_TrySubtract_InsufficientFunds_ReturnsFalse()
        {
            var money = new RpgMoney(0, 5, 0, 0, true);  // 5 GP = 500 CP
            RpgMoney result;

            bool success = money.TrySubtract(CoinValue.CP(501), out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void AutoBalance_TrySubtractRpgMoney_InsufficientFunds_ReturnsFalse()
        {
            var money1 = new RpgMoney(0, 5, 0, 0, true);  // 5 GP = 500 CP
            var money2 = new RpgMoney(0, 0, 0, 501, false);
            RpgMoney result;

            bool success = money1.TrySubtract(money2, out result);

            Assert.False(success);
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(0, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
        }

        [Fact]
        public void AutoBalance_WithMethod_MaintainsBalance()
        {
            var money = new RpgMoney(0, 0, 0, 1234, true);  // Balanced to 1 PP + 2 GP + 3 SP + 4 CP

            var result = money.With(CoinValue.GP(5));

            // Should rebalance: 1 PP + 5 GP + 3 SP + 4 CP = 1534 CP = 1 PP + 5 GP + 3 SP + 4 CP (already balanced)
            Assert.Equal(1, result.PP.Value);
            Assert.Equal(5, result.GP.Value);
            Assert.Equal(3, result.SP.Value);
            Assert.Equal(4, result.CP.Value);
            Assert.True(result.AutoBalance);
        }

        [Fact]
        public void AutoBalance_MixedOperations_FirstAutoBalanced_SecondNot()
        {
            var money1 = new RpgMoney(0, 0, 0, 600, true);   // 6 GP
            var money2 = new RpgMoney(0, 0, 0, 500, false);  // 500 CP

            var result = money1 + money2;

            // Result should maintain autoBalance=true and be balanced
            Assert.Equal(1, result.PP.Value);
            Assert.Equal(1, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(0, result.CP.Value);
            Assert.True(result.AutoBalance);
        }

        [Fact]
        public void AutoBalance_MixedOperations_FirstNot_SecondAutoBalanced()
        {
            var money1 = new RpgMoney(0, 0, 0, 500, false);  // 500 CP
            var money2 = new RpgMoney(0, 0, 0, 600, true);   // 6 GP

            var result = money1 + money2;

            // Result should take autoBalance from first operand
            Assert.Equal(0, result.PP.Value);
            Assert.Equal(6, result.GP.Value);
            Assert.Equal(0, result.SP.Value);
            Assert.Equal(500, result.CP.Value);
            Assert.False(result.AutoBalance);
        }

        // CompareTo additional tests

        [Fact]
        public void CompareTo_LesserValue_ReturnsNegative()
        {
            var money1 = new RpgMoney(0, 1, 0, 0);    // 100 CP
            var money2 = new RpgMoney(1, 0, 0, 0);    // 1000 CP

            int result = money1.CompareTo(money2);

            Assert.True(result < 0);
            Assert.Equal(-1, result);  // Should return -1 for less than
        }

        [Fact]
        public void CompareTo_GreaterValue_ReturnsPositive()
        {
            var money1 = new RpgMoney(1, 0, 0, 0);    // 1000 CP
            var money2 = new RpgMoney(0, 1, 0, 0);    // 100 CP

            int result = money1.CompareTo(money2);

            Assert.True(result > 0);
            Assert.Equal(1, result);  // Should return 1 for greater than
        }

        // ToString with culture tests

        [Fact]
        public void ToString_GeneralFormat_WithCulture_FormatsNumbers()
        {
            var money = new RpgMoney(0, 1234, 0, 0);
            var germanCulture = new System.Globalization.CultureInfo("de-DE");

            string result = money.ToString("G", germanCulture);

            Assert.Equal("1.234 gp", result);
        }

        [Fact]
        public void ToString_FullFormat_WithCulture_FormatsNumbers()
        {
            var money = new RpgMoney(0, 1234, 0, 0);
            var germanCulture = new System.Globalization.CultureInfo("de-DE");

            string result = money.ToString("F", germanCulture);

            Assert.Equal("1.234 gold", result);
        }

        [Fact]
        public void ToString_ValueFormat_WithCulture_FormatsNumbers()
        {
            var money = new RpgMoney(5, 10, 15, 20);
            var germanCulture = new System.Globalization.CultureInfo("de-DE");

            string result = money.ToString("V", germanCulture);

            Assert.Equal("6.170 cp", result);
        }
    }
}
