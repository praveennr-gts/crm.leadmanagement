SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignById_EmailImpressions') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignById_EmailImpressions
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignById_EmailImpressions] ---NULL,39232,'a'
@Status INT= NULL,
@IdCampaign INT,
@AuthenticationToken VARCHAR(500),
@MaxNumberOfRecords INT=1000 

As
Begin

IF @Status=0
Begin

SELECT TOP (@MaxNumberOfRecords)
		0 as IdCampaignEmailImpression,
		b.IdCampaignEmail,
		b.IdCampaign,
		b.IdContact,
		ISNULL(c.FirstName,'')+' '+ISNULL(c.LastName,'') as 'Name',
		ce.Email,
		cp.Phone,
		'' AS ClickThroughURL,
		0 as ValidationStatus,
		DateLogged					= b.DateCreated
	FROM  dbo.CampaignEmail b 
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	LEFT JOIN ContactEmails ce
			ON c.IdContact=ce.IdContact and ce.[Primary] =1
	LEFT JOIN ContactPhones cp
			ON c.IdContact=cp.IdContact and cp.[Primary]=1
	WHERE b.IdCampaign = @IdCampaign
	AND b.ValidationStatus=0
	ORDER BY IdCampaignEmailImpression

END

ELSE IF @Status<>0 AND ISNULL(@Status,'')<>''
Begin

SELECT TOP (@MaxNumberOfRecords)
		IdCampaignEmailImpression,
		a.IdCampaignEmail,
		a.IdCampaign,
		b.IdContact,
		ISNULL(c.FirstName,'')+' '+ISNULL(c.LastName,'') as 'Name',
		ce.Email,
		cp.Phone,
		ISNULL(ClickThroughURL, '') AS ClickThroughURL,
		a.ValidationStatus,
		DateLogged					= DateLogged
	FROM CampaignEmailImpressions a
	INNER JOIN dbo.CampaignEmail b ON a.IdCampaignEmail = b.IdCampaignEmail
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	LEFT JOIN ContactEmails ce
			ON c.IdContact=ce.IdContact and ce.[Primary] =1
	LEFT JOIN ContactPhones cp
			ON c.IdContact=cp.IdContact and cp.[Primary]=1
	WHERE a.IdCampaign = @IdCampaign
	AND a.ValidationStatus=ISNULL(@Status,a.ValidationStatus)
	ORDER BY IdCampaignEmailImpression

END

ELSE IF ISNULL(@Status,'')=''
Begin

SELECT TOP (@MaxNumberOfRecords)
		0 as IdCampaignEmailImpression,
		b.IdCampaignEmail,
		b.IdCampaign,
		b.IdContact,
		ISNULL(c.FirstName,'')+' '+ISNULL(c.LastName,'') as 'Name',
		ce.Email,
		cp.Phone,
		'' AS ClickThroughURL,
		0 as ValidationStatus,
		DateLogged					= b.DateCreated
	FROM  dbo.CampaignEmail b 
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	LEFT JOIN ContactEmails ce
			ON c.IdContact=ce.IdContact and ce.[Primary] =1
	LEFT JOIN ContactPhones cp
			ON c.IdContact=cp.IdContact and cp.[Primary]=1
	WHERE b.IdCampaign = @IdCampaign
	ORDER BY IdCampaignEmailImpression
END

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignById_EmailImpressions
	TO [crm]
	