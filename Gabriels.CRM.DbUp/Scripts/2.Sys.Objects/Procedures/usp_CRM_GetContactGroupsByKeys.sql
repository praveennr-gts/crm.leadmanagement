SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactGroupsByKeys') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactGroupsByKeys
GO

CREATE PROCEDURE usp_CRM_GetContactGroupsByKeys @Keys NVarcharTVP READONLY
AS
BEGIN
	SELECT *
	FROM ContactGroup WITH (NOLOCK)
	WHERE [Key] IN (
			SELECT [Value]
			FROM @Keys
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactGroupsByKeys
	TO [crm]