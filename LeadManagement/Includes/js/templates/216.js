var template = {
   "documenttype":"newsletter",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
   "imageasbackground": false,
   "multipleagents": true,
    sections:[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//image
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"content",
              "layouts":false
           }
        ]
     },
     {//footer
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//themes
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     }
   ],
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;

        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
           // me.flyerContent.propertyDetail = data;
            //main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
           main.find($(".js-property-description")).text(me.limitWords(data, 80));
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

        
        el = main.find(".js-agent-website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.empty(); 

        me.companyLogo(me.agentData, ".js-header-logo", "black");
            main.find($(".js-header-logo img").attr("style", "width:200px"));

          //me.template.addAgentData(me, 0);
        me.addAgentData(agentData);
   },
   

  "html":'<table class="js-main-table main-table" align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="100%">' +
    '<tbody>'+
        '<tr>'+
            '<td>'+
                '<table class="js-main-container" align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                    '<tbody>'+
                        '<tr>'+
                            '<td>'+
                                '<table border="0" cellpadding="0" cellspacing="0" width="600">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td>'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td bgcolor="#6d6e70" style="vertical-align:bottom; background-color:#6d6e70; color:#ffffff; font-size: 14px; font-family: Arial, Helvetica, sans-serif;padding:30px 10px 20px 10px;" valign="bottom" width="400">'+
                                                                '<p style="text-align:center;line-height: 1.25 !important;"><span style="font-size:28px;text-transform: uppercase;">Just Listed!</span><br /><span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrdisp"></span> | <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrcity"></span>, <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrstateabbr"></span> <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrzip"></span><br /><span style="font-size:18px;line-height: 1.25 !important;"><strong><span class="js-property-price"></span></strong></span></p>'+
                                                            '</td>'+
                                                            '<td height="10" width="0"><img border="0" height="10" src="https://bhhsmarketingresource.com/assets/campaigns/_common/shim.gif" style="display:block;" width="0" />'+
                                                            '</td>'+
                                                            '<td height="100" style="vertical-align:middle;" valign="middle" width="200"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[568a0a59-d09a-4a19-954c-b8f650a14949]lux-logo.jpg" alt="" width="200" border="0"></td>'+
                                                        '</tr>'+
                                                    '</tbody>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td>'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td style="vertical-align:top;" valign="top" width="400">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-big-image" width="400" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;height:279px;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        
                                                                        '<tr>'+
                                                                            '<td style="color:#666666; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 10px 0 30px;" width="100%"><p><span style="font-size:14px;line-height: 1.35em;"><strong style="background-color:rgb(255, 255, 255); font-family:arial; font-size:12px"><span class="js-property-description"></span></strong></span></p><strong><p>Bedrooms: <span class="js-property-bedroom"></span><br />Bathrooms: <span class="js-property-bathroom"></span><br /> <span class="js-property-sqft"></span> Sq. Ft.<br />Year Built: <span class="js-property-built"></span></p></strong>'+
                                                                            '</td>'+
                                                                        '</tr>'+
                                                                        
                                                                    '</tbody>'+
                                                                '</table>'+
                                                            '</td>'+
                                                            '<td height="10" width="3"><img border="0" height="10" src="https://bhhsmarketingresource.com/assets/campaigns/_common/shim.gif" style="display:block;" width="3" />'+
                                                            '</td>'+
                                                            '<td style="vertical-align:top;" valign="top" width-="">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="200" height="131" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                          '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="200" height="131" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                          '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="200" height="131" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                          '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="200" height="131" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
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
                                            '<td style="padding:20px 30px 20px 30px;" width="400">'+
                                                '<table width="100%" cellpadding="0" cellspacing="0" border="0">' +
                                                  '<tr>' +
                                                    '<td>'+
                                                      '<table class="js-left-agent" border="0" cellpadding="0" cellspacing="0">' +
                                                        '<tr>' +
                                                          '<td height="120" style="height:120px" valign="top" class="js-agent-photo"></td>' +
                                                          '<td width="100%" valign="top" style="vertical-align:top; padding-left:10px;">' +
                                                              '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                                                                 '<tr>' +
                                                                    '<td style="color:#501e2f; font-size: 12px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;" class="js-agent-name">' +
                                
                                                                    '</td>' +
                                                                 '</tr>' +
                                                                 '<tr>' +
                                                                    '<td style="color:#000000; font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                                                       '<span class="js-agent-title"></span><br>' +
                                                                       '<span class="js-agent-email"></span><br>' +
                                                                       '<span class="js-agent-phoneM"></span><br>' +
                                                                       '<span class="js-agent-website"></span><br>' +
                                                                       '<span><a href="#"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;"></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Twitter" /></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Instagram" /></a></span>' +
                                                                    '</td>' +
                                                                 '</tr>' +
                                                              '</table>' +
                                                          '</td>' +
                                                        '</tr>'+
                                                      '</table>'+ 
                                                      '<table class="js-right-agent" border="0" cellpadding="0" cellspacing="0">' +
                                                        '<tr>' +
                                                          '<td height="120" valign="top" class="js-agent-photo"></td>' +
                                                          '<td width="100%" valign="top" style="vertical-align:top; padding-left:10px;">' +
                                                              '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                                                                 '<tr>' +
                                                                    '<td style="color:#501e2f; font-size: 12px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;" class="js-agent-name">' +
                                
                                                                    '</td>' +
                                                                 '</tr>' +
                                                                 '<tr>' +
                                                                    '<td style="color:#000000; font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                                                       '<span class="js-agent-title"></span><br>' +
                                                                       '<span class="js-agent-email"></span><br>' +
                                                                       '<span class="js-agent-phoneM"></span><br>' +
                                                                       '<span class="js-agent-website"></span><br>' +
                                                                       '<span><a href="#"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;"></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Twitter" /></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Instagram" /></a></span>' +
                                                                    '</td>' +
                                                                 '</tr>' +
                                                              '</table>' +
                                                          '</td>' +
                                                        '</tr>'+
                                                      '</table>'+                                     
                                                    '</td>'               +
                                                    '<td height="45" style="padding:60px 0 20px 0; float:right;" class="js-header-logo"></td>'+
                                                  '</tr>' +
                                                  '<tr>'+
                                                    '<td height="10" style="line-height:15px; font-size:15px;" width="100%"></td>'+
                                                  '</tr>'+
                                               '</table>' +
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
                                                            '<td height="25" width="108"><img border="0" height="25" src="https://bhhsmarketingresource.com/assets/campaigns/_common/shim.gif" style="display:block;" width="108" />'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="95"><a href="#" style="color: #444444;" target="_blank"><img alt="Facebook Share" border="0" height="25" src="https://bhhsmarketingresource.com/assets/campaigns/_common/social-bar/images/facebook.jpg" style="display:block;" width="95" /></a>'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="91"><a href="#" style="color: #444444;" target="_blank"><img alt="Tweet" border="0" height="25" src="https://bhhsmarketingresource.com/assets/campaigns/_common/social-bar/images/twitter.jpg" style="display:block;" width="91" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="89"><a href="#" style="color: #444444;" target="_blank"><img alt="Linkedin Share" border="0" height="25" src="https://bhhsmarketingresource.com/assets/campaigns/_common/social-bar/images/linkedin.jpg" style="display:block;" width="89" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" width="105"><a href="#" style="color: #444444;"><img alt="Forward" border="0" height="25" src="https://bhhsmarketingresource.com/assets/campaigns/_common/social-bar/images/mail.jpg" style="display:block;" width="105" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" width="109"><img border="0" height="25" src="https://bhhsmarketingresource.com/assets/campaigns/_common/shim.gif" style="display:block;" width="109" />'+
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
                                              '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;">18500 Von Karman Ave. Irvine CA 92612</td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td height="2"></td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;"><span class="footer-notice"></span>© 2015 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.® Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity. <img style="height:7px; vertical-align:top; display:inline;" src="https://mc.rltools.com/assets/client/bhhs/images/equalHousing.gif" height="7"></td>'+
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