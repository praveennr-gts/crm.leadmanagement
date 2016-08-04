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
            "title":"source",
            "layouts":[
               { "id":0, "active":true , "class":"js-agent-change", "type":"agent", "name":"Listing Agent"},
               { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"Current Agent"}
            ]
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
        // me.addCustomDetails(listingData);
        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
          var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
          main.find($(".js-property-description")).html(me.limitWords(data, 50));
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

        //me.template.addAgentData(me, 0);
        me.addAgentData(agentData);
   },
"html" : 
          '<table class="js-main-table main-table" cellpadding="0" cellspacing="0" border="0" width="100%" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
            '<tbody>'+
              '<tr>'+
                '<td>'+
                  '<table class="js-main-container" cellpadding="0" cellspacing="0" border="0" width="600" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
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
                                          '<table width="100%" cellpadding="0" cellspacing="0" border="0"> '+
                                           ' <tbody> '+
                                              '<tr> '+
                                                '<td align="center" width="100%" valign="top" style="vertical-align:top;"><span style="font-family: Arial, Helvetica, sans-serif;font-size: 10px;color: #ffffff;margin-top: 0 !important;padding-bottom: .5em !important;line-height: 1.35 !important;">PRESENTED BY:</span></td> '+
                                              '</tr> '+
                                              '<tr> '+
                                                '<td width="100%" height="1"><img style="display:block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" border="0" width="249" height="1"></td> '+
                                              '</tr> '+
                                              '<tr> '+
                                                '<td height="100" valign="top" style="text-align:center; padding-bottom:5px;" class="js-agent-photo"></td> '+
                                              '</tr> '+
                                              '<tr> '+
                                                '<td width="100%" style="font-family: Arial, Helvetica, sans-serif;font-size: 14px;margin-top: 0 !important;padding-bottom: .35em !important;line-height: 1.25 !important;color: #fbecd6;text-align: center;" class="js-agent-name"></td> '+
                                              '</tr> '+
                                              '<tr> '+
                                                '<td style="font-family: Arial, Helvetica, sans-serif;font-size: 12px;color: #ffffff;margin-top: 0 !important;padding-bottom: .35em !important;line-height: 1.25 !important;text-align: center;" width="100%"><span class="js-agent-title">Sales Professional number</span><br>'+
                                                  '<span class="js-agent-phoneM"></span><br>' +
                                                  '<span class="js-agent-phoneO"></span><br>' +
                                                  '<span style="color: #ffffff;" class="js-agent-email"></span><br>' +
                                                  '<a style="color: #ffffff;" class="js-agent-website"></a><br>' +
                                                '</td> '+
                                              '</tr> '+
                                               '<tr> '+
                                                '<td width="100%" height="1"><img style="display:block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" border="0" width="249" height="1"></td> '+
                                              '</tr> '+
                                              '<tr> '+
                                                '<td width="100%" valign="top" style="text-align:center;">'+
                                                  '<span><a href="#" class="fburl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;"></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="twitterurl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Twitter" /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="instaurl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Instagram" /></a></span>' +
                                                '</td> '+
                                              '</tr> '+
                                              '<tr> '+
                                                '<td width="249" height="1"><img style="display:block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" border="0" width="249" height="1"></td> '+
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