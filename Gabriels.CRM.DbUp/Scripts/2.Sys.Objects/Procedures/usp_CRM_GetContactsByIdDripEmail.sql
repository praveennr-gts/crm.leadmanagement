
--SET ANSI_NULLS ON
--GO
--SET QUOTED_IDENTIFIER ON
--GO

--IF OBJECT_ID('usp_CRM_GetContactsByIdDripEmail') IS NOT NULL
--    DROP PROCEDURE usp_CRM_GetContactsByIdDripEmail
--GO

--Create PROCEDURE [dbo].[usp_CRM_GetContactsByIdDripEmail] 
--@IdDripEmail INT

--AS
--BEGIN

--DECLARE @DeduplicationPolicy INT,
--@IdContacts VARCHAR(MAX),
--@IdContactGroups VARCHAR(MAX),
--@IdStatusGroups VARCHAR(MAX),
--@IdLeadTypeGroups VARCHAR(MAX),
--@IdTagGroups VARCHAR(MAX),
--@IdAccountGroup INT,
--@IdAccount INT,
--@IdWebsite INT,
--@IdAgent VARCHAR(50),
--@RecordType INT,
--@AllowBrokerAccessAgentContact CHAR(1)='Y'




--SELECT @IdContacts=LTRIM(RTRIM(IdContacts)),
--@IdContactGroups=LTRIM(RTRIM(IdContactGroups)),
--@IdStatusGroups = LTRIM(RTRIM(IdStatusGroups)),
--@IdTagGroups = LTRIM(RTRIM(IdTagGroups)),
--@IdLeadTypeGroups = LTRIM(RTRIM(IdLeadTypeGroups)),
--@IdAccountGroup=IdAccountGroup,
--@IdAccount=dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount),
--@IdAgent=b.IdRecord,
--@RecordType=b.RecordType
--FROM dbo.Queue_DripEmail a WITH(NOLOCK)
--INNER JOIN dbo.AppUser b WITH(NOLOCK)
--ON a.AuthenticationToken=B.AuthenticationToken
--WHERE a.IdDripEmail=@IdDripEmail


--SET @IdAgent=CASE WHEN @RecordType>2 THEN NULL ELSE @IdAgent END

--IF @IdAccountGroup = 530 AND @IdAccount = 1
--		BEGIN
--			SET @AllowBrokerAccessAgentContact = 'N'
--		END

--IF @IdAccountGroup = 10 AND @IdAccount = 4033
--		BEGIN
--			SET @AllowBrokerAccessAgentContact = 'N'
--		END

--SELECT  @IdWebsite=IdWebsite 
--FROM dbo.Cache_ParentAccounts WITH(NOLOCK)
--WHERE IdAccount=@IdAccount
--AND IdAccountGroup=@IdAccountGroup


--DECLARE @IdContactsTable TABLE (IdContact INT PRIMARY KEY)
--INSERT INTO @IdContactsTable
--    SELECT DISTINCT LTRIM(RTRIM([Value])) FROM dbo.Split(@IdContacts, ',')



--DECLARE @IdContactGroupsTable TABLE (IdContactGroup INT PRIMARY KEY)
--INSERT INTO @IdContactGroupsTable
--    SELECT DISTINCT LTRIM(RTRIM([Value])) FROM dbo.Split(@IdContactGroups, ',')


--DECLARE @IdStatusGroupsTable TABLE (IdStatusGroup INT PRIMARY KEY)
--INSERT INTO @IdStatusGroupsTable
--    SELECT DISTINCT LTRIM(RTRIM([Value])) FROM dbo.Split(@IdStatusGroups, ',')


--DECLARE @IdLeadTypeGroupsTable TABLE (IdLeadTypeGroup INT PRIMARY KEY)
--INSERT INTO @IdLeadTypeGroupsTable
--    SELECT DISTINCT LTRIM(RTRIM([Value])) FROM dbo.Split(@IdLeadTypeGroups, ',')

--DECLARE @IdTagGroupsTable TABLE (IdTagGroup VARCHAR(100) PRIMARY KEY)
--INSERT INTO @IdTagGroupsTable
--    SELECT DISTINCT LTRIM(RTRIM([Value])) FROM dbo.Split(@IdTagGroups, ',')


--;WITH 
--    -- get raw contacts matching any of the filters
--    Raw_Contacts AS (
--        SELECT a.IdContact, 
--                CASE 
--                    WHEN @DeduplicationPolicy = 20 THEN a.IdAgent + '|' + ce.Email
--                    ELSE ce.Email
--                END AS discriminant
--            FROM Contact a WITH(NOLOCK)
--				INNER JOIN dbo.ContactGroup b WITH(NOLOCK)
--					ON a.IdContactGroup = b.IdContactGroup
--                LEFT JOIN Lead l WITH(NOLOCK)
--                    ON a.IdContact = l.IdContact
--                LEFT JOIN ContactTag t WITH(NOLOCK)
--                    ON a.IdContact = t.IdContact AND t.Active=1
--				Left Join ContactEmails ce
--					ON ce.IdContact=a.IdContact and ce.[Primary]=1
--            WHERE
--			(a.IdAgent = ISNULL(@IdAgent, CASE WHEN @AllowBrokerAccessAgentContact='Y' OR l.LeadFlag='Company Lead' THEN a.IdAgent ELSE '' END)
--						OR b.IsShared = 'Y')
--			AND
--			a.IdAccountGroup=@IdAccountGroup AND (a.IdAccount=@IdAccount OR @IdAccount=0 OR (a.IdAccount=0 AND a.IdAccountGroup=546))
--			AND a.Active=1
--			AND  
--                (1 = 0
--                    OR (LEN(@IdContacts) > 0 AND a.IdContact IN (SELECT IdContact FROM @IdContactsTable))
--                    OR (LEN(@IdContactGroups) > 0 AND a.IdContactGroup IN (SELECT IdContactGroup FROM @IdContactGroupsTable))
--                    OR (LEN(@IdStatusGroups) > 0 AND l.IdLeadStatus IN (SELECT IdStatusGroup FROM @IdStatusGroupsTable))
--                    OR (LEN(@IdLeadTypeGroups) > 0 AND l.IdLeadType IN (SELECT IdLeadTypeGroup FROM @IdLeadTypeGroupsTable))
--                    OR (LEN(@IdTagGroups) > 0 AND t.Tag IN (SELECT IdTagGroup FROM @IdTagGroupsTable))
--                )
--				AND a.SubscribedToEmails = 1		--Contact didn't unsubscribe
--							AND NOT EXISTS (SELECT *
--											FROM dbo.Configuration_UnSubscribedEmails  WITH(NOLOCK)
--											WHERE IdWebsite = @IdWebsite
--												AND Email = ce.Email
--												AND (Idagent=a.IdAgent OR ISNULL(IdAgent,'')=''))
--    ),
--    -- deduplicate contacts based on discriminant
--    UniqueContacts AS (
--        SELECT MAX(IdContact) AS IdContact
--            FROM Raw_Contacts
--        GROUP BY discriminant
--    )
--    -- get any additional details per contact
--    SELECT IdContact 
--        FROM UniqueContacts


--END

--GO

--GRANT EXEC ON [dbo].[usp_CRM_GetContactsByIdDripEmail] TO [crm]
