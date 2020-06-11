SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_ProcessListingAlerts') IS NOT NULL
	DROP PROCEDURE usp_ProcessListingAlerts
GO

CREATE PROCEDURE [dbo].[usp_ProcessListingAlerts]  
AS  
BEGIN  
  
SET NOCOUNT ON;  
  
  
INSERT INTO Archive_ListingAlert_Data(DateAdded,IdCampaign,IdListing,Address,AddrCity,AddrStateAbbr,AddressFormatted,  
 AddrZip,PropertyThumbnail,Photos,NameCountryISO3,OpenHouseDate,OpenHouseTime,Bedroom,BathsFull,BathsPartial,Price,  
 CommentsShort,CommentsLong,PostedDaysAgo,CBSAName,AgentPhoto,AgentName,AgentTitle,AgentDesignation,AgentPhoneMobile,  
 AgentPhonePrimary,AgentPhoneOffice,AgentEmail,AgentUrl,ListingType,ListingUrl,ListingTitle,Latitude,Longitude,AddressDisplay,ListingAlertType,DisplayAddress,Addrneighborhood)  
  
 SELECT DateAdded,IdCampaign,IdListing,Address,AddrCity,AddrStateAbbr,AddressFormatted,  
 AddrZip,PropertyThumbnail,Photos,NameCountryISO3,OpenHouseDate,OpenHouseTime,Bedroom,BathsFull,BathsPartial,Price,  
 CommentsShort,CommentsLong,PostedDaysAgo,CBSAName,AgentPhoto,AgentName,AgentTitle,AgentDesignation,AgentPhoneMobile,  
 AgentPhonePrimary,AgentPhoneOffice,AgentEmail,AgentUrl,ListingType,ListingUrl,ListingTitle,Latitude,Longitude,AddressDisplay,ListingAlertType,DisplayAddress,Addrneighborhood  
 FROM ListingAlert_Data  WITH(NOLOCK)  
  
  
  
 Truncate table ListingAlert_Data  
  
  
INSERT INTO Archive_Process_ListingAlert(DateProcessed,IdCampaign,IdWebsite,WebsiteUrl,IdAccountGroup,  
IdAccount,IdContact,Idlead,ContactName,ContactEmail,ContactIdAgent,ContactAgentName,ContactAgentEmail,ContactAgentWebsite,  
CampaignCreatedBy,Frequency,SerializedFilters,SerializedSearchParameters,IsProcessed)  
  
SELECT DateProcessed,IdCampaign,IdWebsite,WebsiteUrl,IdAccountGroup,  
IdAccount,IdContact,Idlead,ContactName,ContactEmail,ContactIdAgent,ContactAgentName,ContactAgentEmail,ContactAgentWebsite,  
CampaignCreatedBy,Frequency,SerializedFilters,SerializedSearchParameters,IsProcessed  
FROM Process_ListingAlert  WITH(NOLOCK)  
  
TRUNCATE TABLE Process_ListingAlert  
  
INSERT INTO Process_ListingAlert(DateProcessed,IdCampaign,IdWebsite,WebsiteUrl,IdAccountGroup,  
IdAccount,IdContact,Idlead,ContactName,ContactEmail,ContactIdAgent,ContactAgentName,ContactAgentEmail,ContactAgentWebsite,  
CampaignCreatedBy,Frequency,SerializedFilters,SerializedSearchParameters,IsProcessed)  
  
Select GETDATE() AS DateProcessed, b.IdCampaign,f.ClientIdWebsite,CASE WHEN e.IdAccountGroup=526 THEN 'www.elliman.com' ELSE g.WebsiteUrl END as WebsiteUrl,e.IdAccountGroup,e.IdAccount,  
e.IdContact,d.IdLead,e.FirstName+' '+e.LastName as ContactName,ce.Email as ContactEmail,e.idagent as ContactIdAgent,  
CASE WHEN c.RecordType=2 THEN c.FirstName+' '+c.LastName ELSE '' END as ContactAgentName,  
CASE WHEN c.RecordType=2 and isnull(c.contactemail,'')<>'' then c.contactemail  
WHEN c.RecordType=2 and isnull(c.email,'')<>'' then c.email   ELSE '' END as ContactAgentEmail,  
CASE WHEN c.RecordType=2 THEN c.ContactWebsite ELSE '' END as ContactAgentWebsite,b.CreatedBy as CampaignCreatedBy,  
Frequency,SerializedFilters,SerializedSearchParameters,0    
from  ListingAlerts b WITH(NOLOCK)  
Inner Join [172.20.21.21].CRM.dbo.Lead d WITH(NOLOCK)  
on b.Idlead=d.Idlead  
Inner Join [172.20.21.21].CRM.dbo.contact e WITH(NOLOCK)  
on d.IdContact=e.IdContact  
Inner Join [172.20.21.21].CRM.dbo.contactemails ce  WITH(NOLOCK)  
on e.idcontact=ce.idcontact and ce.[primary]=1  
Left Join [172.20.21.21].CRM.dbo.AppUser c WITH(NOLOCK)  
on e.IdAccountGroup=c.IdAccountGroup and e.IdAgent=c.IdRecord and c.active='Y'  
Inner Join [172.20.21.21].CRM.dbo.Cache_ParentAccounts f  WITH(NOLOCK)  
on e.IdAccountGroup=f.IdAccountGroup and e.IdAccount=f.IdAccount  
INNER Join vw_CMS_WebsiteURLsPerId g ON f.IdWebsite = g.IdWebsite AND g.IsDefault = 1 
LEFT JOIN [172.20.21.21].CRM.dbo.Configuration_UnsubscribedEmails H ON H.Email = ce.Email AND H.Idwebsite = f.idwebsite and (isnull(H.idagent,'')='' or H.idagent=e.IdAgent) 
where b.IdCampaignType=10  and e.active=1 and e.SubscribedToEmails<>0 and b.active=1  
--and e.email not in(select email from [172.20.21.21].CRM.dbo.Configuration_UnsubscribedEmails where IdWebsite=f.IdWebsite and (isnull(idagent,'')='' or idagent=e.IdAgent))  
and SerializedSearchParameters not like '%d1p1:%'  
AND H.Email IS NULL
AND b.Idlead>0


INSERT INTO Process_ListingAlert(DateProcessed,IdCampaign,IdWebsite,WebsiteUrl,IdAccountGroup,  
IdAccount,IdContact,Idlead,ContactName,ContactEmail,ContactIdAgent,ContactAgentName,ContactAgentEmail,ContactAgentWebsite,  
CampaignCreatedBy,Frequency,SerializedFilters,SerializedSearchParameters,IsProcessed)  

Select distinct  GETDATE() AS DateProcessed, b.IdCampaign,f.ClientIdWebsite,CASE WHEN e.IdAccountGroup=526 THEN 'www.elliman.com' ELSE g.WebsiteUrl END as WebsiteUrl,e.IdAccountGroup,e.IdAccount,  
0 as IdContact,0 as IdLead,''  as ContactName,'' as ContactEmail,'' as ContactIdAgent,  
'' as ContactAgentName,  
'' as ContactAgentEmail,  
'' as ContactAgentWebsite,b.CreatedBy as CampaignCreatedBy,  
Frequency,SerializedFilters,SerializedSearchParameters,0    
from  ListingAlerts b WITH(NOLOCK)  
INNER JOIN  Campaign_Leads cl 
ON b.idcampaign=cl.IdCampaign
Inner Join [172.20.21.21].CRM.dbo.Lead d WITH(NOLOCK)  
on cl.Idlead=d.Idlead  
Inner Join [172.20.21.21].CRM.dbo.contact e WITH(NOLOCK)  
on d.IdContact=e.IdContact  
Inner Join [172.20.21.21].CRM.dbo.contactemails ce  WITH(NOLOCK)  
on e.idcontact=ce.idcontact and ce.[primary]=1  
Left Join [172.20.21.21].CRM.dbo.AppUser c WITH(NOLOCK)  
on e.IdAccountGroup=c.IdAccountGroup and e.IdAgent=c.IdRecord and c.active='Y'  
Inner Join [172.20.21.21].CRM.dbo.Cache_ParentAccounts f  WITH(NOLOCK)  
on e.IdAccountGroup=f.IdAccountGroup and e.IdAccount=f.IdAccount  
INNER Join vw_CMS_WebsiteURLsPerId g ON f.IdWebsite = g.IdWebsite AND g.IsDefault = 1 
LEFT JOIN [172.20.21.21].CRM.dbo.Configuration_UnsubscribedEmails H ON H.Email = ce.Email AND H.Idwebsite = f.idwebsite and (isnull(H.idagent,'')='' or H.idagent=e.IdAgent) 
where b.IdCampaignType=10  and e.active=1 and e.SubscribedToEmails<>0 and b.active=1  
--and e.email not in(select email from crm_dev.dbo.Configuration_UnsubscribedEmails where IdWebsite=f.IdWebsite and (isnull(idagent,'')='' or idagent=e.IdAgent))  
and SerializedSearchParameters not like '%d1p1:%'  
AND H.Email IS NULL
AND ISNULL( b.Idlead,0)=0
  
  
END  
GRANT EXEC
	ON [dbo].usp_ProcessListingAlerts
	TO [crm]