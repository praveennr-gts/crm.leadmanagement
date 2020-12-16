SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER  PROCEDURE [dbo].[usp_Report_GetListingAlertEmailOpenStat] --10,724,'','2017-01-01','2017-07-07',NULL

@IdAccountGroup INT,
@IdAccount INT,
@IdAppUserContext INT,
--@StartDate Datetime,
--@EndDate Datetime,
@IdAgent NVARCHARTVP READONLY

AS
BEGIN

	DECLARE @StartDate DATETIME
	
	DECLARE @EndDate DATETIME

	--IF @StartDate = @EndDate
	--BEGIN

	--SET @EndDate = DATEADD(D, 1, @StartDate)

	--END	
	
	SET @EndDate = (SELECT GETDATE()+1)
	
	SET @StartDate = (SELECT DATEADD(DD,-20,@EndDate))

	DECLARE @AgentFlag BIT = 0

IF EXISTS(SELECT TOP 1 1 FROM @IdAgent)
SET @AgentFlag = 1

	;WITH CTE AS(
	SELECT
		IdCampaign,
		DateCreated,
		ValidationStatus,
		IdContact
	FROM CampaignEmail a WITH(NOLOCK)	
	WHERE a.DateCreated BETWEEN @StartDate AND  @EndDate
	AND a.IdCampaign > 0
	AND ValidationStatus > -100
	)
	,#TEMP as(
	SELECT 
		a.IdCampaign,
		a.DateCreated,
		ValidationStatus,
		IdContact,
		b.Name
	FROM CTE a WITH(NOLOCK)
	INNER JOIN Campaign b 
	on a.idcampaign = b.idcampaign
	WHERE b.IdCampaignType=10
	AND b.Active = 'Y')
	

-----------------------------------------------------------------------------------------------------------------
	-- Get Email Sent Details
-----------------------------------------------------------------------------------------------------------------

SELECT  ISNULL(b.FirstName,'')+' '+ISNULL(b.LastName,'') AS [Lead Name],
		ce.Email AS [Lead Email],
		a.DateCreated AS [Mail Created Date],
		'<a href="/CampaignDetail/'+CONVERT(VARCHAR(20),a.IdCampaign)+'">'+a.name+'</a>' AS [Campaign Name],
		--a.IdCampaignEmail,
		--a.IdCampaign,
		'Email Status'=CASE
							WHEN a.validationstatus='-1' THEN 'Unsubcribed'
							WHEN a.validationstatus='0' THEN 'Unread'
							WHEN a.validationstatus='1' THEN '<font color="#c9922f">Read</font>'
							WHEN a.validationstatus='10' THEN '<font color="#82b346">Click Through</font>'
						END

FROM #TEMP a
INNER JOIN Contact b WITH(NOLOCK)
on a.IdContact = b.IdContact
LEFT JOIN ContactEmails ce
     ON b.IdContact=ce.IdContact and ce.[Primary] =1
LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
WHERE b.IdAccountGroup=@IdAccountGroup
	AND b.IdAccount=@IdAccount
	AND (@AgentFlag = 0 OR T.Value IS NOT NULL) 
ORDER BY a.DateCreated


--FROM #TEMP a
--WHERE EXISTS(SELECT ISNULL(B.FirstName,'')+' '+ISNULL(B.LastName,'') AS Name,B.Email FROM Contact b WITH(NOLOCK) WHERE a.Idcontact = b.IdContact and b.IdAccountGroup=@IdAccountGroup
--	AND b.IdAccount=@IdAccount AND b.IdAgent = ISNULL(@IdAgent,b.IdAgent))
--ORDER BY a.DateCreated	




--select [Lead Name],[Lead Email],[Mail Created Date],[Campaign Name],[Email Status] from VW_ListingAlertSummaryReport 
--	WHERE [Mail Created Date] >= @StartDate
--	AND [Mail Created Date] < @EndDate
--	AND IdAgent = ISNULL(@IdAgent,IdAgent)



END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetListingAlertEmailOpenStat
	TO [crm]

