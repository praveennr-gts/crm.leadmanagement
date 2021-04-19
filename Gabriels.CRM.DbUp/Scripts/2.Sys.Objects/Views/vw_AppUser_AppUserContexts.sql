SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_AppUser_AppUserContexts') IS NOT NULL
	DROP VIEW [vw_AppUser_AppUserContexts]
GO

CREATE  VIEW [dbo].[vw_AppUser_AppUserContexts] WITH SCHEMABINDING  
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
		a.PrimaryEmail,
		a.MobilePhone,
		a.WebsiteName,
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
		a.VideosWithLanguage,
		a.Title,
		a.PreviewImage,
		a.VideoUrl,
		a.YoutubeUrl,
		a.VimeoUrl,
		a.PinterestUrl
	FROM [dbo].[AppUser] a
	INNER JOIN [dbo].[AppUser_Contexts] b
	ON a.IdAppUser = b.IdAppUser 
GO


