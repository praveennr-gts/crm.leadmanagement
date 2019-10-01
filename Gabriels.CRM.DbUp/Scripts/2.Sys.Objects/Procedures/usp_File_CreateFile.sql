SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_File_CreateFile') IS NOT NULL
	DROP PROCEDURE usp_File_CreateFile
GO

CREATE  PROCEDURE [dbo].[usp_File_CreateFile]
	@IdFileType INT,
	@IdParentFile INT = 0,
	@AuthenticationToken VARCHAR(500)=NULL,
	@FileName VARCHAR(500),
	@Url VARCHAR(500),
	@Tag VARCHAR(50) = '',
	@IdAppUser INT=0
AS
BEGIN
	DECLARE @IdAgent AS VARCHAR(50)
	DECLARE @IdAccount AS INT
	DECLARE @IdAccountGroup AS INT,
	@IdAccountHierarchy NVARCHAR(200)
	
	SELECT @IdAccount = IdAccount, @IdAccountGroup = IdAccountGroup,
	@IdAgent = CASE WHEN RecordType = 2 THEN IdRecord ELSE '' END,
	@IdAccountHierarchy=IdAccountHierarchy
	FROM dbo.AppUser WHERE IdAppUser = @IdAppUser OR AuthenticationToken=@AuthenticationToken
	
	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)
	
	SET @IdParentFile= CASE 
							WHEN @IdParentFile = 0 and @IdAgent = '' and @IdFileType = 11 and @IdAccount = 0 THEN 10
							WHEN @IdParentFile = 0 and @IdAgent = '' and @IdFileType = 11 THEN 20
							WHEN @IdParentFile = 0 and @IdAgent <> '' and @IdFileType = 11 THEN 30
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
		          IdAccountHierarchy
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
				  @IdAccountHierarchy
		        )
		        
		SELECT IdFile ,
		        IdFileType ,
		        IdParentFile ,
		        FileName ,
		        Url ,
		        DateCreated,
		        Tag
		FROM dbo.File_Public WHERE IdFile = SCOPE_IDENTITY()
		AND Active = 'Y'

	END		        	
END	

GO

GRANT EXEC
	ON [dbo].usp_File_CreateFile
	TO [crm]