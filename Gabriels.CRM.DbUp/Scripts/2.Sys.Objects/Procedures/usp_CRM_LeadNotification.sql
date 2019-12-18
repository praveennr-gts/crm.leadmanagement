SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_LeadNotification') IS NOT NULL
	DROP PROCEDURE usp_CRM_LeadNotification
GO

CREATE PROCEDURE [dbo].[usp_CRM_LeadNotification]
@IdLead INT,
@IdAgent Varchar(30),
@Neighborhood Varchar(500)

As
Begin


Declare @Body varchar(max),
@Subject Varchar(200),
@AgentEmail Varchar(100),
@CCAddress Varchar(200),
@Name Varchar(100),
@Title Varchar(300),
@Message Varchar(max),
@Leadurl Varchar(500),
@ListingUrl Varchar(500),
@IdContact INT


Select @Body=Body,
@Subject=Subject 
from EmailTemplate with(nolock) Where IdEmailTemplate=25141

Select @AgentEmail=AgentEmail
From Cache_Agent with(nolock)
Where Idwebsite=581 AND IdAgent=@IdAgent

IF @Neighborhood LIKE '%Milford Office%'
SET @CCAddress='clonghenry@chantre.com,info@chantre.com'
ELSE
IF @Neighborhood LIKE '%Honesdale Office%'
SET @CCAddress='cdunn@chantre.com,info@chantre.com'
ELSE
IF @Neighborhood LIKE '%Hemlock Farms Office%'
SET @CCAddress='info@chantre.com'
ELSE
IF @Neighborhood LIKE '%Lake Wallenpaupack%'
SET @CCAddress='info@chantre.com'

Select @Name=ISNULL(a.Firstname,'')+' '+ISNULL(a.LastName,''),@IdContact=a.IdContact
From Contact a with(nolock)
Inner Join Lead b with(nolock)
On a.IdContact=b.Idcontact
Where b.IdLead=@IdLead

Select @Title=Title,@Message=Message,@ListingUrl=ReferrerUrl
From RecordLookup a with(nolock)
Inner Join LeadRecordAssociation b with(nolock)
ON a.IdRecord=b.IdRecord
Where b.IdLead=@IdLead

SET @Leadurl='http://inddcr.crm.gabriels.net/ContactDetail/'+Convert(Varchar,@IdContact)

SET @Body=Replace(
Replace(
Replace(
Replace(
Replace(@Body,'{{ContactName}}',ISNULL(@Name,'')),
	'{{Title}}',ISNULL(@Title,'')),
	'{{{Message}}}',ISNULL(@Message,'')),
	'{{{ActionUrl}}}',ISNULL(@Leadurl,'')),
	'{{SeoURL}}',ISNULL(@ListingUrl,''))



INSERT INTO dbo.queue_email
( 
FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, DateCreated, IdSMTPConfig
)
select 'Xcelerate CRM <crm@gabriels.net>',ISNULL(@AgentEmail, ''),ISNULL(@AgentEmail, ''),ISNULL(@CCAddress, ''),'praveennrjobs@gmail.com',ISNULL(@Subject,''),ISNULL(@Body, ''),Getdate(),0



END


GO

GRANT EXEC
	ON [dbo].usp_CRM_LeadNotification
	TO [crm]