SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateAgentTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateAgentTeam
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateAgentTeam]
	@IdAppUser INT,
	@Name VARCHAR(500),
	@Description VARCHAR(2000) = NULL,
	@Active CHAR(1) = 'Y',
	@IdAgentList VARCHAR(2000) = NULL,
	@IdAgentTeamLeaderList VARCHAR(2000) = NULL
AS
BEGIN

	DECLARE @IdTeam VARCHAR(200),
	@IdAccountGroup INT,
	@IdAccount INT

	Select @IdAccountGroup=IdAccountGroup,
	@IdAccount=dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)
	From AppUser
	Where IdAppUser=@IdAppUser

	INSERT INTO dbo.Team
	(
		IdAccount, IdAccountGroup, Name, [Description], DateCreated, Active
	)
	VALUES
	(
		@IdAccount, @IdAccountGroup, @Name, @Description, GETDATE(), @Active
	)
	

	SET @IdTeam = SCOPE_IDENTITY()


	INSERT INTO dbo.TeamAgentAssociation
	(
		IdTeam, IdAgent, IsTeamLeader
	)
	SELECT DISTINCT
		IdTeam	= @IdTeam,
		IdAgent	= Value,
		'N'
	FROM dbo.Split(@IdAgentList,',')


	INSERT INTO dbo.TeamAgentAssociation
	(
		IdTeam, IdAgent, IsTeamLeader
	)
	SELECT DISTINCT
		IdTeam	= @IdTeam,
		IdAgent	= Value,
		'Y'
	FROM dbo.Split(@IdAgentTeamLeaderList,',')

	SELECT @IdTeam AS IdTeam

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateAgentTeam
	TO [crm]

