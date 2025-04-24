using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.StripePayments;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayerContracts.StripePayments;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.StripePayments
{
    public class StripePaymentsBL : BaseBL, IStripePaymentsBL
    {
        private const string OrderSuccess = "OrderSuccess";

        private readonly IStripePaymentsDAL _stripePaymentsDAL;
        private readonly IAccountBL _accountBL;
        private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;
        private readonly IConfigurationBL _configurationBL;

        public StripePaymentsBL(IStripePaymentsDAL stripePaymentsDAL, IAccountBL accountBL, IDynamicDataProviderFactory dynamicDataProviderFactory, IConfigurationBL configurationBL)
        {
            _stripePaymentsDAL = stripePaymentsDAL;
            _accountBL = accountBL;
            _dynamicDataProviderFactory = dynamicDataProviderFactory;
            _configurationBL = configurationBL;
        }

        public async Task<StripePayment> GetConfigurationPaymentTypeAsync(PaymentType paymentType)
        {
            var paymentTypeName = Enum.GetName(typeof(PaymentType), paymentType);
            var result = await _stripePaymentsDAL.GetConfigurationPaymentTypeAsync(paymentTypeName);

            return Mapper.Map<StripePayment>(result);
        }

        public async Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing, string subscriptionId, string idAgent, string stripePriceId)
        {
            return await _stripePaymentsDAL.AddPaymentLogEntryAsync(idAppUser, idPaymentType, idListing, subscriptionId, idAgent, stripePriceId);
        }

        public async Task<PaymentLog> GetPaymentLogEntryAsync(string stripeSessionId)
        {
            var result = await _stripePaymentsDAL.GetPaymentLogEntryAsync(stripeSessionId);
            return Mapper.Map<PaymentLog>(result);
        }

        public async Task<IEnumerable<PaymentLog>> GetSubscriptionByIdAsync(string subscriptionId)
        {
            var result = await _stripePaymentsDAL.GetSubscriptionByIdAsync(subscriptionId);
            return Mapper.Map<IEnumerable<PaymentLog>>(result);
        }

        public async Task<int> UpdatePaymentLogEntryAsync(string invoiceId, string invoiceStatus, string subscriptionId,
	        string paymentStatus, string paymentIntentStatus, DateTime? subscriptionEndDate, string idAgent,
	        string idListing)
        {
	        return await _stripePaymentsDAL.UpdatePaymentLogEntryAsync(invoiceId, invoiceStatus, subscriptionId,
		        paymentStatus, paymentIntentStatus, subscriptionEndDate, idAgent, idListing);
        }

        public async Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus, DateTime subscriptionEndDate)
        {
            return await _stripePaymentsDAL.UpdateSubscriptionEndDateAsync(subscriptionId, paymentStatus, subscriptionEndDate);
        }

        public async Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate)
        {
            return await _stripePaymentsDAL.CancelSubscriptionAsync(subscriptionId, subscriptionEndDate);
        }

        public async Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate)
        {
            return await _stripePaymentsDAL.MarkUncollectibleSubscriptionAsync(subscriptionId, subscriptionEndDate);
        }        

        public async Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing, string idAgent)
        {
            return await _stripePaymentsDAL.CheckPaymentAsPaidByPaymentTypeAsync(idPaymentType, idAppUser, idListing, idAgent);
        }

        public async Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser, string idListing)
        {
            return await _stripePaymentsDAL.CheckSubscriptionPlanAsUpgradeAsync(subscriptionPlanType, idAppUser, idListing);
        }

        public async Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing)
        {
            return await _stripePaymentsDAL.GetMonthlyPlanSubscriptionIdForCancelAsync(idAppUser, idListing);
        }

        public async Task<IEnumerable<PaymentLog>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId, string idListing, bool isSingleInvoiceSubscription)
        {
            var result = await _stripePaymentsDAL.GetMultipleSubscriptionsForCancelByIdAsync(subscriptionId, idListing, isSingleInvoiceSubscription);
            return Mapper.Map<IEnumerable<PaymentLog>>(result);
        }

        public async Task<SubscriptionCreateResponse> CreateStripeSubscription(ApplicationUser currentUser, int? subscriptionPlanType, bool addCustomDomain, bool addSSLCertificate, string idListing, string paymentBehavior, string promoCode, ProductType productType, string idAgent)
        {
            string promoCodeId = null; 
            if (!string.IsNullOrWhiteSpace(promoCode))
            {
                promoCodeId = await CheckAndGetPromoCode(currentUser, promoCode);
                if(promoCodeId == null)
                {
                    return new SubscriptionCreateResponse
                    {
                        Status = false,
                        Message = "Invalid promoCode"
                    };
                }                
            }
            
            // if idListing is not IsNullOrWhiteSpace, it's a property website, else agent website
            var isPropertyWebsite = productType == ProductType.PropertyWebsite;
            var isBrokerWebsite = productType == ProductType.BrokerWebsite;
            var isBrokerAgentWebsite = productType == ProductType.BrokerAgentWebsite;
            var prodCustomDom = isPropertyWebsite ? PaymentType.PropertyWebsiteCustomDomain : PaymentType.AgentWebsiteCustomDomain;
            var prodSSLCert = isPropertyWebsite ? PaymentType.PropertyWebsiteSSLCertificate : PaymentType.AgentWebsiteSSLCertificate;

            // if user chooses Monthly plan, it's true, else false.
            var isMonSub = subscriptionPlanType == (int)SubscriptionPlanType.Monthly;
            var prodMonPayType = isPropertyWebsite ? PaymentType.MonthlyPropertyWebsite : PaymentType.MonthlyAgentWebsite;
            var prodAnnPayType = isPropertyWebsite ? PaymentType.AnnualPropertyWebsite : PaymentType.AnnualAgentWebsite;
            var prodSubPayType = isBrokerAgentWebsite ? PaymentType.BrokerAgentWebsite : isBrokerWebsite ? PaymentType.MonthlyBrokerWebsite : isMonSub ? prodMonPayType : prodAnnPayType;
            const PaymentType prodBrokerWebsiteAgent = PaymentType.BrokerWebsiteAgent;
            const PaymentType prodBrokerWebsiteMLS = PaymentType.BrokerWebsiteMLS;
            //var prodBrokerAgentWebsite = PaymentType.BrokerAgentWebsite;
            //var prodBrokerTeamWebsite = PaymentType.BrokerTeamWebsite;
            var isEnableBrokerWebsite = _configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableBrokerWebsite);
            var isApplyProration = isEnableBrokerWebsite && isMonSub;

            // if user chooses various interval(month and year) items it's true, else false.
            var isVariousIntervalItems = isMonSub && (addCustomDomain || addSSLCertificate);

            // Create or retrieve a customer
            // If customerId exists for current user retrieve customer, else create a stripe customer for current user and save CustomerId in DB.
            var customer = await CreateOrRetrieveStripeCustomer(currentUser);

            var subscriptionItems = new List<SubscriptionItemOptions>();
            var displayItems = new Dictionary<string, long>();
            long total = 0;

            // Create monthly/annual propertywebsite/agentwebsite
            var stripePlanPayment = new StripePayment();
            if (subscriptionPlanType != null && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodSubPayType, currentUser.IdAppUser, idListing, idAgent))
            {
                stripePlanPayment = await GetConfigurationPaymentTypeAsync(prodSubPayType);
                subscriptionItems.Add(new SubscriptionItemOptions { Price = stripePlanPayment.StripePriceId });

                displayItems.Add(stripePlanPayment.DisplayName, stripePlanPayment.Cost);
                total += stripePlanPayment.Cost;
            }

            // A custom domain add for purchase, if user chooses custom domain and it's not purchased yet.
            var customDomainPayment = new StripePayment();
            addCustomDomain = addCustomDomain && (!isPropertyWebsite || !await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteCustomDomain, currentUser.IdAppUser, idListing, idAgent));
            if (addCustomDomain)
            {
                customDomainPayment = await GetConfigurationPaymentTypeAsync(prodCustomDom);
                if (!isVariousIntervalItems)
                {
                    subscriptionItems.Add(new SubscriptionItemOptions { Price = customDomainPayment.StripePriceId });
                }

                displayItems.Add(customDomainPayment.DisplayName, customDomainPayment.Cost);
                total += customDomainPayment.Cost;
            }

            // A SSLCertificate add for purchase, if user chooses SSLCertificate and it's not purchased yet.
            var sslPayment = new StripePayment();
            addSSLCertificate = addSSLCertificate && (!isPropertyWebsite || !await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteSSLCertificate, currentUser.IdAppUser, idListing, idAgent));
            if (addSSLCertificate)
            {
                sslPayment = await GetConfigurationPaymentTypeAsync(prodSSLCert);
                if (!isVariousIntervalItems)
                {
                    subscriptionItems.Add(new SubscriptionItemOptions { Price = sslPayment.StripePriceId });
                }

                displayItems.Add(sslPayment.DisplayName, sslPayment.Cost);
                total += sslPayment.Cost;
            }

            var brokerWebsiteAgentPayment = new StripePayment();
            if (isBrokerWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerWebsiteAgent, currentUser.IdAppUser, null, idAgent))
            {
                brokerWebsiteAgentPayment = await GetConfigurationPaymentTypeAsync(prodBrokerWebsiteAgent);
                if (!isVariousIntervalItems)
                {
                    subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerWebsiteAgentPayment.StripePriceId });
                }                
            }

            var brokerWebsiteMlsPayment = new StripePayment();
            if (isBrokerWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerWebsiteMLS, currentUser.IdAppUser, null, idAgent))
            {
                brokerWebsiteMlsPayment = await GetConfigurationPaymentTypeAsync(prodBrokerWebsiteMLS);
                if (!isVariousIntervalItems)
                {
                    subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerWebsiteMlsPayment.StripePriceId });
                }
            }

            //var brokerAgentWebsitePayment = new StripePayment();
            //if (isBrokerAgentWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerAgentWebsite, currentUser.IdAppUser, null, idAgent))
            //{
            //    brokerAgentWebsitePayment = await GetConfigurationPaymentTypeAsync(prodBrokerAgentWebsite);
            //    if (!isVariousIntervalItems)
            //    {
            //        subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerAgentWebsitePayment.StripePriceId });
            //    }
            //}

            //if (isBrokerWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerTeamWebsite, currentUser.IdAppUser, null))
            //{
            //    var brokerTeamWebsitePayment = await GetConfigurationPaymentTypeAsync(prodBrokerTeamWebsite);
            //    if (!isVariousIntervalItems)
            //    {
            //        subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerTeamWebsitePayment.StripePriceId });
            //    }
            //}

            // Create the subscription
            // Note: we're expanding the Subscription's latest invoice and that invoice's payment_intent so we can pass it to the front end to confirm the payment
            var subscriptionOptions = new SubscriptionCreateOptions
            {
                Customer = customer.Id,
                Items = subscriptionItems,
                /* Automatically save the payment method to the subscription when the first payment is successful. */
                PaymentSettings = customer.InvoiceSettings.DefaultPaymentMethodId == null ? new SubscriptionPaymentSettingsOptions { SaveDefaultPaymentMethod = "on_subscription" } : null,
                PaymentBehavior = paymentBehavior,
                PromotionCode = promoCodeId,
                BillingCycleAnchorConfig = isApplyProration ? new SubscriptionBillingCycleAnchorConfigOptions { DayOfMonth = 1} : null,
                ProrationBehavior = isApplyProration ? "always_invoice" : "none",
            };

            subscriptionOptions.AddExpand("latest_invoice.payment_intent");
            subscriptionOptions.AddExpand("pending_setup_intent");

            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.CreateAsync(subscriptionOptions);

            // Create monthly/annual propertywebsite/agentwebsite            
            if (subscriptionPlanType != null && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodSubPayType, currentUser.IdAppUser, idListing, idAgent))
            {
                await AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePlanPayment.IdPaymentType, idListing, subscription.Id, idAgent, stripePlanPayment.StripePriceId);
            }

            //To add customDomain payment in Payments_Logs table, if user chooses custom domain and it's not purchased yet.
            if (addCustomDomain && !isVariousIntervalItems)
            {
                await AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodCustomDom, idListing, subscription.Id, idAgent, customDomainPayment.StripePriceId);
            }

            //To add SSLCertificate payment in Payments_Logs table, if user chooses SSLCertificate and it's not purchased yet.
            if (addSSLCertificate && !isVariousIntervalItems)
            {
                await AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodSSLCert, idListing, subscription.Id, idAgent, sslPayment.StripePriceId);
            }

            if (isBrokerWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerWebsiteAgent, currentUser.IdAppUser, null, idAgent))
            {
                await AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodBrokerWebsiteAgent, null, subscription.Id, idAgent, brokerWebsiteAgentPayment.StripePriceId);
            }

            if (isBrokerWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerWebsiteMLS, currentUser.IdAppUser, null, idAgent))
            {
                await AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodBrokerWebsiteMLS, null, subscription.Id, idAgent, brokerWebsiteMlsPayment.StripePriceId);
            }

            //if (isBrokerAgentWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerAgentWebsite, currentUser.IdAppUser, null, idAgent))
            //{
            //    await AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodBrokerAgentWebsite, null, subscription.Id, idAgent, brokerAgentWebsitePayment.StripePriceId);
            //}

            //if (isBrokerWebsite && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodBrokerTeamWebsite, currentUser.IdAppUser, null))
            //{
            //    await AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodBrokerTeamWebsite, null, subscription.Id);
            //}

            if (paymentBehavior == null && subscription.Status == "active")
            {
	            await UpdatePaymentLogEntryAsync(subscription.LatestInvoice?.PaymentIntent?.Invoice?.Id,
		            subscription.LatestInvoice?.PaymentIntent?.Invoice?.Status, subscription.Id, "paid",
		            subscription.LatestInvoice?.PaymentIntent?.PaymentMethodTypes?.FirstOrDefault(),
		            subscription.CurrentPeriodEnd, idAgent, idListing);
            }

            return new SubscriptionCreateResponse
            {
                Subscription = subscription,
                DisplayItems = displayItems,
                Total = total,
                PaymentMethod = customer.InvoiceSettings.DefaultPaymentMethodId,
                Status = true,
            };
        }

        public async Task<Customer> CreateOrRetrieveStripeCustomer(ApplicationUser currentUser)
        {
            var customerService = new CustomerService();

            // if customer exists in Stripe, for current user, retrieve it
            if (!string.IsNullOrWhiteSpace(currentUser.StripeCustomerId))
            {
                return await customerService.GetAsync(currentUser.StripeCustomerId);
            }

            // create customer in Stripe, for current user
            var customerCreateOptions = new CustomerCreateOptions
            {
                Email = currentUser.Email,
                Name = currentUser.Name,
                Metadata = new Dictionary<string, string> { { "IdAppUser", currentUser.IdAppUser.ToString() } }
            };
            var customer = await customerService.CreateAsync(customerCreateOptions);

            // save StripeCustomerId in our DB
            await _accountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token, stripeCustomerId: customer.Id);
            _dynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
            _dynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;

            return customer;
        }

        public async Task UpdateStripeCustomerDefaultPaymentMethod(ApplicationUser currentUser, string paymentMethod)
        {
            if (string.IsNullOrWhiteSpace(paymentMethod)) { return; }

            // Update customer default_payment_method on stripe
            var customerService = new CustomerService();
            var options = new CustomerUpdateOptions { InvoiceSettings = new CustomerInvoiceSettingsOptions { DefaultPaymentMethod = paymentMethod } };
            await customerService.UpdateAsync(currentUser.StripeCustomerId, options);

            // TODO: Is this necessary?
            // Save user default_payment_method on DB
            //await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token, stripeDefaultPaymentMethodId: paymentMethod);
            //DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
            //DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
            //currentUser = AuthenticationManager.CurrentUser;
        }

        public async Task<string> CheckAndGetPromoCode(ApplicationUser currentUser, string promoCode)
        {
	        var stripeCustomer = new Customer();

	        // Get promoCode
	        var promotionCodes = await GetPromoCodes(promoCode);

	        var isValidPromoCode = promotionCodes != null && promotionCodes.Any();

	        if (isValidPromoCode) // To check promoCode and Coupon is Active.
	        {
		        isValidPromoCode = promotionCodes.Any(p => p.Active && p.Coupon.Valid);
	        }

	        if (isValidPromoCode) // To check promoCode is eligible for a customer.
	        {
		        stripeCustomer = await CreateOrRetrieveStripeCustomer(currentUser);
		        isValidPromoCode = promotionCodes.Any(p => p.CustomerId == null || p.CustomerId == stripeCustomer.Id);
	        }

	        if (isValidPromoCode) // To check promoCode is eligible for customer's first time transaction.
	        {
		        var paymentIntentListOptions = new PaymentIntentListOptions { Customer = stripeCustomer.Id, Limit = 1 };
		        var paymentIntentService = new PaymentIntentService();
		        var paymentIntents = await paymentIntentService.ListAsync(paymentIntentListOptions);
		        isValidPromoCode = promotionCodes.Any(p => p.Restrictions.FirstTimeTransaction == false || !paymentIntents.Any());
	        }

	        return isValidPromoCode ? promotionCodes.FirstOrDefault()?.Id : null;
        }

        public async Task<StripeList<PromotionCode>> GetPromoCodes(string promoCode)
        {
	        if (string.IsNullOrWhiteSpace(promoCode))
	        {
		        return null;
	        }

	        var options = new PromotionCodeListOptions { Code = promoCode, Limit = 1 };
	        var service = new PromotionCodeService();
	        var promoCodes = await service.ListAsync(options);

	        return promoCodes;
        }

        public async Task<DateTime?> GetStripeSubscriptionEndDate(bool isSubscription, Session stripeSession)
        {
            if (!isSubscription || string.IsNullOrWhiteSpace(stripeSession.SubscriptionId))
            {
                return null;
            }

            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.GetAsync(stripeSession.SubscriptionId);

            return subscription?.CurrentPeriodEnd;
        }

        public string GetResponseMessage(string action, int idPaymentType, bool isPropertyWebsite, string websiteUrl)
        {
            if (action != OrderSuccess)
            {
                return "<html><body><h1>Payment was unsuccessful. You were not charged.</h1></body></html>";
            }

            if (isPropertyWebsite)
            {
                return $"<html><body><h1>Congratulations on purchasing your Property Website. Here is the link to your website: {websiteUrl}</h1></body></html>";
            }

            switch (idPaymentType)
            {
	            case (int)PaymentType.FullVelocity:
	            {
		            return "<html><body><h1>Thank you for purchasing Velocity CRM!</h1></body></html>";
	            }

	            case (int)PaymentType.AgentWebsiteCustomDomain:
	            case (int)PaymentType.PropertyWebsiteCustomDomain:
	            {
		            return "<html><body><h1>Thank you for purchasing Custom Domain!</h1></body></html>";
	            }

	            case (int)PaymentType.PropertyWebsiteSSLCertificate:
	            case (int)PaymentType.AgentWebsiteSSLCertificate:
	            {
		            return "<html><body><h1>Thank you for purchasing SSL Certificate!</h1></body></html>";
	            }

	            default:
	            {
		            return "<html><body><h1>Thank you for purchasing Agent Website!</h1></body></html>";
	            }
            }
        }

        public async Task HandleStripeSubscriptionCanceled(Subscription stripeSubscription)
        {
            await MarkUncollectibleSubscriptionAsync(stripeSubscription.Id, stripeSubscription.CurrentPeriodEnd);
        }

        public async Task<SubscriptionCreateResponse> ActivateAgentWebsiteSubscription(ApplicationUser currentUser, string idAgent)
        {
            var singleInvoiceSubscriptionId = await GetSingleInvoiceSubscriptionIdAsync(currentUser.IdAppUser);
            if (string.IsNullOrWhiteSpace(singleInvoiceSubscriptionId))
            {
                return await CreateStripeSubscription(currentUser, (int)SubscriptionPlanType.Monthly,
                            false, false, null, "default_incomplete", null, ProductType.BrokerAgentWebsite, idAgent);
            }

            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.GetAsync(singleInvoiceSubscriptionId);
            var displayItems = new Dictionary<string, long>();
            long total = 0;
            var brokerAgentWebsitePayment = await GetConfigurationPaymentTypeAsync(PaymentType.BrokerAgentWebsite);

            if (!await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.BrokerAgentWebsite, currentUser.IdAppUser, null, idAgent))
            {
	            displayItems.Add(brokerAgentWebsitePayment.DisplayName, brokerAgentWebsitePayment.Cost);
	            total += brokerAgentWebsitePayment.Cost;
            }

            return new SubscriptionCreateResponse
            {
	            Subscription = subscription,
	            DisplayItems = displayItems,
	            Total = total,
	            PaymentMethod = subscription.DefaultPaymentMethodId,
	            Status = true,
	            IsSingleInvoiceSubscription = true
            };
        }

        public async Task<bool> DeactivateAgentWebsiteSubscription(ApplicationUser currentUser, string idAgent)
        {
	        var singleInvoiceSubscriptionId = await GetSingleInvoiceSubscriptionIdAsync(currentUser.IdAppUser);
	        var paymentLogs = await GetSubscriptionByIdAsync(singleInvoiceSubscriptionId);

	        var paymentLog = paymentLogs.FirstOrDefault(x => x.SubscriptionId == singleInvoiceSubscriptionId && x.IdAgent == idAgent && x.PaymentStatus == "paid");

	        if (paymentLog != null)
	        {
		        var subscriptionService = new SubscriptionService();
		        var subscription = await subscriptionService.GetAsync(singleInvoiceSubscriptionId);
		        var brokerAgentWebsitePayment = await GetConfigurationPaymentTypeAsync(PaymentType.BrokerAgentWebsite);
		        var subscriptionItems = new List<SubscriptionItemOptions>();
		        var options = new SubscriptionUpdateOptions();

		        if (subscription.Items.Any(x => x.Price.Id == brokerAgentWebsitePayment.StripePriceId))
		        {
			        var subscriptionItem = subscription.Items.FirstOrDefault(x => x.Price.Id == brokerAgentWebsitePayment.StripePriceId);
			        if (subscriptionItem != null)
			        {
				        subscriptionItems.Add(new SubscriptionItemOptions { Id = subscriptionItem.Id, Quantity = subscriptionItem.Quantity - 1 });
			        }

			        options.Items = subscriptionItems;
			        options.ProrationBehavior = "none";
			        var service = new SubscriptionService();
			        await service.UpdateAsync(subscription.Id, options);
			        await UpdatePaymentLogEntryAsync(subscription.LatestInvoice?.PaymentIntent?.Invoice?.Id,
				        subscription.LatestInvoice?.PaymentIntent?.Invoice?.Status, subscription.Id, "canceled",
				        subscription.LatestInvoice?.PaymentIntent?.PaymentMethodTypes?.FirstOrDefault(),
				        DateTime.Now, idAgent, null);

			        return true;
		        }
	        }

	        return false;
        }

        public async Task<string> GetSingleInvoiceSubscriptionIdAsync(int idAppUser)
        {
            return await _stripePaymentsDAL.GetSingleInvoiceSubscriptionIdAsync(idAppUser);
        }

        public async Task<SubscriptionCreateResponse> CreateBrokerWebsiteSubscription(ApplicationUser currentUser)
        {
	        var singleInvoiceSubscriptionId = await GetSingleInvoiceSubscriptionIdAsync(currentUser.IdAppUser);

	        if (string.IsNullOrWhiteSpace(singleInvoiceSubscriptionId))
	        {
		        return await CreateStripeSubscription(currentUser, (int)SubscriptionPlanType.Monthly,
			        false, false, null, "default_incomplete", null, ProductType.BrokerWebsite, null);
	        }

	        var subscriptionService = new SubscriptionService();
	        var subscription = await subscriptionService.GetAsync(singleInvoiceSubscriptionId);
	        var displayItems = new Dictionary<string, long>();
	        long total = 0;
	        var monthlyBrokerWebsitePayment = await GetConfigurationPaymentTypeAsync(PaymentType.MonthlyBrokerWebsite);

	        if (!await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.MonthlyBrokerWebsite, currentUser.IdAppUser, null, null))
	        {
		        displayItems.Add(monthlyBrokerWebsitePayment.DisplayName, monthlyBrokerWebsitePayment.Cost);
		        total += monthlyBrokerWebsitePayment.Cost;
	        }

	        return new SubscriptionCreateResponse
	        {
		        Subscription = subscription,
		        DisplayItems = displayItems,
		        Total = total,
		        PaymentMethod = subscription.DefaultPaymentMethodId,
		        Status = true,
		        IsSingleInvoiceSubscription = true
	        };
        }

        public async Task<SubscriptionCreateResponse> CreatePropertyWebsiteSubscription(ApplicationUser currentUser, int? subscriptionPlanType,
	        bool addCustomDomain, bool addSSLCertificate, string idListing, string promoCode)
        {
	        var singleInvoiceSubscriptionId = await GetSingleInvoiceSubscriptionIdAsync(currentUser.IdAppUser);
	        if (string.IsNullOrWhiteSpace(singleInvoiceSubscriptionId) || subscriptionPlanType == (int)SubscriptionPlanType.Annual)
	        {
		        return await CreateStripeSubscription(currentUser, subscriptionPlanType, addCustomDomain, addSSLCertificate, idListing, "default_incomplete", promoCode, ProductType.PropertyWebsite, null);
	        }

	        var subscriptionService = new SubscriptionService();
	        var subscription = await subscriptionService.GetAsync(singleInvoiceSubscriptionId);
	        var displayItems = new Dictionary<string, long>();
	        long total = 0;

	        if (!await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.MonthlyPropertyWebsite, currentUser.IdAppUser, idListing, null))
	        {
		        var monthlyPropertyWebsitePayment = await GetConfigurationPaymentTypeAsync(PaymentType.MonthlyPropertyWebsite);
		        displayItems.Add(monthlyPropertyWebsitePayment.DisplayName, monthlyPropertyWebsitePayment.Cost);
		        total += monthlyPropertyWebsitePayment.Cost;
	        }

	        if (addCustomDomain && !await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteCustomDomain, currentUser.IdAppUser, idListing, null))
	        {
		        var customDomainPayment = await GetConfigurationPaymentTypeAsync(PaymentType.PropertyWebsiteCustomDomain);
		        displayItems.Add(customDomainPayment.DisplayName, customDomainPayment.Cost);
		        total += customDomainPayment.Cost;
	        }

	        if (addSSLCertificate && !await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteSSLCertificate, currentUser.IdAppUser, idListing, null))
	        {
		        var sslPayment = await GetConfigurationPaymentTypeAsync(PaymentType.PropertyWebsiteSSLCertificate);
		        displayItems.Add(sslPayment.DisplayName, sslPayment.Cost);
		        total += sslPayment.Cost;
	        }

	        return new SubscriptionCreateResponse
	        {
		        Subscription = subscription,
		        DisplayItems = displayItems,
		        Total = total,
		        PaymentMethod = subscription.DefaultPaymentMethodId,
		        Status = true,
		        IsSingleInvoiceSubscription = true
	        };
        }

        public async Task<string> GetStripeCustomerPaymentMethod(ApplicationUser currentUser)
        {
            if (string.IsNullOrWhiteSpace(currentUser.StripeCustomerId))
            {
	            return null;
            }

            // if customer exists in Stripe, for current user, retrieve it
			var customerService = new CustomerService();
            var customer = await customerService.GetAsync(currentUser.StripeCustomerId);

            return customer.InvoiceSettings.DefaultPaymentMethodId;
        }

        public async Task<IEnumerable<ProductSubscription>> GetAllActiveSubscriptionsAsync(int idAppUser)
        {
            return Mapper.Map<IEnumerable<ProductSubscription>>(await _stripePaymentsDAL.GetAllActiveSubscriptionsAsync(idAppUser));
        }

        public async Task<PaymentMethod> GetCustomerDefaultPaymentMethod(ApplicationUser currentUser)
        {
            var customer = new Customer();
            if (!string.IsNullOrWhiteSpace(currentUser.StripeCustomerId))
            {
                var customerService = new CustomerService();
                customer = await customerService.GetAsync(currentUser.StripeCustomerId);
            }

            if (string.IsNullOrWhiteSpace(customer.InvoiceSettings?.DefaultPaymentMethodId))
            {
                return null;
            }

			// TODO: Do we need to modify below?
			// Explanation: the current implementation retrieves a StripeAccount's Payment Method, correct?
			// To retrieve a payment method attached to a customer, we should use the following: https://docs.stripe.com/api/payment_methods/customer?lang=dotnet
			var pmService = new PaymentMethodService();
            return pmService.Get(customer.InvoiceSettings.DefaultPaymentMethodId);
        }

        public async Task<bool> CancelPropertyWebsiteWithoutStripeAsync(string idListing)
        {
            return await _stripePaymentsDAL.CancelPropertyWebsiteWithoutStripeAsync(idListing) > 0;
        }

        public async Task<Tuple<Dictionary<string, long>, long>> GetCheckoutItems(ApplicationUser currentUser, int productType, int? subscriptionPlanType, bool addCustomDomain, bool addSSLCertificate, string idListing, string idAgent)
        {
            var displayItems = new Dictionary<string, long>();
            long total = 0;
            var isPropertyWebsite = productType == (int)ProductType.PropertyWebsite;
            var isBrokerWebsite = productType == (int)ProductType.BrokerWebsite;
            var isBrokerAgentWebsite = productType == (int)ProductType.BrokerAgentWebsite;
            var prodCustomDom = isPropertyWebsite ? PaymentType.PropertyWebsiteCustomDomain : PaymentType.AgentWebsiteCustomDomain;
            var prodSSLCert = isPropertyWebsite ? PaymentType.PropertyWebsiteSSLCertificate : PaymentType.AgentWebsiteSSLCertificate;

            // if user chooses Monthly plan, it's true, else false.
            var isMonSub = subscriptionPlanType == (int)SubscriptionPlanType.Monthly;
            var prodMonPayType = isPropertyWebsite ? PaymentType.MonthlyPropertyWebsite : PaymentType.MonthlyAgentWebsite;

            var prodAnnPayType = isPropertyWebsite ? PaymentType.AnnualPropertyWebsite : PaymentType.AnnualAgentWebsite;
            var prodSubPayType = isBrokerAgentWebsite ? PaymentType.BrokerAgentWebsite : isBrokerWebsite ? PaymentType.MonthlyBrokerWebsite : isMonSub ? prodMonPayType : prodAnnPayType;
            
            if (subscriptionPlanType != null && !await CheckPaymentAsPaidByPaymentTypeAsync((int)prodSubPayType, currentUser.IdAppUser, idListing, idAgent))
            {
                var stripePlanPayment = await GetConfigurationPaymentTypeAsync(prodSubPayType);
                displayItems.Add(stripePlanPayment.DisplayName, stripePlanPayment.Cost);
                total += stripePlanPayment.Cost;
            }

            // A custom domain add for purchase, if user chooses custom domain and it's not purchased yet.           
            addCustomDomain = addCustomDomain && (!isPropertyWebsite || !await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteCustomDomain, currentUser.IdAppUser, idListing, idAgent));
            if (addCustomDomain)
            {
                var customDomainPayment = await GetConfigurationPaymentTypeAsync(prodCustomDom);
                displayItems.Add(customDomainPayment.DisplayName, customDomainPayment.Cost);
                total += customDomainPayment.Cost;
            }

            // A SSLCertificate add for purchase, if user chooses SSLCertificate and it's not purchased yet.            
            addSSLCertificate = addSSLCertificate && (!isPropertyWebsite || !await CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteSSLCertificate, currentUser.IdAppUser, idListing, idAgent));
            if (addSSLCertificate)
            {
                var sslPayment = await GetConfigurationPaymentTypeAsync(prodSSLCert);
                displayItems.Add(sslPayment.DisplayName, sslPayment.Cost);
                total += sslPayment.Cost;
            }
            return new Tuple<Dictionary<string, long>, long> (displayItems, total);
        }
    }
}
