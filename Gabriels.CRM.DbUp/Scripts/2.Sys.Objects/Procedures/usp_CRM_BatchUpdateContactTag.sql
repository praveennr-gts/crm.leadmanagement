SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BatchUpdateContactTag]
	@Tags INTTVP readonly
	,@IdContacts INTTVP readonly
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
	DECLARE @TagAddedIdContact AS TABLE (IdContact INT)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM [vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	INSERT INTO ContactTag (
		IdContact
		,IdTag
		,Active
		)
	OUTPUT INSERTED.IdContact
	INTO @TagAddedIdContact
	SELECT a.Value AS IdContact
		,b.Value AS IdTag
		,1 AS Active
	FROM @IdContacts a
	INNER JOIN @Tags b ON 1 = 1
	LEFT JOIN ContactTag c ON c.IdContact = a.Value
		AND c.IdTag = b.Value
		AND c.Active = 1
	WHERE c.IdContact IS NULL

	-------------------------------------------------------------------------------------------------------------------------
	-- Sync in ContactChangeLogs
	-------------------------------------------------------------------------------------------------------------------------
	INSERT INTO ContactChangeLogs (
		IdContact
		,[Action]
		,[Source]
		)
	SELECT IdContact
		,'update'
		,'usp_CRM_BatchUpdateContactTag'
	FROM @TagAddedIdContact
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BatchUpdateContactTag
	TO [crm]