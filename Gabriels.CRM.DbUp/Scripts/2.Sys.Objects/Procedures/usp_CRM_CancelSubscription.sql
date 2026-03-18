SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_CancelSubscription] @SubscriptionId VARCHAR(100)
	,@PaymentStatus VARCHAR(100) = NULL
	,@SubscriptionEndDate DATETIME = NULL
	,@IdListing VARCHAR(300) = NULL
	,@IdAgent VARCHAR(300) = NULL
AS
BEGIN
	DECLARE @StripeSessionId VARCHAR(100)
		,@IdPaymentType INT
		,@IdAppuser INT
		,@MonthlyExists BIT = 0
		,@AnnualExists BIT = 0
		,@AgentWebsiteMonthlyExists BIT = 0
		,@AgentWebsiteAnnualExists BIT = 0
		,@SubscriptionEndDateForUpgrade DATETIME
		,@Total INT
		,@SubscriptionIdForUpgrade VARCHAR(100)
		,@BrokerAgentWebsiteMonthlyExists BIT = 0
		,@BrokerAgentWebsiteAnnualExists BIT = 0

	SELECT @Total = COUNT(*)
	FROM Payments_Logs
	WHERE SubscriptionId = @SubscriptionId

	IF @Total > 1
	BEGIN
		SELECT @StripeSessionId = SubscriptionId
			,@IdPaymentType = IdPaymentType
			,@IdAppuser = IdAppuser
		FROM Payments_Logs
		WHERE SubscriptionId = @SubscriptionId
			AND IdPaymentType = 6
	END
	ELSE
	BEGIN
		SELECT @StripeSessionId = SubscriptionId
			,@IdPaymentType = IdPaymentType
			,@IdAppuser = IdAppuser
		FROM Payments_Logs
		WHERE SubscriptionId = @SubscriptionId
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND A.IdListing = @IdListing
				AND B.PaymentType = 'MonthlyPropertyWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @MonthlyExists = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND A.IdListing = @IdListing
				AND B.PaymentType = 'AnnualPropertyWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @AnnualExists = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND B.PaymentType = 'MonthlyAgentWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @AgentWebsiteMonthlyExists = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND B.PaymentType = 'AnnualAgentWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @AgentWebsiteAnnualExists = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND A.IdAgent = @IdAgent
				AND B.PaymentType = 'MonthlyBrokerAgentWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @BrokerAgentWebsiteMonthlyExists = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND A.IdAgent = @IdAgent
				AND B.PaymentType = 'AnnualBrokerAgentWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @BrokerAgentWebsiteAnnualExists = 1
	END

	IF @MonthlyExists = 1
		AND @AnnualExists = 1
	BEGIN
		SELECT @SubscriptionEndDateForUpgrade = A.SubscriptionEndDate
			,@SubscriptionIdForUpgrade = A.SubscriptionId
		FROM Payments_Logs A
		INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
		WHERE A.IdAppUser = @IdAppuser
			AND A.IdListing = @IdListing
			AND B.PaymentType = 'AnnualPropertyWebsite'
			AND A.PaymentStatus = 'paid'
			AND A.SubscriptionEndDate > Getdate()
	END

	UPDATE Payments_Logs
	SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE SubscriptionId = @SubscriptionId
		AND (
			(
				IdListing = @IdListing
				AND ISNULL(@IdListing, '') <> ''
				)
			OR (
				IdAgent = @IdAgent
				AND ISNULL(@IdAgent, '') <> ''
				)
			OR (
				ISNULL(@IdListing, '') = ''
				AND ISNULL(@IdAgent, '') = ''
				)
			)

	IF @IdPaymentType IN (
			5
			,6
			)
	BEGIN
		IF @MonthlyExists = 1
			AND @AnnualExists = 1
		BEGIN
			UPDATE Listing_PropertyWebsite
			SET DateExpired = @SubscriptionEndDate
			WHERE IdListing = @IdListing

			UPDATE PropertyWebsiteRequest
			SET SubscriptionId = @SubscriptionIdForUpgrade
			WHERE IdListing = @IdListing
		END
		ELSE
		BEGIN
			INSERT INTO Archive_Listing_PropertyWebsite (
				IdPropertyWebsite
				,IdListing
				,ProcessStatus
				,WebsiteUrl
				,DedicatedDomain
				,Username
				,Password
				,ResponseLog
				,DateCreated
				,DateExpired
				,IdTemplate
				,IncludeBilling
				,InitialDedicatedDomain
				,RenewedDate
				,RedirectURL
				,DateAddedInitialDedicatedDomain
				,DateDeleted
				,PrimaryColor
				,IdWebsite
				)
			SELECT A.IdPropertyWebsite
				,A.IdListing
				,A.ProcessStatus
				,A.WebsiteUrl
				,A.DedicatedDomain
				,A.Username
				,A.Password
				,A.ResponseLog
				,A.DateCreated
				,A.DateExpired
				,A.IdTemplate
				,A.IncludeBilling
				,A.InitialDedicatedDomain
				,A.RenewedDate
				,A.RedirectURL
				,A.DateAddedInitialDedicatedDomain
				,GETDATE()
				,A.PrimaryColor
				,A.IdWebsite
			FROM Listing_PropertyWebsite A
			WHERE IdListing = @IdListing

			INSERT INTO Archive_PropertyWebsiteRequest (
				IdRequest
				,IdPropertyWebsite
				,IdListing
				,DateCreated
				,IdAppUser
				,ProcessStatus
				,CreateDomainName
				,ResetDomainName
				,DomainName
				,IdTemplate
				,ResponseLog
				,ListingAddress
				,RequestType
				,StripeSessionId
				,IdWebsite
				,SubscriptionId
				,PrimaryColor
				)
			SELECT IdRequest
				,IdPropertyWebsite
				,IdListing
				,DateCreated
				,IdAppUser
				,ProcessStatus
				,CreateDomainName
				,ResetDomainName
				,DomainName
				,IdTemplate
				,ResponseLog
				,ListingAddress
				,RequestType
				,StripeSessionId
				,IdWebsite
				,SubscriptionId
				,PrimaryColor
			FROM PropertyWebsiteRequest
			WHERE IdListing = @IdListing

			DELETE
			FROM Listing_PropertyWebsite
			WHERE IdListing = @IdListing

			DELETE
			FROM PropertyWebsiteRequest
			WHERE IdListing = @IdListing
		END
	END

	IF @MonthlyExists = 1
		AND @AnnualExists = 1
	BEGIN
		UPDATE Listing_PropertyWebsite
		SET DateExpired = @SubscriptionEndDateForUpgrade
		WHERE IdListing = @IdListing
	END
	ELSE
	BEGIN
		IF @IdPaymentType IN (
				5
				,6
				)
		BEGIN
			UPDATE Payments_Logs
			SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
				,DateUpdated = GETDATE()
				,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
			WHERE PaymentStatus = 'paid'
				AND IdAppUser = @IdAppuser
				AND IdPaymentType IN (
					8
					,10
					)
				AND SubscriptionEndDate > Getdate()
		END
	END

	IF (
			@AgentWebsiteMonthlyExists = 0
			AND @AgentWebsiteAnnualExists = 0
			)
		OR (
			@AgentWebsiteMonthlyExists = 0
			AND @AgentWebsiteAnnualExists = 1
			)
		OR (
			@AgentWebsiteMonthlyExists = 1
			AND @AgentWebsiteAnnualExists = 0
			)
	BEGIN
		IF @IdPaymentType IN (
				2
				,9
				)
		BEGIN
			UPDATE Payments_Logs
			SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
				,DateUpdated = GETDATE()
				,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
			WHERE PaymentStatus = 'paid'
				AND IdAppUser = @IdAppuser
				AND IdPaymentType IN (
					7
					,11
					)
				AND SubscriptionEndDate > Getdate()
		END
	END

	IF (
			@BrokerAgentWebsiteMonthlyExists = 0
			AND @BrokerAgentWebsiteAnnualExists = 0
			)
		OR (
			@BrokerAgentWebsiteMonthlyExists = 0
			AND @BrokerAgentWebsiteAnnualExists = 1
			)
		OR (
			@BrokerAgentWebsiteMonthlyExists = 1
			AND @BrokerAgentWebsiteAnnualExists = 0
			)
	BEGIN
		IF @IdPaymentType IN (
				15
				,16
				)
		BEGIN
			UPDATE Payments_Logs
			SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
				,DateUpdated = GETDATE()
				,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
			WHERE PaymentStatus = 'paid'
				AND IdAppUser = @IdAppuser
				AND IdPaymentType IN (17)
				AND SubscriptionEndDate > Getdate()
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CancelSubscription
	TO [crm]