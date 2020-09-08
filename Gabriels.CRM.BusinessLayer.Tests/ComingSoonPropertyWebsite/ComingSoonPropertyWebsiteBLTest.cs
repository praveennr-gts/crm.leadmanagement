using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ComingSoonPropertyWebsite
{
	[TestFixture]
	public class ComingSoonPropertyWebsiteBLTest
	{
		[Test]
		public void Test_MatchActiveListingAsync()
		{
			//Arrange
			var comingSoonPropertyWebsiteDAL = new Mock<IComingSoonPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var comingSoonPropertyWebsiteBL = new ComingSoonPropertyWebsiteBL(comingSoonPropertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await comingSoonPropertyWebsiteBL.MatchActiveListingAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
		[Test]
		public void Test_DeactivateAsync()
		{
			//Arrange
			var comingSoonPropertyWebsiteDAL = new Mock<IComingSoonPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var comingSoonPropertyWebsiteBL = new ComingSoonPropertyWebsiteBL(comingSoonPropertyWebsiteDAL.Object, applicationUserProvider.Object);
			
			//Act
			AsyncTestDelegate testDelegate = async () => await comingSoonPropertyWebsiteBL.DeactivateAsync(It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
		[Test]
		public async Task Test_GetComingSoonPropertyWebsiteAsync()
		{
			//Arrange
			var comingSoonPropertyWebsiteDAL = new Mock<IComingSoonPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			comingSoonPropertyWebsiteDAL.Setup(dal => dal.GetComingSoonPropertyWebsiteAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new ComingSoonPropertyWebsiteDataInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var comingSoonPropertyWebsiteBL = new ComingSoonPropertyWebsiteBL(comingSoonPropertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await comingSoonPropertyWebsiteBL.GetComingSoonPropertyWebsiteAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
		[Test]
		public async Task Test_GetMatchedActiveListingsAsync()
		{
			//Arrange
			var comingSoonPropertyWebsiteDAL = new Mock<IComingSoonPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			comingSoonPropertyWebsiteDAL.Setup(dal => dal.GetMatchedActiveListingsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ListingInfo>>(new List<ListingInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var comingSoonPropertyWebsiteBL = new ComingSoonPropertyWebsiteBL(comingSoonPropertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await comingSoonPropertyWebsiteBL.GetMatchedActiveListingsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
		[Test]
		public async Task Test_CreateComingSoonPropertyWebsiteRequestAsync()
		{
			//Arrange
			var comingSoonPropertyWebsiteDAL = new Mock<IComingSoonPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			// int , int , string , string , string , string , string , string , string , bool , DateTime , string 
			comingSoonPropertyWebsiteDAL.Setup(dal => dal.CreateComingSoonPropertyWebsiteRequestAsync(
							It.IsAny<int>(), 
							It.IsAny<int>(), 
							It.IsAny<string>(), 
							It.IsAny<string>(), 
							It.IsAny<string>(), 
							It.IsAny<string>(), 
							It.IsAny<string>(), 
							It.IsAny<string>(), 
							It.IsAny<string>(), 
							It.IsAny<bool>(), 
							It.IsAny<DateTime>(),
							It.IsAny<int>(),
							It.IsAny<string>()))
				.Returns(Task.FromResult(new ComingSoonPropertyWebsiteDataInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			var comingSoonPropertyWebsiteBL = new ComingSoonPropertyWebsiteBL(comingSoonPropertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await comingSoonPropertyWebsiteBL.CreateComingSoonPropertyWebsiteRequestAsync(It.IsAny<int>(),
							It.IsAny<string>(),
							It.IsAny<string>(),
							It.IsAny<string>(),
							It.IsAny<string>(),
							It.IsAny<string>(),
							It.IsAny<string>(),
							It.IsAny<string>(),
							It.IsAny<bool>(),
							It.IsAny<DateTime>(),
							It.IsAny<int>(),
							It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}

