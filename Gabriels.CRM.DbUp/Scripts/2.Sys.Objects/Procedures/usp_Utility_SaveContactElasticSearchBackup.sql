SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_SaveContactElasticSearchBackup') IS NOT NULL
	DROP PROCEDURE usp_Utility_SaveContactElasticSearchBackup
GO

CREATE PROCEDURE usp_Utility_SaveContactElasticSearchBackup @IdAppUser INT
	,@Data NVARCHAR(MAX)
AS
BEGIN
	INSERT INTO ContactElasticSearchBackups (
		IdAppUser
		,Data
		)
	SELECT @IdAppUser
		,@Data
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_SaveContactElasticSearchBackup
	TO [crm]