using Microsoft.VisualStudio.TestTools.UnitTesting;
using ToyShop.Model;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace TestProject2
{
    [TestClass]
    public class UserTests
    {
        [TestMethod]
        public void User_WithAdminRole_ReturnsCorrectProperties()
        {
            // Arrange
            var user = new User { Role = "Администратор" };

            // Act & Assert
            Assert.IsTrue(user.IsAdmin);
            Assert.IsFalse(user.IsManager);
            Assert.IsFalse(user.IsUser);
            Assert.IsFalse(user.IsGuest);
            Assert.IsTrue(user.UiVisability.StoreButtonsVisible);
            Assert.IsTrue(user.UiVisability.StoreFilterVisible);
            Assert.IsTrue(user.UiVisability.OrdersVisible);
            Assert.IsTrue(user.UiVisability.OrdersButtonsVisible);
        }

        [TestMethod]
        public void User_WithManagerRole_ReturnsCorrectProperties()
        {
            // Arrange
            var user = new User { Role = "Менеджер" };

            // Act & Assert
            Assert.IsFalse(user.IsAdmin);
            Assert.IsTrue(user.IsManager);
            Assert.IsFalse(user.IsUser);
            Assert.IsFalse(user.IsGuest);
            Assert.IsFalse(user.UiVisability.StoreButtonsVisible);
            Assert.IsTrue(user.UiVisability.StoreFilterVisible);
            Assert.IsTrue(user.UiVisability.OrdersVisible);
            Assert.IsFalse(user.UiVisability.OrdersButtonsVisible);
        }

        [TestMethod]
        public void User_WithClientRole_ReturnsCorrectProperties()
        {
            // Arrange
            var user = new User { Role = "Авторизованный клиент" };

            // Act & Assert
            Assert.IsFalse(user.IsAdmin);
            Assert.IsFalse(user.IsManager);
            Assert.IsTrue(user.IsUser);
            Assert.IsFalse(user.IsGuest);
            Assert.IsFalse(user.UiVisability.StoreButtonsVisible);
            Assert.IsFalse(user.UiVisability.StoreFilterVisible);
            Assert.IsFalse(user.UiVisability.OrdersVisible);
            Assert.IsFalse(user.UiVisability.OrdersButtonsVisible);
        }

        [TestMethod]
        public void User_DefaultRoleIsGuest()
        {
            // Arrange
            var user = new User();

            // Act & Assert
            Assert.AreEqual("Гость", user.Role);
        }
    }
}
