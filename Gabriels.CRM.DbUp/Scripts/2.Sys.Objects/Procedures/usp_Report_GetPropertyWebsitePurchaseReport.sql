SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetPropertyWebsitePurchaseReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
AS
BEGIN
	IF ISNULL(@EndDate, '') = ''
		OR @StartDate = @EndDate
		SET @EndDate = DATEADD(ms, - 2, DATEADD(dd, 1, DATEDIFF(dd, 0, @StartDate)))
	SET @EndDate = DATEADD(ms, - 2, DATEADD(dd, 1, DATEDIFF(dd, 0, @EndDate)))

	--SELECT DATEADD(ms, -2, DATEADD(dd, 1, DATEDIFF(dd, 0, GetDate())))
	DECLARE @PropertyWebsiteMonthly INT
		,@PropertyWebsiteAnnual INT
		,@CustomDomainPurchased INT
		,@SSLCertficatesPurchased INT
		,@TotalRevenue DECIMAL(10, 2)

	SELECT @PropertyWebsiteMonthly = Count(1)
	FROM Payments_Logs A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
		AND B.Active = 'Y'
		AND B.DefaultContext = 1
	WHERE A.IdPaymentType = 5
		AND A.PaymentStatus IN (
			'paid'
			,'canceled'
			)
		AND A.DateCreated >= @StartDate
		AND A.DateCreated <= @EndDate
		AND B.IdAccountGroup = @IdAccountGroup

	SELECT @PropertyWebsiteAnnual = Count(1)
	FROM Payments_Logs A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
		AND B.Active = 'Y'
		AND B.DefaultContext = 1
	WHERE A.IdPaymentType = 6
		AND A.PaymentStatus IN (
			'paid'
			,'canceled'
			)
		AND A.DateCreated >= @StartDate
		AND A.DateCreated <= @EndDate
		AND B.IdAccountGroup = @IdAccountGroup

	SELECT @CustomDomainPurchased = Count(1)
	FROM Payments_Logs A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
		AND B.Active = 'Y'
		AND B.DefaultContext = 1
	WHERE A.IdPaymentType = 10
		AND A.PaymentStatus IN (
			'paid'
			,'canceled'
			)
		AND A.DateCreated >= @StartDate
		AND A.DateCreated <= @EndDate
		AND B.IdAccountGroup = @IdAccountGroup

	SELECT @SSLCertficatesPurchased = Count(1)
	FROM Payments_Logs A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
		AND B.Active = 'Y'
		AND B.DefaultContext = 1
	WHERE A.IdPaymentType = 8
		AND A.PaymentStatus IN (
			'paid'
			,'canceled'
			)
		AND A.DateCreated >= @StartDate
		AND A.DateCreated <= @EndDate
		AND B.IdAccountGroup = @IdAccountGroup

	SET @TotalRevenue = (@PropertyWebsiteMonthly * 7) + (@PropertyWebsiteAnnual * 28) + (@CustomDomainPurchased * 15) + (@SSLCertficatesPurchased * 15)

	SELECT @PropertyWebsiteMonthly AS 'Monthly Website Purchased'
		,@PropertyWebsiteAnnual AS 'Annual Website Purchased'
		,@PropertyWebsiteMonthly + @PropertyWebsiteAnnual AS 'Total Website Purchased'
		,@CustomDomainPurchased AS 'Custom Domains Purchased'
		,@SSLCertficatesPurchased AS 'SSL Certificates Purchased'
		,CONVERT(VARCHAR, @TotalRevenue) + ' $' AS 'Total Revenue'
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPropertyWebsitePurchaseReport
	TO [crm]