using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using Gabriels.CRM.DataAccessLayerContracts.EnvironmentVariables;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.EnvironmentVariables
{
	[TestFixture]
	public class EnvironmentVariablesBLTest
	{
		[Test]
		public async Task Test_GetEnvironmentVariableAsync()
		{
			var environmentVariablesDAL = new Mock<IEnvironmentVariablesDAL>();

			environmentVariablesDAL.Setup(dal => dal.GetEnvironmentVariableAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(string.Empty));

			var environmentVariablesBL = new EnvironmentVariablesBL(environmentVariablesDAL.Object);

			//Act
			var result = await environmentVariablesBL.GetEnvironmentVariableAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
