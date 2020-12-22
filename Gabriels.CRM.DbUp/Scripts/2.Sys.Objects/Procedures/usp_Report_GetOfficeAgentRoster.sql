SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetOfficeAgentRoster') IS NOT NULL
	DROP PROCEDURE usp_Report_GetOfficeAgentRoster
GO

CREATE PROCEDURE [dbo].[usp_Report_GetOfficeAgentRoster]
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@IdAgent NVARCHARTVP READONLY,
	@OfficeIdAccount INT = NULL
AS
BEGIN

	
	-------TEMPORARY VARIABLE--------
	
	
	DECLARE @IdAccountPrimary INT,
			@IdWebsite INT,
			@AccountHierarchy NVARCHAR(200),
			@IsPrimaryAccount BIT = 0,
			@AgentExists BIT = 0

	IF EXISTS(SELECT TOP 1 1 FROM @IdAgent)
	SET @AgentExists = 1
	

	-------- GET ACCOUNT PRIMARY AND WEBSITE ID ---------------
	
	SELECT @IdAccountPrimary = IdAccountPrimary,
			@IdWebsite = ClientIdWebSite,
			@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = ISNULL(@OfficeIdAccount,@IdAccount)	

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
	AgentPhoneMobile	=	ISNULL(A.AgentPhoneMobile,''),
	[Account ID]		=   ISNULL(A.IdAccount,'') ,
	[Account Name]		=	ISNULL(CP.AccountName,'')
	FROM Cache_Agent A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH(NOLOCK) ON A.IdAccountGroup = CP.IdAccountGroup 
	AND A.IdAccount =CP.IdAccount 
	LEFT JOIN @IdAgent T ON T.Value = A.IdAgent
	WHERE A.IdWebsite = @IdWebsite
	AND (
				((@IsPrimaryAccount = 1
				OR @IdAccount = 0) AND @OfficeIdAccount IS NULL )
				OR a.IdAccount = ISNULL(@OfficeIdAccount,@IdAccount)
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
	AND (T.Value IS NOT NULL OR @AgentExists = 0)
	ORDER BY AgentName 

END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetOfficeAgentRoster
	TO [crm]