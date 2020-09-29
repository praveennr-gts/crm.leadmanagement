using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.MassEmail;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.MassEmail;
using Gabriels.CRM.DataAccessLayerContracts.MassEmail;
using Moq;
using NUnit.Framework;


namespace Gabriels.CRM.BusinessLayer.Tests.MassEmail
{
	[TestFixture]
	public class MassEmailBLTest
	{
		[Test]
		public async Task Test_GetMassEmailStatsAsync()
		{
			//Arrange
			var massEmailDAL = new Mock<IMassEmailDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			massEmailDAL.Setup(dal => dal.GetMassEmailStatsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<MassEmailStatsInfo>>(new List<MassEmailStatsInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var massEmailBL = new MassEmailBL(massEmailDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await massEmailBL.GetMassEmailStatsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
		[Test]
		public async Task Test_GetMassEmailClickThroughUrlStatsAsync()
		{
			//Arrange
			var massEmailDAL = new Mock<IMassEmailDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			massEmailDAL.Setup(dal => dal.GetMassEmailClickThroughUrlStatsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<MassEmailClickThroughUrlStatsInfo>>(new List<MassEmailClickThroughUrlStatsInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var massEmailBL = new MassEmailBL(massEmailDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await massEmailBL.GetMassEmailClickThroughUrlStatsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
		[Test]
		public async Task Test_GetMassEmailContactStatsAsync()
		{
			//Arrange
			var massEmailDAL = new Mock<IMassEmailDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();


			massEmailDAL.Setup(dal => dal.GetMassEmailContactStatsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult<Tuple<IEnumerable<MassEmailContactStatsInfo>, long>>(
						new Tuple<IEnumerable<MassEmailContactStatsInfo>, long>(new List<MassEmailContactStatsInfo>(), 0)));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context() });

			var massEmailBL = new MassEmailBL(massEmailDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await massEmailBL.GetMassEmailContactStatsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}


