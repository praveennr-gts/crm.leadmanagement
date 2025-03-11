DELETE FROM [dbo].[AgentWebsite_PageManager]
      WHERE [IdAppUser] = 0
GO


INSERT INTO [dbo].[AgentWebsite_PageManager]
           ([IdAppUser]
           ,[CurrentPages]
           ,[AreServiceAreaNodesValid])
     VALUES
           (0
           ,'[{ "name": "SALES", "url": "sales/int", "seopath": "sales/int", "type": "location", "uuid": "a4eb8a46-901d-42d0-b8c4-7f6796df2acd", "openInNewWindow": false, "editable": true, "pageuuid": "00000000-0000-0000-0000-000000000000", "IsCustomPage": false, "isSortable": true, "locationName": null, "location": null, "IdRegion": 0, "IsServiceArea": false, "ServiceAreaNumber": 0, "pageId": 0, "linkChilds": [], "childs": [] }, { "name": "RENTALS", "url": "rentals/int", "seopath": "rentals/int", "type": "location", "uuid": "4f5d04ad-a1a5-4508-9575-a4437d55f970", "openInNewWindow": false, "editable": true, "pageuuid": "00000000-0000-0000-0000-000000000000", "IsCustomPage": false, "isSortable": true, "locationName": null, "location": null, "IdRegion": 0, "IsServiceArea": false, "ServiceAreaNumber": 0, "pageId": 0, "linkChilds": [], "childs": [] }, { "name": "AGENTS", "url": "agents/int", "seopath": "agents/int", "type": "Page", "uuid": "d5246f4d-0161-4c77-a19b-ebfd2b1277ed", "openInNewWindow": false, "editable": true, "pageuuid": "00000000-0000-0000-0000-000000000000", "IsCustomPage": false, "isSortable": true, "locationName": null, "location": null, "IdRegion": 0, "IsServiceArea": false, "ServiceAreaNumber": 0, "pageId": 0, "linkChilds": [], "childs": [] }, { "name": "OFFICE", "url": "offices/int", "seopath": "offices/int", "type": "Page", "uuid": "cfa0b965-edaa-4a45-849c-5aaf566a1d14", "openInNewWindow": false, "editable": true, "pageuuid": "00000000-0000-0000-0000-000000000000", "IsCustomPage": false, "isSortable": true, "locationName": null, "location": null, "IdRegion": 0, "IsServiceArea": false, "ServiceAreaNumber": 0, "pageId": 0, "linkChilds": [], "childs": [] }, { "name": "ABOUT", "url": "about-us", "seopath": "about-us", "type": "Page", "uuid": "eb5524d7-3642-4c94-9077-7c5b9e9768aa", "openInNewWindow": false, "editable": true, "pageuuid": "00000000-0000-0000-0000-000000000000", "IsCustomPage": false, "isSortable": true, "locationName": null, "location": null, "IdRegion": 0, "IsServiceArea": false, "ServiceAreaNumber": 0, "pageId": 0, "linkChilds": [], "childs": [] }]'
           ,1)
GO


SELECT * FROM [dbo].[AgentWebsite_PageManager]
      WHERE [IdAppUser] = 0
GO
