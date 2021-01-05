SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_AppendRecordLookup] @IdRecord VARCHAR(50)
	,@PropertyThumbnail VARCHAR(4000)
	,@Title VARCHAR(4000)
	,@Channel VARCHAR(50) = NULL
	,@PropertyLink VARCHAR(4000) = NULL
	,@Address VARCHAR(4000) = NULL
AS
BEGIN
	BEGIN TRY
		IF NOT EXISTS (
				SELECT *
				FROM [ext].[vw_RecordLookup]
				WHERE IdRecord = @IdRecord
				)
			INSERT INTO CRM.dbo.RecordLookup (
				IdRecord
				,PropertyThumbnail
				,Title
				,Channel
				,PropertyLink
				,[Address]
				)
			VALUES (
				@IdRecord
				,-- IdRecord - varchar(50)
				@PropertyThumbnail
				,-- PropertyThumbnail - varchar(4000)
				@Title
				,-- Title - varchar(4000)
				LOWER(@Channel)
				,@PropertyLink
				,@Address
				)
	END TRY

	BEGIN CATCH		

		IF ERROR_NUMBER() = 2627
		BEGIN
			SELECT 'Duplicate IdRecord:' + @IdRecord
		END
		ELSE
		BEGIN
		DECLARE @ErrorMessage NVARCHAR(4000)
			,@ErrorSeverity INT
			,@ErrorState INT

		SELECT @ErrorMessage = ERROR_MESSAGE()
			,@ErrorSeverity = ERROR_SEVERITY()
			,@ErrorState = ERROR_STATE()

			RAISERROR (
					@ErrorMessage
					,@ErrorSeverity
					,@ErrorState
					)
		END
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_AppendRecordLookup
	TO [crm]