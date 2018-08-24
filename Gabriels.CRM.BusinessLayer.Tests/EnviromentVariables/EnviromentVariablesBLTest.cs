using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.EnviromentVariables;
using Gabriels.CRM.DataAccessLayerContracts.EnviromentVariables;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.EnviromentVariables
{
	[TestFixture]
	public class EnviromentVariablesBLTest
	{
		[Test]
		public async Task Test_GetEnvironmentVariableAsync()
		{
			var environmentVariablesDAL = new Mock<IEnviromentVariablesDAL>();

			environmentVariablesDAL.Setup(dal => dal.GetEnvironmentVariableAsync(It.IsAny<String>()))
				.Returns(Task.FromResult(String.Empty));

			var environmentVariablesBL = new EnviromentVariablesBL(environmentVariablesDAL.Object);

			//Act
			var result = await environmentVariablesBL.GetEnvironmentVariableAsync(It.IsAny<String>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
