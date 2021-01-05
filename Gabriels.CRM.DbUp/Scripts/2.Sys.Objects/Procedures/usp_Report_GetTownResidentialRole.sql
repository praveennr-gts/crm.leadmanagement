SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetTownResidentialRole] 
(
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdAppUserContext INT
)
AS
BEGIN
 
     SELECT            ISNULL(FirstName,'')+' '+ISNULL(LastName, '') AS 'User Name' ,
                       CASE WHEN RecordType = 2 THEN 'Agent'
                            WHEN RecordType = 3 THEN 'Admin'
                            WHEN RecordType = 4 THEN 'Master Admin'
                            ELSE '' END AS 'Role',
                      CASE WHEN Active = 'Y' THEN 'Active'
                             WHEN Active = 'N' THEN 'InActive'
                             ELSE '' END AS 'Status'
     FROM Appuser 
     WHERE IdAccountGroup= 567 
       AND IdAccount IN ( SELECT IdAccount FROM Cache_ParentAccounts WHERE IdWebsite = 567) 
     ORDER BY [User Name]


END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetTownResidentialRole
	TO [crm]