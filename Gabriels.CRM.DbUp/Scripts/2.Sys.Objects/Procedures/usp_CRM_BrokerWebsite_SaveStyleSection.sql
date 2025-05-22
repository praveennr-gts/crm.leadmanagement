SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_BrokerWebsite_SaveStyleSection') IS NOT NULL
	DROP PROCEDURE usp_CRM_BrokerWebsite_SaveStyleSection
GO

CREATE PROCEDURE usp_CRM_BrokerWebsite_SaveStyleSection
@IdAppUser INT,
@StyleSectionJson NVARCHAR(MAX)

AS 

BEGIN


Declare @IdWebsite INT

Select @IdWebsite = IdWebsite
FROM Cache_ParentAccounts a
Inner Join AppUser_Contexts b
ON a.IdAccountGroup = b.IdAccountGroup AND a.IdAccount = b.IdAccount
WHERE b.IsDefault=1 AND b.IdAppUser=@IdAppUser


IF EXISTS(SELECT TOP 1 1 FROM BrokerWebsite_StyleSection WHERE IdWebsite = @IdWebsite)
UPDATE BrokerWebsite_StyleSection
SET StyleSectionJson= @StyleSectionJson
WHERE IdWebsite = @IdWebsite

ELSE 
INSERT INTO BrokerWebsite_StyleSection(IdWebsite,StyleSectionJson)
SELECT @IdWebsite,@StyleSectionJson

END

GO

GRANT EXEC ON usp_CRM_BrokerWebsite_SaveStyleSection TO crm
GO