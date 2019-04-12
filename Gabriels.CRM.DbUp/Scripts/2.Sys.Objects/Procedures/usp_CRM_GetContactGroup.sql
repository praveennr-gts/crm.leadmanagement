SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactGroup
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactGroup] @IdAppUser INT
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL
		,@IdAccount INT
		,@IdAccountGroup INT

	SELECT @IdAgent = CASE 
			WHEN RecordType > 2
				THEN NULL
			ELSE IdRecord
			END
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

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
		,[Key] AS 'Key'
	FROM dbo.ContactGroup WITH (NOLOCK)
	WHERE (
			(
				IdAccount = @IdAccount
				OR IdAccount = 0
				)
			AND (
				IdAccountGroup = @IdAccountGroup
				OR IdAccountGroup = 0
				)
			)
		AND
		--https://workflow.gabriels.net/browse/DECKERB-435--Decker Client request to hide Showing Agents contact group
		1 = CASE 
			WHEN (
					(
						@IdAccountGroup = 10
						AND @IdAccount = 83246
						AND IdContactGroup IN (
							1
							,3
							)
						)
					OR (
						@IdAccountGroup = 546
						AND @IdAccount = 0
						AND IdContactGroup IN (1)
						)
					OR (
						@IdAccountGroup = 10
						AND @IdAccount IN (
							3001
							,689
							)
						AND IdContactGroup IN (1)
						)
					OR (
						@IdAccountGroup = 10
						AND @IdAccount = 83246
						AND IdContactGroup IN (
							295
							,310
							)
						AND @IdAgent IS NOT NULL
						)
					OR (
						(
							@IdAccountGroup = 279
							AND IdContactGroup IN (
								1
								,3
								)
							)
						OR (
							@IdAccountGroup = 279
							AND ISNULL(@IdAgent, '') <> ''
							AND ISNULL(IsShared, 'N') = 'N'
							AND IdContactGroup <> 5
							)
						)
					)
				THEN 0
			ELSE 1
			END
	ORDER BY CASE 
			WHEN (
					@IdAccountGroup = 279
					OR (
						@IdAccountGroup = 10
						AND @IdAccount = 83246
						)
					)
				AND IdContactGroup = 5
				THEN 1
			ELSE 2
			END
		,NAME
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactGroup
	TO [crm]