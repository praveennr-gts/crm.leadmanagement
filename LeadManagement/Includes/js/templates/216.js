var template = {                   
  "version": 1.2,                  //version 1.1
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
    "image":false,
    "text":false,
    "agent": {
      "active":true,
      "content":{
        "options":[
          {"id":0, "active":true , "name":"standard a"},
          {"id":1, "active":false, "name":"standard b"}
        ]
      },
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer":false,
    "theme": {
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"marine blue"},
        {"id":1, "active":false, "name":"burgundy"},
        {"id":2, "active":false, "name":"wine berry"}
      ]
    },
    "page": false
  },
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var main = generateBrochure.iframe;
        var el = undefined;
        var me = generateBrochure;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;

         //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
           // me.flyerContent.propertyDetail = data;
            //me.iframe.find(".js-property-description").html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
           me.iframe.find(".js-property-description").html(me.limitWords(data, 80));
        };

        el = main.find(".js-property-addrdisp");
        el.empty();
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay) : el.empty();
        
        el = main.find(".js-property-addrcity");
        el.empty();
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.text(listingData.AddrCity) : el.empty();

        el = main.find(".js-property-addrstateabbr");
        el.empty();
        (listingData.AddrStateAbbr != '' && listingData.AddrStateAbbr != null) ? el.text(listingData.AddrStateAbbr) : el.empty();       
        
        el = main.find(".js-property-addrzip");
        el.empty();
        (listingData.AddrZip != '' && listingData.AddrZip != null) ? el.text(listingData.AddrZip) : el.empty();

        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();
        
        el = main.find(".js-property-mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text(' MLS '+ listingData.IdMLS) : el.empty();
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text( listingData.BathsCombined) : el.empty();
        
        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty(); 
        
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay): el.text("0"); 
        
    
        el = main.find(".js-property-openhousetime");
        el.empty();
        var date1="",date2="",time1="";
       
        if(listingData.OpenHouseTime != '' && listingData.OpenHouseTime != null)
          {
            time1 = ""+listingData.OpenHouseTime;
          }
        if(time1 != '')   
        el.text(time1);

        el = main.find(".js-property-openhousedate");
        el.empty();
        var date1="",date2="",time1="";
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        if(listingData.OpenHouseDate != '' && listingData.OpenHouseDate != null)
          {
            date1 = listingData.OpenHouseDate;
            var date1_split = date1.split("/");
            date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1]+","+date1_split[2];
          }

        if(date1 != '')   
        el.text(date1);
        
       
        me.companyLogo(me.agentData, ".js-header-logo", "black");
        main.find($(".js-header-logo img").attr("style", "width:180px"));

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
       var section = me.iframe.find(".js-agent");
       var options = me.template.agentOptions(me, A1, A2, false);
       me.renderSection(section, "#agentlayout1", options, "agent");

     },
      changeAgentLayout : function (layout, documentType, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
       var section =  me.iframe.find(".js-agent");
       var p = me.currentTemplateParams;
       switch (action){
         //LAYOUT
         case "layout":
           me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
           switch (layout) {
             case "0":
                   var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
             case "1": 
                   var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==1);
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
                   var options = me.template.agentOptions(me, A1, A2, false);
                   me.renderSection(section, "#agentlayout1", options, "agent");
             break;
             case "1":
                   var options = me.template.agentOptions(me, A1, A2, true);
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
       modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption option[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
       switch(JSON.stringify(me.agentScheme)){
         case '[0,0,0]':
         case '[0,1,0]':
           modifier('source',  1, 'active',    false);
           me.menuUpdateSettings('agent', 0, 'source');
         break;
         case '[1,0,0]':
           modifier('layout',  0, 'available', true ),
           modifier('content', 0, 'available', true ),
           modifier('source',  1, 'available', true ),
           modifier('content', 0, 'active',    true ),
           modifier('content', 1, 'active',    false);
           me.menuUpdateSettings('agent', 0, 'content');
         break;
         case '[1,0,1]':
           modifier('layout',  0, 'active',    false);
           me.menuUpdateSettings('agent', 1, 'layout');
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
           me.menuUpdateSettings('agent', 1, 'layout');
           me.menuUpdateSettings('agent', 1, 'content');
         break;
         console.log(me.agentScheme);
       }
     },
     agentOptions: function(me, A1, A2, title){
       modifier = function(A){
         return (A == false) ? false : {
               'AgentName': A.AgentName,
               'AgentName': A.AgentName,
               'AgentTitle': title ? false : A.AgentTitle,
               'AgentEmail': A.AgentEmail,
               'AgentPhonePrimary': A.AgentPhonePrimary,
               'AgentPhoneOffice': A.AgentPhoneOffice,
               'AgentWebsite': A.AgentUrl,
               'AgentAddressHTML': A.AgentAddressHTML,
               'AdvertiserName':A.AdvertiserName,
               'AgentPhoto': me.generateImage(100, 140, A.AgentPhoto, true)
         }
       }
       return {
           'Agent1': modifier(A1),
           'Agent2': modifier(A2)
       }
     },
  "html":'<table class="js-main-table main-table" align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="100%">' +
    '<tbody>'+
        '<tr>'+
            '<td>'+
                '<table class="js-main-container main-container" align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                    '<tbody>'+
                        '<tr>'+
                            '<td>'+
                                '<table border="0" cellpadding="0" cellspacing="0" width="600">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td valign="top">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td bgcolor="#6d6e70" style="vertical-align:bottom; background-color:#6d6e70; color:#ffffff; font-size: 14px; font-family: Arial, Helvetica, sans-serif;padding:30px 10px 20px 10px;" valign="bottom" width="400">'+
                                                                '<p style="text-align:center;line-height: 1.25 !important;"><span style="font-size:28px;text-transform: uppercase;">Just Listed!</span><br /><span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrdisp"></span> | <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrcity"></span>, <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrstateabbr"></span> <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrzip"></span><br /><span style="font-size:18px;line-height: 1.25 !important;"><strong><span class="js-property-price"></span></strong></span></p>'+
                                                            '</td>'+
                                                            '<td height="100" style="vertical-align:middle;" valign="middle" width="200"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[568a0a59-d09a-4a19-954c-b8f650a14949]lux-logo.jpg" alt="" width="200" border="0"></td>'+
                                                        '</tr>'+
                                                    '</tbody>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td valign="top">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td style="vertical-align:top;padding-top:4px;" valign="top" width="400">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-big-image" width="400" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; height:279px;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td style="color:#666666; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 10px 0 30px;" width="100%"><p><span style="font-size:14px;line-height: 1.35em;"><span style="background-color:rgb(255, 255, 255); font-family:arial; font-size:12px"><span class="js-property-description"></span></span></span></p><strong><p>Bedrooms: <span class="js-property-bedroom"></span><br />Bathrooms: <span class="js-property-bathroom"></span><br /> <span class="js-property-sqft"></span> Sq. Ft.<br />Year Built: <span class="js-property-built"></span></p></strong>'+
                                                                            '</td>'+
                                                                        '</tr>'+
                                                                    '</tbody>'+
                                                                '</table>'+
                                                            '</td>'+
                                                            '<td valign="top" width="3"><img border="0" height="10" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="3" />'+
                                                            '</td>'+
                                                            '<td style="vertical-align:top;padding-top:4px;padding-left:1px">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:4px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                        '</tr>'+
                                                                       
                                                                        '<tr>'+
                                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:4px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                        '</tr>'+
                                                                        
                                                                        '<tr>'+
                                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:4px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                        '</tr>'+
                                                                       
                                                                        '<tr>'+
                                                                           '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                        '</tr>'+
                                                                    '</tbody>'+
                                                                '</table>'+
                                                            '</td>'+
                                                        '</tr>'+
                                                    '</tbody>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                          '<td>'+
                                            '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                              '<tbody>'+
                                                  '<tr>'+
                                                    '<td style="padding:20px 30px 20px 30px;" width="400">'+
                                                        '<table width="100%" cellpadding="0" cellspacing="0" border="0">' +
                                                          '<tr class="js-agent">' +
                                                            //js-agent
                                                          '</tr>' +
                                                          '<tr>'+
                                                            '<td height="10" style="line-height:15px; font-size:15px;" width="100%"></td>'+
                                                          '</tr>'+
                                                       '</table>' +
                                                    '</td>'+
                                                    '<td style="padding:60px 10px 20px 10px; float:right;" width="200">'+
                                                      '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                        '<tbody>'+
                                                            '<tr>'+
                                                              '<td height="45" width="100%" class="js-header-logo"></td>'+
                                                            '</tr>'+
                                                        '</tbody>'+
                                                      '</table>'+
                                                    '</td>'+
                                                  '</tr>'+
                                                '</tbody>'+
                                              '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td bgcolor="#6d6e70" height="20" style="background-color:#6d6e70; line-height:15px; font-size:15px;" width="100%"></td>'+
                                        '</tr>'+
                                    '</tbody>'+
                                '</table>'+

                                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td height="15" style="line-height:15px; font-size:15px;" width="100%"></td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td>'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td height="25" width="108"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="108" />'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="95"><a  track-click="false" href="https://www.facebook.com/sharer/sharer.php?u={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Facebook Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[ed300ca2-8851-4ed1-9086-33288d231931]facebook.jpg" style="display:block;" width="95" /></a>'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="91"><a  track-click="false" href="https://twitter.com/home?status={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Tweet" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[14933b21-0859-437f-8601-aea5c2091493]twitter.jpg" style="display:block;" width="91" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="89"><a  track-click="false" href="https://www.linkedin.com/shareArticle?mini=true&url={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Linkedin Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[b52fa68c-2f2e-4559-8a91-fc88fb5cc972]linkedin.jpg" style="display:block;" width="89" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" width="105"><a track-click="false" href="mailto:?&subject=&body={CampaignPublicAccessUrl}" style="color: #444444;"><img alt="Forward" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[95a3a4f4-3e27-426f-8b51-b4ff42749083]mail.jpg" style="display:block;" width="105" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" width="109"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="109" />'+
                                                            '</td>'+
                                                        '</tr>'+
                                                    '</tbody>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td height="10" style="line-height:10px; font-size:10px;" width="100%"></td>'+
                                        '</tr>'+
                                    '</tbody>'+
                                '</table>'+
                                '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;"><tbody>'+
                                            '<tr>'+
                                              '<td height="10"></td>'+
                                            '</tr> '+
                                            '<tr>'+
                                              '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;" class="js-agent-address"></td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td height="2"></td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;"  class="js-footer2"></td>'+
                                           ' </tr>'+
                                            '<tr>'+
                                              '<td height="15"></td>'+
                                            '</tr>'+
                                          '</tbody></table>'+
                                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                                    '<tbody>'+                                       
                                        '<tr>'+
                                            '<td height="15"></td>'+
                                        '</tr>'+
                                    '</tbody>'+
                                '</table>'+
                                
                              '</td>'+
                        '</tr>'+
                    '</tbody>'+
                '</table>'+
            '</tr>'+
    '</tbody>'+
  '</table>'
}