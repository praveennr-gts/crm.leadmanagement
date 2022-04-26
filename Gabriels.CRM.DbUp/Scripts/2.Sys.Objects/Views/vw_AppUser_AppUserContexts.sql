SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[vw_AppUser_AppUserContexts] WITH SCHEMABINDING  
AS
	SELECT 
		a.IdAppUser,
		a.Email,
		a.FirstName,
		a.LastName,
		a.Password,
		b.IdAccountGroup,
		b.IdAccount,
		b.IdAgent,
		b.RecordType,
		a.FacebookUrl,
		a.TwitterUrl,
		a.LinkedInUrl,
		a.DateCreated,
		a.AuthenticationToken,
		a.Active,
		a.LeadRoutingEnabled,
		a.ReplyToEmail,
		a.IdNotificationPreference,
		a.InstagramUrl,
		a.ContactEmail,
		a.PrimaryPhone AS 'ContactMobile',
		a.PrimaryPhone,
		a.ContactWebsite,
		a.RealtorProfileUrl,
		a.DateUpdated,
		a.DeactivatedDate,
		a.SalesGoal,
		a.RentalsGoal,
		a.SalesCommissionGoal,
		a.RentalsCommissionGoal,
		a.FollowUpSMS,
		a.FollowUpEmail,
		a.FollowUpCalendar,
		a.IncludeMyListingInDailyQuickLook,
		a.ConfluenceHelpEnabled,
		a.IncludeMyListingInDailyLook,
		b.AccountHierarchy,
		a.AuthorizeLoginAs,
		b.IdAppUserContext,
		b.IsDefault as 'DefaultContext',
		b.IsActive as 'ActiveContext',
		b.Name as 'ContextName',
		a.AgentTitle,
		a.AgentLogo, 
		a.Bio,
		a.SecondaryEmail,
		a.YoutubeUrl,
		a.VimeoUrl,
		a.PinterestUrl,
		a.IsEmailSESVerfied,
		a.SecondaryPhone,
		a.PrimaryPhoneType,
		a.SecondaryPhoneType,
		a.ExistingSESVerifiedEmail
	FROM [dbo].[AppUser] a
	INNER JOIN [dbo].[AppUser_Contexts] b
	ON a.IdAppUser = b.IdAppUser
GO