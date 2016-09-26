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
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;

        var reg1 = /<\/?[^>]+(>|$)/g ; //empty html tags
        main.find($(".js-property-description")).html(listingData.CommentsLong.replace(reg1, ""));
        
        el = main.find(".js-property-addrcity");
        el.empty();
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.text(listingData.AddrCity) : el.empty();

        el = main.find(".js-property-addrstateabbr");
        el.empty();
        (listingData.AddrStateAbbr != '' && listingData.AddrStateAbbr != null) ? el.text(listingData.AddrStateAbbr) : el.empty();       

        el = main.find(".js-property-addrzip");
        el.empty();
        (listingData.AddrZip != '' && listingData.AddrZip != null) ? el.text(listingData.AddrZip) : el.empty();

        el = main.find(".address-Display");
        el.empty();
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay) : el.remove();

        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text( listingData.IdMLS) : el.empty();
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsFull != '' && listingData.BathsFull != null) ? el.text( listingData.BathsFull) : el.empty();
        
        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty();

        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();             
        el = main.find(".lot");
        el.empty();
        (listingData.LotSizeDisplay != '' && listingData.LotSizeDisplay != null) ? el.text(listingData.LotSizeDisplay) : el.empty(); 
         
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay+" sq.ft"): el.empty(); 
         
       var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".website");
        el.empty();
        (data.WebsiteURL != '' && el != undefined && data.WebsiteURL != null)? el.append(data.WebsiteURL).attr("href", 'http://' + data.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

        me.companyLogo(me.agentData, ".js-header-logo", "black");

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
       var options = me.template.agentOptions(me, A1, A2, false);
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

   "html":'<table class="main-table js-main-table" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; background-color:#FFF;" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
           '<tbody>'+
              '<tr>'+
                 '<td>'+
           
                    '<table style="background: #FFFFFF;" border="0" width="100%" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">'+
                      '<tbody>'+
                        '<tr>'+
                           '<td>'+
                              '<table style="background: #FFFFFF;" border="0" width="600" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">'+
                                 '<tbody>'+
                                    '<tr>'+
                                       '<td>'+
                                          '<table style="background-color: #ffffff;" border="0" width="600" cellspacing="0" cellpadding="0" bgcolor="#ffffff">'+
                                             '<tbody>'+
                                                '<tr>'+
                                                   '<td width="600" height="100%" align="center" style="color:#FFFFFF; font-size:12px;vertical-align:middle">'+
                                                      '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                         '<tr>'+
                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:0px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-big-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="400" style="background:#DDDDDD;display:block;">Drop Image here</td></tr>' +                                                  
                                                         '<tr>'+
                                                            '<td style="background-color: #501e2f; vertical-align: top; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 16px;color: #FFF;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1.15 !important;text-align: center;padding: 10px 30px 10px 30px;" class="address-Display">'+
                                                            '</td>'+
                                                         '</tr>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td>'+
                                                      '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                         '<tbody>'+
                                                            '<tr>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td valign="top" class="js-small-image" align="middle" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="6" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="3" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td valign="top" class="js-small-image" align="middle" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="6" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="3" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td valign="top" class="js-small-image" align="middle" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                            '</tr>'+
                                                         '</tbody>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td style="vertical-align:bottom;font-family: Arial, Helvetica, sans-serif;padding:10px 10px 0 10px;" valign="bottom" width="400">'+
                                                    '<strong><div style="text-align:center;line-height: 1.25 !important;margin-bottom:10px"><span style="font-size:14px;border:none;color:#666666;" class="address-Display"></span> <span style="color:#666666;font-weight:bold;font-size:14px">|</span> <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrcity"></span><span style="color:#666666;font-weight:bold;font-size:14px">,</span> <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrstateabbr"></span> <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrzip"></span></div></strong>'+
                                                  '</td>'+
                                                '</tr>'+
                                                
                                                '<tr>'+
                                                   '<td style="text-align:center;vertical-align:bottom;font-family: Arial, Helvetica, sans-serif;color:#666666;"><strong><div style="margin-bottom:10px">Bedrooms: <span class="js-property-bedroom"></span> | Bathrooms: <span class="js-property-bathroom"></span> Full<br /> <span class="js-property-sqft"></span> | Year Built: <span class="js-property-built"></span></div></strong>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 12px;color: #58585A; margin-top: 0px !important; margin-bottom: 0.35em !important; line-height: 1.3 !important; text-align: justify; vertical-align: top; padding: 0 30px 10px 30px;" valign="top" width="100%"><span class="js-property-description"></span><strong> <span class="js-property-price"></span></strong>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                              
                                                  '<td height="45" style="text-align:center;" class="js-header-logo"></td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td style="padding-left:30px;padding-right:30px;padding-top:15px;">'+
                                                    '<table cellpadding="0" cellspacing="0" width="100%">'+
                                                      '<tr>'+
                                                        '<td width="540" align="left" style="border-bottom:1px solid #cbcbcb;"></td>'+
                                                      '</tr>'+
                                                    '</table>'+
                                                  '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="padding: 10px 30px 0px;">'+
                                                      '<table border="0" width="100%" cellspacing="0" cellpadding="0" height="120">'+
                                                         '<tbody>'+
                                                            '<tr>'+
                                                               '<td style="vertical-align: top;" valign="top">'+
                                                                  '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                                     '<tbody>'+
                                                                        '<tr>'+
                                                                           '<td>'+
                                                                              '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                                                 '<tbody>'+
                                                                                 //Agent Options
                                                                                 '<tr class="js-agent">'+
                                                                                 '</tr>'+
                                                                                 '</tbody>'+
                                                                              '</table>'+
                                                                           '</td>'+
                                                                        '</tr>'+
                                                                     '</tbody>'+
                                                                  '</table>'+
                                                               '</td>'+

                                                            '</tr>'+
                                                         '</tbody>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                             '</tbody>'+
                                          '</table>'+
                                          '<table style="background: #501e2f;" border="0" width="600" cellspacing="0" cellpadding="0" bgcolor="#501e2f">'+
                                             '<tbody>'+
                                                '<tr>'+
                                                   '<td style="line-height: 15px; font-size: 15px;" width="100%" height="15"></td>'+
                                                '</tr>'+
                                             '</tbody>'+
                                          '</table>'+
                                          '<table style="background: #FFFFFF;" border="0" width="600" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
                                             '<tbody>'+
                                                '<tr>'+
                                                   '<td style="line-height: 15px; font-size: 15px;" width="100%" height="15">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td>'+
                                                      '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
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
                                                '<tr>'+
                                                   '<td style="line-height: 10px; font-size: 10px;" width="100%" height="10">'+
                                                   '</td>'+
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
                                       '</td>'+
                                    '</tr>'+
                                 '</tbody>'+
                              '</table>'+
                           '</td>'+
                        '</tr>'+
                     '</tbody>'+
                  '</table>'+

                '<td>'+
              '</tr>'+
           '</tbody>'+
        '</table>'
      }