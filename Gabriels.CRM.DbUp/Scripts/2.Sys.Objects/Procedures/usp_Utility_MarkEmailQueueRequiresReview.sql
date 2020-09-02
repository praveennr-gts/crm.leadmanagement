SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_MarkEmailQueueRequiresReview') IS NOT NULL
	DROP PROCEDURE usp_Utility_MarkEmailQueueRequiresReview
GO

CREATE PROCEDURE [dbo].[usp_Utility_MarkEmailQueueRequiresReview] @IdEmail INT
	,@IdClient INT = 0
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Query NVARCHAR(1000)
		,@TableName VARCHAR(100)

	SELECT @TableName = TableName
	FROM Configuration_Client_QueueEmail_Table
	WHERE IdWebsite = @IdClient

	SET @Query = 'Update ' + @TableName + ' WITH(RowLock) SET RequiresReview=1 WHERE IdEmail=' + Convert(VARCHAR, @IdEmail)

	EXEC sp_executesql @Query
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_MarkEmailQueueRequiresReview
	TO [crm]