SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateEmailTemplates') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateEmailTemplates
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateEmailTemplates] @AuthenticationToken VARCHAR(500)
	,@IdEmailTemplate INT
	,@IdEmailTemplateGroup INT = NULL
	,@Name VARCHAR(200) = NULL
	,@DefaultCC VARCHAR(200) = NULL
	,@DefaultBCC VARCHAR(200) = NULL
	,@DefaultFrom VARCHAR(200) = NULL
	,@Subject VARCHAR(200) = NULL
	,@Body NVARCHAR(MAX) = NULL
	,@useTemplateStudio CHAR(1) = NULL
	,@AdditionalData VARCHAR(MAX) = NULL
	,@SocialMediaShareImageUrl VARCHAR(500) = NULL
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
		,@IdEmailTemplateType INT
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
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdEmailTemplateType = IdEmailTemplateType
	FROM EmailTemplate
	WHERE IdEmailTemplate = @IdEmailTemplate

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

	IF @IdEmailTemplateGroup = 100
		IF @IdAccountGroup <> 10
			OR @IdAccount NOT IN (
				11
				,517
				,3001
				,83246
				,601
				)
			SET @IdEmailTemplateGroup = 0 --ONLY SIR CORP COULD CREATE TEMPLATES IN SIR BRANDING FOLDER (AS IT IS A SHREAD FOLDER)	

	IF @IdAccount IS NOT NULL
	BEGIN
		UPDATE dbo.EmailTemplate
		SET NAME = ISNULL(@Name, NAME)
			,DefaultCC = ISNULL(@DefaultCC, DefaultCC)
			,DefaultBCC = ISNULL(@DefaultBCC, DefaultBCC)
			,DefaultFrom = ISNULL(@DefaultFrom, '')
			,Subject = ISNULL(@Subject, Subject)
			,Body = ISNULL(@Body, Body)
			,DateModified = GETDATE()
			,ShouldGeneratePreviewImage = 'Y'
			,IdEmailTemplateGroup = ISNULL(@IdEmailTemplateGroup, IdEmailTemplateGroup)
			,useTemplateStudio = ISNULL(@useTemplateStudio, useTemplateStudio)
			,AdditionalData = @AdditionalData
			,SocialMediaShareImageUrl = ISNULL(@SocialMediaShareImageUrl, SocialMediaShareImageUrl)
		WHERE IdEmailTemplate = @IdEmailTemplate
			AND (
				(
					(
						IdAccount = @IdAccount
						OR AccountHierarchy LIKE @AccountHierarchy + '%'
						OR @ListingDocumentSharing = 1
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						CreatedBy = ISNULL(@IdAgent, '')
						OR (
							@ListingDocumentSharing = 1
							AND @IdEmailTemplateType = 25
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
				OR (@AuthenticationToken = '0E6350F5-A2BD-4746-8D56-B3D30A74FC78')
				) --Master Account --GTS Internal User Only

		IF @IdEmailTemplateType = 20
			EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
				,@IdTemplate = @IdEmailTemplate
				,@TemplateType = 4
		ELSE
			EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser = @IdAppUser
				,@IdTemplate = @IdEmailTemplate
				,@TemplateType = 2
	END
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_UpdateEmailTemplates
	TO [crm]