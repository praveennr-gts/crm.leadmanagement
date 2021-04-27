using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Teams;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Teams;
using Gabriels.CRM.DataAccessLayerContracts.Teams;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Teams
{
	[TestFixture]
	public class TeamsBLTest
	{
		[Test]
		public async Task Test_GetTeamsAsync()
		{
			//Arrange
			var teamsDAL = new Mock<ITeamsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			teamsDAL.Setup(dal => dal.GetTeamsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<TeamInfo>, int>(Enumerable.Empty<TeamInfo>(), 0)));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var teamsBL = new TeamsBL(teamsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await teamsBL.GetTeamsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetTeamAgentsByTeamIdAsync()
		{
			var teamsDAL = new Mock<ITeamsDAL>();
			teamsDAL.Setup(dal => dal.GetTeamAgentsByTeamIdAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(Enumerable.Empty<AgentInfo>()));

			var teamsBL = new TeamsBL(teamsDAL.Object);

			//Act
			var result = await teamsBL.GetTeamAgentsByTeamIdAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
