SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_GetConsultants') IS NOT NULL
	DROP PROCEDURE usp_GTS_GetConsultants
GO

CREATE PROCEDURE [dbo].[usp_GTS_GetConsultants] 
	@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAgent VARCHAR(30) = NULL		
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)		
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT IdAppUser
		,a.IdAgent
		,FirstName + ' ' + LastName AS 'Name'
	FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
	INNER JOIN TeamAgentAssociation b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
	INNER JOIN Team c WITH (NOLOCK) ON b.IdTeam = c.IdTeam
	WHERE c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount = @IdAccount
		AND c.NAME = 'service'
		AND (
			a.IdAppUserContext = @IdAppUserContext
			OR @IdAgent IS NULL
			)
END
GO

GRANT EXEC
	ON [dbo].usp_GTS_GetConsultants
	TO [crm]