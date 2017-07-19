
var template = {                   //Listing announcement
  "version": 1.2,                  //version 1.2
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
  "menu": {
    "header":false,
    "image":{
      "active":true,
      "layouts":[
        {"id":0, "active":true , "name":"4 pic horiz."},
        {"id":1, "active":false, "name":"3 pic horiz."},
        {"id":2, "active":false, "name":"1 pic"},
        {"id":3, "active":false, "name":"3 pic vert."},
        {"id":4, "active":false, "name":"4 pic vert."},
        {"id":5, "active":false, "name":"4 pic square"}
      ]
    },
    "text":{
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"full width column"},
        {"id":1, "active":false, "name":"column & bulleted list"},
        {"id":2, "active":false, "name":"bulleted list"}
      ]
    },
    "agent": {
      "active":false,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"2 agents"},
          {"id":1, "active":false, "name":"1 agent"},
          // {"id":2, "active":false, "name":"3 agents"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true , "name":"Headshot"},
          {"id":1, "active":false, "name":"Text-only"}
        ]
      }
    },
    "footer":false,
    "theme":false,
    "page": false
  },
  changeTextLayout : function(layout, documentType, me) {
    var section = me.modal.find(".js-text:visible");

    switch (layout) {
      case "0":
            var options = {
               text0:  {id: 2, text: me.getEditorText({id: 2, words: 1000}), words: 1000, wordsPerLine: 20, }
            }; 
            me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
            var options = {
               text1: {id: 2, text: me.getEditorText({id: 2, words: 1000}), words: 1000 , wordsPerLine: 12},
               text2: {id: 4, text: me.getEditorText({id: 4, words: 1000}), words: 1000 , wordsPerLine: 3 }
            };
            me.renderSection(section, "#textlayout2", options, "text");
      break;
      case "2":
            var options = {
               text0: {id: 5, text: me.getEditorText({id: 5, words: 1000}), words: 1000 , wordsPerLine: 5 }
            };
            me.renderSection(section, "#textlayout3", options, "text");
      break;
    }
  },
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [450, 750, 200, 246]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3] + 1, url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3],     url: images[2], urlO: me.cachedImages[2], padding: '4px 2px 0 2px'},
                                {height: size[2], width: size[3] + 1, url: images[3], urlO: me.cachedImages[3], padding: '4px 0   0 2px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [450, 750, 200, 373]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 0   0 2px'}]
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "2":
            var size = [654, 750, '', '']; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "3":
            var size = [654, 373, 325, 373]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 2px 4px'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '2px 0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "4":
            //          H  , W   , h  , w 
            var size = [654, 370, 214, 373]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2] + 1, width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 0   4px'},
                                {height: size[2] + 1, width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '5px 0 5px 4px'},
                                {height: size[2],     width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '0   0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "5":
            //          H  , W   , h  , w 
            var size = ['', '', 325, 374]; 
            var images = me.renderImage(size);
            var options = {
              left:  { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '0   2px 2px   0'},
                                {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '2px 2px 0     0'}]
                     },
              right: { images: [{height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '0   0   2px   2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '2px 0   0     2px'}]
                     }
            };
            me.renderSection(section, "#imagelayout3", options);
        break;
    }
  },
  addData : function(me, data){
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");

      //Todo this for CLM-2036
      el = main.find(".js-property-address1");
      el.text(listingData.Address+ ', ' +listingData.AddrCity+ ', '+ listingData.AddrStateAbbr + ' '+listingData.AddrZip);

      el = main.find(".js-website-url");
      (listingData.SeoURL == "" || listingData.SeoURL == undefined ) ? el.text("www.goldengatesir.com") : el.text(listingData.SeoURL);
     
      me.addCustomDetails(listingData);
      me.companyLogo(me.agentData, ".js-header-logo", "white", "224");
      me.template.addAgentData(me);
   },
        
  addAgentData : function (me) {
       me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

       var AD =  me.newAgentData[0],
           A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
           A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

       //general parameters
       me.currentTemplateParams = {
         'DefaultAgent': AD,
         'Agent1': A1,
         'Agent2': A2
       }; 

       //load agentScheme array with the initial settings - this should be custom for every theme 
       if (A2 != false) { 
         me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
         A1.AgentTitle!=void 0 || A2.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
         me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
       } else {
         if (A1!=false){
           A1.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1;
           me.agentScheme[2] = 0;
         } else {
           AD.AgentTitle!=void 0? me.agentScheme[1]=0 : me.agentScheme[1]=1;
           me.agentScheme[2] = 1;
         }
       };

       console.log("A1:>> "+JSON.stringify(A1));
       var section = me.modal.find(".js-agent:visible");
       var options = me.template.agentOptions(me, A1, A2, true);
       me.renderSection(section, "#agentlayout1", options, "agent");

     },
      changeAgentLayout : function (layout, documentType, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
       var section =  me.modal.find(".js-agent:visible");
       var p = me.currentTemplateParams;
       switch (action){
         //LAYOUT
         case "layout":
           me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
           switch (layout) {
             case "0":
                   var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==0);
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
             case "1": 
                   var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==0);
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
           };
           me.agentScheme[0] = parseInt(layout);
           me.template.updateAgentMenu(me);
         break;
         //CONTENT
         case "content":
           me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
           A2 = (me.agentScheme[0] == 1) ? false : A2;
           switch (layout) {
             case "0":
                   var options = me.template.agentOptions(me, A1, A2, true);
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
             case "1":
                   var options = me.template.agentOptions(me, A1, A2, false);
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
           };
           me.agentScheme[1] = parseInt(layout);
           me.template.updateAgentMenu(me);
         break;
         //SOURCE
         case "source":
           me.agentScheme[0] == 1 ? (A1 = p.Agent1, A2 = false) : (A1 = p.Agent1, A2 = p.Agent2);
           switch (layout) {
             case "0":
                   var options = {
                      'Agent1': (A1 == false) ? false :{
                       'AgentName': A1.AgentName,
                       'AgentTitle': (me.agentScheme[1]==1 || (A1.AgentTitle == void 0 && A1.AgentTitle == void 0)) ? false : A1.AgentTitle,
                       'AgentEmail': A1.AgentEmail,
                       'AgentWebsite': A1.AgentUrl,
                       'AgentAddressHTML': A1.AgentAddressHTML,
                       'AgentPhonePrimary': A1.AgentPhonePrimary,
                       'AgentPhoneOffice': A1.AgentPhoneOffice,
                       'AdvertiserName':A1.AdvertiserName,
                       'AgentPhoto': me.generateImage(100, 140, A1.AgentPhoto, true)
                      },
                      'Agent2': (A2 == false) ? false : {
                       'AgentName': A2.AgentName,
                       'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                       'AgentWebsite': A2.AgentUrl,
                       'AgentAddressHTML': A2.AgentAddressHTML,
                       'AgentEmail': A2.AgentEmail,
                       'AgentPhonePrimary': A2.AgentPhonePrimary,
                       'AgentPhoneOffice': A2.AgentPhoneOffice,
                       'AdvertiserName':A2.AdvertiserName,
                       'AgentPhoto': me.generateImage(100, 140, A2.AgentPhoto, true)
                      },
                   };
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
             case "1":
                   if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
                   me.agentScheme[0] = 1;
                   var options = {
                      'Agent1': p.DefaultAgent,
                      'Agent2': false
                   };
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
           };
           me.agentScheme[2] = parseInt(layout);
           me.template.updateAgentMenu(me);
         break;
       }
     },
     //-------------helpers--------------
     updateAgentMenu: function(me){
       modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
       switch(JSON.stringify(me.agentScheme)){
         case '[0,0,0]':
         case '[0,1,0]':
           modifier('source',  1, 'active',    false);
           me.updateMenuSettings('agent', 0, 'source');
         break;
         case '[1,0,0]':
           modifier('layout',  0, 'available', true ),
           modifier('content', 0, 'available', true ),
           modifier('source',  1, 'available', true ),
           modifier('content', 0, 'active',    true ),
           modifier('content', 1, 'active',    false);
           me.updateMenuSettings('agent', 0, 'content');
         break;
         case '[1,0,1]':
           modifier('layout',  0, 'active',    false);
           me.updateMenuSettings('agent', 1, 'layout');
         break;
         case '[1,1,0]':
           modifier('layout',  0, 'available', true ),
           modifier('content', 0, 'available', true ),
           modifier('source',  1, 'available', true );
         break;
         case '[1,1,1]':
           modifier('layout',  0, 'available', false),
           modifier('layout',  0, 'active',    false),
           modifier('layout',  1, 'active',    true ),
           modifier('content', 0, 'available', false),
           modifier('content', 0, 'active',    false),
           modifier('content', 1, 'active',    true );
           me.updateMenuSettings('agent', 1, 'layout');
           me.updateMenuSettings('agent', 1, 'content');
         break;
       }
       console.log(me.agentScheme);
     },
     agentOptions: function(me, A1, A2, image){
       modifier = function(A){
         return (A == false) ? false : {
               'AgentName': A.AgentName,
               'AgentTitle': A.AgentTitle,
               'AgentEmail': A.AgentEmail,
               'AgentPhonePrimary': A.AgentPhonePrimary,
               'AgentPhoneOffice': A.AgentPhoneOffice,
               'AgentWebsite': A.AgentUrl,
               'AgentAddressHTML': A.AgentAddressHTML,
               'AdvertiserName':A.AdvertiserName,
               'AgentPhoto': image ? me.generateImage(80, 102, A.AgentPhoto, true) : false
         }
       }
       return {
           'Agent1': modifier(A1),
           'Agent2': modifier(A2)
       }
     },
  "html": '<table class="main-table js-main-table" style="background-color:#FFF;" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
        '<table bgcolor="#FFF" class="js-main-container" width="750" align="center" border="0" cellpadding="0" cellspacing="0" style="background-color:#FFF;table-layout:fixed">'+
            '<tr>'+
              '<td>'+  
                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                  '<tr class="js-theme-modifier" modifier-type="background">'+
                      '<td valign="middle" style="padding: 20px 30px;">'+
                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                              '<tr style="font-size:14px;">'+
                                '<td align="left" width="440">'+
                                  '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                    '<tr>'+
                                      '<td valign="middle" width="100%" align="left" style="font-size: 18px; font-family: Verdana, Geneva, sans-serif; border:none;color:#FFFFFF;">'+
                                        '<div edit-align="left" data-id="6" words="14" wpl="7" type="other" class="js-property-address1 js-new-edit"></div>'+
                                      '</td>' +
                                    '</tr>'+
                                   '</table>'+
                                '</td>'+
                                '<td class="js-header-logo" valign="middle" width="250" align="right" style="border:none;color:#FFFFFF;">'+
                                '</td>'+
                              '</tr>'+
                          '</table>'+
                      '</td>'+
                  '</tr>'+

                  '<tr class="js-images">'+
                      '<td valign="top">'+
                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                  '<td class="js-drop-zone js-big-image" height="450" bgcolor="#DDD" style="color:#FFFFFF; font-size:12px;">'+
                                      '<div style="color:#FFFFFF; font-size:12px;ext-align:center">Drop image here</div>'+
                                  '</td>'+
                              '</tr>'+
                              '<tr>'+
                                  '<td valign="top">'+
                                      '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                          '<tr>'+
                                              '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                                      '<tr>'+
                                                          '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                      '</tr>'+
                                                  '</table>'+
                                              '</td>'+
                                              '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                                      '<tr>'+
                                                          '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                      '</tr>'+
                                                  '</table>'+
                                              '</td>'+
                                              '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                                      '<tr>'+
                                                          '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                      '</tr>'+
                                                  '</table>'+
                                              '</td>'+
                                          '</tr>'+
                                      '</table>'+
                                  '</td>'+
                              '</tr>'+
                          '</table>'+
                      '</td>'+
                  '</tr>'+

                  '<tr>'+ 
                      '<td width="100%" style="vertical-align:top; padding:0 0px;">'+
                        '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                          '<tr>'+ 
                            '<td valign="top" width="500" style="color: #002B5E; font-weight:500; font-size: 18px; font-family: Verdana, Geneva, sans-serif; padding: 10px 0 0 0;" valign="right">'+ 
                              '<div data-id="0" edit-align="left" class="js-property-address1 js-new-edit"></div>' +

                            '</td>'+ 
                            '<td valign="top" width="250" style="color: #002B5E; font-weight:500; font-size: 18px; font-family: Verdana, Geneva, sans-serif; padding: 10px 0 0 0;" valign="right" align="right">' + 
                              '<div data-id="1" edit-align="right" class="js-property-price js-new-edit"></div>' +
                            '</td>'+
                          '</tr>'+
                        '</table>' +
                      '</td>'+ 
                  '</tr>'+

                  '<tr class="js-text">'+
                    '<td>'+
                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+ 
                          '<td width="100%" valign="top" style=" padding:15px 0px; line-height: 16px; font-size: 14px; font-family: Verdana, Geneva, sans-serif; color: rgb(0, 43, 94); text-align:justify;">' + 
                            '<div data-id="2" type="property-description" words="1000" wpl="20" class="js-new-edit"></div>' + 
                          '</td>'+
                        '</tr>' + 
                      '</table>' +
                    '</td>' +
                  '</tr>' +

                  '<tr>' +
                    '<td style="vertical-align:top; padding:0 0px;" width="100%">' +
                      '<div data-id="3" edit-align="left" class="js-new-edit js-website-url" style="color: #002B5E; font-size: 16px; font-family: Verdana, Geneva, sans-serif;">www.deckerbullocksir.com</div>' + 
                    '</td>' +
                  '</tr>' +

                  '<tr class="js-agent"></tr>'+

                  '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background">'+
                      '<td valign="top" style="padding: 20px 25px; font-size:10px; text-align:left; font-family: Verdana, Geneva, sans-serif;color:#FFFFFF;">This material is based upon information which we consider reliable, but ­because it is supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes, including price or withdrawal without notice. ©MMXVI Sotheby’s ­International Realty Affiliates LLC. An Equal Housing Opportunity Company. Each Office is Independently Owned and Operated.</td>' +
                  '</tr>'+
                '</table>'+
              '</td>'+ 
            '</tr>'+
          '</table>'+
      '</td>'+ 
    '</tr>'+
  '</table>'
}