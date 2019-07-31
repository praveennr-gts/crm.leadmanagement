SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GTS_GetCustomers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GTS_GetCustomers
GO

CREATE PROCEDURE [dbo].[usp_CRM_GTS_GetCustomers]
AS
BEGIN
	SELECT a.IdContact
		,ISNULL(a.FirstName,'')+' '+ISNULL(a.LastName,'') as Name
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	WHERE b.IdLeadStatus = 1000
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GTS_GetCustomers
	TO [crm]