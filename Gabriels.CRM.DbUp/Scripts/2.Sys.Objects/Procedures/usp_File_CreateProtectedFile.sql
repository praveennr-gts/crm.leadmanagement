SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_File_CreateProtectedFile') IS NOT NULL
	DROP PROCEDURE usp_File_CreateProtectedFile
GO

CREATE PROCEDURE [dbo].[usp_File_CreateProtectedFile] @AuthenticationToken VARCHAR(500)
	,@IdFileType INT
	,@IdSource VARCHAR(50)
	,@FileName VARCHAR(500)
	,@FileSize INT
	,@StorageAccessKey VARCHAR(500)
	,@PasswordProtection VARCHAR(500)
	,--MD5 Encryption of Access Password   
	@IsPrivate CHAR(1) = 'Y'
	,@IdDocumentType INT = NULL
AS
BEGIN
	DECLARE @IdAgent AS VARCHAR(50)
	DECLARE @IdAccount AS INT
	DECLARE @IdAccountGroup AS INT
		,@IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAgent = IdRecord
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF @IdAgent IS NOT NULL
	BEGIN
		INSERT INTO dbo.File_Protected (
			IdFileType
			,IdSource
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,FileName
			,FileSize
			,StorageAccessKey
			,PasswordProtection
			,IsPrivate
			,DateCreated
			,IdAccountHierarchy
			)
		VALUES (
			@IdFileType
			,@IdSource
			,@IdAgent
			,-- IdAgent - varchar(50)  
			@IdAccount
			,@IdAccountGroup
			,@FileName
			,-- FileName - varchar(500)  
			@FileSize
			,-- FileSize - int  
			@StorageAccessKey
			,-- StorageAccessKey - varchar(500)  
			@PasswordProtection
			,-- PasswordProtection - varchar(500)  
			@IsPrivate
			,GETDATE()
			,@IdAccountHierarchy
			)

		DECLARE @IdFile AS INT = SCOPE_IDENTITY()

		IF @IdFileType = 2
			AND @IdDocumentType IS NOT NULL --Customer File  
		BEGIN
			INSERT INTO dbo.GTS_CustomerDocument (
				IdLead
				,IdFile
				,IdDocumentType
				)
			VALUES (
				@IdSource
				,-- IdLead - int  
				@IdFile
				,-- IdFile - int  
				@IdDocumentType -- IdDocumentType - int  
				)
		END

		SELECT @IdFile AS IdFile
	END
END
GO

GRANT EXEC
	ON [dbo].usp_File_CreateProtectedFile
	TO [crm]