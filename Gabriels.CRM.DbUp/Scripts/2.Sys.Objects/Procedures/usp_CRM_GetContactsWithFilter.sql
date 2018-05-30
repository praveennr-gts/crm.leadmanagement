--SET ANSI_NULLS ON
--GO
--SET QUOTED_IDENTIFIER ON
--GO

--IF OBJECT_ID('usp_CRM_GetContactsWithFilter') IS NOT NULL
--    DROP PROCEDURE usp_CRM_GetContactsWithFilter
--GO

--CREATE PROCEDURE [dbo].[usp_CRM_GetContactsWithFilter]

----[usp_CRM_GetContactsWithFilter] @IdAccountGroup=567,@IdAgent=NULL,@IdAccount=0,@IdContacts=NULL,
----@IncludeExtraInfo='N',@ExcludeUnsubscribedContacts='Y',
----@EnableAgentContactGroup='N',@RecordsFrom=0,@RecordsTo=500,@SearchTerm='rock',@OrderBy='name',@OrderAscending=1

--	@IdAccountGroup INT = NULL, -- IdAgent is uniquely identified under each IdAccountGroup
--	@IdAgent nvarchar(50) = NULL,
--	@IdAccount INT = NULL,
--	@IdContacts VARCHAR(MAX) = NULL,
--	@IncludeExtraInfo CHAR(1) = 'N',
--	@ExcludeUnsubscribedContacts CHAR(1) = 'N',
--	@EnableAgentContactGroup CHAR(1) = 'N',
--	@RecordsFrom INT = 0,
--	@RecordsTo INT = NULL,
--	@SearchTerm VARCHAR(128) = NULL,
--	@OrderBy NVARCHAR(64),
--	@OrderAscending BIT = 0,
--	@IdContactGroup INT=NULL,
--	@Tag VARCHAR(100)=NULL,
--	@IdLead INT =NULL,
--	@IncludeCompanyDetails Bit=0,
--	@IncludeLeadDetails Bit=0
	
--AS
--BEGIN
	
--	SET NOCOUNT ON;



--	--------------------------------------------------------------------------------------
--	-- Temp Variables
--	--------------------------------------------------------------------------------------

--	DECLARE @AccountName VARCHAR(500),
--			@AccountLogo VARCHAR(2000),
--			@AccountPrimaryContactEmail VARCHAR(500),
--			@AccountPrimaryContactPhone VARCHAR(100),
--			@IdWebsite INT,
--			@WebsiteUrl VARCHAR(500),
--			@OfficeName VARCHAR(500),
--			@AllowAgentAccessBrokerContacts CHAR(1) = 'N',
--			@AllowBrokerAccessAgentContact CHAR(1) = 'Y'
	
--	--DECLARE @ContactAddress
--	--table (Idcontact int,Address1 varchar(500),Address2 varchar(500),City varchar(500),State varchar(500),Zip varchar(500),Country varchar(500), RowNo int)
			
	
--	Create Table #ContactAddress
--	 (Idcontact int,Address1 varchar(500),Address2 varchar(500),City varchar(500),State varchar(500),Zip varchar(500),Country varchar(500), RowNo int)
			
--	-- max number of records allowed to be returned
--	DECLARE @MaxAllowedRecords INT = 100
--	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)

	
--	--------------------------------------------------------------------------------------
--	-- Get Primary Account & Website
--	--------------------------------------------------------------------------------------

--	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)
	
	
--	Select ce1.email as emails,ce1.tag as tags,ce1.phone as phones,a1.* INTO #ContactDetails
--	FROM dbo.[vw_ContactDetails] ce1
--	Inner Join Contact a1
--	ON ce1.IdContact=a1.Idcontact
--	Where a1.IdAccountGroup=@IdAccountGroup
--	AND ( a1.IdAccount=@IdAccount OR @IdAccount=0)
--	AND a1.Active=1


--	SELECT @IdWebsite = IdWebsite
--	FROM dbo.Cache_ParentAccounts WITH(NOLOCK)
--	WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount


--	--------------------------------------------------------------------------------------
--	-- Special Logic
--	--------------------------------------------------------------------------------------

--	-- BHHS Result to stop broker viewing agent contacts
--	IF @IdAccountGroup = 530 AND @IdAccount = 1
--		BEGIN
--			SET @AllowBrokerAccessAgentContact = 'N'
--		END

--	IF @IncludeExtraInfo='Y'
--		BEGIN
--		insert into #ContactAddress
--			select a.Idcontact,Address1,Address2,City,State,Zip,Country,
--						ROW_NUMBER() OVER(PARTITION BY IdContactAddress ORDER BY IdContactAddress) as RowNo
--						from ContactAddresses a
--						join #ContactDetails b
--						on a.IdContact = b.IdContact

--			DELETE FROM #ContactAddress WHERE RowNo<>1
--		END


		
--		IF @IncludeLeadDetails<>1
--		BEGIN
--		;WITH CTEResults AS
--		(
		
--			SELECT DISTINCT
--				IdContact				= a.IdContact,	
--				IdContactGroup			= a.IdContactGroup,	
--				ContactGroupName		= b.Name,
--				IdParentContact			= a.IdParentContact,
--				IdAccount				= a.IdAccount,
--				IdAccountGroup			= a.IdAccountGroup,
--				IdAgent					= a.IdAgent,
--				Name					= a.Name,
--				Email					= cee.Email,
--				Emails					= a.Emails,
--				Phone					= cp.Phone,
--				Phones					= a.Phones,
--				ExtraInfo				= a.ExtraInfo,
--				Tag						=  a.Tags,
--				DateCreated				= a.DateCreated,
--				Active					= a.Active,
--				IdLead					= ISNULL(d.IdLead, -1),
--				IdLeadStatus			= d.IdLeadStatus,
--				IdLeadType				= d.IdLeadType,
--				SubscribedToEmails 		= a.SubscribedToEmails ,
--				DateLastActive			= d.DateLastActive,
--				CompanyName				= cc.Name,
--				EmployeeCount			= cc.EmployeeCount,
--				LeadFlag				= d.LeadFlag,
--				Address1				= ca.Address1,
--				Address2				= ca.Address2,
--				City					= ca.City,
--				State					= ca.State,
--				Zip						= ca.Zip,
--				Country					= ca.Country,
--				IdWebsite				= d.IdWebSite,
--				IdUser					= d.IdUser,
--				LeadStatusName			= ls.Name,
--				a.Consultant,
--				a.Budget,
--				ROW_NUMBER() OVER (ORDER BY 
--								CASE WHEN @OrderAscending = 1 THEN
--									CASE 
--										WHEN @OrderBy = 'Name' THEN a.[Name]
--										WHEN @OrderBy = 'Group' THEN b.[Name]
--										WHEN @OrderBy = 'Email' THEN cee.[Email]
--										ELSE convert(char(20),a.DateCreated,120)
--									END END ASC,
--								CASE WHEN @OrderAscending = 0 THEN
--									CASE 
--										WHEN @OrderBy = 'Name' THEN a.[Name]
--										WHEN @OrderBy = 'Group' THEN b.[Name]
--										WHEN @OrderBy = 'Email' THEN cee.[Email]
--										ELSE convert(char(20),a.DateCreated,120)
--									END END DESC
--			) AS RowNumber 
			
--			FROM dbo.#ContactDetails a with(nolock)
--				INNER JOIN dbo.ContactGroup b with(nolock)
--					ON a.IdContactGroup = b.IdContactGroup
--				LEFT JOIN #ContactAddress ca
--					ON a.IdContact=ca.IdContact 
--				LEFT JOIN dbo.Lead d with(nolock)
--					ON a.IdContact = d.IdContact AND d.IdLeadStatus > 0
--				LEFT JOIN ContactCompanies cc
--					ON a.IdCompany=cc.IdCompany AND @IncludeCompanyDetails=1
--				LEFT JOIN ContactEmails cee
--					ON a.IdContact=cee.Idcontact AND cee.[Primary]=1
--				LEFT JOIN ContactPhones cp
--					ON a.IdContact=cp.IdContact AND cp.[Primary]=1				
--				LEFT JOIN LeadStatus ls
--					ON d.IdLeadStatus=ls.IdLeadStatus
--			WHERE ( @AllowAgentAccessBrokerContacts = 'Y'
--					OR
--					b.IsShared = 'Y'
--					OR
--					a.IdAgent = ISNULL(@IdAgent, CASE WHEN @AllowBrokerAccessAgentContact='Y' OR d.LeadFlag='Company Lead' THEN a.IdAgent ELSE '' END)
--					)
--				AND (@ExcludeUnsubscribedContacts = 'N'
--						OR (a.SubscribedToEmails  = 1
--							AND NOT EXISTS (SELECT *
--											FROM dbo.Configuration_UnSubscribedEmails WITH(NOLOCK)
--											WHERE IdWebsite = @IdWebsite
--												AND Email = cee.Email
--												AND (Idagent=@IdAgent OR ISNULL(IdAgent,'')='')
--												)))
--				AND (@IdContacts IS NULL
--					OR
--					(',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdContact) + ',%') -- If @IdContacts is NOT NULL
--					)
--				AND 1=CASE WHEN @EnableAgentContactGroup='N' AND a.IdAgent<>ISNULL(@IdAgent,a.IdAgent) THEN 0 ELSE 1 END                   
--				AND 1=CASE WHEN ISNULL(@SearchTerm,'')='' THEN 1
--						WHEN ((a.name LIKE '%'+@SearchTerm+'%') OR (cee.email LIKE '%'+@SearchTerm+'%') OR (b.Name LIKE '%'+@SearchTerm+'%') ) THEN 1
--						ELSE 0 END
--				AND a.IdContactGroup= ISNULL(@IdContactGroup,a.IdContactGroup)
--				AND 1= CASE WHEN ISNULL(@Tag,'')='' THEN 1
--							WHEN ISNULL(@Tag,'')<>'' AND EXISTS(SELECT 1 FROM dbo.ContactTag WITH(NOLOCK) WHERE IdContact=a.IdContact AND Tag=@Tag) THEN 1
--							ELSE 0 END
--		)

	
		

---- get columns that are needed
--SELECT  IdContact, IdContactGroup, ContactGroupName, IdLead, IdAgent, IdAccount, IdAccountGroup, Name, Email,Emails, Phone,Phones, ExtraInfo, DateCreated,RowNumber,Tag,
--CompanyName,EmployeeCount,LeadFlag,
----Address1,Address2,City,State,Zip,Country,
--IdWebsite,IdUser,DateLastActive as LastActive,IdLeadStatus,LeadStatusName,IdLeadType,
--SubscribedToEmails,Consultant,Budget
--		-- get total results (code needs this)
--		, (SELECT COUNT(*) FROM CTEResults) AS TotalResults
--	FROM CTEResults WITH (NOLOCK) 
--	-- set pagination bounds
--	WHERE RowNumber BETWEEN @RecordsFrom AND @RecordsTo 
--	order by RowNumber


--	END


--	IF @IncludeLeadDetails=1
--		BEGIN
--		;WITH CTEResults AS
--		(
		
--			SELECT DISTINCT
--				IdContact				= a.IdContact,	
--				IdContactGroup			= a.IdContactGroup,	
--				ContactGroupName		= b.Name,
--				IdParentContact			= a.IdParentContact,
--				IdAccount				= a.IdAccount,
--				IdAccountGroup			= a.IdAccountGroup,
--				IdAgent					= a.IdAgent,
--				Name					= a.Name,
--				Email					= cee.Email,
--				Emails					= a.Emails,
--				Phone					= cp.Phone,
--				Phones					= a.Phones,
--				ExtraInfo				= a.ExtraInfo,
--				Tag						= a.Tags,
--				DateCreated				= a.DateCreated,
--				Active					= a.Active,
--				IdLead					= ISNULL(d.IdLead, -1),
--				IdLeadStatus			= d.IdLeadStatus,
--				IdLeadType				= d.IdLeadType,
--				SubscribedToEmails 		= a.SubscribedToEmails ,
--				DateLastActive			= d.DateLastActive,
--				CompanyName				= cc.Name,
--				EmployeeCount			= cc.EmployeeCount,
--				LeadFlag				= d.LeadFlag,
--				ContactListingsCount	= cclp.ContactListingsCount,
--				SavedListingsCount		= cclp.SavedListingsCount,
--				SavedSearchesCount		= cclp.SavedSearchesCount,
--				ListingSearchesCount	= cclp.ListingSearchesCount,
--				Address1				= ca.Address1,
--				Address2				= ca.Address2,
--				City					= ca.City,
--				State					= ca.State,
--				Zip						= ca.Zip,
--				Country					= ca.Country,
--				IdWebsite				= d.IdWebSite,
--				IdUser					= d.IdUser,
--				LeadStatusName			= ls.Name,
--				a.consultant,
--				a.Budget,
--				ROW_NUMBER() OVER (ORDER BY 
--								-- add sort options for ascending and descending sorting
--								CASE WHEN @OrderAscending = 1 THEN
--									CASE 
--										WHEN @OrderBy = 'Name' THEN a.[Name]
--										WHEN @OrderBy = 'Group' THEN b.[Name]
--										WHEN @OrderBy = 'Email' THEN cee.[Email]
--										ELSE convert(char(20),a.DateCreated,120)
--									END END ASC,
--								CASE WHEN @OrderAscending = 0 THEN
--									CASE 
--										WHEN @OrderBy = 'Name' THEN a.[Name]
--										WHEN @OrderBy = 'Group' THEN b.[Name]
--										WHEN @OrderBy = 'Email' THEN cee.[Email]
--										ELSE convert(char(20),a.DateCreated,120)
--									END END DESC
--			) AS RowNumber 
			
--			FROM dbo.#ContactDetails a with(nolock)
--				INNER JOIN dbo.ContactGroup b with(nolock)
--					ON a.IdContactGroup = b.IdContactGroup
--				INNER JOIN dbo.Lead d with(nolock)
--					ON a.IdContact = d.IdContact AND d.IdLeadStatus > 0
--				LEFT JOIN ContactEmails cee
--					ON a.IdContact=cee.Idcontact AND cee.[Primary]=1	
--				LEFT JOIN ContactPhones cp
--					ON a.IdContact=cp.IdContact AND cp.[Primary]=1				
--				LEFT JOIN ContactCompanies cc
--					ON a.IdCompany=cc.IdCompany AND @IncludeCompanyDetails=1
--				LEFT JOIN dbo.Cache_ClientListingPortfolioCount cclp
--					ON d.IdLead=cclp.IdLead
--				LEFT JOIN #ContactAddress ca
--					ON a.IdContact=ca.IdContact
--				LEFT JOIN LeadStatus ls
--					ON d.IdLeadStatus=ls.IdLeadStatus
--			WHERE ( @AllowAgentAccessBrokerContacts = 'Y'
--					OR
--					b.IsShared = 'Y'
--					OR
--					a.IdAgent = ISNULL(@IdAgent, CASE WHEN @AllowBrokerAccessAgentContact='Y' OR d.LeadFlag='Company Lead' THEN a.IdAgent ELSE '' END)
--					)
--				AND 1=CASE WHEN a.IdAccount<>874 THEN 1
--				 WHEN a.IdAccountGroup=10 AND a.IdAccount=874 AND ISNULL(@IdAgent,'')='' AND ISNULL(d.LeadFlag,'')<>'Company Lead' THEN 0
--							ELSE 1 END
--				AND d.IdLeadStatus > 0
--				AND d.IdLeadStatus < 1000
--				AND (@ExcludeUnsubscribedContacts = 'N'
--						OR (a.SubscribedToEmails  = 1
--							AND NOT EXISTS (SELECT *
--											FROM dbo.Configuration_UnSubscribedEmails WITH(NOLOCK)
--											WHERE IdWebsite = @IdWebsite
--												AND Email = cee.Email
--												AND (Idagent=@IdAgent OR ISNULL(IdAgent,'')='')
--												)))
--				AND (@IdContacts IS NULL
--					OR
--					(',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdContact) + ',%') -- If @IdContacts is NOT NULL
--					)
--				AND 1=CASE WHEN @EnableAgentContactGroup='N' AND a.IdAgent<>ISNULL(@IdAgent,a.IdAgent) THEN 0 ELSE 1 END                   
--				AND 1=CASE WHEN ISNULL(@SearchTerm,'')='' THEN 1
--						WHEN ((a.name LIKE '%'+@SearchTerm+'%') OR (cee.email LIKE '%'+@SearchTerm+'%') OR (b.Name LIKE '%'+@SearchTerm+'%') ) THEN 1
--						ELSE 0 END
--				AND a.IdContactGroup= ISNULL(@IdContactGroup,a.IdContactGroup)
--				AND 1= CASE WHEN ISNULL(@Tag,'')='' THEN 1
--							WHEN ISNULL(@Tag,'')<>'' AND EXISTS(SELECT 1 FROM dbo.ContactTag WITH(NOLOCK) WHERE IdContact=a.IdContact AND Tag=@Tag) THEN 1
--							ELSE 0 END
						
			
--		)

		


---- get columns that are needed
--SELECT  IdContact, IdContactGroup, ContactGroupName, IdLead, IdAgent, IdAccount, IdAccountGroup, Name, Email, Emails, Phone, Phones, ExtraInfo, DateCreated,RowNumber,Tag,
--CompanyName,EmployeeCount,LeadFlag,ContactListingsCount,SavedListingsCount,SavedSearchesCount,ListingSearchesCount,
--Address1,Address2,City,State,Zip,Country,IdWebsite,IdUser,DateLastActive as LastActive,IdLeadStatus,LeadStatusName,IdLeadType,
--SubscribedToEmails,consultant,Budget
--		-- get total results (code needs this)
--		, (SELECT COUNT(*) FROM CTEResults) AS TotalResults
--	FROM CTEResults WITH (NOLOCK) 
--	-- set pagination bounds
--	WHERE RowNumber BETWEEN @RecordsFrom AND @RecordsTo 
--	order by RowNumber

--	END

--END
--GO

--GRANT EXEC ON [dbo].usp_CRM_GetContactsWithFilter TO [crm]