SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_EWS_DeleteContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_EWS_DeleteContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_EWS_DeleteContact] @IdContact INT
	,@AuthenticationToken VARCHAR(500)
	,@DateModified DATETIME
	,@SyncProviderType INT =1
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAccountHierarchy = IdAccountHierarchy	
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken

	IF EXISTS (
			SELECT 1
			FROM Contact WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND (IdAccount = @IdAccount OR IdAccountHierarchy LIKE @IdAccountHierarchy+'%')
				AND IdContact = @IdContact
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		INSERT INTO ContactChangeLogs (
			IdContact
			,Action
			,IsProcessed
			,Source
			,DateCreated
			)
		SELECT @IdContact
			,'delete'
			,0
			,'EWS delete'
			,Getdate()
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_EWS_DeleteContact
	TO [crm]