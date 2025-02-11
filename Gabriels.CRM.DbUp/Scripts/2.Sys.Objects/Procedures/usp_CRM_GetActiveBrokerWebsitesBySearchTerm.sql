SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_GetActiveBrokerWebsitesBySearchTerm] @SearchTerm VARCHAR(30) = NULL
AS
BEGIN
	DECLARE @MonthlyBrokerWebsite_IdPaymentType INT

	SELECT @MonthlyBrokerWebsite_IdPaymentType = IdPaymentType
	FROM Configuration_PaymentTypes
	WHERE PaymentType = 'MonthlyBrokerWebsite'

	SELECT DISTINCT IdAppuser
	INTO #Active_BrokerClients
	FROM Payments_Logs WITH (NOLOCK)
	WHERE IdPaymentType = @MonthlyBrokerWebsite_IdPaymentType
		AND PaymentStatus = 'paid'
		AND CONVERT(VARCHAR(10), SubscriptionEndDate, 121) >= CONVERT(VARCHAR(10), GETDATE(), 121)

	SELECT DISTINCT c.IdWebsite
		,b.FirstName + ' ' + b.LastName AS ClientName
	INTO #Results
	FROM #Active_BrokerClients a
	INNER JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppuser = b.IdAppUser
	INNER JOIN Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE b.Active = 'Y'

	SELECT *
	FROM #Results
	WHERE ISNULL(@SearchTerm, '') = ''
		OR ClientName LIKE '%' + @SearchTerm + '%'
		OR IdWebsite LIKE '%' + @SearchTerm + '%'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetActiveBrokerWebsitesBySearchTerm
	TO [crm]