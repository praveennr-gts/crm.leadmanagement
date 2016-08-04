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
            "layouts":[
               { "id":0, "active":true , "class":"js-agent-content", "type":"agent", "name":"standard a"},
               { "id":1, "active":false, "class":"js-agent-content", "type":"agent", "name":"standard b"}
            ]
         },
         {
            "title":"source",
            "layouts":[
               { "id":0, "active":true , "class":"js-agent-change", "type":"agent", "name":"listing agent"},
               { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"current agent"}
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
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"theme", "name":"marine blue"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"burgundy"},
               { "id":2, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"wine berry"}
            ]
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
        var reg1 = /<\/?[^>]+(>|$)/g ; //empty html tags
        main.find($(".js-property-description")).html(listingData.CommentsLong.replace(reg1, ""));

        el = main.find(".address");
        el.empty();
        (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();

        el = main.find(".price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text(listingData.Price) : el.remove();
        
        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS# " + listingData.IdMLS) : el.remove();
        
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
                        
        el = main.find(".website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.remove(); 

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

        me.companyLogo(me.agentData, ".js-header-logo", "black", "150", null);

        me.addAgentData(agentData);
  },
  textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = el.html();

        content = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");
        var html ='<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
                '<div class="wrap-btn">' +
                    '<button type="button" class="js-cancel-editing btn btn-default">Close</button>' +
                    '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
                '</div>' +
            '</div>';

        //avoid having multiple boxes opened
        if (typeof $(".js-edit-box") != undefined) {
            $(".js-edit-box").remove();
        };

        //generate box content
        $(".js-preview-area:visible").append(html);

        //button events
        $('.js-cancel-editing').on('click', function () {
            $(".js-edit-box").remove();
        });

        $('.js-done-editing').on('click', function () {
          var content = $(".js-editing-textarea").val().replace(/\r\n|\r|\n/g , "<br/>");

       // if(main.find(".js-message"))
       //   content = me.limitWords(content, me.template.wordsnumber);

        el.empty().html(content + me.editTextButton);
          $(".js-edit-box").remove();
        });
  },
   "html":'<table class="main-table js-main-table" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; background-color:#FFF;" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
            '<tbody>'+
              '<tr>'+
                  '<td>'+
                    '<table class="js-main-container" style="background: #FFFFFF;" border="0" width="600" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">'+
                      '<tbody>'+
                        '<tr>'+
                          '<td>'+
                            '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                              '<tbody>'+
                                '<tr>'+
                                  '<td>'+
                                    '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                      '<tbody>'+
                                        '<tr>'+
                                          '<td width="100%" height="120" valign="middle" style="text-align: center;"><img src="https://s3.amazonaws.com/gtsmedia/[47554d2c-4992-4db1-8d49-5a5a0e0abcb9]bhhnj-lc-logo.jpg" alt="" width="300" height="120" border="0" /></td>'+               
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
                                          '<td style="vertical-align:top;" valign="top" width="397">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                              '<tbody>'+
                                                '<tr>'+
                                                  '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td bgcolor="#DDD" height="279" class="js-small-image js-drop-zone" width="100%" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td style="color:#FFF; background-color: #501e2f; padding: 10px 5px 7px 5px; text-align:center;font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;" bgcolor="#501e2f">'+
                                                    '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                       '<tbody>'+
                                                          '<tr>'+
                                                             '<td style="font-size: 22px;color: #ffffff; margin-bottom: .15em !important; line-height: 1.5 !important; text-align: center; margin-top: 0 !important;">JUST LISTED!'+
                                                             '</td>'+
                                                          '</tr>'+
                                                          '<tr>'+
                                                            '<td class="address" style="font-size: 12px; text-transform: uppercase; color: #ffffff; text-align: center; margin-bottom: .35em !important; line-height: 1.5 !important; margin-top: 0 !important;"></td>'+
                                                          '</tr>'+
                                                          '<tr>'+
                                                            '<td class="price" style="font-size: 18px; text-transform: uppercase; color: #ffffff; text-align: center; margin-bottom: .35em !important; line-height: 1.2 !important; margin-top: 0 !important;">$0</td>'+
                                                          '</tr>'+
                                                          '<tr>'+
                                                            '<td class="mls" style="font-size: 9px; text-transform: uppercase; color: #ffffff; text-align: center; margin-bottom: .35em !important; line-height: 1.2 !important;  margin-top: 0 !important;"></td>'+
                                                          '</tr>'+
                                                       '</tbody>'+
                                                    '</table>'+
                                                 '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td style="color:#666666; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 10px 5px 30px;" width="100%"><span style="font-size:12px;line-height: 1.35em;"><span class="js-property-description"></span></span></td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td style="color:#666666; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:0px 0px 0 30px;line-height:1.35" width="100%"><p><strong>Bedrooms: <span class="js-property-bedroom"></span> <br /> Bathrooms: <span class="js-property-bathroom"></span><br /><span class="js-property-sqft"></span><br />Year Built: <span class="js-property-built"></p></strong></td>'+
                                                '</tr>'+
                                                
                                              '</tbody>'+
                                            '</table>'+
                                          '</td>'+
                                          '<td height="10" width="3"></td>'+
                                          '<td style="vertical-align:top;" valign="top" width="200">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                              '<tbody>'+
                                                '<tr>'+
                                                  '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="130" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                '</tr>'+                                                
                                                '<tr>'+
                                                  '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="130" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="130" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="130" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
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
                            '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                              '<tr>'+
                                '<td style="padding:20px 0px 20px 30px;" width="100%">'+
                                  '<table width="100%" cellpadding="0" cellspacing="0" border="0">' +
                                    '<tr>' +
                                      '<td height="120" valign="top" class="js-agent-photo"></td>' +
                                      '<td width="300" valign="top" style="vertical-align:top;padding-left:5px">' +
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
                                                   '<a style="color:#000000;" target="_blank" class="js-agent-email"></a><br>' +
                                                   '<a style="color:#000000;" target="_blank" class="js-agent-website"></a><br>' +
                                                '</td>' +
                                             '</tr>' +
                                             '<tr>'+
                                                '<td width="100%" height="24" align="left" style="text-align:left;"><a href="#" class="fburl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Facebook"  /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="twitterurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Twitter" /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="instaurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Instagram" /></a></td>'+
                                            '</tr>'+
                                          '</table>' +
                                      '</td>' +
                                      '<td width="200" valign="middle" style="padding:0px 10px 0px 10px;">'+
                                        '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                                             '<tr>' +
                                                '<td width="100%" height="auto" align="center" class="js-header-logo">'+
                                              '</tr>'+
                                          '</table>'+
                                      '</td>'+
                                    '</tr>' +
                                  '</table>' +
                                '</td>'+
                              '</tr>'+
                              '<tr>'+
                                '<td style="background-color: #6d6e70; line-height: 30px; font-size: 30px;" bgcolor="#6d6e70" width="100%" height="30"> </td>'+
                              '</tr>'+
                            '</table>'+
                            '<table style="background: #FFFFFF;" border="0" align="center" width="600" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
                               '<tbody>'+
                                  '<tr>'+
                                     '<td style="line-height: 15px; font-size: 15px;" width="100%" height="15"> </td>'+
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
                                           '</tbody>'+
                                        '</table>'+
                                     '</td>'+
                                  '</tr>'+
                                  '<tr>'+
                                     '<td style="line-height: 10px; font-size: 10px;" width="100%" height="10"> </td>'+
                                  '</tr>'+
                               '</tbody>'+
                            '</table>'+
                            '<table style="background: #FFFFFF;" border="0" width="600" align="center" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
                               '<tbody>'+
                                  '<tr>'+
                                     '<td height="10"> </td>'+
                                  '</tr>'+
                                  '<tr>'+
                                     '<td class="js-agent-address" style="color: #737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align: center;" width="100%"></td>'+
                                  '</tr>'+
                                  '<tr>'+
                                     '<td height="2"> </td>'+
                                  '</tr>'+
                                  '<tr>'+
                                     '<td style="color: #737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;" width="100%" class="js-footer2"></td>'+
                                  '</tr>'+
                                  '<tr>'+
                                     '<td height="15"> </td>'+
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
          '</table>'
}