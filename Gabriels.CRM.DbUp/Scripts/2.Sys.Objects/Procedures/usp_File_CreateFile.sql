SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_File_CreateFile]
	@IdFileType INT,
	@IdParentFile INT = 0,
	@FileName VARCHAR(500),
	@Url VARCHAR(500),
	@Tag VARCHAR(50) = '',
	@IdAppUserContext INT,
	@IdListing VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @IdAgent AS VARCHAR(50)
	DECLARE @IdAccount AS INT
	DECLARE @IdAccountGroup AS INT,
	@AccountHierarchy NVARCHAR(200),
	@IsSharedWithAgents BIT=0,
	@IdAppUser INT,
	@MyDocumentAccess BIT = 0
	
	SELECT @IdAccount = IdAccount, @IdAccountGroup = IdAccountGroup,
	@IdAgent = CASE WHEN RecordType = 2 THEN IdAgent ELSE '' END,
	@AccountHierarchy=AccountHierarchy,
	@IdAppUser=IdAppUser
	FROM dbo.AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext

	IF(@IdParentFile = 0 AND @IdAccountGroup = 680)
	BEGIN
		SET @MyDocumentAccess = 1
	END

	IF EXISTS(Select TOP 1 1 FROM AppUser_Features
	WHERE IdAppUser=@IdAppUser AND [dbo].[udf_CRM_GetConfigurationInfoKeyValue](Features, 'enableFileShareToAgents')='true')
	SET @IsSharedWithAgents=1
	
	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)
	
	SET @IdParentFile= CASE 
							WHEN @IdParentFile = 0 and @IdAgent = '' and @IdFileType in (11,110) and @IdAccount = 0 AND @MyDocumentAccess = 0 THEN 10
							WHEN @IdParentFile = 0 and @IdAgent = '' and @IdFileType in (11,110) AND @MyDocumentAccess= 0 THEN 20
							WHEN @IdParentFile = 0 and @IdAgent <> '' and @IdFileType in (11,110) AND @MyDocumentAccess = 0 THEN 30
							WHEN @IdParentFile = 0 AND @MyDocumentAccess = 1 THEN 0
							ELSE @IdParentFile
							END
	IF @IdAgent IS NOT NULL
	BEGIN
		INSERT INTO dbo.File_Public
		        ( 
				  IdParentFile,
				  IdFileType ,
		          IdAccount ,
		          IdAccountGroup ,
		          IdAgent,
		          FileName ,
		          Url ,
		          DateCreated,
		          Tag,
		          AccountHierarchy,
				  IsSharedWithAgents,
				  IdListing,
				  IdAppUserContext
		        )
		VALUES  ( 
				  @IdParentFile,
				  @IdFileType,
		          @IdAccount , -- IdAccount - int
				  @IdAccountGroup , -- IdAccountGroup - int
				  @IdAgent,
				  @FileName,
				  @Url , -- Url - varchar(500)
				  GETDATE(),
				  @Tag,
				  @AccountHierarchy,
				  @IsSharedWithAgents,
				  @IdListing,
				  @IdAppUserContext
		        )
		        
		SELECT IdFile ,
		        IdFileType ,
		        IdParentFile ,
		        FileName ,
		        Url ,
		        a.DateCreated,
		        Tag,
				IdListing,
				b.FirstName+' '+b.LastName as Uploader 
		FROM dbo.File_Public a
		LEFT JOIN dbo.vw_AppUser_AppUserContexts b
		ON a.IdAppUserContext = b.IdAppUserContext
		WHERE IdFile = SCOPE_IDENTITY()
		AND a.Active = 'Y'

	END		        	
END
GO

GRANT EXEC
	ON [dbo].usp_File_CreateFile
	TO [crm]