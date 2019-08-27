IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=478 AND IdPropertyWebsiteTheme=10)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 478,10,'USVI Sales Properties'

GO

IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=478 AND IdPropertyWebsiteTheme=130)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 478,130,'USVI Villa Rentals'

GO

IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=452 AND IdPropertyWebsiteTheme=1030)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 452,1030,'Kuper Realty - Version 1'

GO

IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=452 AND IdPropertyWebsiteTheme=2030)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 452,2030,'Kuper Realty - Version 2'

GO

IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=258 AND IdPropertyWebsiteTheme=1030)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 258,1030,'AFH - Version 1'

GO

IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=258 AND IdPropertyWebsiteTheme=40)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 258,40,'AFH - Version 2'

GO

IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=526 AND IdPropertyWebsiteTheme=-1)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 526,-1,'DE - Light Theme'

GO

IF NOT EXISTS(Select TOP 1 1 FROM Configuration_PropertyWebsites_Themes Where IdWebsite=526 AND IdPropertyWebsiteTheme=1030)
Insert Into Configuration_PropertyWebsites_Themes(IdWebsite,IdPropertyWebsiteTheme,ThemeName)
Select 526,1030,'DE - Dark Theme'
