SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetUnlimitedSirFormSubmissionReport') IS NOT NULL
	DROP PROCEDURE usp_Report_GetUnlimitedSirFormSubmissionReport
GO

CREATE PROCEDURE [dbo].[usp_Report_GetUnlimitedSirFormSubmissionReport]

@IdAccountGroup INT,
@IdAccount INT,
@IdUser INT,
@StartDate DATETIME,
@EndDate DATETIME,
@IdAgent VARCHAR(50) = NULL

AS
BEGIN

	IF @StartDate = @EndDate
	BEGIN

	SET @EndDate = DATEADD(D, 1, @StartDate)

	END	

	SELECT ISNULL(a.Firstname+' '+a.LastName,'') AS Name,
			ISNULL(ce.email,'') AS Email,
			ISNULL(cp.phone,'') AS Phone,
			c.DateCreated as [Form Submitted Date],
			ISNULL(c.Message,'') AS Mesage
	FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK)
			ON a.IdContact=b.Idcontact
		INNER JOIN dbo.LeadRecordAssociation c WITH (NOLOCK)
			ON b.Idlead=c.IdLead
		LEFT JOIN ContactEmails ce
			ON a.IdContact=ce.IdContact and ce.[Primary] =1
		LEFT JOIN ContactPhones cp
			ON a.IdContact=cp.IdContact and cp.[Primary]=1		
	WHERE a.IdAccountGroup=10 
		AND a.IdAccount=4039 
		AND c.IdRecord like 'FormSubmission-l%'
		AND c.DateCreated >= @StartDate
		AND c.DateCreated < @EndDate
	ORDER BY c.DateCreated

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetUnlimitedSirFormSubmissionReport
	TO [crm]

