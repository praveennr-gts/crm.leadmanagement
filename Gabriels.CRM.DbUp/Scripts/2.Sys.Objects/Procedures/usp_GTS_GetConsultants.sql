SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_GetConsultants') IS NOT NULL
	DROP PROCEDURE usp_GTS_GetConsultants
GO

CREATE PROCEDURE [dbo].[usp_GTS_GetConsultants] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAgent VARCHAR(30) = NULL
		,@IdAppUser INT
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAppUser = a.IdAppUser
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM dbo.AppUser a WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Contexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE b.IdAppUserContext = @IdAppUserContext

	SELECT IdAppUser
		, IdRecord AS IdAgent
		,FirstName + ' ' + LastName AS 'Name'
	FROM AppUser a WITH (NOLOCK)
	INNER JOIN TeamAgentAssociation b WITH (NOLOCK) ON a.IdRecord = b.IdAgent
	INNER JOIN Team c WITH (NOLOCK) ON b.IdTeam = c.IdTeam
	WHERE c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount = @IdAccount
		AND c.NAME = 'service'
		AND (
			a.IdAppUser = @IdAppUser
			OR @IdAgent IS NULL
			)
END
GO

GRANT EXEC
	ON [dbo].usp_GTS_GetConsultants
	TO [crm]