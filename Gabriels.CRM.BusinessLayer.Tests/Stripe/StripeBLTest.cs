using Gabriels.CRM.BusinessLayer.Stripe;
using Moq;
using NUnit.Framework;
using Stripe.Checkout;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Stripe
{
    [TestFixture]
    public class StripeBLTest
    {        

        [Test]
        public async Task Test_GetSubscriptionEndDateAsync()
        {
            //Arrange
            var stripeBL = new StripeBL();

            //Act            
            var result = await stripeBL.GetSubscriptionEndDateAsync(It.IsAny<bool>(), It.IsAny<Session>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public async Task Test_EndSubscriptionAfterOneYearAsync()
        {
            //Arrange
            var stripeBL = new StripeBL();

            //Act            
            var result = await stripeBL.EndSubscriptionAfterOneYearAsync(It.IsAny<bool>(), It.IsAny<Session>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
