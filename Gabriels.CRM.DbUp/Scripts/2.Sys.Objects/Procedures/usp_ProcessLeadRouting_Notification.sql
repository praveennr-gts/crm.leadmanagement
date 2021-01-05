SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_ProcessLeadRouting_Notification') IS NOT NULL
    DROP PROCEDURE usp_ProcessLeadRouting_Notification
GO

CREATE PROCEDURE [dbo].[usp_ProcessLeadRouting_Notification]
	@IdLead INT,
	@Type VARCHAR(100),
	@IdAgent VARCHAR(30)
AS
BEGIN

	DECLARE
		@IdAccount INT
		,@IdAccountGroup INT
		,@TemplateHeaderLogo VARCHAR(500)
		,@Message VARCHAR(MAX)
		,@IdEmailTemplate INT
		,@FromAddress VARCHAR(4000)
		,@CCAddress VARCHAR(4000)
		,@BCCAddress VARCHAR(4000)
		,@Subject VARCHAR(200)
		,@IdContact INT
		,@ActivityComments VARCHAR(MAX)
		,@NotifiedAgentName VARCHAR(500)
		,@ListingAddress NVARCHAR(4000)
		,@ListingNote NVARCHAR(4000)
		,@IdWebsite INT
		,@LeadType VARCHAR(100)
		,@ContactName VARCHAR(200)
		,@IdAppUser INT
		,@AgentName NVARCHAR(200)
		,@ContactEmail VARCHAR(100)
		,@ContactPhone VARCHAR(100)


	----------------------------------------------------------------------------------------
	-- Get Lead Routing Details
	----------------------------------------------------------------------------------------
	SELECT @IdAccount = b.IdAccount
		,@IdAccountGroup = b.IdAccountGroup
		,@IdContact = b.IdContact
		,@ListingNote = REPLACE(c.[Message], '\n', '<br/>')
		,@ListingAddress = ISNULL(d.Title, '')
		,@LeadType = CWL.NAME
		,@ContactName = ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,'')
		,@ContactPhone = cp.Phone
		,@ContactEmail = cee.Email
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	LEFT JOIN LeadRecordAssociation c WITH (NOLOCK) ON a.IdLead = c.IdLead AND  ISNULL(c.IdRecord, '') <> 'BHHS-l-NOMLSID'
	LEFT JOIN RecordLookup d WITH (NOLOCK) ON c.IdRecord = d.IdRecord
	left JOIN Configuration_LeadTypes lt ON a.IdLeadType = lt.IdLeadType
	LEFT JOIN Configuration_Website_LeadTypes CWL ON CWL.IdLeadType = lt.IdLeadType AND CWL.IdWebsite = 0
	LEFT JOIN ContactEmails cee WITH (NOLOCK) ON a.IdContact = cee.Idcontact
			AND cee.[Primary] = 1
	LEFT JOIN ContactPhones cp WITH (NOLOCK) ON  a.IdContact = cp.IdContact
			AND cp.[Primary] = 1
	WHERE a.IdLead = @IdLead
		

	Select Top 1 @IdAppUser=IdAppUser
	FROM Log_LeadRoutingLeads
	Where IdLead=@IdLead
	ORDER BY IdLog DESC

	SELECT 
		@AgentName = FirstName + ' ' + LastName
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAgent = @IdAgent 
		AND IdAccountGroup = @IdAccountGroup
		
	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

				
	SELECT @FromAddress = ISNULL(DefaultFrom, '')
		,@CCAddress = ISNULL(DefaultCC, '')
		,@BCCAddress = ISNULL(DefaultBCC, '')
		,@Subject = ISNULL([Subject], '')
		,@Message = ISNULL(Body, '')
	FROM dbo.EmailTemplate WITH (NOLOCK)
	WHERE IdEmailTemplateType=200
	AND IdAccountGroup=@IdAccountGroup
	AND (IdAccount=@IdAccount OR IdAccount=0)
	AND Name=@Type

	DECLARE @IdSmtpConfig INT = NULL

	SELECT @IdSmtpConfig = IdSmtpConfig
	FROM Configuration_CustomSMTP
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	INSERT INTO dbo.Queue_Email (
		FromAddress
		,ReplyToAddress
		,ToAddress
		,CCAddress
		,BCCAddress
		,[Subject]
		,Body
		,Headers
		,Attachments
		,DateCreated
		,IdSMTPConfig
		,IsPriority
		)
	SELECT FromAddress = @FromAddress
		,ReplyToAddress = ''
		,ToAddress = Email
		,CCAddress = @CCAddress
		,BCCAddress = 'senthil@gabriels,praveen@gabriels.net,senthilmserd@gmail.com,praveennrjobs@gmail.com,mailforvinoth.s@gmail.com'
		,[Subject] = @Subject
		,Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@Message, '{{UserName}}', FirstName+' '+LastName),  '{{AgentName}}', @AgentName), '{{ListingAddress}}', ISNULL(@ListingAddress, '')),'{{ContactName}}', ISNULL(@ContactName, '')), '{{Title}}', ISNULL(@ListingAddress, '')),'{{ContactEmail}}', ISNULL(@ContactEmail, '')),'{{ContactPhone}}', ISNULL(@ContactPhone, ''))
		,Headers = ''
		,Attachments = ''
		,DateCreated = GETDATE()
		,IdSMTPConfig = ISNULL(@IdSmtpConfig, 3)
		,IsPriority = 1
	FROM AppUser
	WHERE IdAppUser = @IdAppUser		

				
END

GO

GRANT EXEC ON 
	[dbo].usp_ProcessLeadRouting_Notification 
	TO [crm]