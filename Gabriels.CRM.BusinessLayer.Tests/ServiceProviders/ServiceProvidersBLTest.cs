using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.ServiceProviders;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ServiceProviders;
using Gabriels.CRM.DataAccessLayerContracts.ServiceProviders;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ServiceProviders
{
	[TestFixture]
	public class ServiceProvidersBLTest
	{
		[Test]
		public async Task Test_GetServiceProviderByIdAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var serviceProvidersDAL = new Mock<IServiceProvidersDAL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			serviceProvidersDAL.Setup(dal => dal.GetServiceProviderByIdAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new ServiceProviderInfo()));

			var serviceProvidersBL = new ServiceProvidersBL(serviceProvidersDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await serviceProvidersBL.GetServiceProviderByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetServiceProvidersAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var serviceProvidersDAL = new Mock<IServiceProvidersDAL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { CurrentContext = new Context() });

			serviceProvidersDAL.Setup(dal => dal.GetServiceProvidersAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ServiceProviderInfo>>(new List<ServiceProviderInfo>()));

			var serviceProvidersBL = new ServiceProvidersBL(serviceProvidersDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await serviceProvidersBL.GetServiceProvidersAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetServiceProviderCategoriesAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var serviceProvidersDAL = new Mock<IServiceProvidersDAL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { CurrentContext = new Context() });

			serviceProvidersDAL.Setup(dal => dal.GetServiceProviderCategoriesAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ServiceProviderCategoryInfo>>(new List<ServiceProviderCategoryInfo>()));

			var serviceProvidersBL = new ServiceProvidersBL(serviceProvidersDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await serviceProvidersBL.GetServiceProviderCategoriesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddServiceProviderAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var serviceProvidersDAL = new Mock<IServiceProvidersDAL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { CurrentContext = new Context() });

			serviceProvidersDAL.Setup(dal => dal.AddServiceProviderAsync(It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var serviceProvidersBL = new ServiceProvidersBL(serviceProvidersDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await serviceProvidersBL.AddServiceProviderAsync(It.IsAny<int>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_UpdateServiceProviderAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var serviceProvidersDAL = new Mock<IServiceProvidersDAL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			serviceProvidersDAL.Setup(dal => dal.UpdateServiceProviderAsync(It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var serviceProvidersBL = new ServiceProvidersBL(serviceProvidersDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await serviceProvidersBL.UpdateServiceProviderAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_ReviewServiceProviderAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var serviceProvidersDAL = new Mock<IServiceProvidersDAL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			serviceProvidersDAL.Setup(dal => dal.ReviewServiceProviderAsync(It.IsAny<int>(),
					It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var serviceProvidersBL = new ServiceProvidersBL(serviceProvidersDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await serviceProvidersBL.ReviewServiceProviderAsync(It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetServiceProviderReviewsAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var serviceProvidersDAL = new Mock<IServiceProvidersDAL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			serviceProvidersDAL.Setup(dal => dal.GetServiceProviderReviewsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ServiceProviderReviewInfo>>(new List<ServiceProviderReviewInfo>()));

			var serviceProvidersBL = new ServiceProvidersBL(serviceProvidersDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await serviceProvidersBL.GetServiceProviderReviewsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
