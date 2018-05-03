SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[usp_CRM_CreateCampaign_MassEmail]
	@Name VARCHAR(500),
    @CreatedBy varchar(50),
    @PreviewEmailSubject VARCHAR(500) = '',
    @PreviewEmailHTML TEXT = NULL,
	@IdAccountGroup INT=NULL,
	@IdEmailTemplate INT=0,
	@IdAppuser INT = 0,
	@PostToYapmo BIT = 0
AS
BEGIN	    

DECLARE @IdWebsite INT

	SELECT @IdWebsite=b.IdWebsite
	FROM dbo.AppUser a
	INNER JOIN dbo.Cache_ParentAccounts b
	ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
	WHERE a.IdAppUser=@IdAppuser


	INSERT INTO dbo.Campaign
			( Name ,
			  IdCampaignType,
			  Active ,
			  DateCreated ,
			  CreatedBy ,
			  IdAccountGroup,
			  IdAppuser
			)
	VALUES  ( @Name , -- Name - varchar(500)
			  1000,
			  'Y' , -- Active - char(1)
			  GETDATE() , -- DateCreated - datetime
			  @CreatedBy,
			  @IdAccountGroup,
			  ISNULL(@IdAppuser,'')
			 )
	
	DECLARE @IdCampaign AS INT
	
	SET @IdCampaign = SCOPE_IDENTITY()
	
	INSERT INTO dbo.Campaign_MassEmail
	        ( IdCampaign, PreviewEmailSubject, PreviewEmailHTML, PublicAccessToken,IdEmailTemplate )
	VALUES  ( @IdCampaign, -- IdCampaign - int
			  @PreviewEmailSubject,
	          @PreviewEmailHTML,  -- PreviewEmailHTML - text
	          NEWID(),
			  @IdEmailTemplate
	          )

	IF @PostToYapmo = 1
	BEGIN

	INSERT INTO Yapmo_CampaignPost(IdCampaign,DateCreated,ProcessStatus)
	SELECT @IdCampaign,Getdate(),0

	END


	          
	SELECT @IdCampaign AS IdCampaign
END        
