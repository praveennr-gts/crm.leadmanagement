SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_UpdateContactCompany] @IdCompany INT
	,@Name VARCHAR(128)
	,@EmployeeCount NVARCHAR(300) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		UPDATE ContactCompanies
		SET Name = ISNULL(@Name, Name)
			,EmployeeCount = ISNULL(@EmployeeCount, EmployeeCount)
		WHERE IdCompany = @IdCompany

		SELECT 0 AS Result;
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);

		SELECT 1 AS Result;
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_UpdateContactCompany
	TO [crm]