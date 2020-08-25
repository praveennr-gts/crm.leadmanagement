SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_DeleteEmailQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_DeleteEmailQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_DeleteEmailQueue] @IdEmail INT
	,@IdClient INT = 0
AS
BEGIN
	DECLARE @Query NVARCHAR(1000)
		,@TableName VARCHAR(100)

	SELECT @TableName = TableName
	FROM Configuration_Client_QueueEmail_Table
	WHERE IdWebsite = @IdClient

	SET @Query = 'DELETE FROM ' + @TableName + ' WHERE IdEmail = ' + Convert(VARCHAR, @IdEmail)

	EXEC sp_executesql @Query
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_DeleteEmailQueue
	TO [crm]