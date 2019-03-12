SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetQueueEmailById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetQueueEmailById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetQueueEmailById] @IdEmail INT
AS
BEGIN
	SELECT *
	FROM Queue_Email
	WHERE IdEmail = @IdEmail
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetQueueEmailById
	TO [crm]