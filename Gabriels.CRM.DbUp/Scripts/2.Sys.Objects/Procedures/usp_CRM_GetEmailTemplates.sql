SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetEmailTemplates') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetEmailTemplates
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetEmailTemplates] ---NULL,10,948,10
	@IdAgent VARCHAR(50) = NULL
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdEmailTemplateType INT = 20
AS
BEGIN
	--08/31/15: Adjust dates with UTC offset for display
	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	DECLARE @IdAppUser INT
		,@IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAppUser = IdAppUser
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
		AND IdAccountGroup = @IdAccountGroup
		AND IdRecord = @IdAgent

	IF @IdEmailTemplateType = 10
	BEGIN
		SELECT a.IdEmailTemplate
			,IdEmailTemplateType
			,IdEmailTemplateGroup
			,NAME
			,DefaultFrom
			,DefaultCC
			,DefaultBCC
			,Subject
			,Body = ''
			,DateModified = DateModified
			,IsShared
			,PreviewImageUrl
			,ShouldGeneratePreviewImage
			,ListingSectionList
			,AllowUpdate = CASE 
				WHEN CreatedBy = ISNULL(@IdAgent, '')
					AND IdAccount = @IdAccount
					THEN 'Y'
				ELSE 'N'
				END
			,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
			,CASE 
				WHEN IsShared = 'Y'
					THEN 0
				WHEN IsShared = 'N'
					AND b.IdAppUser IS NULL
					THEN 1
				ELSE 2
				END AS 'ShareType'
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
		WHERE (
				(
					(
						CreatedBy = ISNULL(@IdAgent, '')
						OR IsShared = 'Y'
						OR b.IdAppUser = @IdAppUser
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						IdAccount = @IdAccount
						OR IdAccount = 0
						AND IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
						)
					)
				OR (
					IdAccountGroup = 0
					AND IdAccount = 0
					) -- Exclude default templates for HG Christies
				)
			AND 1 = CASE 
				WHEN @IdAccountGroup IN (
						533
						,562
						,567
						,558
						,279
						)
					AND IdAccountGroup = 0
					THEN 0
				WHEN @IdAccountGroup = 170
					AND @IdAccount = 82278
					AND IdAccountGroup = 0
					THEN 0
				WHEN @IdAccountGroup = 10
					AND @IdAccount IN (
						83246
						,517
						,689
						,3001
						)
					AND IdAccountGroup = 0
					THEN 0
				WHEN @IdAccountGroup = 10
					AND @IdAccount = 4033
					AND a.IdEmailTemplate IN (
						2
						,3
						,4
						,5
						,6
						,7
						,5376
						)
					THEN 0
				ELSE 1
				END
			AND IdEmailTemplateType IN (
				10
				,11
				,12
				)
			AND Active = 'Y'
		ORDER BY NAME ASC
	END
	ELSE IF @IdEmailTemplateType = 20
	BEGIN
		SELECT a.IdEmailTemplate
			,IdEmailTemplateType
			,IdEmailTemplateGroup
			,NAME
			,DefaultFrom
			,DefaultCC
			,DefaultBCC
			,Subject
			,Body = ''
			,DateModified = DateModified
			,IsShared
			,PreviewImageUrl
			,ShouldGeneratePreviewImage
			,ListingSectionList
			,AllowUpdate = CASE 
				WHEN CreatedBy = ISNULL(@IdAgent, '')
					AND IdAccount = @IdAccount
					THEN 'Y'
				ELSE 'N'
				END
			,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
			,CASE 
				WHEN IsShared = 'Y'
					THEN 0
				WHEN IsShared = 'N'
					AND b.IdAppUser IS NULL
					THEN 1
				ELSE 2
				END AS 'ShareType'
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
		WHERE (
				(
					(
						CreatedBy = ISNULL(@IdAgent, '')
						OR IsShared = 'Y'
						OR b.IdAppUser = @IdAppUser
						) -- OR (CreatedBy = ISNULL(@IdAgent, CreatedBy) AND @IdAccountGroup=10 AND @IdAccount=948))
					AND IdAccountGroup = @IdAccountGroup
					AND (
						(
							IdAccount = @IdAccount
							OR IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
							)
						OR (
							IdAccount = 0
							AND IsShared = 'Y'
							OR b.IdAppUser = @IdAppUser
							)
						)
					)
				OR (
					IdAccountGroup = 0
					AND IdAccount = 0
					)
				OR (
					IdEmailTemplateGroup = 200
					AND IdAccountGroup = 493
					AND IdAccount = 495
					AND @IdAccountGroup NOT IN (
						514
						,533
						)
					)
				)
			AND (
				IdEmailTemplateType IN (
					20
					,500
					)
				OR (
					@IdAccountGroup = 514
					AND IdEmailTemplateType = 30
					)
				)
			AND Active = 'Y'
		ORDER BY DateModified DESC
	END
	ELSE
	BEGIN
		SELECT a.IdEmailTemplate
			,IdEmailTemplateType
			,IdEmailTemplateGroup
			,NAME
			,DefaultFrom
			,DefaultCC
			,DefaultBCC
			,Subject
			,Body = ''
			,DateModified = DateModified
			,IsShared
			,PreviewImageUrl
			,ShouldGeneratePreviewImage
			,ListingSectionList
			,AllowUpdate = CASE 
				WHEN CreatedBy = ISNULL(@IdAgent, '')
					AND IdAccount = @IdAccount
					THEN 'Y'
				ELSE 'N'
				END
			,ISNULL(useTemplateStudio, 'N') AS 'useTemplateStudio'
			,CASE 
				WHEN IsShared = 'Y'
					THEN 0
				WHEN IsShared = 'N'
					AND b.IdAppUser IS NULL
					THEN 1
				ELSE 2
				END AS 'ShareType'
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
		WHERE (
				(
					(
						CreatedBy = ISNULL(@IdAgent, '')
						OR IsShared = 'Y'
						OR b.IdAppUser = @IdAppUser
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						IdAccount = @IdAccount
						OR IdAccount = 0
						OR IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
						OR (
							IdAccount = 0
							AND IsShared = 'Y'
							OR b.IdAppUser = @IdAppUser
							)
						)
					)
				OR (
					IdAccountGroup = 0
					AND IdAccount = 0
					)
				OR IdEmailTemplateType IN (
					1000
					,1010
					) -- If Templates are in Xcelerate Library or in SIR Branding, they will be shared across all clients.
				--OR (IdEmailTemplateType = 25 AND IdAccountGroup = 533  AND @IdAccountGroup = 533)-- CLM-2905 Warburg Realty - Listing Detail - Listing Document - Allow Access to Email Template
				)
			AND IdEmailTemplateType = @IdEmailTemplateType
			AND Active = 'Y'
		ORDER BY DateModified DESC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplates
	TO [crm]
GO
