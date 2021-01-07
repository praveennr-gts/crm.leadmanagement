SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GGSIR_GetAgentSenderAddressReport_EastBay') IS NOT NULL
	DROP PROCEDURE usp_Report_GGSIR_GetAgentSenderAddressReport_EastBay
GO

CREATE PROCEDURE [dbo].[usp_Report_GGSIR_GetAgentSenderAddressReport_EastBay]
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdAppUserContext INT
AS
BEGIN

	DECLARE @IdWebsite INT, @Id1 VARCHAR(MAX)

	SET @IdAccount = 83246

	SELECT @IdWebsite=IdWebsite FROM Cache_ParentAccounts WHERE IdAccount=@IdAccount AND IdAccountGroup=@IdAccountgroup

	----------------------------------------------------
		--- Regional Wise Get IdAccount
	-----------------------------------------------------
	
		CREATE TABLE #RegionalAccount(Id int Identity, IdAccountGroup INT, IdAccount INT, WebsiteName VARCHAR(300))
	
		INSERT INTO #RegionalAccount
		SELECT IdAccountGroup, IdAccount, WebsiteName
		FROM Cache_ParentAccounts
		WHERE IdWebsite = 561
	
	------------------------------------------------------------------------------------------------------------
	
		SET @Id1 = (SELECT STUFF((SELECT ',' + CAST(IdAccount as VARCHAR)
			FROM #RegionalAccount
			WHERE IdAccount in(94,130,518,621,689,698,932,2000,2984,3052,3151,3351,5012,82509,83476,83478,83480,83482,83484,83486,83488) 
			FOR XML PATH('')), 1, 1, ''))
	
		SELECT AgentName   = ISNULL(AgentNameFirst, '')+' '+ISNULL(AgentNameLast, ''), 
			   AgentEmail  = ISNULL(B.ContactEmail,ISNULL(A.AgentEmail,'')),
			   IdAccount   = A.IdAccount,
			   IdAccountGroup = A.IdAccountGroup,
			   IdWebsite  = A.IdWebsite INTO #TEMP
		FROM dbo.Cache_Agent A
		INNER JOIN dbo.vw_AppUser_AppUserContexts B
			ON A.IdAgent = B.IdAgent 
			AND a.IdAccount = b.IdAccount 
			AND A.IdAccountGroup = b.IdAccountGroup 
			AND B.DefaultContext = 1
		WHERE a.IdWebsite = @IdWebsite 
			AND b.IdAccount IN(SELECT VALUE FROM dbo.Split(@Id1,',')) AND b.IdAccountGroup = @IdAccountgroup


		SELECT AgentName, 
			   AgentEmail, 
			   AgentOffice = C.AccountName INTO #TEMP1
		FROM #TEMP  D
		LEFT JOIN dbo.Cache_ParentAccounts C
		ON  D.IdAccount = C.IdAccount AND D.IdAccountGroup = C.IdAccountGroup


		SELECT AgentName,
			   AgentEmail = CASE WHEN AgentEmail NOT LIKE '%@ggsir.com' THEN  '<font color=red>' +AgentEmail+ '</font>' ELSE AgentEmail END
			   --AgentOffice
		FROM #TEMP1 
		ORDER BY AgentName


END

GO

GRANT EXEC
	ON [dbo].usp_Report_GGSIR_GetAgentSenderAddressReport_EastBay
	TO [crm]