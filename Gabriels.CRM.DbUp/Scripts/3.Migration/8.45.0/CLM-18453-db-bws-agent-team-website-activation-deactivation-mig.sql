SET IDENTITY_INSERT Configuration_PaymentTypes ON;

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PaymentTypes
		WHERE PaymentType = 'BrokerAgentWebsite'
		)
BEGIN
	INSERT INTO Configuration_PaymentTypes (
		IdPaymentType
		,PaymentType
		,DisplayName
		,Cost
		,IsRecurring
		,StripePriceId
		,StripeEventName
		)
	SELECT 15
		,'BrokerAgentWebsite'
		,'Broker Agent Website'
		,35.00
		,1
		,'price_1Q0Mo4BUmBAZBIgtjL3ABumZ'
		,'broker_agent_websites'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PaymentTypes
		WHERE PaymentType = 'BrokerTeamWebsite'
		)
BEGIN
	INSERT INTO Configuration_PaymentTypes (
		IdPaymentType
		,PaymentType
		,DisplayName
		,Cost
		,IsRecurring
		,StripePriceId
		,StripeEventName
		)
	SELECT 16
		,'BrokerTeamWebsite'
		,'Broker Team Website'
		,35.00
		,1
		,'price_1Q0MpABUmBAZBIgtE56aphP1'
		,'broker_team_websites'
END
GO

SET IDENTITY_INSERT Configuration_PaymentTypes OFF;


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM BrokerWebsite_AgentWebsiteDefaultDefaultPayLoad
		)
BEGIN
	INSERT INTO BrokerWebsite_AgentWebsiteDefaultDefaultPayLoad (DefaultPayLoad)
	SELECT '{
  "IsLive": true,
  "IsSimplified": true,
  "DomainName": "{{DomainName}}",
  "UseSecure": true,
  "UseMediaInRandomOrder": true,
  "AutoUpdateListings": false,
  "slides": [],
  "htmlContainers": [],
  "pages": [],
  "testimonials": [{{testimonials}}],
  "pressReleases": [{{pressReleases}}],
  "ContentFormat": [
    {
      "ContentType": "CustomTiles",
      "Active": true
    },
    {
      "ContentType": "PropertyWidgets",
      "Active": true
    },
    {
      "ContentType": "ProfessionalProfile",
      "Active": true
    }
  ],
  "links": [],
  "propertyWidgets": [
    {
      "type": "ExclusiveProperties",
      "Title": "Exclusive Properties",
      "rows": 1,
      "SortOrder": "priceHigh",
      "DisplayListings": "allListings"
    },
    {
      "type": "MyTransactions",
      "Title": "My Transactions",
      "rows": 1,
      "SortOrder": "priceHigh",
      "DisplayListings": "allListings"
    }
  ],
  "tiles": [
    {
      "name": "SEARCH SALES",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://static-ind-homesnyc-production.gtsstatic.net/resources/siteresources/My%20Folder/Homepage/card_section/search_sales.png"
    },
    {
      "name": "SEARCH SALES",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://static-ind-homesnyc-production.gtsstatic.net/resources/siteresources/My%20Folder/Homepage/card_section/search_rentals.png"
    },
    {
      "name": "PRICE REDUCED",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://static-ind-homesnyc-production.gtsstatic.net/resources/siteresources/My%20Folder/Homepage/card_section/price_reduced.png"
    },
    {
      "name": "OPEN HOUSES",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://static-ind-homesnyc-production.gtsstatic.net/resources/siteresources/My%20Folder/Homepage/card_section/open_houses.png"
    },
    {
      "name": "SEARCH BUILDINGS",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://static-ind-homesnyc-production.gtsstatic.net/resources/siteresources/My%20Folder/Homepage/card_section/search_buildings.png"
    },
    {
      "name": "NEWLY LISTED",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://static-ind-homesnyc-production.gtsstatic.net/resources/siteresources/My%20Folder/Homepage/card_section/newly_listed.png"
    },
    {
      "name": "Untitled",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/templatestudio/no-image.png"
    },
    {
      "name": "Untitled123",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/templatestudio/no-image.png"
    },
    {
      "name": "Untitled",
      "clickThroughLink": "https://somecoolurl.com",
      "imageUrl": "https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/templatestudio/no-image.png"
    }
  ],
  "fonts": {
    "PrimaryFont": "Arial",
    "SecondaryFont": "Roboto",
    "FontOptions": [
      "Arial",
      "Gothic A1",
      "Monserrat",
      "Open Sans",
      "Playfair Display",
      "Roboto",
      "Tahoma",
      "Times New Roman",
      "Verdana"
    ]
  },
  "agentProfile": {
    "IdAgent": "{{IdAgent}}",
    "IdAccountGroup": {{IdAccountGroup}},
    "IdAccount": {{IdAccount}},
    "FirstName": "{{FirstName}}",
    "LastName": "{{LastName}}",
    "AgentTitle": "{{AgentTitle}}",
    "AgentProfile": "{{AgentProfile}}",
    "profilePhoto": "{{profilePhoto}}",
    "contactInfo": {
      "primaryEmail": "{{primaryEmail}}",
      "PrimaryPhone": "{{PrimaryPhone}}",
      "Fax": "{{Fax}}",
      "HomePhone": "{{HomePhone}}",
      "MobilePhone": "{{MobilePhone}}",
      "OfficePhone": "{{OfficePhone}}"
    },
    "SocialMedia": {
       "Facebook": "{{Facebook}}",
		"Twitter": "{{Twitter}}",
		"LinkedIn": "{{LinkedIn}}",
		"Instagram": "{{Instagram}}",
		"Youtube": "{{Youtube}}",
		"Pinterest": "{{Pinterest}}"
    },
    "address": {
      "address1": "{{address1}}",
      "city": "{{city}}",
      "postalCode": "{{postalCode}}",
      "Country": "{{Country}}",
      "State": "{{State}}",
    },
    "Videos": [
      {
        "language": "",
        "title": "",
        "previewImage": "",
        "videoURL": "",
        "showVideo": "false"
      }
    ],
    "supercedeFlags": {
      "SupercedeAgentInfo": "true",
      "SupercedeAgentContact": "true",
      "SupercedeAgentProfile": "true",
      "SupercedeAgentVideos": "false"
    },
    "ServiceAreas": []
  },
  "dynamicStyles": {
    "primaryFont": "Arial",
    "titleFont": "Times New Roman",
    "primaryColor": "#71E30D",
    "secondaryColor": "#AAAAAA",
    "backgroundAccent": "#BBBBBB",
    "sectionTitle": "#C29B40",
    "headerText": "#002349",
    "headerBackground": "#F4F5F5"
  }
}'
END
GO

