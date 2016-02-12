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

        me.companyLogo(me.agentData, ".js-header-logo", "white");
            main.find($(".js-header-logo img").attr("style", "width:200px"));

      // //    //me.template.addAgentData(me, 0);
         me.addAgentData(agentData);
   },
"html" : '<table class="js-main-table main-table" cellpadding="0" cellspacing="0" border="0" width="100%" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
  '<tbody>'+
    '<tr>'+
      '<td>'+
        '<table class="js-main-container" cellpadding="0" cellspacing="0" border="0" width="600" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
          '<tbody>'+
            '<tr>'+
              '<td>'+
                '<table cellpadding="0" cellspacing="0" border="0" width="600" bgcolor="#501e2f" style="background-color:#501e2f;">'+
                  '<tbody>'+
                    '<tr>'+
                      '<td class="js-header-logo" bgcolor="#501e2f" style="background-color:#501e2f; padding:25px 0 20px 0; text-align:center;"  height="55"></td>'+
                    '</tr>'+
                    '<tr>'+
                     '<td width="600" height="147"><img style="display:block; color:#000000; font-size:24px;" src="https://bhhsmarketingresource.com/assets/campaigns/ecard/pureromance/_2015-new/2468-open-house-door/images/main.jpg" border="0" width="600" height="147" alt="Open House"></td>'+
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
                                      '<td style="padding:0 15px 0 65px;height:170px;">'+
                                        '<table width="265" style="padding:0 15px 0 65px;height:170px;">'+
                                          '<tr>'+
                                            '<td width="265" class="js-drop-zone js-big-image" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;width:265px;">Drop Image here</td> '+
                                          '</tr> '+
                                        '</table>'+
                                      '</td>'+
                                    '</tr> '+
                                    '<tr> '+
                                      '<td width="100%" valign="top" style="vertical-align:top; padding:6px 20px 20px 65px;"><p align="left"><span style="font-family: Arial, Helvetica, sans-serif;font-size: 13px;color: #ffffff;margin-top: 0 !important;margin-bottom: .5em !important;line-height: 1.35 !important;" class="js-property-description"></span> <strong><span style="font-family: Arial, Helvetica, sans-serif;font-size: 16px;color: #fbecd6;margin-top: 0 !important;margin-bottom: .5em !important;line-height: 1.35 !important;" class="js-property-price"></span></strong></p></td> '+
                                    '</tr> '+
                                  '</tbody> '+
                                '</table> '+
                              '</td> '+
                              '<td width="1" height="15" valign="top" bgcolor="#B55F7C" style="background-color:#B55F7C; vertical-align:top;"><img style="display:block;" src="https://bhhsmarketingresource.com/assets/campaigns/_common/shim.gif" border="0" width="1" height="15"></td> '+
                              '<td valign="top" style="vertical-align:top;"> '+
                                '<table width="100%" cellpadding="0" cellspacing="0" border="0"> '+
                                 ' <tbody> '+
                                    '<tr> '+
                                      '<td align="center" width="100%" valign="top" style="vertical-align:top;"><p style="font-family: Arial, Helvetica, sans-serif;font-size: 10px;color: #ffffff;margin-top: 0 !important;margin-bottom: .5em !important;line-height: 1.35 !important;">PRESENTED BY:</p></td> '+
                                    '</tr> '+
                                    '<tr> '+
                                      '<td height="120" valign="top" style="text-align:center; padding-bottom:5px;" class="js-agent-photo"></td> '+
                                    '</tr> '+
                                    '<tr> '+
                                      '<td width="100%" style="font-family: Arial, Helvetica, sans-serif;font-size: 14px;margin-top: 0 !important;margin-bottom: .35em !important;line-height: 1.25 !important;color: #fbecd6;text-align: center;" class="js-agent-name"></td> '+
                                    '</tr> '+
                                    '<tr> '+
                                      '<td style="font-family: Arial, Helvetica, sans-serif;font-size: 12px;color: #ffffff;margin-top: 0 !important;margin-bottom: .35em !important;line-height: 1.25 !important;text-align: center;" width="100%"><p>Sales Professional number<br></p>'+
                                        '<span class="js-agent-email"></span><br>' +
                                        '<span class="js-agent-phoneM"></span><br>' +
                                        '<a style="color: #ffffff;" class="js-agent-website"></a><br>' +
                                        '<span><a href="#"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;"></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Twitter" /></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Instagram" /></a></span>' +
                                      '</td> '+
                                    '</tr> '+
                                    
                                    '<tr> '+
                                      '<td width="249" height="1"><img style="display:block;" src="https://bhhsmarketingresource.com/assets/campaigns/_common/shim.gif" border="0" width="249" height="1"></td> '+
                                    '</tr> '+
                                  '</tbody> '+
                                '</table> '+
                              '</td> '+
                            '</tr> '+
                          '</tbody> '+
                        '</table> '+
                      '</td> '+
                    '</tr> '+
                  '</tbody> '+
                '</table> '+
                '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;"> '+
                  '<tbody> '+
                   '<tr> '+
                      '<td width="100%" height="15" style="line-height:15px; font-size:15px;">&nbsp;</td> '+
                    '</tr> '+
                    
                    '<tr> '+
                      '<td width="100%" height="10" style="line-height:10px; font-size:10px;">&nbsp;</td> '+
                    '</tr> '+
                  '</tbody> '+
                '</table> '+
                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                  '<tbody>'+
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
              '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
                '<tbody>'+
                  '<tr>'+
                    '<td height="10"></td>'+
                  '</tr>'+
                  '<tr>'+
                    '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;">18500 Von Karman Ave.Irvine CA 92612'+
                    '</td>'+
                  '</tr>'+
                '<tr>'+
                  '<td height="2"></td>'+
                '</tr>'+
                '<tr>'+
                  '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;"><span class="footer-notice"></span>© 2015 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.® Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity.<img style="height:7px; vertical-align:top; display:inline;" src="https://mc.rltools.com/assets/client/bhhs/images/equalHousing.gif" height="7">'+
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