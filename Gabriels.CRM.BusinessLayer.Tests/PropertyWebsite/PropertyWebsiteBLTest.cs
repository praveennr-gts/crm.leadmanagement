using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.PropertyWebsite
{
	using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
	using Gabriels.CRM.Common.Entities.Enums;
	using Gabriels.CRM.DataAccessLayer.Entities.Common;

	[TestFixture]
	public class PropertyWebsiteBLTest
	{
		[Test]
		public async Task Test_GetPropertyWebsiteAsync()
		{
			//Arrange
			var propertyWebsiteDAL = new Mock<IPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			
			propertyWebsiteDAL.Setup(dal => dal.GetPropertyWebsiteAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new PropertyWebsiteDataInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var propertyWebsiteBL = new PropertyWebsiteBL(propertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await propertyWebsiteBL.GetPropertyWebsiteAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
		[Test]
		public async Task Test_GetPropertyWebsiteThemesAsync()
		{
			//Arrange
			var propertyWebsiteDAL = new Mock<IPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			propertyWebsiteDAL.Setup(dal => dal.GetPropertyWebsiteThemesAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<PropertyWebsiteThemeInfo>>(new List<PropertyWebsiteThemeInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var propertyWebsiteBL = new PropertyWebsiteBL(propertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await propertyWebsiteBL.GetPropertyWebsiteThemesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CreatePropertyWebsiteRequestAsync()
		{
			//Arrange
			var propertyWebsiteDAL = new Mock<IPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			propertyWebsiteDAL.Setup(dal => dal.CreatePropertyWebsiteRequestAsync(
					It.IsAny<PropertyWebsiteRequestType>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new PropertyWebsiteDataInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser {Website = new Website()});

			var propertyWebsiteBL = new PropertyWebsiteBL(propertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await propertyWebsiteBL.CreatePropertyWebsiteRequestAsync(
				It.IsAny<PropertyWebsiteRequestType>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ExtendPropertyWebsiteExpirationDateAsync()
		{
			//Arrange
			var propertyWebsiteDAL = new Mock<IPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var accountDAL = new Mock<IAccountDAL>();

			propertyWebsiteDAL.Setup(dal => dal.ExtendPropertyWebsiteExpirationDateAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new PropertyWebsiteDataInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context { IdAppUserContext = 1 } });

			accountDAL.Setup(dal => dal.AddEmailNotification(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var propertyWebsiteBL = new PropertyWebsiteBL(propertyWebsiteDAL.Object, applicationUserProvider.Object, accountDAL.Object);

			//Act
			var result = await propertyWebsiteBL.ExtendPropertyWebsiteExpirationDateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetPropertyWebsiteForMainNavAsync()
		{
			//Arrange
			var propertyWebsiteDAL = new Mock<IPropertyWebsiteDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			propertyWebsiteDAL.Setup(dal => dal.GetPropertyWebsiteForMainNavAsync(It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<IEnumerable<PWListingInfo>>(new List<PWListingInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var propertyWebsiteBL = new PropertyWebsiteBL(propertyWebsiteDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await propertyWebsiteBL.GetPropertyWebsiteForMainNavAsync(new List<ListingES>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}
