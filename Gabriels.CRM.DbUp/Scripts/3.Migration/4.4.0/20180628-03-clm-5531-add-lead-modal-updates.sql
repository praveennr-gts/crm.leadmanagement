


Delete from Configuration_ClientCustomerType where IdWebsite=526

Go

If Not Exists(Select 1 from Contact_ContactTypes Where name='Renter')
Insert into Contact_ContactTypes(Name,LeadType)
Select 'Renter',NULL

Go

If Not Exists(Select 1 from Contact_ContactTypes Where name='Investor')
Insert into Contact_ContactTypes(Name,LeadType)
Select 'Investor',NULL

Go

If Not Exists(Select 1 from Contact_ContactTypes Where name='Parents Buying')
Insert into Contact_ContactTypes(Name,LeadType)
Select 'Parents Buying','Standard'

Go


If Not Exists(Select 1 from Contact_ContactTypes Where name='International Buyer')
Insert into Contact_ContactTypes(Name,LeadType)
Select 'International Buyer','Standard'


Go


IF Not Exists(Select 1 from Configuration_Website_ContactTypes where idwebsite=526 and Name='International Buyer')
Insert into Configuration_Website_ContactTypes(IdWebsite,IdContactType,Name,Enabled)
Select 526,(select IdContactType from  Contact_ContactTypes where Name='International Buyer'),'International Buyer',1


Go


IF Not Exists(Select 1 from Configuration_Website_ContactTypes where idwebsite=526 and Name='Parents Buying')
Insert into Configuration_Website_ContactTypes(IdWebsite,IdContactType,Name,Enabled)
Select 526,(select IdContactType from  Contact_ContactTypes where Name='Parents Buying'),'Parents Buying',1


Go


IF Not Exists(Select 1 from Configuration_Website_ContactTypes where idwebsite=526 and Name='Investor')
Insert into Configuration_Website_ContactTypes(IdWebsite,IdContactType,Name,Enabled)
Select 526,(select IdContactType from  Contact_ContactTypes where Name='Investor'),'Investor',1


Go


IF Not Exists(Select 1 from Configuration_Website_ContactTypes where idwebsite=526 and Name='Renter')
Insert into Configuration_Website_ContactTypes(IdWebsite,IdContactType,Name,Enabled)
Select 526,(select IdContactType from  Contact_ContactTypes where Name='Renter'),'Renter',1

