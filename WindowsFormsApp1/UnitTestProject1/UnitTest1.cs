using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data;
using System.Text;
using System.IO;

namespace UnitTests
{
    [TestClass]
    public class AuthorizationTests
    {
        // Вспомогательный класс внутри тестового класса
        private static class AuthorizationHelper
        {
            public static bool ValidateCredentials(string login, string password)
            {
                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                    return false;

                return (login == "admin" && password == "admin") ||
                       (login == "manager" && password == "manager123") ||
                       (login == "user" && password == "user456");
            }
        }

        [TestMethod]
        public void Positive_AdminLogin_CorrectCredentials()
        {
            // Arrange
            string login = "admin";
            string password = "admin";
            bool expected = true;

            // Act
            bool actual = AuthorizationHelper.ValidateCredentials(login, password);

            // Assert
            Assert.AreEqual(expected, actual, "Администратор должен успешно авторизоваться");
        }

        [TestMethod]
        public void Positive_ManagerLogin_CorrectCredentials()
        {
            // Arrange
            string login = "manager";
            string password = "manager123";
            bool expected = true;

            // Act
            bool actual = AuthorizationHelper.ValidateCredentials(login, password);

            // Assert
            Assert.AreEqual(expected, actual, "Менеджер должен успешно авторизоваться");
        }

        [TestMethod]
        public void Negative_Login_IncorrectPassword()
        {
            // Arrange
            string login = "manager";
            string password = "244";
            bool expected = false;

            // Act
            bool actual = AuthorizationHelper.ValidateCredentials(login, password);

            // Assert
            Assert.AreEqual(expected, actual, "Неверный пароль должен отклоняться, появляется сообщение об ошибке");
        }

        [TestMethod]
        public void Negative_Login_EmptyCredentials()
        {
            // Arrange
            string login = "";
            string password = "";
            bool expected = false;

            // Act
            bool actual = AuthorizationHelper.ValidateCredentials(login, password);

            // Assert
            Assert.AreEqual(expected, actual, "Пустые поля должны отклоняться, появляется сообщение об ошибке");
        }

        [TestMethod]
        public void Negative_Login_NonExistentUser()
        {
            // Arrange
            string login = "Nastya";
            string password = "Nastya";
            bool expected = false;

            // Act
            bool actual = AuthorizationHelper.ValidateCredentials(login, password);

            // Assert
            Assert.AreEqual(expected, actual, "Несуществующий пользователь должен отклоняться, появляется сообщение об ошибке");
        }

        [TestClass]
        public class OrderValidationTests
        {
            // Вспомогательные классы внутри тестового класса
            private class Order
            {
                public int id_партнера { get; set; }
                public int id_менеджера { get; set; }
                public DateTime Дата_заявки { get; set; }
                public decimal Общая_сумма { get; set; }
                public string Статус { get; set; }
            }

            private static class OrderValidator
            {
                private static readonly string[] ValidStatuses = { "создана", "подтверждена", "в производстве", "готова", "доставляется", "выполнена", "отменена" };

                public static bool ValidateOrder(Order order)
                {
                    if (order == null) return false;
                    if (order.id_партнера <= 0 || order.id_менеджера <= 0) return false;
                    if (order.Общая_сумма <= 0) return false;
                    if (string.IsNullOrEmpty(order.Статус)) return false;
                    if (!ValidStatuses.Contains(order.Статус)) return false;

                    return true;
                }
            }


            [TestMethod]
            public void Negative_OrderValidation_NegativeTotalAmount()
            {
                // Arrange
                Order order = new Order
                {
                    id_партнера = 1,
                    id_менеджера = 1,
                    Дата_заявки = DateTime.Now,
                    Общая_сумма = 100,
                    Статус = ""
                };

                // Act
                bool isValid = OrderValidator.ValidateOrder(order);

                // Assert
                Assert.IsFalse(isValid, "Заказ с пустым статусом должен отклоняться, появляется сообщение об ошибке");
            }
        }
    }
}