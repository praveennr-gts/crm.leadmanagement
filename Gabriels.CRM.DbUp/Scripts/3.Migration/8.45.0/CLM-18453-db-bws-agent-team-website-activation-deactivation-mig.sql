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
  "domainName": "{{domainName}}",
  "useMediaInRandomOrder": true,
  "autoUpdateListings": false,
  "slides": [],
  "htmlContainers": [],
  "pages": [],
  "testimonials": "[{{testimonials}}]",
  "pressReleases": "[{{pressReleases}}]",
  "contentFormat": [
    {
      "contentType": "CustomTiles",
      "active": true
    },
    {
      "contentType": "PropertyWidgets",
      "active": true
    },
    {
      "contentType": "ProfessionalProfile",
      "active": true
    }
  ],
  "links": [],
  "propertyWidgets": [
    {
      "type": "ExclusiveProperties",
      "title": "Exclusive Properties",
      "rows": 1,
      "sortOrder": "priceHigh",
      "displayListings": "allListings"
    },
    {
      "type": "MyTransactions",
      "title": "My Transactions",
      "rows": 1,
      "sortOrder": "priceHigh",
      "displayListings": "allListings"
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
    "primaryFont": "Arial",
    "secondaryFont": "Roboto",
    "fontOptions": [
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
    "idAgent": "{{idAgent}}",
    "idAccountGroup": "{{idAccountGroup}}",
    "idAccount": "{{idAccount}}",
    "firstName": "{{firstName}}",
    "lastName": "{{lastName}}",
    "agentTitle": "{{agentTitle}}",
    "agentProfile": "{{agentProfile}}",
    "profilePhoto": "{{profilePhoto}}",
    "contactInfo": {
      "primaryEmail": "{{primaryEmail}}",
      "PrimaryPhone": "{{PrimaryPhone}}",
      "fax": "{{fax}}",
      "homePhone": "{{homePhone}}",
      "mobilePhone": "{{mobilePhone}}",
      "officePhone": "{{officePhone}}"
    },
    "socialMedia": {
       "facebook": "{{facebook}}",
		"twitter": "{{twitter}}",
		"linkedIn": "{{linkedIn}}",
		"instagram": "{{instagram}}",
		"youtube": "{{youtube}}",
		"pinterest": "{{pinterest}}"
    },
    "address": {
      "address1": "{{address1}}",
      "city": "{{city}}",
      "postalCode": "{{postalCode}}",
      "country": "{{country}}",
      "state": "{{state}}"
    },
    "videos": [
      {
        "language": "",
        "title": "",
        "previewImage": "",
        "videoURL": "",
        "showVideo": "false"
      }
    ],
    "supercedeFlags": {
      "supercedeAgentInfo": "true",
      "supercedeAgentContact": "true",
      "supercedeAgentProfile": "true",
      "supercedeAgentVideos": "false"
    },
    "serviceAreas": []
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

