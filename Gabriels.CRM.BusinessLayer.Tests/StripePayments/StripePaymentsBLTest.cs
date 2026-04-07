using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.StripePayments;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.StripePayments;
using Gabriels.CRM.DataAccessLayerContracts.StripePayments;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;

namespace Gabriels.CRM.BusinessLayer.Tests.StripePayments
{
    [TestFixture]
    public class StripePaymentsBLTest
    {
        public StripePaymentsBL stripePaymentsBL;
        public Mock<IStripePaymentsDAL> stripePaymentsDAL;
        public Mock<IAccountBL> accountBL;
        public Mock<IDynamicDataProviderFactory> dynamicDataProviderFactory;
        public Mock<IApplicationUserProvider> appUserProvider;
        public Mock<ApplicationUser> appUser;
        public Mock<Context> context;
        public Mock<IConfigurationBL> configurationBL;

        [SetUp]
        public void Setup()
        {
            stripePaymentsDAL = new Mock<IStripePaymentsDAL>();
            appUser = new Mock<ApplicationUser>();
            accountBL = new Mock<IAccountBL>();
            dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();
            appUserProvider = new Mock<IApplicationUserProvider>();
            context = new Mock<Context>();
            configurationBL = new Mock<IConfigurationBL>();

            appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
            appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
            stripePaymentsBL = new StripePaymentsBL(stripePaymentsDAL.Object, accountBL.Object, dynamicDataProviderFactory.Object, configurationBL.Object);
        }

        [Test]
        public async Task Test_GetConfigurationPaymentTypeAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.GetConfigurationPaymentTypeAsync(It.IsAny<string>())).Returns(Task.FromResult(new StripePaymentInfo()));           

            //Act
            var result = await stripePaymentsBL.GetConfigurationPaymentTypeAsync(It.IsAny<PaymentType>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_AddPaymentLogEntryAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.AddPaymentLogEntryAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));

            //Act
            var result = await stripePaymentsBL.AddPaymentLogEntryAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetPaymentLogEntryAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.GetPaymentLogEntryAsync(It.IsAny<string>())).Returns(Task.FromResult(new PaymentLogInfo()));

            //Act
            var result = await stripePaymentsBL.GetPaymentLogEntryAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetSubscriptionByIdAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.GetSubscriptionByIdAsync(It.IsAny<string>())).Returns(Task.FromResult(new List<PaymentLogInfo>().AsEnumerable()));

            //Act
            var result = await stripePaymentsBL.GetSubscriptionByIdAsync(It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_UpdatePaymentLogEntryAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.UpdatePaymentLogEntryAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), 
                It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));

            //Act
            var result = await stripePaymentsBL.UpdatePaymentLogEntryAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_UpdateSubscriptionEndDateAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.UpdateSubscriptionEndDateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(Task.FromResult(1));

            //Act
            var result = await stripePaymentsBL.UpdateSubscriptionEndDateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_CancelSubscriptionAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.CancelSubscriptionAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));

            //Act
            var result = await stripePaymentsBL.CancelSubscriptionAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_MarkUncollectibleSubscriptionAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.MarkUncollectibleSubscriptionAsync(It.IsAny<string>(), It.IsAny<DateTime>())).Returns(Task.FromResult(1));

            //Act
            var result = await stripePaymentsBL.MarkUncollectibleSubscriptionAsync(It.IsAny<string>(), It.IsAny<DateTime>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_CheckPaymentAsPaidByPaymentTypeAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.CheckPaymentAsPaidByPaymentTypeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(true));
            
            //Act
            var result = await stripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_CheckSubscriptionPlanAsUpgradeAsync()
        {
            //Arrange            
            stripePaymentsDAL.Setup(dal => dal.CheckSubscriptionPlanAsUpgradeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
            
            //Act
            var result = await stripePaymentsBL.CheckSubscriptionPlanAsUpgradeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_GetMonthlyPlanSubscriptionIdForCancelAsync()
        {
            //Arrange
            stripePaymentsDAL.Setup(dal => dal.GetMonthlyPlanSubscriptionIdForCancelAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(string.Empty));
            
            //Act
            var result = await stripePaymentsBL.GetMonthlyPlanSubscriptionIdForCancelAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetMultipleSubscriptionsForCancelByIdAsync()
        {
            //Arrange
            stripePaymentsDAL.Setup(dal => dal.GetMultipleSubscriptionsForCancelByIdAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(Task.FromResult(new List<PaymentLogInfo>().AsEnumerable()));

            //Act
            var result = await stripePaymentsBL.GetMultipleSubscriptionsForCancelByIdAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_GetSubscriptionIdAsync()
        {
            //Arrange
            stripePaymentsDAL.Setup(dal => dal.GetSubscriptionIdAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(string.Empty));

            //Act
            var result = await stripePaymentsBL.GetSubscriptionIdAsync(It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
