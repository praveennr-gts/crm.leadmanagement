SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_BrokerWebsite_GetStyleSection') IS NOT NULL
	DROP PROCEDURE usp_CRM_BrokerWebsite_GetStyleSection
GO

CREATE PROCEDURE usp_CRM_BrokerWebsite_GetStyleSection
@IdAppUser INT

AS 

BEGIN


Declare @IdWebsite INT

Select @IdWebsite = IdWebsite
FROM Cache_ParentAccounts a
Inner Join AppUser_Contexts b
ON a.IdAccountGroup = b.IdAccountGroup AND a.IdAccount = b.IdAccount
WHERE b.IsDefault=1 AND b.IdAppUser=@IdAppUser

SELECT * FROM BrokerWebsite_StyleSection WHERE IdWebsite = @IdWebsite


END

GO

GRANT EXEC ON usp_CRM_BrokerWebsite_GetStyleSection TO crm
GO