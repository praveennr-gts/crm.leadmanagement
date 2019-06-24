
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactTags') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactTags
GO

USE [CRM_Dev]
GO
/****** Object:  StoredProcedure [dbo].[usp_CRM_GetContactTags]    Script Date: 6/24/2019 5:00:28 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[usp_CRM_GetContactTags] @IdAppUser INT
	,@IncludePredefined BIT = 1
	,@IncludeCompany BIT = 1
	,@IncludeCreatedByInfo BIT = 0
	,@EnableAgentContactGroup BIT = 0
	,@IncludeCompanySendOnly BIT = 0
	WITH RECOMPILE
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountgroup INT
		,@IdAgent VARCHAR(50) = NULL
		,@DisplayCompanySendOnly BIT = 0

	SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](IdAccountgroup, IdAccount)
		,@IdAccountgroup = IdAccountgroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM appuser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'associate-company-send-only-tag') = 1)
		AND (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-company-send-only-tag') = 1)
		AND @IncludeCompanySendOnly=1
	SET @DisplayCompanySendOnly=1;;

	WITH CTEResults
	AS (
		SELECT CT.IdTag
			,Count(*) AS 'Count'
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN dbo.ContactTag CT WITH (NOLOCK) ON a.IdContact = CT.IdContact
		INNER JOIN dbo.Configuration_Tags CTS WITH (NOLOCK) ON CT.IdTag=CTS.IdTag
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR a.IdAccount = 0
				)
			AND (
				a.IdAgent = ISNULL(@IdAgent, IdAgent)
				OR (
					1 = CASE 
						WHEN (@IdAgent IS NOT NULL)
							AND @EnableAgentContactGroup = 0
							THEN 0
						WHEN CTS.IsCompanySendOnly=1
							THEN 1
						ELSE 0
						END
					)
				)
			AND a.Active = 1
			AND ISNULL(CT.Active, 0) = 1
		GROUP BY CT.IdTag
		)
	SELECT co.IdTag
		,Co.NAME AS NAME
		,co.IsPredefined
		,co.IsCompany
		,ISNULL(ce.Count, 0) AS 'NumberOfContacts'
		,au.FirstName + ' ' + au.LastName AS 'UserName'
		,co.IsRestricted
		,co.[Key] AS 'Key'
		,co.IsCompanySendOnly
	FROM Configuration_Tags Co WITH (NOLOCK)
	LEFT JOIN CTEResults ce WITH (NOLOCK) ON Co.IdTag = ce.IdTag
	LEFT JOIN AppUser au ON @IncludeCreatedByInfo = 1
		AND Co.IdAppUser = au.IdAppUser
	WHERE co.IdAccountGroup = @IdAccountGroup
		AND (
			co.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR co.IdAccount = 0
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