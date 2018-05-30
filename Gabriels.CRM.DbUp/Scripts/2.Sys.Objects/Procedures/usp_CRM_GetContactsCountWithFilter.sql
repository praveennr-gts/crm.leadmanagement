
--SET ANSI_NULLS ON
--GO
--SET QUOTED_IDENTIFIER ON
--GO

--IF OBJECT_ID('usp_CRM_GetContactsCountWithFilter') IS NOT NULL
--    DROP PROCEDURE usp_CRM_GetContactsCountWithFilter
--GO

--Create PROCEDURE [dbo].[usp_CRM_GetContactsCountWithFilter]

----[usp_CRM_GetContactsWithFilter] @IdAccountGroup=567,@IdAgent=NULL,@IdAccount=0,@IdContacts=NULL,
----@IncludeExtraInfo='N',@AllowAgentAccessBrokerContacts='N',@ExcludeUnsubscribedContacts='Y',@AllowBrokerAccessAgentContact='Y',
----@EnableAgentContactGroup='N',@RecordsFrom=0,@RecordsTo=500,@SearchTerm='rock',@OrderBy='name',@OrderAscending=1

--	@IdAccountGroup INT = NULL, -- IdAgent is uniquely identified under each IdAccountGroup
--	@IdAgent nvarchar(50) = NULL,
--	@IdAccount INT = NULL,
--	@IdContacts VARCHAR(MAX) = NULL,
--	@ExcludeUnsubscribedContacts CHAR(1) = 'N',
--	@EnableAgentContactGroup CHAR(1) = 'N',
--	@IdStatusGroups VARCHAR(500)=NULL,
--	@IdGroups VARCHAR(500)=NULL,
--	@IdLeadTypeGroups VARCHAR(500)=NULL,
--	@IdLead INT = NULL,
--	@IdTagGroups VARCHAR(MAX)=NULL,
--	@IncludeCompanyDetails BIT=0,
--	@IncludeLeadDetails BIT=0
	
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
--			@AllowBrokerAccessAgentContact CHAR(1) = 'Y',
--			@AllowAgentAccessBrokerContacts CHAR(1) = 'N'
			
			
--	-- max number of records allowed to be returned
--	---DECLARE @MaxAllowedRecords INT = 100
--	---SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)


	

--	--------------------------------------------------------------------------------------
--	-- Get Primary Account & Website
--	--------------------------------------------------------------------------------------

--	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)

--	--SET @IdAgent=CASE WHEN @IdAgent='0' THEN '' END

	

--	SELECT @IdWebsite = IdWebsite
--	FROM dbo.Cache_ParentAccounts WITH(NOLOCK)
--	WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount


--	--------------------------------------------------------------------------------------
--	-- Special Logic
--	--------------------------------------------------------------------------------------
	
--	-- Mauritius SIR: Agents can access Broker's contacts
--	IF @IdAccountGroup = 10 AND @IdAccount = 4246
--		BEGIN
--			SET @AllowAgentAccessBrokerContacts = 'Y'
--		END

--	-- BHHS Result to stop broker viewing agent contacts
--	IF @IdAccountGroup = 530 AND @IdAccount = 1
--		BEGIN
--			SET @AllowBrokerAccessAgentContact = 'N'
--		END
		
--	-- Venture SIR to stop broker viewing agent contacts
--	IF @IdAccountGroup = 10 AND @IdAccount = 4033
--		BEGIN
--			SET @AllowBrokerAccessAgentContact = 'N'
--		END
		
		
		
		
--			SELECT COUNT(DISTINCT ce.email) as 'Count'
			
--			FROM dbo.Contact a with(nolock)
--				INNER JOIN dbo.ContactGroup b with(nolock)
--					ON a.IdContactGroup = b.IdContactGroup
--				LEFT JOIN dbo.Lead d with(nolock)
--					ON a.IdContact = d.IdContact AND d.IdLeadStatus > 0
--				LEFT JOIN dbo.LeadStatus LS WITH(nolock)
--					ON d.IdLeadStatus=LS.IdLeadStatus
--				LEFT JOIN dbo.LeadType LT WITH(nolock)
--					ON d.IdLeadType=LT.IdLeadType
--				LEFT JOIN dbo.ContactTag CT WITH(nolock)
--					ON a.IdContact=CT.IdContact AND CT.Active=1
--				LEFT JOIN ContactEmails ce
--					ON a.IdContact=ce.IdContact and ce.[Primary] =1
				
--				LEFT JOIN Configuration_UnSubscribedEmails c WITH(NOLOCK) 
--				ON ce.Email=c.Email AND c.IdWebsite = @IdWebsite
--				AND (c.Idagent=@IdAgent OR ISNULL(c.IdAgent,'')='')
			
--			WHERE ( @AllowAgentAccessBrokerContacts = 'Y'
--					OR
--					b.IsShared = 'Y'
--					OR
--					a.IdAgent = ISNULL(@IdAgent, CASE WHEN @AllowBrokerAccessAgentContact='Y' OR d.LeadFlag='Company Lead' THEN a.IdAgent ELSE '' END)
--					)
--				AND (a.IdAccount = @IdAccount OR @IdAccount = 0 OR (a.IdAccount=0 AND a.IdAccountGroup=546))
--				AND a.IdAccountGroup = @IdAccountGroup
--				AND a.Active = 1
--				AND (@ExcludeUnsubscribedContacts = 'N'
--						OR (a.SubscribedToEmails = 1
--							AND c.Email IS NULL))
--				AND (@IdContacts IS NULL
--					OR
--					(',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdContact) + ',%') -- If @IdContacts is NOT NULL
--					)
--				AND (@IdStatusGroups IS NULL
--					OR
--					(',' + @IdStatusGroups + ',') LIKE ('%,' + CONVERT(VARCHAR, LS.IdLeadStatus) + ',%')
--					)
--				AND (@IdLeadTypeGroups IS NULL
--					OR
--					(',' + @IdLeadTypeGroups + ',') LIKE ('%,' + CONVERT(VARCHAR, LT.IdLeadType) + ',%')
--					)
--				AND 1=CASE WHEN ISNULL(@Idlead,'')<>'' AND d.IdLead=@IdLead THEN 1 
--						WHEN ISNULL(@Idlead,'')='' THEN 1 END

--				--AND (@IdTagGroups IS NULL
--				--	OR 
--				--	(',' + @IdTagGroups + ',') LIKE ('%,'+(SELECT TAG FROM ContactTag WITH(NoLock) WHERE Idlead=d.Idlead) + ',%')
--				--	)
--				AND (@IdTagGroups IS NULL
--					OR 
--					(',' + @IdTagGroups + ',') LIKE ('%,'+CT.Tag + ',%')
--					)

--				AND (@IdGroups IS NULL
--					OR
--					(',' + @IdGroups + ',') LIKE ('%,' + CONVERT(VARCHAR, b.IdContactGroup) + ',%')
--					)
--				AND 1=CASE WHEN @EnableAgentContactGroup='N' AND a.IdAgent<>ISNULL(@IdAgent,a.IdAgent) THEN 0 ELSE 1 END                   
--				--AND a.IdContactGroup= ISNULL(@IdGroups,a.IdContactGroup)
				
	

--END

--GO

--GRANT EXEC ON [dbo].[usp_CRM_GetContactsCountWithFilter] TO [crm]