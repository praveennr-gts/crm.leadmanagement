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
	SELECT IdContactGroup
		,CASE 
			WHEN IsShared = 'Y'
				THEN ISNULL(NAME, '') + ' Shared'
			ELSE ISNULL(NAME, '')
			END AS NAME
		,ISNULL(Description, '') AS [Description]
		,CASE 
			WHEN ISNULL(IsShared, 'N') = 'N'
				THEN 0
			ELSE 1
			END AS IsShared
		,ISNULL(IsRestricted, 0) AS IsRestricted
		,[Key] as 'Key'
	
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