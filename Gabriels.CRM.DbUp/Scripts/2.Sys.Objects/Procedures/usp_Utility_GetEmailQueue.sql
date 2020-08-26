SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetEmailQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetEmailQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetEmailQueue] @NoOfRecords INT = 400
	,@IdClient INT = 0
AS
BEGIN
	DECLARE @Query NVARCHAR(MAX)
		,@TableName VARCHAR(100)

	SELECT @TableName = TableName
	FROM Configuration_Client_QueueEmail_Table
	WHERE IdWebsite = @IdClient

	SET @Query = 'SELECT TOP ' + convert(VARCHAR, @NoOfRecords) + '
		IdEmail
		,FromAddress
		,ReplyToAddress
		,ToAddress
		,CCAddress
		,BCCAddress
		,[Subject]
		,Body
		,Headers
		,Attachments
		,DateCreated
		,IdSMTPConfig
		,IdCampaignEmail
		,CampaignPublicAccessUrl
		,BodyText
		,ValidationGuid
	FROM ' + @TableName + ' WHERE RequiresReview = 0
		AND body IS NOT NULL
	ORDER BY CASE WHEN IsPriority = 1 THEN 1 WHEN BCCAddress = ''gtsautoresponder@gmail.com'' THEN 2 ELSE 3 END
		,IdEmail'

	EXEC sp_executesql @Query
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetEmailQueue
	TO [crm]