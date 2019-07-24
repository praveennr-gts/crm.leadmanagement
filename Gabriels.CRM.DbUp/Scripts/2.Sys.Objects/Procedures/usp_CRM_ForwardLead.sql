SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ForwardLead') IS NOT NULL
	DROP PROCEDURE usp_CRM_ForwardLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_ForwardLead]
	@IdLead INT,
	@Email VARCHAR(100),
	@AuthenticationToken VARCHAR(100)
AS
BEGIN

	DECLARE	@Body VARCHAR(MAX),
			@FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>',
			@ToAddress VARCHAR(4000) = @Email,
			@CCAddress VARCHAR(4000) = 'praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net,vinoth@gabriels.net',
			@Subject VARCHAR(200) = 'Referral Lead',
			@IdAgent VARCHAR(100)
	
	SELECT
		@IdAgent = CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken
	
	
	SELECT * INTO #TEMP FROM
	(
	SELECT				
				IdAccount				= c.IdAccount,
				IdAccountGroup			= c.IdAccountGroup,
				IdLead					= b.IdLead,
				IdContact				= b.IdContact,
				LeadStatus				= f.Name,
				LeadType				= e.Name,
				ContactName				= c.Name,
				ContactEmail			= ce.Email,
				ContactPhone			= cp.Phone,
				ContactDateCreated		= CONVERT(VARCHAR, dbo.udf_CRM_GetUTCAdjustedDateTime(c.IdAccountGroup, c.IdAccount, c.DateCreated, NULL), 101),
				ContactListings			= ISNULL(LA.IdRecord,''),
				Title					= ISNULL(RL.Title,''),
				PropertyLink			= ISNULL(RL.PropertyLink,''),
				IdAgent					= ISNULL(Ap.IdRecord, ''),
				AgentName				= CASE WHEN ISNULL(LTRIM(RTRIM(ISNULL(Ap.FirstName,'') + ' ' + ISNULL(Ap.LastName,''))),'Admin')='' THEN 'Admin' 
											Else ISNULL(LTRIM(RTRIM(ISNULL(Ap.FirstName,'') + ' ' + ISNULL(Ap.LastName, ''))),'Admin') END,
				Comments				= ISNULL(LA.Message,''),
				IdWebsite				= h.IdWebsite,
				TemplateHeaderLogo1		= ISNULL(g.TemplateHeaderLogo,''),
				WebsiteName				= h.Websitename
			FROM dbo.Lead b
				INNER JOIN dbo.Contact c
					ON b.IdContact = c.IdContact
				LEFT JOIN ContactEmails ce
					ON c.IdContact=ce.IdContact and ce.[Primary] =1
				LEFT JOIN ContactPhones cp
					ON c.IdContact=cp.IdContact and cp.[Primary]=1
				INNER JOIN dbo.LeadType e
					ON b.IdLeadType = e.IdLeadType				
				LEFT JOIN dbo.LeadRecordAssociation LA
					ON b.IdLead = LA.IdLead 
				LEFT JOIN dbo.RecordLookup RL
					ON LA.IdRecord	= RL.IdRecord	
				INNER JOIN dbo.Configuration_Feature g
					ON (c.IdAccount = g.IdAccount OR g.IdAccount=0) AND c.IdAccountGroup = g.IdAccountGroup
				INNER JOIN dbo.Cache_ParentAccounts h
					ON c.IdAccountGroup = h.IdAccountGroup AND c.IdAccount = h.IdAccount
				CROSS APPLY(SELECT TOP 1 [Name] FROM dbo.Configuration_LeadStatus WITH(NOLOCK)
					WHERE b.IdLeadStatus = IdLeadStatus) f
				LEFT JOIN dbo.AppUser Ap
					ON c.IdAgent = Ap.IdRecord	AND Ap.IdAccountGroup = c.IdAccountGroup
			WHERE b.IdLead = @IdLead AND
					C.IdAgent = ISNULL(@IdAgent,C.IdAgent)	
 )FF	
 		
	-------------------------------------------------------------------------------------------------------------------------------
	--- Replace Template Name Values
	-------------------------------------------------------------------------------------------------------------------------------
				
		SELECT @Body = Body FROM EmailTemplate WHERE IdEmailTemplate = 4649
				
			SELECT @Body= REPLACE(@Body,'{{TemplateHeaderLogo}}',TemplateHeaderLogo1) FROM #TEMP
				
				SELECT @Body = REPLACE(@Body,'[AgentName]',AgentName) FROM #TEMP
				
					SELECT  @Body = REPLACE(@Body,'[BrokerName]',WebsiteName) FROM #TEMP
				
						SELECT @Body  = REPLACE(@Body,'{{LEADTYPE}}',LeadType) FROM #TEMP
				
							SELECT  @Body  = REPLACE(@Body,'{{ContactName}}',ContactName) FROM #TEMP
				
								SELECT @Body  = REPLACE(@Body,'{{ContactEmail}}',ContactEmail) FROM #TEMP
				
									SELECT @Body  = REPLACE(@Body,'{{ContactPhone}}',ContactPhone) FROM #TEMP
				
										SELECT @Body  = REPLACE(@Body,'{{DateCreated}}',ContactDateCreated) FROM #TEMP
				
											SELECT @Body  =REPLACE(REPLACE(@Body,'{{{SeoURL}}}',ISNULL(PropertyLink,'')),'{{Title}}',ISNULL(Title,'')) FROM #TEMP
				
												SELECT @Body  = REPLACE(@Body,'{{{Message}}}',Comments) FROM #TEMP
				
													SELECT @Body = REPLACE(@Body,'{{#ContactListings}}','')
				
														SELECT @Body = REPLACE(@Body,'{{/ContactListings}}','')
				
	----------------------------------------------------------------------------------------------------------------------------------------------
	---				Sending Email
	----------------------------------------------------------------------------------------------------------------------------------------------			
		IF EXISTS(SELECT 1 FROM #TEMP)
		BEGIN

		INSERT INTO crm.dbo.Queue_Email
		(
			FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig
		)
		VALUES
		(
			@FromAddress, '', @ToAddress, '', @CCAddress, @Subject, @Body, '', '', GETDATE(), 100
		)
		END			
			
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ForwardLead
	TO [crm]