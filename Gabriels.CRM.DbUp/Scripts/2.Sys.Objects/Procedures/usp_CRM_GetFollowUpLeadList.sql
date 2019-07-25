SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetFollowUpLeadList') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetFollowUpLeadList
GO

--CREATE PROCEDURE [dbo].[usp_CRM_GetFollowUpLeadList]
--	@IdAccountGroup INT,
--	@IdAccount INT,
--	@IdAgent VARCHAR(50) = NULL	
--AS
--BEGIN

--	IF @IdAccountGroup=434 AND @IdAccount=435
--	Begin

--	SELECT * FROM
--	(
--	SELECT a.IdLead, b.IdContact, ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,'') as Name, a.IdLeadStatus, DATEDIFF(DAY, a.DateLastActive, GETDATE()) AS LastActiveDaysElapsed, c.name as 'LeadStatus' 
--	FROM dbo.Lead a
--	INNER JOIN dbo.Contact b ON a.IdContact = b.IdContact
--	LEFT JOIN dbo.LeadStatus c ON a.IdLeadStatus=c.IdLeadStatus
--	WHERE b.IdAccountGroup=@IdAccountGroup
--		AND b.IdAccount=@IdAccount
--		AND	b.IdAgent= ISNULL(@IdAgent,b.IdAgent)
--	) Temp
--	WHERE (Temp.IdLeadStatus = 145 AND Temp.LastActiveDaysElapsed > 14)
--		OR(Temp.IdLeadStatus = 160 AND Temp.LastActiveDaysElapsed > 5)
--		OR(Temp.IdLeadStatus = 170 AND Temp.LastActiveDaysElapsed > 2)
--		OR(Temp.IdLeadStatus = 180 AND Temp.LastActiveDaysElapsed > 1)
--		-- OR	(Temp.LastActiveDaysElapsed>180 AND Temp.IdLeadStatus > 10 AND Temp.IdLeadStatus < 1000)
--	ORDER BY 
--	CASE Temp.IdLeadStatus 
--	WHEN 145 THEN 1
--	WHEN 160 THEN 2
--	WHEN 170 THEN 3
--	WHEN 180 THEN 4
--	END, 
--	Temp.LastActiveDaysElapsed

--	END
--	ELSE
--	Begin

--	SELECT * FROM
--	(
--	SELECT a.IdLead, b.IdContact, ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,'') as Name, a.IdLeadStatus, DATEDIFF(DAY, a.DateLastActive, GETDATE()) AS LastActiveDaysElapsed 
--	FROM dbo.Lead a
--	INNER JOIN dbo.Contact b ON a.IdContact = b.IdContact
--	LEFT JOIN dbo.LeadStatus c ON a.IdLeadStatus=c.IdLeadStatus
--	WHERE b.IdAccountGroup=@IdAccountGroup
--		AND b.IdAccount=@IdAccount
--		AND	b.IdAgent= ISNULL(@IdAgent,b.IdAgent)
--	) Temp
--	WHERE (Temp.IdLeadStatus = 30 AND Temp.LastActiveDaysElapsed>30)
--		OR	(Temp.IdLeadStatus = 40 AND Temp.LastActiveDaysElapsed>60)		
--		OR (Temp.IdLeadStatus = 35 AND Temp.LastActiveDaysElapsed > 7)
--		-- OR	(Temp.LastActiveDaysElapsed>180 AND Temp.IdLeadStatus > 10 AND Temp.IdLeadStatus < 1000)
--	ORDER BY 
--	CASE Temp.IdLeadStatus 
--	WHEN 35 THEN 1 
--	WHEN 30 THEN 2 
--	WHEN 40 THEN 3 END, 
--	Temp.LastActiveDaysElapsed
--	END
--END

--GO

--GRANT EXEC
--	ON [dbo].usp_CRM_GetFollowUpLeadList
--	TO [crm]
