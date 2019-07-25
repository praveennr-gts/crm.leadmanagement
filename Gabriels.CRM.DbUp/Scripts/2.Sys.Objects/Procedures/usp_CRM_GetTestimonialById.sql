SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTestimonialById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTestimonialById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTestimonialById]  
	@PublicAccessToken VARCHAR(100)
AS
BEGIN
	SELECT DISTINCT
		IdTestimonial = a.IdTestimonial,
		IdDeal = a.IdDeal,
		PublicAccessToken = a.PublicAccessToken,
		DateCreated = a.DateCreated,
		ProcessStatus = a.ProcessStatus,
		Rating = a.Rating,
		Message = a.Message,
		DateSubmitted = a.DateSubmitted,
		IdListing = b.IdListing,
		AddressDisplay = b.AddressDisplay,
		ListingPrice = b.ListingPrice,
		IdLead = c.IdLead,
		IdContact = d.IdContact,
		IdAccount = d.IdAccount,
		IdAccountGroup = d.IdAccountGroup,
		Name = ISNULL(d.Firstname,'')+' '+ISNULL(d.LastName,''),
		Email = ce.Email,
		Phone = cp.Phone,
		Active = d.Active,
		IdAgent = e.IdAgent,
		AgentNameFirst = e.AgentNameFirst,
		AgentNameLast = e.AgentNameLast,
		AgentEmail = e.AgentEmail,
		AgentPhoto = e.AgentPhoto,
		AgentPhonePrimary = e.AgentPhonePrimary,
		AgentPhoneOffice = e.AgentPhoneOffice,
		AgentPhoneMobile = e.AgentPhoneMobile,
		AgentUrl = e.AgentUrl,
		AgentProfile = e.AgentProfile,
		ZillowReviewRequestURL = z.ReviewRequestURL,
		AgentTitle = e.AgentTitle,
		IdWebsite = f.IdWebsite,
		PropertyThumbnail = RL.PropertyThumbnail,
		RealtorProfileUrl = ISNULL(g.RealtorProfileUrl,''),
		FacebookUrl	= ISNULL(g.FacebookUrl,'')
	FROM dbo.Testimonial a
	INNER JOIN dbo.Deal b
	ON a.IdDeal = b.IdDeal
	LEFT JOIN dbo.RecordLookup RL
	ON b.IdListing = RL.IdRecord
	INNER JOIN dbo.Lead c
	ON b.IdLead = c.IdLead
	INNER JOIN Contact d
	ON c.IdContact = d.IdContact
	LEFT JOIN ContactEmails ce
	ON d.IdContact=ce.IdContact and ce.[Primary] =1
	LEFT JOIN ContactPhones cp
	ON d.IdContact=cp.IdContact and cp.[Primary]=1
	INNER JOIN Cache_ParentAccounts f
	ON d.IdAccount = f.IdAccount and d.IdAccountGroup = f.IdAccountGroup
	INNER JOIN Cache_agent e
	ON d.IdAgent = e.IdAgent AND d.IdAccountGroup = e.IdAccountGroup AND e.IdWebsite = f.IdWebsite
	LEFT JOIN dbo.AppUser g
	ON e.IdAccountGroup = g.IdAccountGroup AND e.IdAccount = g.IdAccount AND e.IdAgent = g.IdRecord AND g.RecordType = 2
	LEFT JOIN dbo.Cache_ZillowReview z
	ON g.IdAppUser = z.IdAppUser
	WHERE a.PublicAccessToken = @PublicAccessToken
END	

	GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTestimonialById
	TO [crm]

