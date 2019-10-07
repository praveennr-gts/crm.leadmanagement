using Gabriels.CRM.BusinessLayer.Help;
using Gabriels.CRM.DataAccessLayerContracts.Help;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Help
{
	[TestFixture]
	public class ConfluenceHelpBLTest
	{
		[Test]
		public async Task Test_GetAllTooltipsAsync()
		{
			//Arrange
			var confluenceHelpDAL = new Mock<IConfluenceHelpDAL>();
			var tooltipHtmlNodesProvider = new Mock<ITooltipHtmlNodesProvider>();

			confluenceHelpDAL.Setup(dal => dal.GetHelpPageAsync(It.IsAny<string>())).Returns(Task.FromResult(string.Empty));
			tooltipHtmlNodesProvider.Setup(provider => provider.GetNodesFromPageContent(It.IsAny<string>())).Returns(new List<Tuple<string, string>>
			{
				new Tuple<string, string>(string.Empty, string.Empty)
			});

			var confluenceHelpBL = new ConfluenceHelpBL(confluenceHelpDAL.Object, tooltipHtmlNodesProvider.Object);

			//Act
			var result = await confluenceHelpBL.GetAllTooltipsAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetTooltipAsync()
		{
			//Arrange
			var confluenceHelpDAL = new Mock<IConfluenceHelpDAL>();
			var tooltipHtmlNodesProvider = new Mock<ITooltipHtmlNodesProvider>();

			confluenceHelpDAL.Setup(dal => dal.GetHelpPageAsync(It.IsAny<string>())).Returns(Task.FromResult(string.Empty));
			tooltipHtmlNodesProvider.Setup(provider => provider.GetNodesFromPageContent(It.IsAny<string>())).Returns(new List<Tuple<string, string>>
			{
				new Tuple<string, string>(string.Empty, string.Empty)
			});

			var confluenceHelpBL = new ConfluenceHelpBL(confluenceHelpDAL.Object, tooltipHtmlNodesProvider.Object);

			//Act
			var result = await confluenceHelpBL.GetTooltipAsync(It.IsAny<string>(), string.Empty);

			//Assert
			Assert.IsNotNull(result);
		}
	}
}