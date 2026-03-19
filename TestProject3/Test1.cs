using Microsoft.EntityFrameworkCore;
using Moq;
using ToyShop.Data;
using ToyShop.Model;
using ToyShop.Services;
using ToyShop.ViewModel;

namespace TestProject3
{
    [TestClass]
    public class AuthViewModelTests
    {
        private Mock<UserContext> _mockUserContext;
        private Mock<IServiceProvider> _mockServiceProvider;
        private Mock<AppDbContext> _mockDbContext;
        private AuthViewModel _viewModel;

        [TestInitialize]
        public void Setup()
        {
            _mockUserContext = new Mock<UserContext>();
            _mockServiceProvider = new Mock<IServiceProvider>();
            _mockDbContext = new Mock<AppDbContext>();

            // Настройка mock-базы данных с тестовыми пользователями
            var users = new List<User>
        {
            new User { Login = "test@mail.com", Password = "password123", Role = "Администратор", Fio = "Тестов Тест Тестович" },
            new User { Login = "user@mail.com", Password = "userpass", Role = "Авторизованный клиент", Fio = "Клиентов Клиент Клиентович" }
        }.AsQueryable();

            var mockSet = new Mock<DbSet<User>>();
            mockSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(users.Provider);
            mockSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(users.Expression);
            mockSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(users.ElementType);
            mockSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

            _mockDbContext.Setup(c => c.Users).Returns(mockSet.Object);

            _viewModel = new AuthViewModel(_mockUserContext.Object, _mockServiceProvider.Object, _mockDbContext.Object);
        }

        [TestMethod]
        public async Task LoginAsync_WithValidCredentials_UpdatesUserContext()
        {
            // Arrange
            _viewModel.Login = "test@mail.com";
            _viewModel.Password = "password123";

            // Act
            await _viewModel.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.IsNotNull(_mockUserContext.Object.CurrentUser);
            Assert.AreEqual("test@mail.com", _mockUserContext.Object.CurrentUser.Login);
            Assert.AreEqual("Администратор", _mockUserContext.Object.CurrentUser.Role);
        }

        [TestMethod]
        public async Task LoginAsync_WithInvalidCredentials_DoesNotUpdateUserContext()
        {
            // Arrange
            _viewModel.Login = "wrong@mail.com";
            _viewModel.Password = "wrongpass";

            // Act
            await _viewModel.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.IsNull(_mockUserContext.Object.CurrentUser);
        }

        [TestMethod]
        public async Task LoginAsync_WithEmptyFields_DoesNotUpdateUserContext()
        {
            // Arrange
            _viewModel.Login = "";
            _viewModel.Password = "";

            // Act
            await _viewModel.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.IsNull(_mockUserContext.Object.CurrentUser);
        }

        [TestMethod]
        public void LoginAsGuest_SetsGuestUser()
        {
            // Act
            _viewModel.LoginAsGuestCommand.Execute(null);

            // Assert
            Assert.IsNotNull(_mockUserContext.Object.CurrentUser);
            Assert.AreEqual("Гость", _mockUserContext.Object.CurrentUser.Role);
        }
    }
}
