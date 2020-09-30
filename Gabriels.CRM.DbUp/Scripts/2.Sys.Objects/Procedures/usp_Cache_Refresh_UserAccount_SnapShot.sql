SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_Refresh_UserAccount_SnapShot') IS NOT NULL
	DROP PROCEDURE usp_Cache_Refresh_UserAccount_SnapShot
GO

CREATE PROCEDURE [dbo].[usp_Cache_Refresh_UserAccount_SnapShot]
AS
BEGIN
 	
 	SET NOCOUNT ON;
 	
 	SELECT 
		b.IdWebsite,
 		c.WebsiteName,
 		COUNT(*) AS TotalUser,
 		SUM(
			CASE 
				WHEN (
						(a.RecordType > 2 AND a.Active = 'Y') 
						OR (
								A.Active = 'N' 
								AND a.RecordType>2 
								AND (
										(
											DATEPART(mm, DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE()))) 
												= DATEPART(mm, DATEADD(mm, 0, DATEADD(dd, -DAY(DeactivatedDate) + 1, DeactivatedDate)))
											AND DATEPART(YY, DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE())))
												= DATEPART(YY, DATEADD(mm, 0, DATEADD(dd, -DAY(DeactivatedDate) + 1, DeactivatedDate)))
										)
										OR DATEADD(s, -1, DATEADD(mm, DATEDIFF(m, 0, GETDATE() - 1) + 1, 0)) < a.DeactivatedDate
									)
							)
						)
					THEN 1 
					ELSE 0 
				END
			) AS ActiveAdminAccount,
 		SUM( 
			CASE 
				WHEN (
						(a.RecordType = 2 AND a.Active = 'Y') 
						OR (
								A.Active = 'N' 
								AND a.RecordType = 2 
								AND (
										(
											DATEPART(mm, DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE())))
												= DATEPART(mm, DATEADD(mm, 0, DATEADD(dd, -DAY(DeactivatedDate) + 1, DeactivatedDate)))
											AND DATEPART(YY, DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE()))) 
												= DATEPART(YY, DATEADD(mm, 0, DATEADD(dd, -DAY(DeactivatedDate) + 1, DeactivatedDate)))
										) 
										OR DATEADD(s, -1, DATEADD(mm, DATEDIFF(m, 0, GETDATE() - 1) + 1, 0)) < a.DeactivatedDate
									)
							)
						)
					THEN 1 
					ELSE 0 
				END 
			) AS ActiveAgentAccount,
		SUM( 
				CASE 
					WHEN (
							a.RecordType > 2 
							AND a.Active = 'N' 
							AND DeactivatedDate < CONVERT(VARCHAR(10), DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE())), 101) 
						) 
					THEN 1 
					ELSE 0 
				END 
			) AS InactiveAdminAccount,
 		SUM( 
				CASE 
					WHEN (
							a.RecordType = 2 
							AND a.Active = 'N' 
							AND DeactivatedDate < CONVERT(VARCHAR(10), DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE())), 101) 
						) 
					THEN 1 
					ELSE 0 
				END 
			) AS InactiveAgentAccount,
 		f.DateCreated as LaunchDate
 	INTO #TEMP
 	FROM dbo.vw_AppUser_AppUserContexts a WITH(NOLOCK)
 		INNER JOIN dbo.Cache_ParentAccounts b WITH(NOLOCK)
 			ON a.IdAccount = b.IdAccount 
			AND a.IdAccountGroup = b.IdAccountGroup
			AND a.DefaultContext = 1
 		INNER JOIN dbo.vw_Admin_Website c WITH(NOLOCK)
 			ON b.IdWebsite=c.IdWebSite
 		INNER JOIN dbo.GTS_CustomerInfo d
 			ON b.IdWebsite = d.IdWebsite
 		INNER JOIN dbo.lead e
 			ON d.IdLead = e.IdLead
 		INNER JOIN dbo.GTS_CustomerLaunch f
 			ON e.IdLead = f.IdLead
 	WHERE IdLaunchStatus = 1200 
		AND (
				A.Active = 'Y' 
				OR (
						A.Active = 'N'
 						AND DATEPART(mm, DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE()))) 
							= DATEPART(mm, DATEADD(mm, 0, DATEADD(dd, -DAY(DeactivatedDate) + 1, DeactivatedDate)))
						AND DATEPART(YY, DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE()))) 
							= DATEPART(YY, DATEADD(mm, 0, DATEADD(dd, -DAY(DeactivatedDate) + 1, DeactivatedDate)))
					) 
				OR DATEADD(s, -1, DATEADD(mm, DATEDIFF(m, 0, GETDATE() - 1) + 1, 0)) < a.DeactivatedDate
			)
 		AND a.DateCreated < DATEADD(m, DATEDIFF(m, 0, GETDATE()), 0)
 	GROUP BY b.IdWebsite, c.WebsiteName, f.DateCreated
 	ORDER BY c.WebsiteName
 	
 	
 	INSERT INTO XcelerateClient_UserAccount_SnapShot
		(DateOfMonth, IdWebsite, WebsiteName, TotalUser, ActiveAdminAccount, ActiveAgentAccount, InActiveAdminAccount, InActiveAgentAccount, LaunchDate)
 	SELECT 
		CONVERT(VARCHAR(10), DATEADD(mm, -1, DATEADD(dd, -DAY(GETDATE()) + 1, GETDATE())), 101) AS DateOfMonth,
		IdWebsite, 
		WebsiteName, 
		TotalUser, 
		ActiveAdminAccount, 
		ActiveAgentAccount, 
		InactiveAdminAccount, 
		InactiveAgentAccount, 
		LaunchDate
 	FROM #Temp
 	WHERE IdWebsite IN
		(
			SELECT Idwebsite 
			FROM GTS_CustomerInfo
 			WHERE IdLead IN (SELECT IdLead FROM Lead WHERE IdLeadStatus in(1000, 1200))
		)
 	
 	
END

GO

GRANT EXEC
	ON [dbo].usp_Cache_Refresh_UserAccount_SnapShot
	TO [crm]
