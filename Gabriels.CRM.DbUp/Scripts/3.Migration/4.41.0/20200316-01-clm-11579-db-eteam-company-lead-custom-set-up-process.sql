IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3047 OR Description='Attempted Contact')
Insert Into ActivityType(ActivityType,Description)
Values (3047,'Attempted Contact')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3048 OR Description='In Communication')
Insert Into ActivityType(ActivityType,Description)
Values (3048,'In Communication')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3049 OR Description='Appointment Set')
Insert Into ActivityType(ActivityType,Description)
Values (3049,'Appointment Set')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3050 OR Description='Met with Lead')
Insert Into ActivityType(ActivityType,Description)
Values (3050,'Met with Lead')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3051 OR Description='Actively Searching')
Insert Into ActivityType(ActivityType,Description)
Values (3051,'Actively Searching')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3052 OR Description='Submitting Offers')
Insert Into ActivityType(ActivityType,Description)
Values (3052,'Submitting Offers')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3053 OR Description='Offer Accepted')
Insert Into ActivityType(ActivityType,Description)
Values (3053,'Offer Accepted')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3054 OR Description='Exclusive Agreement Signed')
Insert Into ActivityType(ActivityType,Description)
Values (3054,'Exclusive Agreement Signed')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3055 OR Description='Under Contract')
Insert Into ActivityType(ActivityType,Description)
Values (3055,'Under Contract')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3056 OR Description='Closed')
Insert Into ActivityType(ActivityType,Description)
Values (3056,'Closed')

GO

IF NOT EXISTS(Select 1 FROM ActivityType where ActivityType=3057 OR Description='Unresponsive')
Insert Into ActivityType(ActivityType,Description)
Values (3057,'Unresponsive')

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Attempted Contact')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Attempted Contact'),'Attempted Contact','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='In Communication')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='In Communication'),'In Communication','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Appointment Set')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Appointment Set'),'Appointment Set','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Met with Lead')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Met with Lead'),'Met with Lead','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Actively Searching')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Actively Searching'),'Actively Searching','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Submitting Offers')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Submitting Offers'),'Submitting Offers','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Offer Accepted')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Offer Accepted'),'Offer Accepted','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Exclusive Agreement Signed')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Exclusive Agreement Signed'),'Exclusive Agreement Signed','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Under Contract')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Under Contract'),'Under Contract','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Closed')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Closed'),'Closed','Y',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_LeadActivity where Idwebsite=526 AND Description='Unresponsive')
Insert Into Configuration_LeadActivity(Idwebsite,ActivityType,Description,AllowLogActivity,IsCompanyActivityType)
select 526,(Select ActivityType FROM ActivityType where  Description='Unresponsive'),'Unresponsive','Y',1

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCompanyLead', 'true')
WHERE IdAccountGroup = 526