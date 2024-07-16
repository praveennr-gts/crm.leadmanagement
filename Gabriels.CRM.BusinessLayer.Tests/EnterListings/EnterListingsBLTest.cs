using Gabriels.CRM.BusinessLayer.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.EnterListings;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.EnterListings
{
    [TestFixture]
    public class EnterListingsBLTest
    {
        public EnterListingsBL enterListingsBL;
        public Mock<IEnterListingsDAL> enterListingsDAL;
        public Mock<IApplicationUserProvider> appUserProvider;
        public Mock<ApplicationUser> appUser;
        public Mock<Context> context;
        public Mock<ITimeZoneBL> timeZoneBL;       


        [SetUp]
        public void Setup()
        {
            enterListingsDAL = new Mock<IEnterListingsDAL>();
            appUser = new Mock<ApplicationUser>();
            appUserProvider = new Mock<IApplicationUserProvider>();
            context = new Mock<Context>();
            timeZoneBL = new Mock<ITimeZoneBL>();

            appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
            appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
            enterListingsBL = new EnterListingsBL(enterListingsDAL.Object, appUserProvider.Object, timeZoneBL.Object);
        }

        [Test]
        public async Task Test_GetListingTypesAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetListingTypesAsync()).Returns(Task.FromResult(new List<ListingTypeInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetListingTypesAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetListingStatusAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetListingStatusAsync()).Returns(Task.FromResult(new List<ListingStatusInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetListingStatusAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetPropertyTypesAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetPropertyTypesAsync()).Returns(Task.FromResult(new List<ListingPropertyTypeInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetPropertyTypesAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetFinancialTimePeriodsAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetFinancialTimePeriodsAsync()).Returns(Task.FromResult(new List<FinancialTimePeriodInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetFinancialTimePeriodsAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetOpenhouseTimesAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetOpenhouseTimesAsync()).Returns(Task.FromResult(new List<OpenhouseTimeInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetOpenhouseTimesAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetOpenhouseTypesAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetOpenhouseTypesAsync()).Returns(Task.FromResult(new List<OpenhouseTypeInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetOpenhouseTypesAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetPhoneTypesAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetPhoneTypesAsync()).Returns(Task.FromResult(new List<PhoneTypeInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetPhoneTypesAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetLanguagesAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetLanguagesAsync()).Returns(Task.FromResult(new List<LanguageInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetLanguagesAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_SaveEnterListingAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.SaveEnterListingAsync(It.IsAny<EnterListingInfo>(), It.IsAny<int>())).Returns(Task.FromResult(new ListingInfo()));

            //Act
            var result = await enterListingsBL.SaveEnterListingAsync(It.IsAny<EnterListing>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetEnterListingByIdListingAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetEnterListingByIdListingAsync(It.IsAny<string>()))
                .Returns(Task.FromResult(new EnterListingInfo()));

            //Act
            var result = await enterListingsBL.GetEnterListingByIdListingAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetAmenitiesCategoryAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetAmenitiesCategoryAsync()).Returns(Task.FromResult(new List<AmenitiesCategoryInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetAmenitiesCategoryAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetAmenitiesAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetAmenitiesAsync(It.IsAny<string>())).Returns(Task.FromResult(new List<AmenitiesInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetAmenitiesAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_CheckEnterListingIsAvailableInCRMAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.CheckEnterListingIsAvailableInCRMAsync(It.IsAny<string>())).Returns(Task.FromResult(true));

            //Act
            var result = await enterListingsBL.CheckEnterListingIsAvailableInCRMAsync(It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_GetInActiveListingsAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetEnterListingsByStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>())).Returns(Task.FromResult(new Tuple<string, int>(It.IsAny<string>(), 0)));

            //Act
            var result = await enterListingsBL.GetEnterListingsByStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_DeleteInactiveListingAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.DeleteInactiveListingAsync(It.IsAny<string>())).Returns(Task.FromResult(1));

            //Act
            var result = await enterListingsBL.DeleteInactiveListingAsync(It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_CheckMLSIdExistsInDBAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.CheckMLSIdExistsInDBAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));

            //Act
            var result = await enterListingsBL.CheckMLSIdExistsInDBAsync(It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_GetRecentlyEnteredLocationByUserAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetRecentlyEnteredLocationByUserAsync(It.IsAny<int>())).Returns(Task.FromResult(new RecentlyEnteredLocationInfo()));

            //Act
            var result = await enterListingsBL.GetRecentlyEnteredLocationByUserAsync();

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetEnterListingsForPWMAsync()
        {
            //Arrange
            enterListingsDAL.Setup(dal => dal.GetEnterListingsForPWMAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(new List<ListingInfo>().AsEnumerable()));

            //Act
            var result = await enterListingsBL.GetEnterListingsForPWMAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

    }
}
