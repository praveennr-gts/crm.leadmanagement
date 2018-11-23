SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactGroupsByIds') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactGroupsByIds
GO

CREATE PROCEDURE usp_CRM_GetContactGroupsByIds @Ids IntTVP READONLY
AS
BEGIN
	SELECT *
	FROM ContactGroup WITH (NOLOCK)
	WHERE IdContactGroup IN (
			SELECT [Value]
			FROM @Ids
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactGroupsByIds
	TO [crm]