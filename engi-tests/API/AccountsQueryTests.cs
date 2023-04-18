using Xunit;
using Engi.Substrate.Server.Types;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GraphQL;
using Moq;

namespace Engi.Substrate.Tests
{
    public class AccountsQueryTests
    {
        // Test for removing the 10-account limit
        [Fact]
        public async Task AccountsQuery_NoAccountLimit()
        {
            // Arrange
            var accountsQuery = new AccountsQuery();
            var addresses = Enumerable.Range(1, 15).Select(i => $"address{i}").ToArray();

            // Create a mock IResolveFieldContext<object?>
            var contextMock = new Mock<IResolveFieldContext<object?>>();
            contextMock.Setup(c => c.GetArgument<string[]>("addresses")).Returns(addresses);

            // Act
            var result = await accountsQuery.CheckExistenceAsync(contextMock.Object);

            // Assert
            Assert.NotNull(result);
            var accountExistenceList = result as List<AccountExistence>;
            Assert.NotNull(accountExistenceList);
            Assert.Equal(15, accountExistenceList.Count);
        }
    }
}
