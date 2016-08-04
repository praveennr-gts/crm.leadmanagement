var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": false,
  "sections":[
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
   },
   {//page
      "active":false,
      "subsections":[
         {
            "title":"floorplan",
            "layouts":false
         }
      ],
      "name": "page"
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
         main.find($(".js-property-description")).html(me.limitWords(data, me.template.wordsnumber));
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
      (listingData.BathsFull != '' && listingData.BathsFull != null) ? el.text( listingData.BathsFull) : el.empty();
      
      el = main.find(".js-property-built");
      el.empty();
      (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text(' | Year Built: ' + listingData.BuiltYear) : el.empty(); 
      
      el = main.find(".js-property-sqft");
      el.empty();
      (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay +"  Sq Ft"): el.empty(); 
      
      el = main.find(".js-agent-officeName");
      el.empty();
      (listingData.AdvertiserName != '' && listingData.AdvertiserName != null) ? el.text(listingData.AdvertiserName): el.remove();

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
      if(listingData.OpenHouseDate != '' && listingData.OpenHouseDate != null)  {
        date1 = listingData.OpenHouseDate;
        var date1_split = date1.split("/");
        date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1]+","+date1_split[2];
      }
      if(date1 != '')   
      el.text(date1);

      me.companyLogo(me.agentData, ".js-header-logo", "black");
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
                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td style="padding-bottom:3px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td bgcolor="#501e2f" height="100" style="background-color:#501e2f;color:#ffffff; font-size: 14px; font-family: Arial, Helvetica, sans-serif;" width="422" align="center">'+
                                                              '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                '<tbody>'+
                                                                  '<tr>'+
                                                                      '<td width="100%" style="color:#ffffff; font-size: 14px; font-family: Arial, Helvetica, sans-serif;padding-left:30px"><span style="font-family:Georgia, Geneva, serif; font-size:30px; color:#fbecd6;"><em>Just Listed!</em></span><br /><span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrdisp"></span> | <span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrcity"></span>, <span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrstateabbr"></span> <span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrzip"></span></td>'+
                                                                  '</tr>'+
                                                                '</tbody>'+
                                                              '</table>'+
                                                            '</td>'+
                                                            '<td height="10" width="3"></td>'+
                                                            '<td style="background:#fbecd6;" valign="middle" width="174" height="100"><table border="0" cellpadding="0" cellspacing="0" width="100%"><tr><td width="10"></td><td valign="middle" width="154" class="js-header-logo" style="background-color: #fbecd6;text-align: center;"></td><td width="10"></td></tr></table></td>'+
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
                                                          '<td>'+
                                                            '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                '<tbody>'+
                                                                    '<tr>'+
                                                                        '<td style="vertical-align:top;padding-right:3px" valign="top" width="423">'+
                                                                            '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                                '<tbody>'+
                                                                                    '<tr>'+
                                                                                        '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-big-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="277" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                                    '</tr>'+
                                                                                    '<tr>'+
                                                                                        '<td bgcolor="#fbecd6" style="background-color:#fbecd6; color:#501e2f; font-size: 14px; font-family: Arial, Helvetica, sans-serif; padding:15px 30px;" width="100%"><strong>Huge Rooms! &nbsp;Great neighborhood.</strong>'+
                                                                                        '</td>'+
                                                                                    '</tr>'+
                                                                                    '<tr>'+
                                                                                        '<td style="color:#666666; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 10px 0 30px;" width="100%"><p><span style="font-family:georgia,serif;font-size:14px;color:#666666; ">Good afternoon&nbsp;</span></p><p><span style="font-family:georgia,serif;font-size:14px;color:#666666; ">You are invited to stop by and preview this lovely home....</span></p><p><span style="font-size:14px;font-family:georgia,serif;color:#666666; ">Open House <span class="js-property-openhousedate"></span> <br><span class="js-property-openhousetime" style="font-size:14px;font-family:georgia,serif;color:#666666; "></span></p><p><span style="font-size:14px;line-height: 1.35em;"><strong style="color:#666666; background-color:rgb(255, 255, 255); font-family:arial; font-size:12px"><span class="js-property-description"></span></strong></span></p><p style="color:#666666; font-family: Arial, Helvetica, sans-serif;">Bedrooms: <span class="js-property-bedroom"></span> | Bathrooms: <span class="js-property-bathroom"></span> Full<br /><span style="color:#666666;" class="js-property-sqft"></span><span style="color:#666666;" class="js-property-built"></span></p><p style="font-family: Arial, Helvetica, sans-serif;"><span style="font-size:16px"><strong><span class="js-property-price"></span></strong></span><span class="js-property-mls" style="font-size:9px"></span></p>'+
                                                                                        '</td>'+
                                                                                    '</tr>'+
                                                                                    '<tr>'+
                                                                                        '<td height="45" style="padding:24px 0 20px 0; text-align:center;" class="js-header-logo"></td>'+
                                                                                    '</tr>'+
                                                                                '</tbody>'+
                                                                            '</table>'+
                                                                        '</td>'+
                                                                        '<td style="vertical-align:top;" valign="top" width="174">'+
                                                                            '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                                '<tbody>'+
                                                                                    '<tr>'+
                                                                                      '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                                    '</tr>'+
                                                                                    '<tr>'+
                                                                                      '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                                    '</tr>'+
                                                                                    '<tr>'+
                                                                                      '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                                    '</tr>'+
                                                                                    '<tr>'+
                                                                                      '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                                    '</tr>'+
                                                                                '</tbody>'+
                                                                            '</table>'+
                                                                        '</td>'+
                                                                   ' </tr>'+
                                                                  '</tbody>'+
                                                              '</table>'+
                                                          '</td>'+
                                                        '</tr>'+
                                                    '</tbody>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td style="padding:20px 30px 20px 30px;" width="540">'+
                                                '<table width="100%" cellpadding="0" cellspacing="0" border="0">' +
                                                  '<tr>' +
                                                     '<td height="120" valign="top" class="js-agent-photo"></td>' +
                                                     '<td width="100%" valign="top" style="vertical-align:top; padding-left:10px;">' +
                                                        '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                                                           '<tr>' +
                                                              '<td style="color:#501e2f; font-size: 12px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;font-weight: 600;" class="js-agent-name">' +
                          
                                                              '</td>' +
                                                           '</tr>' +
                                                           '<tr>' +
                                                              '<td style="color:#000000; font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                                                 '<span class="js-agent-title"></span><br>' +
                                                                 '<span class="js-agent-phoneM"></span><br>' +
                                                                 '<span class="js-agent-phoneO"></span><br>' +
                                                                 '<span class="js-agent-officeName"></span><br>' +
                                                                 '<span class="js-agent-officeAddr"></span><br>' +
                                                                 '<span class="js-agent-email"></span><br>' +
                                                                 '<a style="color:#000000;" target="_blank" class="js-agent-website"></a><br>' +
                                                              '</td>' +
                                                           '</tr>' +
                                                           '<tr>'+
                                                            '<td width="100%" height="24" align="left" style="text-align:left;"><a href="#" class="fburl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Facebook"  /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="twitterurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Twitter" /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="instaurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Instagram" /></a></td>'+
                                                           '</tr>'+
                                                        '</table>' +
                                                     '</td>' +
                                                  '</tr>' +
                                               '</table>' +
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td bgcolor="#501e2f" height="15" style="background-color:#501e2f; line-height:15px; font-size:15px;" width="100%"></td>'+
                                        '</tr>'+
                                    '</tbody>'+
                                '</table>'+

                                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="100%">'+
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

                                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="100%">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td height="10"></td>'+
                                        '</tr>'+
                                        '<tr>'+
                                          '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;" class="js-agent-address">'+
                                          '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                           '<td height="2">'+
                                           '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                           '<td style="color: #737373; font-size: 8px; line-height: 1.25em !important;font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;" width="100%"  class="js-footer2">'+
                                           '</td>'+
                                        '</tr>'+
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