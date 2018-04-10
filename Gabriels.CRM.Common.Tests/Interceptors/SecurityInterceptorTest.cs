using System.Linq;
using System.Reflection;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Interceptors;
using Gabriels.CRM.Common.Reflection;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.Common.Tests.Interceptors
{
	[TestFixture]
	public class SecurityInterceptorTest
	{
		[Test]
		public void Test_Intercept_WhenNullAttributes_DoNothing()
		{
			//Arrange
			var attrValidator = new Mock<IAuthorizationAttributeValidator>();
			var reflector = new Mock<IReflector>();
			var interceptor = new SecurityInterceptor(attrValidator.Object, reflector.Object);
			var invocation = new Mock<IInvocation>();

			reflector.Setup(refl => refl.GetAttributes<AuthorizeAttribute>(It.IsAny<MethodInfo>())).Returns(() => null);

			//Act

			//Assert
			Assert.DoesNotThrow(() => interceptor.Intercept(invocation.Object));
		}

		[Test]
		public void Test_Intercept_WhenEmptyAttributes_DoNothing()
		{
			//Arrange
			var attrValidator = new Mock<IAuthorizationAttributeValidator>();
			var reflector = new Mock<IReflector>();
			var interceptor = new SecurityInterceptor(attrValidator.Object, reflector.Object);
			var invocation = new Mock<IInvocation>();

			reflector.Setup(refl => refl.GetAttributes<AuthorizeAttribute>(It.IsAny<MethodInfo>())).Returns(Enumerable.Empty<AuthorizeAttribute>());

			//Act

			//Assert
			Assert.DoesNotThrow(() => interceptor.Intercept(invocation.Object));
		}
	}
}
