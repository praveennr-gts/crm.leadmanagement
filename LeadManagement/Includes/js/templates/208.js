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
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        // console.log(listingData);
        var reg1 = /<\/?[^>]+(>|$)/g ; //empty html tags
        main.find($(".js-property-description")).html(listingData.CommentsLong.replace(reg1, ""));

        el = main.find(".js-property-address2");
          if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity+","+listingData.AddrStateAbbr+" "+listingData.AddrZip);

        el = main.find(".address");
        el.empty();
        (listingData.Address != '' && listingData.Address != null) ? el.text(listingData.Address) : el.remove();

        // el = main.find(".address");
        // el.empty();
        // (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();

        el = main.find(".price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text("Price: " + listingData.Price) : el.remove();
        
        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS) : el.remove();
        
        el = main.find(".bedrooms");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text("Bedrooms: " + listingData.Bedroom) : el.remove();
        
        el = main.find(".baths");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text("Bathroom: " + listingData.BathsCombined) : el.remove();
        
        el = main.find(".built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text("Year Built: " + listingData.BuiltYear) : el.remove(); 
        
        el = main.find(".sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay): el.remove(); 
        
        el = main.find(".openhouse");
        el.empty();
        var date1="",date2="",time1="";
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        if(listingData.OpenHouseDate != '' && listingData.OpenHouseDate != null) {
            date1 = listingData.OpenHouseDate;
            var date1_split = date1.split("/");
            date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1];
          }
        if(listingData.OpenHouseDate2 != '' && listingData.OpenHouseDate2 != null) {
            date2 = listingData.OpenHouseDate2;
            var date2_split = date2.split("/");
            date2 = "- "+date2_split[1];
          }
        if(listingData.OpenHouseTime != '' && listingData.OpenHouseTime != null) {
            time1 = ", "+listingData.OpenHouseTime;
          }
        if(date1 != '' || date2 != '' || time1 != '')   
        el.html("Open House: <br />"+date1+date2+time1);

      el = main.find($(".js-agent-phoneM"));
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append('Cell:' + agentData.AgentPhonePrimary);
        };

        el = main.find($(".js-agent-phoneO"));
        el.empty();
        if (agentData.AgentPhoneOffice != '' && el != undefined && agentData.AgentPhoneOffice != null) {
            el.append('Office:' + agentData.AgentPhoneOffice);
        };
                
         var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

        el = main.find(".js-agent-offcaddr");
        el.empty();
        (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null)? el.text(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, "")): el.remove(); 

        el = main.find(".js-agent-offcname");
        el.empty();
        (listingData.AdvertiserName != '' && listingData.AdvertiserName != null)? el.text(listingData.AdvertiserName): el.remove(); 

          el = main.find($(".js-agent-address"));
        el.empty();
        if (agentData.AgentAddressHTML != '' && el != undefined && agentData.AgentAddressHTML != null) {
            el.append(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };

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
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay + ' sq.ft.'): el.empty(); 

        var content = '';
        var x = ['Bedrooms:', 'Bathrooms:', listingData.SqFeetInteriorDisplay,'Year Built:'];
        var y = [listingData.Bedroom, listingData.BathsCombined, 'sq. ft.', listingData.BuiltYear];

        for ( i=0; i < x.length; i++) {
          switch(x[i]) {
            case 'INTERIOR AREA':
              units = 'SF';
            break;
            case 'LAND AREA':
              units = 'Acres';
            break;
            default:
              units = '';
          };
          content += (y[i] != '' && y[i] != null) ? '<tr><td >'+ x[i] +'</td><td style="word-break: break-word;">'+ y[i] + ' ' + units +'</td></tr>' : '';   
        };

        main.find(".js-property-details").html(content);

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
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
      '<tr>'+
        '<td>'+
           '<table cellpadding="0" cellspacing="0" border="0" width="600" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
              '<tr>'+
                 '<td>'+
                    '<table cellpadding="0" cellspacing="0" border="0" width="600">'+
                       '<tr>'+
                          '<td width="100%" height="15" bgcolor="#501e2f" style="background-color:#501e2f; line-height:15px; font-size:15px;">&nbsp;</td>'+
                       '</tr>'+                       
                       '<tr>'+
                          '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-top:3px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-big-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="350" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                       '</tr>'+                       
                       '<tr>'+
                          '<td width="600" height="82" bgcolor="#fbecd6" style="background-color:#fbecd6;"><img style="display:block; color:#501e2f; font-family:  &#39;Georgia&#39;, &#39;Times New Roman &#39;, &#39;sans-serif &#39;; font-size: 30px;" src="https://s3.amazonaws.com/gtsmedia/[1cc97332-9ae4-473d-8b9a-9f6abe14e972]bhhsnj_OpenHouse.jpg" title="bhhsnj_OpenHouse.jpg" border="0" width="600" height="82" alt="Open House"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td>'+
                             '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                '<tr>'+
                                   '<td valign="top" style="vertical-align:top;">'+
                                      '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                         '<tr>'+
                                            '<td class="openhouse"  width="370" style="padding-left:50px; padding-right:30px; padding-top:30px; color:#333333; font-size: 13px; line-height:1.4; font-weight:bold;font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;;">'+
                                            '</td>'+
                                         '</tr>'+
                                         '<tr>'+
                                            '<td width="100%" height="4" style="line-height:4px; font-size:4px;">&nbsp;</td>'+
                                         '</tr>'+
                                         '<tr>'+
                                            '<td width="370" style="padding-left:50px; padding-right:30px; padding-bottom:20px; color:#333333; font-size: 13px; line-height:1.4; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;;font-weight:bold;">'+
                                               '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                                 '<tr>'+
                                                  '<td style="font-style:italic;font-weight:normal;font-family: Georgia, Times New Roman, serif; font-size:16px; color:#501e2f;"><p><span class="address"></span><br>'+
                                                  '<span class="js-property-address2"></span></p></td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                    '<td width="100%" height="4" style="line-height:4px; font-size:4px;">&nbsp;</td>'+
                                                 '</tr>'+
                                                  '<tr>'+
                                                   '<td class="js-property-description" style="font-weight:normal;padding-top:6px"></td>'+
                                                  '</tr>'+
                                                  '<tr>' +
                                                    '<td style="color:#333333; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 0px 0 0px;line-height:1.35" width="100%"><p><strong>Bedrooms: <span style="color:#333333;" class="js-property-bedroom"></span> <br /> Bathrooms: <span style="color:#333333;" class="js-property-bathroom"></span><br /><span style="color:#333333;" class="js-property-sqft"></span><br />Year Built: <span style="color:#333333;" class="js-property-built"></p></strong></td>'+
                                                  '</tr>' +
                                                  '<tr>'+
                                                   '<td class="price" style="font-size:18px; color:#501e2f;padding-top:7px;">$0</td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                    '<td width="100%" height="4" style="line-height:4px; font-size:4px;">&nbsp;</td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                   '<td class="mls" style="font-size:10px;font-weight:normal;padding-top:7px;"></td>'+
                                                  '</tr>'+
                                               '</table>'+
                                            '</td>'+
                                         '</tr>'+
                                      '</table>'+
                                   '</td>'+
                                   '<td valign="top" style="vertical-align:top;">'+
                                      '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                         '<tr>'+
                                            '<td class="js-header-logo" width="230" style="text-align:center; padding-top:24px; padding-right:10px; padding-bottom:30px;"></td>'+
                                         '</tr>'+
                                         '<tr class="js-agent">'+
                                          '</tr>'+
                                      '</table>'+
                                   '</td>'+
                                '</tr>'+
                             '</table>'+
                          '</td>'+
                       '</tr>'+
                    '</table>'+
                    '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
                       '<tr>'+
                          '<td width="100%" height="15" style="line-height:15px; font-size:15px;">&nbsp;</td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td>'+
                             '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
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
                             '</table>'+
                          '</td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td width="100%" height="10" style="line-height:10px; font-size:10px;">&nbsp;</td>'+
                       '</tr>'+
                    '</table>'+
                    '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
                       '<tr>'+
                          '<td height="10"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;" class="js-agent-address">'+
                          '</td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td height="2"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;;" class="js-footer2"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td height="15"></td>'+
                       '</tr>'+
                    '</table>'+
                 '</td>'+
              '</tr>'+
           '</table>'+

      '</td>'+
   '</tr>'+
'</table>'
}
