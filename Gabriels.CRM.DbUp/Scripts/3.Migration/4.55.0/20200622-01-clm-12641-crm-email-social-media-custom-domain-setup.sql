IF Not Exists(Select 1 FROM Configuration_EmailServiceUrl WHERE IdWebsite=170)
Insert Into Configuration_EmailServiceUrl(IdWebsite,EmailServiceUrl)
Select 170,'https://share.christiesrealestate.com'