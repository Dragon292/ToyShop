
using System.Windows.Media;
using ToyShop.Model;

namespace TestProject1
{
    [TestClass]
    public class TovarTests
    {
        [TestMethod]
        public void ItogPrice_WithDiscount_ReturnsCorrectValue()
        {
            // Arrange
            var tovar = new Tovar
            {
                Price = 1000,
                DeistvSkidka = 20
            };
            decimal expected = 800; // 1000 - 20% = 800

            // Act
            decimal actual = tovar.ItogPrice;

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Background_DiscountGreaterThan17_ReturnsFFDEAD()
        {
            // Arrange
            var tovar = new Tovar { DeistvSkidka = 18 };
            var expectedColor = "#FFDEAD";

            // Act
            var background = tovar.Background;
            var actualColor = background.Color.ToString();

            // Assert
            StringAssert.Contains(actualColor, expectedColor);
        }

        [TestMethod]
        public void Background_DiscountLessThan17_ReturnsF5DEB3()
        {
            // Arrange
            var tovar = new Tovar { DeistvSkidka = 10 };
            var expectedColor = "#F5DEB3";

            // Act
            var background = tovar.Background;
            var actualColor = background.Color.ToString();

            // Assert
            StringAssert.Contains(actualColor, expectedColor);
        }

        [TestMethod]
        public void SkladColor_ZeroQuantity_ReturnsBlue()
        {
            // Arrange
            var tovar = new Tovar { KolvoNaSklad = 0 };
            var expectedColor = "#FFAAEEFF"; // ARGB формат

            // Act
            var skladColor = tovar.SkladColor;
            var actualColor = skladColor.Color.ToString();

            // Assert
            StringAssert.Contains(actualColor, "AAEEFF");
        }

        [TestMethod]
        public void SkladColor_PositiveQuantity_ReturnsTransparent()
        {
            // Arrange
            var tovar = new Tovar { KolvoNaSklad = 5 };

            // Act
            var skladColor = tovar.SkladColor;

            // Assert
            Assert.AreEqual(Colors.Transparent, skladColor.Color);
        }
    }
}
