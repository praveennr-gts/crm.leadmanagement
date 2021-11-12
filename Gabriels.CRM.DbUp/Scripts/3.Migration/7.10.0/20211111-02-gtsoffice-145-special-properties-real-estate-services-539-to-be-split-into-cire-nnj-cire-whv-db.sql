IF DB_ID('CRM_GTS') IS NOT NULL
BEGIN

DECLARE @IdContact INT, @Email NVARCHAR(500), @IdLead INT
 
INSERT INTO Contact(IdContactGroup,IdAgent,IdAccount,IdAccountGroup,Email,Extrainfo,Tag,Datecreated,Active,SubscribedToEmails,DateModified,Title,IdCompany,Firstname,
Lastname,IdContactStatus,AccountHierarchy,Unengaged)
Select IdContactGroup,IdAgent,IdAccount,IdAccountGroup,Email,Extrainfo,Tag,Datecreated,Active,SubscribedToEmails,DateModified,Title,IdCompany,'Christie''s Int''l Real Estate',
'WHV (Westchester)',IdContactStatus,AccountHierarchy,Unengaged
from contact where idcontact = 8603

SET @IdContact = SCOPE_IDENTITY()

SET @Email = (SELECT Email FROM Contact WITH(NOLOCK) WHERE IdContact = @IdContact)

IF(ISNULL(@Email,'') <> '')
BEGIN
INSERT INTO ContactEmails(IdContact,Email,[Verified],[Primary])
SELECT @IdContact,@Email,1,1
END

INSERT INTO lead(IdWebsite,IdContact,IdUser,IdLeadStatus,IdLeadType,DateLastActive,LeadFlag,Referral,DateAssigned)
Select 600,@IdContact,0,1000,80,'2020-12-23 13:55:35.720','Affinity Platform,Xcelerate CRM',NULL,'2017-05-10 09:51:58.213'

SET @IdLead = SCOPE_IDENTITY()

INSERT INTO GTS_CustomerInfo(
	[IdLead]
      ,[IdAgent_Sales]
      ,[IdAgent_SIM]
      ,[IdAgent_CSM]
      ,[IdContractTerm]
      ,[IdWebsite]
      ,[BetaSiteUrl]
      ,[ProductionLaunchUrl]
      ,[ImplementationCycle]
      ,[Powering_Affinity]
      ,[Powering_Xcelerate]
      ,[IdAccountGroup]
      ,[AdminGroupId]
      ,[SiteName]
      ,[AdminSiteUrl]
      ,[BetaSiteStatus]
      ,[ImplementationType]
      ,[Implementation_Affinity]
      ,[Implementation_Xcelerate]
      ,[CustomerTier]
      ,[EstimatedLaunchDate]
      ,[Monthly_AdvanceAgentWebsite]
	  )
	  SELECT 
	  @IdLead
      ,[IdAgent_Sales]
      ,[IdAgent_SIM]
      ,[IdAgent_CSM]
      ,[IdContractTerm]
      ,600
      ,[BetaSiteUrl]
      ,[ProductionLaunchUrl]
      ,[ImplementationCycle]
      ,[Powering_Affinity]
      ,[Powering_Xcelerate]
      ,[IdAccountGroup]
      ,[AdminGroupId]
      ,[SiteName]
      ,[AdminSiteUrl]
      ,[BetaSiteStatus]
      ,[ImplementationType]
      ,[Implementation_Affinity]
      ,[Implementation_Xcelerate]
      ,[CustomerTier]
      ,[EstimatedLaunchDate]
      ,[Monthly_AdvanceAgentWebsite]
	  FROM GTS_CustomerInfo
	  WHERE IdLead = 60737

	  INSERT INTO GTS_CustomerLaunch(
[IdLead]
      ,[IdLaunchStatus]
      ,[DateCreated]
	  )
	  SELECT @IdLead
      ,[IdLaunchStatus]
      ,[DateCreated]
	  FROM [GTS_CustomerLaunch]
  WHERE idlead = 60737

END

	

