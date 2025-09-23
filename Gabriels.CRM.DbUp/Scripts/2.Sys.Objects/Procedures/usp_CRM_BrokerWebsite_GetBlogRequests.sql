SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_GetBlogRequests]
AS
BEGIN
	INSERT INTO BrokerWebsite_Blog_Request (
		Idwebsite
		,ClientName
		,DomainName
		,DateCreated
		)
	SELECT DISTINCT A.Idwebsite
		,C.WebsiteName
		,B.DomainName AS DomainName
		,GETDATE()
	FROM BrokerWebsite_Launch_Log A WITH (NOLOCK)
	INNER JOIN BrokerWebsite_Domain B WITH (NOLOCK) ON A.Idwebsite = B.Idwebsite
	LEFT JOIN Cache_ParentAccounts C WITH (NOLOCK) ON A.Idwebsite = C.Idwebsite
	LEFT JOIN BrokerWebsite_Blog_Request D WITH (NOLOCK) ON D.Idwebsite = A.Idwebsite
	WHERE D.DomainName IS NULL

	SELECT Id
		,Idwebsite
		,ClientName
		,DomainName
		,ProcessStatus
		,RetryStatus
	FROM BrokerWebsite_Blog_Request
	WHERE ProcessStatus IN (
			0
			,2
			,- 1
			)
		AND RetryStatus IN (
			0
			,1
			,2
			,3
			)
END
GO

GRANT EXEC
	ON [usp_CRM_BrokerWebsite_GetBlogRequests]
	TO CRM