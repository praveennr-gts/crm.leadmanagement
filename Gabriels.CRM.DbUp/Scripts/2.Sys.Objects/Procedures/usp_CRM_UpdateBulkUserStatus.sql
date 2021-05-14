SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateBulkUserStatus] @LoggedIdAppUserContext INT
	,@IdAppUsers IntTVP READONLY
	,@Activate BIT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @ActivateStatus CHAR(1)

	IF @Activate = 1
		SET @ActivateStatus = 'Y'
	ELSE
		SET @ActivateStatus = 'N'

	BEGIN TRY
		UPDATE a
		SET a.Active = @ActivateStatus
		FROM AppUser a
		INNER JOIN @IdAppUsers b ON a.IdAppUser = b.Value

		SELECT 1 AS Result;
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);

		SELECT 0 AS Result;
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateBulkUserStatus
	TO [crm]