using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Testimonials;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Testimonials;
using Gabriels.CRM.DataAccessLayerContracts.Testimonials;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Testimonials
{
	[TestFixture]
	class TestimonialBLTest
	{
		public TestimonialBL testimonialBL;
		public Mock<Context> context;
		public Mock<ITestimonialDAL> testimonialDAL;
		public Mock<IApplicationUserProvider> appUserProvider;
		public Mock<ITimeZoneBL> timezoneBL;

		[SetUp]
		public void Setup()
		{
			testimonialDAL = new Mock<ITestimonialDAL>();
			context = new Mock<Context>();
			appUserProvider = new Mock<IApplicationUserProvider>();
			timezoneBL = new Mock<ITimeZoneBL>();
			testimonialBL = new TestimonialBL(testimonialDAL.Object, appUserProvider.Object, timezoneBL.Object);
		}

		[Test]
		public async Task Test_GetTestimonialsAsync()
		{

			//Arrange
			testimonialDAL.Setup(dal => dal.GetTestimonialsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<TestimonialInfo>()));

			//Act
			var result = await testimonialBL.GetTestimonialsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_RequestTestimonialAsync()
		{
			//Arrange
			testimonialDAL.Setup(dal => dal.RequestTestimonialAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await testimonialBL.RequestTestimonialAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ResendTestimonialAsync()
		{
			//Arrange
			testimonialDAL.Setup(dal => dal.ResendTestimonialAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await testimonialBL.ResendTestimonialAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual(true, result);
		}
	}
}
