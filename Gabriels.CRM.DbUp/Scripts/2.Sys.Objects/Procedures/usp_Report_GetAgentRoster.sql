SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentRoster') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentRoster
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentRoster]
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdUser INT
AS
BEGIN

	-------TEMPORARY VARIABLE--------
	
	
	DECLARE @IdAccountPrimary INT,
			@IdWebsite INT,
			@AccountHierarchy NVARCHAR(200)
	

	-------- GET ACCOUNT PRIMARY AND WEBSITE ID ---------------
	
	SELECT @IdAccountPrimary = IdAccountPrimary,
			@IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	Select @AccountHierarchy = AccountHierarchy
	From AppUser WITH(NOLOCK)
	Where IdAppUser=@IdUser

				 
	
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
	WHERE EXISTS (SELECT *
				  FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
				  WHERE IdAccountGroup = A.IdAccountGroup
						AND (IdAccount = A.IdAccount OR @IdAccount = 0 OR AccountHierarchy LIKE @AccountHierarchy+'%')
						AND IdAccountGroup = @IdAccountGroup
						AND (IdAccountPrimary = @IdAccountPrimary OR AccountHierarchy LIKE @AccountHierarchy+'%'))
						AND IdWebsite = @IdWebsite
	ORDER BY AgentName 

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentRoster
	TO [crm]


