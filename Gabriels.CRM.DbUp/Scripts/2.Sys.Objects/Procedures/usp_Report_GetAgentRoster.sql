SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentRoster') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentRoster
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentRoster]--- 170,82486,9058
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdUser INT
AS
BEGIN

	-------TEMPORARY VARIABLE--------
	
	
	DECLARE @IdAccountPrimary INT,
			@IdWebsite INT,
			@AccountHierarchy NVARCHAR(200),
			@IsPrimaryAccount BIT = 0
	

	-------- GET ACCOUNT PRIMARY AND WEBSITE ID ---------------
	
	SELECT @IdAccountPrimary = IdAccountPrimary,
			@IdWebsite = ClientIdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	Select @AccountHierarchy = AccountHierarchy
	From AppUser_Contexts WITH(NOLOCK)
	Where IdAppUser=@IdUser AND IsActive = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IsPrimaryAccount = 1
	END

				 
	
	--------------GET AGENTS ---------------------		 
				 
	SELECT 
	AgentPhoto			=	'<img src="'+ISNULL(A.AgentPhoto,'')+'" style="width:50px"/>',
	AgentName			=	CASE WHEN ISNULL(A.AgentNameFirst,'') <> '' AND ISNULL(A.AgentNameLast,'') <> ''
										THEN A.AgentNameFirst + ' ' + A.AgentNameLast
								   ELSE COALESCE(A.AgentNameFirst, A.AgentNameLast, '')
								   END,
	AgentEmail			=	ISNULL(A.AgentEmail,''),
	AgentPhonePrimary	=	ISNULL(A.AgentPhonePrimary,''),
	AgentPhoneMobile	=	ISNULL(A.AgentPhoneMobile,'')
	FROM Cache_Agent A WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
	AND (
				@IsPrimaryAccount = 1
				OR @IdAccount = 0
				OR a.IdAccount = @IdAccount
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
	ORDER BY AgentName 

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentRoster
	TO [crm]