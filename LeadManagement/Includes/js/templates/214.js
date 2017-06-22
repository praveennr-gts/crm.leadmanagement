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
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer":false,
    "theme": false,
    "page": false
  },
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var main = generateBrochure.iframe;
        var el = undefined;
        var me = generateBrochure;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        // me.addCustomDetails(listingData);
        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
          var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
          me.iframe.find(".js-property-description").html(me.limitWords(data, 50));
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
        var parser = document.createElement('a');
        parser.href = listingData.SeoURL;
      
        me.companyLogo(me.agentData, ".js-header-logo", "white");
        main.find($(".js-header-logo img").attr("style", "width:200px"));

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
      "html" : 
          '<table class="js-main-table main-table" cellpadding="0" cellspacing="0" border="0" width="100%" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
            '<tbody>'+
              '<tr>'+
                '<td>'+
                  '<table class="js-main-container main-container" align="center" cellpadding="0" cellspacing="0" border="0" width="600" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
                    '<tbody>'+
                      '<tr>'+
                        '<td>'+
                          '<table cellpadding="0" cellspacing="0" border="0" width="100%" bgcolor="#501e2f" style="background-color:#501e2f;">'+
                            '<tbody>'+
                              '<tr>'+
                                '<td class="js-header-logo" valign="middle" bgcolor="#501e2f" style="background-color:#501e2f; padding:25px 0 20px 0; text-align:center;"  height="55"></td>'+
                              '</tr>'+
                              '<tr>'+
                               '<td width="600" height="147" align="middle"><img style="display:block; color:#000000; font-size:24px;" src="https://s3.amazonaws.com/gtsmedia/[cd8db49e-20f8-46fb-9c20-d622957fb90e]main.jpg" border="0" width="600" height="147" alt="Open House"></td>'+
                              '</tr>'+
                              '<tr>'+
                                '<td width="100%" valign="top" style="vertical-align:top; padding:30px 10px 24px 10px;"><p style="font-family: Georgia, Times, serif;font-size: 20px;color: #ffffff;margin-top: 0 !important;margin-bottom: .25em !important;line-height: 1.15 !important;text-align: center;"><span class="js-property-openhousedate"></span> | <span class="js-property-openhousetime"></span></p><p style ="font-family: Georgia, Times, serif;font-size: 16px;color: #ffffff;margin-top: 0 !important;margin-bottom: .25em !important;line-height: 1.15 !important;text-align: center;"><span style="font-size:16px;border:none;color:#FFFFFF;" class="js-property-addrdisp"></span> | <span style="font-size:16px;border:none;color:#FFFFFF;" class="js-property-addrcity"></span>, <span style="font-size:16px;border:none;color:#FFFFFF;" class="js-property-addrstateabbr"></span> <span style="font-size:16px;border:none;color:#FFFFFF;" class="js-property-addrzip"></span></p></td>'+
                              '</tr>'+
                              '<tr>'+
                                '<td style="padding-bottom:20px;">'+
                                  '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                    '<tbody>'+
                                      '<tr>'+
                                        '<td valign="top" style="vertical-align:top;">'+
                                          '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                            '<tbody>'+
                                              '<tr>'+
                                                '<td style="padding:0 15px 0 65px;">'+
                                                  '<table width="265" height="170">'+
                                                    '<tr>'+
                                                      '<td width="265" class="js-drop-zone js-big-image" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;width:265px;">Drop Image here</td> '+
                                                    '</tr> '+
                                                  '</table>'+
                                                '</td>'+
                                              '</tr> '+
                                              '<tr> '+
                                                '<td width="100%" valign="top" style="vertical-align:top; padding:6px 20px 20px 65px;">'+
                                                    '<table width="265" height="170">'+
                                                      '<tr>'+
                                                        '<td><span style="font-family: Arial, Helvetica, sans-serif;font-size: 13px;color: #ffffff;margin-top: 0 !important;margin-bottom: .5em !important;line-height: 1.35 !important;" class="js-property-description"></span> <strong><span style="font-family: Arial, Helvetica, sans-serif;font-size: 16px;color: #ffffff;margin-top: 0 !important;margin-bottom: .5em !important;line-height: 1.35 !important;" class="js-property-price"></span></strong></td> '+
                                                      '</tr> '+
                                                  '</table>'+
                                                '</td>'+
                                              '</tr> '+
                                            '</tbody> '+
                                          '</table> '+
                                        '</td> '+
                                        '<td width="1" height="15" valign="top" bgcolor="#B55F7C" style="background-color:#B55F7C; vertical-align:top;"><img style="display:block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" border="0" width="1" height="15"></td> '+
                                        '<td valign="top" style="vertical-align:top;"> '+
                                          '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="padding: 0 5px;"> '+
                                              '<tr class="js-agent"><td>&nbsp;&nbsp;</td></tr>'+
                                              //js-agent 
                                          '</table> '+
                                        '</td> '+
                                      '</tr> '+
                                    '</tbody> '+
                                  '</table> '+
                                '</td> '+
                              '</tr> '+
                            '</tbody> '+
                          '</table> '+
                          '<table width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;"> '+
                            '<tbody> '+
                             '<tr> '+
                                '<td width="100%" height="15" style="line-height:15px; font-size:15px;">&nbsp;</td> '+
                              '</tr> '+
                              
                              '<tr> '+
                                '<td width="100%" height="10" style="line-height:10px; font-size:10px;">&nbsp;</td> '+
                              '</tr> '+
                            '</tbody> '+
                          '</table> '+
                          '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="100%">'+
                            '<tbody>'+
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
                          '</tbody>'+
                        '</table>'+
                        '<table width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
                          '<tbody>'+
                            '<tr>'+
                              '<td height="5"></td>'+
                            '</tr>'+
                            '<tr>'+
                              '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;" class="js-agent-address">'+
                              '</td>'+
                            '</tr>'+
                            '<tr>'+
                              '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;" class="js-footer">'+
                              '</td>'+
                            '</tr>'+
                          '<tr>'+
                            '<td height="15"></td>'+
                          '</tr>'+
                        '</tbody>'+
                      '</table>'+
                      '</td> '+
                    '</tr> '+
                  '</tbody> '+
                '</table> '+
                '</td> '+
              '</tr> '+
            '</tbody> '+
          '</table>'
}