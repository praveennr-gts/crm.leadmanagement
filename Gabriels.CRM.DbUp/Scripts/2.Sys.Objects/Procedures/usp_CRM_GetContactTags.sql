SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactTags') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactTags
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactTags] @IdAppUser INT
	,@IncludePredefined BIT = 1
	,@IncludeCompany BIT = 1
	,@IncludeCreatedByInfo BIT = 0
	,@IncludeCompanySendOnly BIT = 0
	WITH RECOMPILE
AS
BEGIN
SET @IncludeCompanySendOnly=1
	DECLARE @IdAccount INT
		,@IdAccountgroup INT
		,@IdAgent VARCHAR(50) = NULL
		,@IdAccountHierarchy INT
		,@DisplayCompanySendOnly BIT = 0

	SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](IdAccountgroup, IdAccount)
		,@IdAccountgroup = IdAccountgroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM appuser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'associate-company-send-only-tag') = 1)
		AND (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-company-send-only-tag') = 1)
		AND @IncludeCompanySendOnly=1
	SET @DisplayCompanySendOnly=1

SELECT co.IdTag
		,Co.NAME AS NAME
		,co.IsPredefined
		,co.IsCompany
		,au.FirstName + ' ' + au.LastName AS 'UserName'
		,co.IsRestricted
		,co.[Key] AS 'Key'
		,co.IsCompanySendOnly
	FROM Configuration_Tags Co WITH (NOLOCK)
	LEFT JOIN AppUser au ON @IncludeCreatedByInfo = 1
		AND Co.IdAppUser = au.IdAppUser
	WHERE co.IdAccountGroup = @IdAccountGroup
		AND (
			co.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR co.IdAccount = 0
			OR co.IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
			)
		AND (
			co.IdAppUser = @IdAppUser
			OR (
				@IncludePredefined = 1
				AND co.IsPredefined = 1
				)
			OR (
				@IncludeCompany = 1
				AND co.IsCompany = 1
				)
			OR (
				@DisplayCompanySendOnly = 1
				AND co.IsCompanySendOnly = 1
				)
			)
	ORDER BY NAME
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactTags
	TO [crm]