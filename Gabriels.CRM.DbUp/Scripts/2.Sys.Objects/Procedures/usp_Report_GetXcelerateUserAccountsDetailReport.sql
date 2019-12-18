SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetXcelerateUserAccountsDetailReport') IS NOT NULL
	DROP PROCEDURE usp_Report_GetXcelerateUserAccountsDetailReport
GO

CREATE PROCEDURE [dbo].[usp_Report_GetXcelerateUserAccountsDetailReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	---@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	SELECT b.IdWebsite
		,c.WebsiteName
		,a.FirstName + ' ' + a.LastName AS UserName
		,CASE 
			WHEN (RecordType > 2)
				THEN 'Admin'
			ELSE 'Agent'
			END AS UserType
		,a.DateCreated
		,a.DeactivatedDate
	FROM CRM.dbo.AppUser a WITH (NOLOCK)
	INNER JOIN CRM.dbo.Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
	INNER JOIN CRM.dbo.vw_Admin_Website c WITH (NOLOCK) ON b.IdWebsite = c.IdWebSite
	INNER JOIN dbo.GTS_CustomerInfo d ON b.IdWebsite = d.IdWebsite
	INNER JOIN dbo.lead e ON d.IdLead = e.IdLead
	INNER JOIN dbo.GTS_CustomerLaunch f ON e.IdLead = f.IdLead
	INNER JOIN Contact CT WITH (NOLOCK) ON CT.IdContact = e.IdContact
	WHERE IdLaunchStatus = 1200
		AND (
			A.Active = 'Y'
			OR (
				A.Active = 'N'
				AND Datepart(mm, dateadd(mm, 0, dateadd(dd, - DAY(@StartDate) + 1, @StartDate))) = Datepart(mm, dateadd(mm, 0, dateadd(dd, - DAY(DeactivatedDate) + 1, DeactivatedDate)))
				AND Datepart(YY, dateadd(mm, 0, dateadd(dd, - DAY(@StartDate) + 1, @StartDate))) = Datepart(YY, dateadd(mm, 0, dateadd(dd, - DAY(DeactivatedDate) + 1, DeactivatedDate)))
				)
			OR DATEADD(s, - 1, DATEADD(mm, DATEDIFF(m, 0, @StartDate) + 1, 0)) < a.DeactivatedDate
			)
		AND a.DateCreated < convert(DATE, dateadd(mm, 1, dateadd(dd, - DAY(@StartDate) + 1, @StartDate)))
		AND CT.IdContactStatus IN (
			1000
			,1200
			)
	ORDER BY c.WebsiteName
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetXcelerateUserAccountsDetailReport
	TO [crm]