IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_AmazonS3'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_AmazonS3 ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Campaigns'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Campaigns ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_DealTypes'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_DealTypes ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_DuplicatedContactsNotificationWidget'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_DuplicatedContactsNotificationWidget ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Files'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Files ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_LeadSummary'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_LeadSummary ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_LeadSummary'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_LeadSummary ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_ModelValidators'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_ModelValidators ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_ModelValidators'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_ModelValidators ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_NewsWidget'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_NewsWidget ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_PropertyPurposes'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_PropertyPurposes ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_PropertyWebsites_Themes'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_PropertyWebsites_Themes ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_SalesPipelineWidget'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_SalesPipelineWidget ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_AccountGroupCRMUrlAssociation'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_AccountGroupCRMUrlAssociation ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_CustomSMTP'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_CustomSMTP ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_SAML_XpressDocsServiceProviders'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_SAML_XpressDocsServiceProviders ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Website_Settings'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Website_Settings ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_ActivityTypeStatusUpdateMapping'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_ActivityTypeStatusUpdateMapping ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_AQApprovers'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_AQApprovers ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_ClientCustomerType'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_ClientCustomerType ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_DashboardWidgets'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_DashboardWidgets ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_DealStatuses'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_DealStatuses ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_DealTypesStatuses'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_DealTypesStatuses ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_EmailTemplates'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_EmailTemplates ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_FollowUpLead'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_FollowUpLead ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_LeadRouting'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_LeadRouting ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_ListingDocumentCreationApprovalStatus'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_ListingDocumentCreationApprovalStatus ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_OrderPrint'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_OrderPrint ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_QuickSearch'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_QuickSearch ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_SAML_DotloopServiceProviders'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_SAML_DotloopServiceProviders ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_SpamRules'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_SpamRules ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Website_Listing_CustomFilters'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Website_Listing_CustomFilters ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_WebsiteLeadTypes'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_WebsiteLeadTypes ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'CustomWidget_Configuration'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE CustomWidget_Configuration ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_CalendarEventsWidget'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_CalendarEventsWidget ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_ContactSecondaryOwners'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_ContactSecondaryOwners ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_DocuSign'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_DocuSign ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Feature'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Feature ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_LeadActivity'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_LeadActivity ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_MarketPulseWidget'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_MarketPulseWidget ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_NewListingsWidget'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_NewListingsWidget ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_PrintProviders_XpressDocsPrintProviders'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_PrintProviders_XpressDocsPrintProviders ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_RecentInquiriesWidget'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_RecentInquiriesWidget ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_SAML_IdentityProviders'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_SAML_IdentityProviders ADD [AccountHierarchy] NVARCHAR (200)
END
GO


IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Tags'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Tags ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Website_ContactTypes'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Website_ContactTypes ADD [AccountHierarchy] NVARCHAR (200)
END
GO

IF NOT EXISTS (
        SELECT *
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'Configuration_Website_ListingExpenseCategories'
            AND COLUMN_NAME = 'AccountHierarchy'
        )
BEGIN
    ALTER TABLE Configuration_Website_ListingExpenseCategories ADD [AccountHierarchy] NVARCHAR (200)
END
GO







