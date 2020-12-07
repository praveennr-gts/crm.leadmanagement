using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Files;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayerContracts.Files;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Files
{
	[TestFixture]
	public class FilesBLTest
	{
		[Test]
		public async Task Test_GetFilesAsync()
		{
			//Arrange
			var filesDAL = new Mock<IFilesDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			filesDAL.Setup(dal => dal.GetFilesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>())).Returns(Task.FromResult(Enumerable.Empty<UploadedFileInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var filesBL = new FilesBL(filesDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await filesBL.GetFilesAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetFileTagsAsync()
		{
			//Arrange
			var filesDAL = new Mock<IFilesDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			filesDAL.Setup(dal => dal.GetFileTagsAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<string>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var filesBL = new FilesBL(filesDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await filesBL.GetFileTagsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
