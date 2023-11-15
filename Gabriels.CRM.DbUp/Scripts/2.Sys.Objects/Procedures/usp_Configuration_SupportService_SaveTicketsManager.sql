SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_SupportService_SaveTicketsManager] @IdAppUser INT
	,@PerPage INT
	,@SortColumn VARCHAR(100)
	,@SortMode VARCHAR(100)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SupportService_TicketsManager
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		DELETE
		FROM Configuration_SupportService_TicketsManager
		WHERE IdAppUser = @IdAppUser
	END

	INSERT INTO Configuration_SupportService_TicketsManager (
		IdAppUser
		,PerPage
		,SortColumn
		,SortMode
		)
	SELECT @IdAppUser
		,@PerPage
		,@SortColumn
		,@SortMode
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_SupportService_SaveTicketsManager
	TO [crm]