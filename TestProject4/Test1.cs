using Microsoft.EntityFrameworkCore;
using Moq;
using ToyShop.Data;
using ToyShop.Model;
using ToyShop.Services;
using ToyShop.ViewModel;

namespace TestProject4
{
    [TestClass]
    public class StoreViewModelTests
    {
        private Mock<UserContext> _mockUserContext;
        private Mock<AppDbContext> _mockDbContext;
        private StoreViewModel _viewModel;
        private User _testUser;
        private List<Tovar> _testTovars;

        [TestInitialize]
        public void Setup()
        {
            _mockUserContext = new Mock<UserContext>();
            _mockDbContext = new Mock<AppDbContext>();

            _testUser = new User();
            _mockUserContext.Object.CurrentUser = _testUser;

            // Создание тестовых товаров с реальными путями из приложения
            _testTovars = new List<Tovar>
            {
                new Tovar
                {
                    Articul = "TEST1",
                    NaimenTovar = "Тестовый товар 1",
                    FotoTov = "/Resourses/Image/1.jpg", // Реальный путь из вашего кода
                    Price = 1000,
                    DeistvSkidka = 10,
                    KolvoNaSklad = 5
                },
                new Tovar
                {
                    Articul = "TEST2",
                    NaimenTovar = "Тестовый товар 2",
                    FotoTov = null, // Товар без фото - должна подставиться заглушка
                    Price = 2000,
                    DeistvSkidka = 20,
                    KolvoNaSklad = 0
                },
                new Tovar
                {
                    Articul = "TEST3",
                    NaimenTovar = "Тестовый товар 3",
                    FotoTov = "/Resourses/Image/3.jpg", // Реальный путь из вашего кода
                    Price = 3000,
                    DeistvSkidka = 5,
                    KolvoNaSklad = 10
                }
            };

            // Настройка mock DbSet
            var mockSet = new Mock<DbSet<Tovar>>();
            mockSet.As<IQueryable<Tovar>>().Setup(m => m.Provider).Returns(_testTovars.AsQueryable().Provider);
            mockSet.As<IQueryable<Tovar>>().Setup(m => m.Expression).Returns(_testTovars.AsQueryable().Expression);
            mockSet.As<IQueryable<Tovar>>().Setup(m => m.ElementType).Returns(_testTovars.AsQueryable().ElementType);
            mockSet.As<IQueryable<Tovar>>().Setup(m => m.GetEnumerator()).Returns(_testTovars.AsQueryable().GetEnumerator());

            _mockDbContext.Setup(c => c.Tovars).Returns(mockSet.Object);
        }

        [TestMethod]
        public void Constructor_LoadsTovarsFromDatabase()
        {
            // Arrange
            _testUser.Role = "Гость";

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.IsNotNull(_viewModel.Tovars);
            Assert.AreEqual(3, _viewModel.Tovars.Count);
            Assert.AreEqual("TEST1", _viewModel.Tovars[0].Articul);
            Assert.AreEqual("TEST2", _viewModel.Tovars[1].Articul);
            Assert.AreEqual("TEST3", _viewModel.Tovars[2].Articul);
        }

        [TestMethod]
        public void Constructor_WhenFotoTovIsNull_SetsDefaultPicture()
        {
            // Arrange
            _testUser.Role = "Гость";
            string expectedDefaultPath = "/Resourses/Image/picture.png"; // Путь из вашего кода

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.AreEqual(expectedDefaultPath, _viewModel.Tovars[1].FotoTov,
                "Для товара без фото должна подставиться заглушка picture.png");
            Assert.AreEqual("/Resourses/Image/1.jpg", _viewModel.Tovars[0].FotoTov);
            Assert.AreEqual("/Resourses/Image/3.jpg", _viewModel.Tovars[2].FotoTov);
        }

        [TestMethod]
        public void Constructor_WhenFotoTovHasValue_KeepsOriginalPath()
        {
            // Arrange
            _testUser.Role = "Гость";

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.AreEqual("/Resourses/Image/1.jpg", _viewModel.Tovars[0].FotoTov);
            Assert.AreEqual("/Resourses/Image/3.jpg", _viewModel.Tovars[2].FotoTov);
        }

        [TestMethod]
        public void Constructor_AllTovarsHaveValidPaths()
        {
            // Arrange
            _testUser.Role = "Гость";

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            foreach (var tovar in _viewModel.Tovars)
            {
                Assert.IsNotNull(tovar.FotoTov, $"У товара {tovar.Articul} отсутствует путь к изображению");
                Assert.IsTrue(tovar.FotoTov.StartsWith("/Resourses/Image/"),
                    $"Путь {tovar.FotoTov} должен начинаться с /Resourses/Image/");
            }
        }

        [TestMethod]
        public void Constructor_ForGuestUser_SetsFilterAndButtonsFalse()
        {
            // Arrange
            _testUser.Role = "Гость";

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.IsFalse(_viewModel.FilterVisibility);
            Assert.IsFalse(_viewModel.BtnVisibility);
        }

        [TestMethod]
        public void Constructor_ForManagerUser_SetsFilterTrueButtonsFalse()
        {
            // Arrange
            _testUser.Role = "Менеджер";

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.IsTrue(_viewModel.FilterVisibility);
            Assert.IsFalse(_viewModel.BtnVisibility);
        }

        [TestMethod]
        public void Constructor_ForAdminUser_SetsFilterAndButtonsTrue()
        {
            // Arrange
            _testUser.Role = "Администратор";

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.IsTrue(_viewModel.FilterVisibility);
            Assert.IsTrue(_viewModel.BtnVisibility);
        }

        [TestMethod]
        public void Constructor_ForAuthorizedClientUser_SetsFilterAndButtonsFalse()
        {
            // Arrange
            _testUser.Role = "Авторизованный клиент";

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.IsFalse(_viewModel.FilterVisibility);
            Assert.IsFalse(_viewModel.BtnVisibility);
        }

        [TestMethod]
        public void Constructor_WhenUserIsNull_SetsFilterAndButtonsFalse()
        {
            // Arrange
            _mockUserContext.Object.CurrentUser = null;

            // Act
            _viewModel = new StoreViewModel(_mockUserContext.Object, _mockDbContext.Object);

            // Assert
            Assert.IsFalse(_viewModel.FilterVisibility);
            Assert.IsFalse(_viewModel.BtnVisibility);
        }
    }
}
