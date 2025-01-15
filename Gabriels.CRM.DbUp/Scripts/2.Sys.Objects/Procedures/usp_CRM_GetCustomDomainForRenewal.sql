SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetCustomDomainForRenewal]
AS
BEGIN
	BEGIN TRAN

	BEGIN TRY
		INSERT INTO Archive_CustomDomain_Renewal (
			[IdAppuser]
			,[DomainName]
			,[DomainExpiredDate]
			,[DateCreated]
			,[ProcessStatus]
			,[RetryStatus]
			)
		SELECT [IdAppuser]
			,[DomainName]
			,[DomainExpiredDate]
			,[DateCreated]
			,[ProcessStatus]
			,[RetryStatus]
		FROM [CustomDomain_Renewal] WITH (NOLOCK)
		WHERE (
				[ProcessStatus] = 1
				OR [RetryStatus] = 2
				)

		DELETE
		FROM [CustomDomain_Renewal]
		WHERE (
				[ProcessStatus] = 1
				OR [RetryStatus] = 2
				)

		SELECT DISTINCT a.DomainName
			,a.DateExpired
			,b.IdAppuser
		INTO #PropertyWebsiteRenewalDomain
		FROM [Listing_PropertyWebsite_CustomDomainDetails] a WITH (NOLOCK)
		INNER JOIN [Payments_Logs] b WITH (NOLOCK) ON a.SubscriptionId = b.SubscriptionId
		WHERE CONVERT(VARCHAR(10), a.DateExpired, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 121)
			AND b.PaymentStatus = 'paid'
			AND b.IdPaymentType = 10
			AND CONVERT(VARCHAR(10), b.SubscriptionEndDate, 121) >= CONVERT(VARCHAR(10), GETDATE(), 121)

		SELECT DISTINCT a.DomainName
			,b.SubscriptionEndDate AS DateExpired
			,b.IdAppuser
		INTO #AgentWebsiteRenewalDomain
		FROM AgentWebsite_Domain_Request a WITH (NOLOCK)
		INNER JOIN Payments_Logs b WITH (NOLOCK) ON a.IdAppuser = b.IdAppuser
		WHERE IsYourDomain = 0
			AND b.IdPaymentType = 7
			AND b.PaymentStatus = 'paid'
			AND CONVERT(VARCHAR(10), b.SubscriptionEndDate, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 121)

		UPDATE [CustomDomain_Renewal]
		SET RetryStatus = RetryStatus + 1
		FROM [CustomDomain_Renewal] a
		INNER JOIN [Listing_PropertyWebsite_CustomDomainDetails] b ON a.DomainName = b.DomainName
		WHERE a.ProcessStatus = 0
			AND CONVERT(VARCHAR(10), a.DomainExpiredDate, 121) = CONVERT(VARCHAR(10), b.DateExpired, 121)
			AND a.RetryStatus < 3

		UPDATE [CustomDomain_Renewal]
		SET RetryStatus = RetryStatus + 1
		FROM [CustomDomain_Renewal] a
		INNER JOIN [Payments_Logs] b ON a.IdAppuser = b.IdAppuser
		WHERE a.ProcessStatus = 0
			AND b.IdPaymentType = 7
			AND b.PaymentStatus = 'paid'
			AND CONVERT(VARCHAR(10), a.DomainExpiredDate, 121) = CONVERT(VARCHAR(10), b.SubscriptionEndDate, 121)
			AND a.RetryStatus < 3

		INSERT INTO [CustomDomain_Renewal] (
			IdAppuser
			,DomainName
			,DomainExpiredDate
			,DateCreated
			,ProcessStatus
			,RetryStatus
			)
		SELECT a.IdAppUser
			,a.DomainName
			,a.DateExpired
			,GETDATE()
			,0
			,0
		FROM #PropertyWebsiteRenewalDomain a
		LEFT JOIN [CustomDomain_Renewal] b ON a.DomainName = b.DomainName
		WHERE b.DomainName IS NULL
		
		UNION ALL
		
		SELECT a.IdAppUser
			,a.DomainName
			,a.DateExpired
			,GETDATE()
			,0
			,0
		FROM #AgentWebsiteRenewalDomain a
		LEFT JOIN [CustomDomain_Renewal] b ON a.DomainName = b.DomainName
		WHERE b.DomainName IS NULL

		SELECT DISTINCT DomainName
		FROM [CustomDomain_Renewal]
		WHERE ProcessStatus = 0
			AND RetryStatus < 3

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCustomDomainForRenewal
	TO [crm]