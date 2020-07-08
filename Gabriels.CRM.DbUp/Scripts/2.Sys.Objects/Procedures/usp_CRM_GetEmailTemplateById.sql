SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetEmailTemplateById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetEmailTemplateById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetEmailTemplateById] @IdEmailTemplate INT
	,@AuthenticationToken VARCHAR(500) = NULL
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	--08/31/15: Adjust dates with UTC offset for display  
	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@AccountHierarchy NVARCHAR(200)
		,@ListingDocumentSharing BIT = 0

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAppUser = IdAppUser
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF EXISTS (
			SELECT 1
			FROM AppUser_Features
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'enableListingDocumentsSharing') = 'true'
				AND IdAppuser = @IdAppUser
			)
	BEGIN
		IF EXISTS (
				SELECT 1
				FROM @IdAgents
				)
		BEGIN
			SET @ListingDocumentSharing = 1
		END
	END

	IF @IdAccount IS NOT NULL
	BEGIN
		SELECT a.IdEmailTemplate
			,IdEmailTemplateType
			,IdEmailTemplateGroup
			,NAME
			,DefaultFrom
			,DefaultCC
			,DefaultBCC
			,Subject
			,Body
			,DateModified = DateModified
			,IsShared
			,ListingSectionList
			,PreviewImageUrl
			,AllowUpdate = CASE 
				WHEN (
						CreatedBy = ISNULL(@IdAgent, '')
						OR (
							CreatedBy = ISNULL(@IdAgent, CreatedBy)
							AND (
								(
									IdAccountGroup = 10
									AND IdAccount = 948
									)
								OR IdAccountGroup = 279
								)
							)
						OR (
							@ListingDocumentSharing = 1
							AND CreatedBy IN (
								SELECT ISNULL(CASE 
											WHEN (VALUE LIKE '%-a-%')
												THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
											ELSE VALUE
											END, '')
								FROM @IdAgents
								)
							)
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						IdAccount = @IdAccount
						OR IdAccount = 0
						OR AccountHierarchy LIKE @AccountHierarchy + '%'
						OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
						OR @ListingDocumentSharing = 1
						)
					THEN 'Y'
				WHEN @AuthenticationToken = '0E6350F5-A2BD-4746-8D56-B3D30A74FC78'
					THEN 'Y' -- Allow Shared GTS Account to Update ANY Template  
				ELSE 'N'
				END
			,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
			,AdditionalData
			,SocialMediaShareImageUrl
		FROM dbo.EmailTemplate a WITH (NOLOCK)
		LEFT JOIN (
			SELECT IdEmailTemplate
				,IdAppUser
				,ROW_NUMBER() OVER (
					PARTITION BY IdEmailTemplate ORDER BY CASE 
							WHEN IdAppUser = @IdAppUser
								THEN 1
							ELSE 2
							END
					) AS RowNo
			FROM EmailTemplate_Users
			) b ON a.IdEmailTemplate = b.IdEmailTemplate
			AND b.RowNo = 1
		WHERE a.IdEmailTemplate = @IdEmailTemplate
			AND (
				(
					(
						IdAccount = @IdAccount
						OR IdAccount = 0
						OR AccountHierarchy LIKE @AccountHierarchy + '%'
						OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
						OR @ListingDocumentSharing = 1
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						CreatedBy = ISNULL(@IdAgent, '')
						OR b.IdAppUser = @IdAppUser
						OR IsShared = 1
						OR (
							CreatedBy = ISNULL(@IdAgent, CreatedBy)
							AND (
								(
									IdAccountGroup = 10
									AND IdAccount = 948
									)
								OR IdAccountGroup = 279
								)
							)
						OR (
							@ListingDocumentSharing = 1
							AND CreatedBy IN (
								SELECT ISNULL(CASE 
											WHEN (VALUE LIKE '%-a-%')
												THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
											ELSE VALUE
											END, '')
								FROM @IdAgents
								)
							)
						)
					)
				OR (
					IdAccount = 0
					AND IdAccountGroup = 0
					)
				OR (
					IdAccountGroup = 10
					AND IdEmailTemplateType = 1010
					)
				OR (
					IdEmailTemplateType = 25
					AND IdAccountGroup = 533
					AND @IdAccountGroup = 533
					)
				OR IdEmailTemplateType = 1000
				OR @AuthenticationToken = '0E6350F5-A2BD-4746-8D56-B3D30A74FC78'
				) -- Allow Shared GTS Account to Update ANY Template  
	END
END
GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplateById
	TO [crm]
