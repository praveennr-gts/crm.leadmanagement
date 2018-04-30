SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_Utility_GetSSOMetaDataByAuthenticationToken]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_Utility_GetSSOMetaDataByAuthenticationToken]
END
GO 

CREATE PROCEDURE [dbo].[usp_Utility_GetSSOMetaDataByAuthenticationToken]
	@AuthenticationToken VARCHAR(500),
	@IdSSOProvider INT = 0
AS
BEGIN
	-- 10 Toolkit CMA
	-- 20 XpressDocs
	-- 30 ListHub
	-- 40 DotLoop
	DECLARE @IdAccountGroup INT,
		@IdAccount INT,
		@IdAppUser INT,
		@IdAgent VARCHAR(50),
		@RecordType INT,
		@Email VARCHAR(500),
		@SSOUserId VARCHAR(500)
	
	SELECT @IdAccountGroup = IdAccountGroup,
		@IdAccount = IdAccount,
		@IdAppUser = IdAppUser,
		@IdAgent = IdRecord,
		@RecordType = RecordType,
		@Email = Email,
		@SSOUserId = 'XC-' + CONVERT(VARCHAR, IdAppUser)
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken
	
	IF @IdSSOProvider = 10
	BEGIN	
		IF NOT EXISTS	
		(SELECT * FROM dbo.SSO_ToolkitCMA
			WHERE IdAccountGroup = @IdAccountGroup AND 
			((IdAccount = @IdAccount AND IdAgent = @IdAgent AND @RecordType = 2) OR EmailAddress = @Email))
		
			INSERT INTO dbo.SSO_ToolkitCMA
					( IdAccountGroup ,
					  IdAccount ,
					  IdAgent ,
					  Login ,
					  CompanyId ,
					  UserId ,
					  FirstName ,
					  LastName ,
					  EmailAddress ,
					  OfficeName ,
					  OfficeAddress1 ,
					  OfficeCity ,
					  OfficeZip ,
					  OfficePhone ,
					  OfficeFax ,
					  CellPhoneMobile ,
					  Office_Group ,
					  Agent_Photo
					)
				SELECT 				   
					   IdAccountGroup	=	a.IdAccountGroup,
					   IdAccount		=	a.IdAccount,
					   IdAgent			=	a.IdRecord,
					   Login			=	Email,
					   CompanyId		=	'144', --Hardcode for BHHSNJ
					   UserId			=	@SSOUserId,
					   FirstName		=	a.FirstName ,
					   LastName			=	a.LastName ,
					   EmailAddress		=	a.Email ,
					   b.OfficeName ,
					   b.OfficeAddress1 ,
					   b.OfficeCity ,
					   b.OfficeZip ,
					   OfficePhone		=	COALESCE(b.OfficePhone, c.AgentPhoneOffice, 'N/A'),
					   b.OfficeFax ,
					   CellPhoneMobile	=	COALESCE(a.ContactMobile , c.AgentPhoneMobile, 'N/A'),
					   Office_Group		=	b.OfficeName,
					   Agent_Photo		=	ISNULL(c.AgentPhoto, '')
				FROM dbo.AppUser a
				LEFT JOIN dbo.SSO_XpressDocs_Office b ON a.IdAccountGroup = b.IdAccountGroup AND a.IdAccount = b.IdAccount
				LEFT JOIN dbo.Cache_Agent c ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount AND a.IdRecord = c.IdAgent
				WHERE AuthenticationToken = @AuthenticationToken AND a.IdAccountGroup = 514 -- Logic for BHHSNJ
				
		SELECT * FROM dbo.SSO_ToolkitCMA
		WHERE IdAccountGroup = @IdAccountGroup AND 
		((IdAccount = @IdAccount AND IdAgent = @IdAgent AND @RecordType = 2) OR EmailAddress = @Email) -- Legacy Support
		AND UserId = CASE WHEN LEFT(UserId, 3) = 'XC-' THEN @SSOUserId ELSE UserId END --FORCE XC Check if available
	END
	
	IF @IdSSOProvider = 20
	BEGIN	
		SELECT IdSSOXpressDocs ,
               IdAccountGroup ,
               IdAccount ,
               IdAgent ,
               CompanyId ,
               OfficeName ,
               OfficeID ,
               CASE WHEN ISNULL(OfficeLinkID,'') = '' THEN OfficeID ELSE OfficeLinkID END AS OfficeLinkId,
               AgentID ,
               CASE WHEN ISNULL(AgentLinkID,'') = '' THEN AgentID ELSE AgentLinkID END AS AgentLinkID,
               LastName ,
               FirstName ,
               MiddleName ,
               OfficeAddress1 ,
               OfficeAddress2 ,
               OfficeCity ,
               OfficeState ,
               OfficeZip ,
               OfficePhone ,
               OfficeFax ,
               CellPhoneMobile ,
               EmailAddress ,
               Website ,
               DateCreated ,
               DateLastModified ,
               Active ,
               [Delete] ,
               [Non-Profit Status] ,
               Login ,
			   IdAgent as 'UserId',
			   UserType
		FROM dbo.SSO_XpressDocs
		WHERE IdAccountGroup = @IdAccountGroup AND 
		((IdAccount = @IdAccount AND IdAgent = @IdAgent AND @RecordType = 2) OR EmailAddress = @Email) -- Legacy Support
		AND AgentLinkID = CASE WHEN LEFT(AgentLinkID, 3) = 'XC-' THEN @SSOUserId ELSE AgentLinkID END --FORCE XC Check if available			
	END
	
	IF @IdSSOProvider = 30
		SELECT 'XC-' + CONVERT(VARCHAR, @IdAppUser) as UserId
		
	IF @IdSSOProvider = 40
	BEGIN
		SELECT DISTINCT
		LastName = b.LastName,
		FirstName = b.FirstName,
		UserId = b.Email,
		EmailAddress = b.Email
		FROM TMP_KuperSIR_DotLoop_SSO a
		INNER JOIN AppUser b
		ON A.IdAppuser = B.IdAppUser
		WHERE A.IdAppuser = @IdAppUser
	END		

	
	IF @IdSSOProvider = 50
	BEGIN
	SELECT IdSSOXpressDocs ,
               IdAccountGroup ,
               IdAccount ,
               IdAgent ,
               CompanyId ,
               OfficeName ,
               OfficeID ,
               CASE WHEN OfficeLinkID = '' THEN OfficeID ELSE OfficeLinkID END AS OfficeLinkId,
               RIGHT(IdAgent,CHARINDEX('-',REVERSE(Idagent))-1) as 'OLRAgentId' ,
               CASE WHEN AgentLinkID = '' THEN AgentID ELSE AgentLinkID END AS AgentLinkID,
               LastName ,
               FirstName ,
               MiddleName ,
               OfficeAddress1 ,
               OfficeAddress2 ,
               OfficeCity ,
               OfficeState ,
               OfficeZip ,
               OfficePhone ,
               OfficeFax ,
               CellPhoneMobile ,
               EmailAddress ,
               Website ,
               DateCreated ,
               DateLastModified ,
               Active ,
               [Delete] ,
               [Non-Profit Status] ,
               Login
		FROM dbo.SSO_XpressDocs
		WHERE IdAccountGroup = @IdAccountGroup AND 
		((IdAccount = @IdAccount AND IdAgent = @IdAgent AND @RecordType = 2) OR EmailAddress = @Email) -- Legacy Support
		
	END
		
END

GO

GRANT EXEC ON [dbo].[usp_Utility_GetSSOMetaDataByAuthenticationToken] TO [crm]