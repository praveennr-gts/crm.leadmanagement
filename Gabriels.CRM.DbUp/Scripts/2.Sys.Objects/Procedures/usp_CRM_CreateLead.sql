SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateLead') IS NOT NULL
    DROP PROCEDURE usp_CRM_CreateLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateLead]
	@Comments NVARCHAR(MAX),
	@IdLeadStatus INT,
	@IdLeadType INT,
	@AuthenticationToken VARCHAR(500) = NULL,
	@LeadFlag VARCHAR(MAX) = NULL,
	@IdContact INT
AS
BEGIN

	-------------------------------------------------------------------------------------------------------------------------
	-- Temp Variables
	-------------------------------------------------------------------------------------------------------------------------

	DECLARE @IdLead INT=NULL,
			@IdWebsite INT,
			@FlagNameCheck INT,
			@FlagAgentCheck INT,
			@IdAgentLogged VARCHAR(50), -- the user who is logged in the system, performing the "Add Lead" action
			@RecordType INT,
			@Name NVARCHAR(100),
			@Email NVARCHAR(150),
			@IdAgent NVARCHAR(50),
			@IdAccount INT,
			@IdAccountGroup INT,
			@IsDuplicate Bit=0

	-------------------------------------------------------------------------------------------------------------------------
	-- Get Website
	-------------------------------------------------------------------------------------------------------------------------
	
	

	Select @Name= ISNULL(a.FirstName,'')+' '+ISNULL(a.LastName,''),
	@Email=cee.Email,
	@IdAgent=Idagent,
	@IdAccountGroup=IdAccountGroup,
	@IdAccount=IdAccount
	From Contact a
	LEFT JOIN ContactEmails cee
	ON a.IdContact=cee.Idcontact AND cee.[Primary]=1	
	Where a.Idcontact=@IdContact


	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
	

	-------------------------------------------------------------------------------------------------------------------------
	-- Check Lead Exists
	-------------------------------------------------------------------------------------------------------------------------

	--Ticket MAURITIUS-17: Check Name + Email for Mauritius SIR, instead of just Email
	--Ticket SIRUNLIMIT-211: Check Name + Email for Unlimited SIR, instead of just Email
	--Ticket CLM-1361: Check Name + IdAgent for Decker Bullock SIR, instead of just Email

	IF ISNULL(@Email,'')<>''
	BEGIN
	SET @FlagNameCheck = 1
	SET @FlagAgentCheck = CASE WHEN @IdWebsite IN (288,295,561,470,279) THEN 1 ELSE 0 END


	SELECT @IdLead = IdLead
	FROM dbo.Lead a
		INNER JOIN dbo.Contact ct
			ON a.IdContact = ct.IdContact
		INNER JOIN ContactEmails cee
	ON a.IdContact=cee.Idcontact AND cee.[Primary]=1

	WHERE ct.IdAccount = @IdAccount
		AND ct.IdAccountGroup = @IdAccountGroup 
		AND ISNULL(cee.Email,'') = ISNULL(@Email,'')
		AND ISNULL(ct.FirstName,'')+' '+ISNULL(ct.LastName,'') = ISNULL((CASE WHEN @FlagNameCheck = 1 THEN @Name ELSE ISNULL(ct.FirstName,'')+' '+ISNULL(ct.LastName,'') END),'')
		AND ISNULL(ct.IdAgent,'') = ISNULL((CASE WHEN @FlagAgentCheck = 1 THEN @IdAgent ELSE ct.IdAgent END),'')
		AND ISNULL(cee.Email,'') <> 'none@none.com'
		AND ct.Active = 1
	END

	Declare @ErrorMessage Varchar(MAX)=NULL
	IF ISNULL(@IdLead,'')<>''
	Begin
	SET @ErrorMessage= 'Duplicated Contact : ' + @Name + ' / ' + @Email	
	SET @IsDuplicate=1
	END


	-------------------------------------------------------------------------------------------------------------------------
	-- Create Lead If Not Exists
	-------------------------------------------------------------------------------------------------------------------------

	IF @IdLead IS NULL
		BEGIN

			---------------------------------------------------
			-- User Level Validations
			---------------------------------------------------

			SELECT
				@RecordType		= RecordType,
				@IdAgentLogged	= CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
			FROM dbo.AppUser
			WHERE AuthenticationToken = @AuthenticationToken


			SET @LeadFlag = CASE WHEN ISNULL(@RecordType,2) = 3 THEN @LeadFlag ELSE NULL END		--Only Broker-level users can set LeadFlag
			
			
			---------------------------------------------------
			-- Create Contact
			---------------------------------------------------

			--EXEC @IdContact = dbo.usp_CRM_CreateContact
			--	@IdContactGroup = 0, -- int
			--	@IdAgent = @IdAgent, -- varchar(50)
			--	@IdAccount = @IdAccount, -- int
			--	@IdAccountGroup = @IdAccountGroup, -- int
			--	@Name = @Name, -- nvarchar(100)
			--	@Email = @Email, -- nvarchar(150)
			--	@ExtraInfo = '{}' ,
			--	@ShowResult = 'N',
			--	---@ContactFlag=@ContactFlag,
			--	@ContactType=@ContactType,
			--	@Consultant=@Consultant,
			--	@Budget=@Budget


			---------------------------------------------------
			-- Create Lead
			---------------------------------------------------

			INSERT INTO dbo.Lead
			(
				IdWebsite, IdContact, IdUser, IdLeadStatus, IdLeadType, LeadFlag
			)
			VALUES 
			(
				0,						-- Manual Input / Not Web Lead
				@IdContact,
				0,						-- IdUser - int          
				@IdLeadStatus,
				@IdLeadType,
				@LeadFlag
			)     


			SET @IdLead = SCOPE_IDENTITY()


			---------------------------------------------------
			-- Add Lead Activity
			---------------------------------------------------
			
			EXEC usp_CRM_AppendLeadActivity
				@IdLead = @IdLead,
				@IdLeadContact = @IdContact,
				@ActivityType = 1000,
				@IdAgent = @IdAgentLogged,
				@IdRecord = '',
				@Comments = @Comments,
				@IdContact = @IdContact
			
			
			
			--IF @IdAgentLogged <> @IdAgent
			--	BEGIN
			--		EXEC dbo.usp_CRM_ReassignLead 
			--			@IdLead = @IdLead, -- int
			--			@IdAgent = @IdAgent, -- nvarchar(50)
			--			@Comments = @Comments -- nvarchar(max)
			--	END
			

			---------------------------------------------------
			---- Update Signature
			-----------------------------------------------------

			----Update two related signatures (Lead + Agent, Lead + No Agent)
			----usp_CRM_CreateContact will update the related Contact Signatures
			--DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)	+ '^' + CONVERT(VARCHAR,@IdAccountGroup),
			--		@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount) + '^' + CONVERT(VARCHAR,@IdAccount),
			--		@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^',
			--		@IdCacheTypeList VARCHAR(MAX) = '100^100',
			--		@SignatureList VARCHAR(MAX) = CONVERT(VARCHAR(100),NEWID()) + '^' + CONVERT(VARCHAR(100),NEWID())
			
			--EXEC usp_Utility_UpdateCacheSignatureList
			--		@IdAccountGroupList = @IdAccountGroupList,
			--		@IdAccountList = @IdAccountList,
			--		@IdAgentList = @IdAgentList,
			--		@IdCacheTypeList = @IdCacheTypeList,
			--		@SignatureList = @SignatureList				
		END 		        


	-------------------------------------------------------------------------------------------------------------------------
	-- Return IdLead
	-------------------------------------------------------------------------------------------------------------------------

	SELECT @IdLead AS IdLead,@ErrorMessage AS ErrorMessage,@IsDuplicate AS IsDuplicate


END

GO

GRANT EXEC ON [dbo].[usp_CRM_CreateLead] TO [crm]

