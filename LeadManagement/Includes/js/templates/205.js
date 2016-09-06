var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",     //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": false,         //for layouts with multiple agents (value: true or false)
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
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"one column"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"two column"}
            ]
         }
      ]
   },
   {//agent
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"default"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"custom"}
            ]
         },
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
  addData: function(generateBrochure, data) {
      var me = generateBrochure;
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");
      var el = undefined;

      el = main.find(".js-property-address1");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
      el = main.find(".js-property-address2");
      if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity+", "+listingData.AddrStateAbbr+", "+listingData.AddrZip);

      $(".mycolumn2").before("<!--[if !mso]><!-->");
      $(".mycolumn2").after("<!--<![endif]-->");

      main.find(".mycolumn2").attr('style', 'display: none !important');

      //add property description
      el = main.find(".js-property-description");
      if (agentData.IdWebsite == 242) 
        var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
      else
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
      el.html(data);

       if (agentData.IdWebsite == 525) {
        main.find($(".js-address-price")).html(listingData.AddressDisplay +", Belize"+ '<br>' + text);
       }

      if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) {
        main.find(".js-property-addressdisp").html(listingData.AddrDisplay);
      }

      el = main.find(".js-property-price");
        if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);

      me.companyLogo(me.agentData, ".js-header-logo", "white", "500");
      me.companyLogo(me.agentData, ".js-second-logo", "black", "500");

      //add agent details
      me.template.addAgentData(me, 0);

      //adding footer logo
      me.companyLogo(me.agentData, ".js-footer-logo", "white");

      if (agentData.IdWebsite == 479) {
          html = '<td>'+
                  '<table width="600" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D"><tr>'+
                  '<td valign="center" style="padding:10px 0px;text-align:center"><img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                  '</td>'+
                  '</tr><tr>'+
                    '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                    '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp;<a href="www.listsothebysrealty.com" style="color:#ffffff;text-decoration:none">www.listsothebysrealty.com</a></div>'+
                    '</td></tr><tr><td align="center" style="font-size: 9px;color: #ffffff; padding: 5px 4px;word-break: break-word;">'+
                   '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div></td></tr><tr><td>&nbsp;</td></tr></table></td>';

          el = main.find(".js-footer-list");
          el.replaceWith(html);
      } else if (agentData.IdWebsite == 525) {
            el = main.find(".js-property-address2");
              if (listingData.AddrCity != '' && listingData.AddrCity != null) 
                {
                  el.text(listingData.AddrCity+", "+listingData.AddrStateAbbr+",Belize "+listingData.AddrZip);
                  el.css('color','#000');
                }
      };
  }, 
  addAgentData : function (generateBrochure, layout) {
    var me = generateBrochure;
    var main = $(".js-main-table:visible"),el;
    var agentData = (me.agentDataCustom != '' && layout == 0) ? me.agentDataCustom[0] : me.agentData;
    generateAgentData(main.find($(".js-agent-layout")), agentData);
    function generateAgentData(mainEl, data){
      el = mainEl.find($(".js-agent-photo"));
      el.empty();
      if (data.AgentPhoto != '') {
          el.html("<img src='" + me.generateImage(80, 102, data.AgentPhoto) + "'/>");
      }
      //this was moved from the generate-brochure file
      el = mainEl.find(".js-agent-description");
      el.empty();
      
      if (data.AgentProfile != '' && el != undefined && data.AgentProfile != null) {
        el.append(data.AgentProfile);
      }
      el = mainEl.find(".js-agent-name");
      el.empty();
      if (data.AgentName != '' && el != undefined && data.AgentName != null) {
          var url = (data.AgentUrl != '') ? data.AgentUrl : '#';
          el.append(data.AgentName);
          el.attr("href", url);
      };
      el = mainEl.find(".js-agent-title");
      (data.AgentTitle != '' && data.AgentTitle != null) ? el.text(data.AgentTitle) : el.empty();
      el = mainEl.find(".js-agent-email");
      (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
      el = mainEl.find($(".js-agent-phoneM"));
      el.empty();
      if (data.AgentPhonePrimary != '' && el != undefined && data.AgentPhonePrimary != null) {
          el.append('M: ' + data.AgentPhonePrimary);
      };
      el = mainEl.find($(".js-agent-phoneO"));
      el.empty();
      if (data.AgentPhoneOffice != '' && el != undefined && data.AgentPhoneOffice != null) {
          el.append('O: ' + data.AgentPhoneOffice);
      };
      el = mainEl.find(".js-website");
      el.empty();
      (data.AgentUrl != '' && el != undefined && data.AgentUrl != null)? el.append(data.AgentUrl).attr("href",data.AgentUrl): el.remove(); 
      };
  },
  changeTextLayout : function(layout, documentType, me) {
    var type = "text";

    var main = $(".js-main-table");
    var column1 = main.find(".mycolumn1"); 
    var column2 = main.find(".mycolumn2"); 
  
    switch (layout) {
      case "0":
        $(".mycolumn1").css("display", "block");
        $(".mycolumn2").attr('style', 'display: none; display: none !important;');
        $(".js-main-table").html($(".js-main-table").html().replace("<!--[if !mso]><!-->",""));
        $(".js-main-table").html($(".js-main-table").html().replace("<!--<![endif]-->",""));
        $(".mycolumn2").before("<!--[if !mso]><!-->");
        $(".mycolumn2").after("<!--<![endif]-->");
       // me.informer(type, layout);
        break;
      case "1":
        $(".mycolumn2").css("display", "block");
        $(".mycolumn1").attr('style', 'display: none; display: none !important;');
        $(".js-main-table").html($(".js-main-table").html().replace("<!--[if !mso]><!-->",""));
        $(".js-main-table").html($(".js-main-table").html().replace("<!--<![endif]-->",""));
        $(".mycolumn1").before("<!--[if !mso]><!-->");
        $(".mycolumn1").after("<!--<![endif]-->");

       //me.informer(type, layout);
        $(".edit-text").append('<div class="js-button-edit placeholder"><span class="text" title="Edit Text"><i class="icon-pencil"></i></span></div>');          
        break;
    }
  },

  "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
          '<table bgcolor="#FFF" class="js-main-container" width="600" align="center" border="0" cellpadding="0" cellspacing="0">'+

              '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                  '<td valign="middle" style="padding:20px;">'+
                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr style="font-size:15px;">'+
                            '<td align="left"  width="50%">'+
                              '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                '<tr>'+
                                '<td class="js-property-address1" valign="middle" width="100%" align="left" style="font-size:14px;border:none;color:#FFFFFF;"></td>'+
                                '</tr>'+
                                '<tr>'+
                                '<td class="js-property-address2" valign="middle" width="100%" align="left" style="font-size:14px;border:none;color:#FFFFFF;"></td>'+
                               '</tr>'+
                               '</table>'+
                            '</td>'+
                              '<td class="js-header-logo" valign="middle" width="50%" align="right" style="border:none;color:#FFFFFF;">'+
                              '</td>'+
                          '</tr>'+
                      '</table>'+
                  '</td>'+
              '</tr>'+

              '<tr class="js-images">'+
                  '<td valign="top">'+
                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>'+
                              '<td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                  'Drop image here'+
                              '</td>'+
                          '</tr>'+
                          '<tr>'+
                              '<td valign="top">'+
                                  '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                      '<tr>'+
                                          '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">'+
                                                  '<tr>'+
                                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                  '</tr>'+
                                              '</table>'+
                                          '</td>'+
                                          '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">'+
                                                  '<tr>'+
                                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                  '</tr>'+
                                              '</table>'+
                                          '</td>'+
                                          '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">'+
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
                  '<td width="99%" style="vertical-align:top; padding: 10px 30px 0 30px;">'+
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                      '<tr>'+ 
                        '<td class="js-property-addressdisp" valign="top"  style="width:80%;  text-align: left; color: #002B5E; font-weight:600; font-size: 18px;"></td>'+ 
                        '<td class="js-property-price" valign="top" style="text-align: right; width: 20%; color: #002B5E;  font-weight:600; font-size: 18px;"></td>'+
                      '</tr>'+
                    '</table>' +
                  '</td>'+ 
              '</tr>'+

              '<tr class="mycolumn1">'+
                '<td class="one-column1" width="100%" >'+
                  '<table border="0" cellpadding="0" cellspacing="0">'+
                    '<tr>'+ 
                      '<td width="100%"style="padding:10px 30px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: rgb(0, 43, 94);font-size: 13px;text-align:justify;"> <div class="js-property-description" style="vertical-align:middle;overflow:hidden;"></div></td>'+
                    '</tr>' + 
                    '<tr>'+
                        '<td valign="top" height="205" style="padding:10px 30px;">'+
                            '<table border="0" cellpadding="0" cellspacing="0">'+
                                
                                '<tr>' +
                                  '<td>' +
                                    '<table class="js-agent-layout" border="0" cellpadding="0" cellspacing="0">' +
                                        '<tr>' +
                                            '<td class="js-agent-photo" width="80" height="102" style="padding:0 10px 0 0" valign="top"></td>' +
                                            '<td class="js-agent-details" valign="top" align="left">' +
                                                '<table border="0" cellpadding="0" cellspacing="0"  style="font-size:14px;">' +
                                                    '<tr>' +
                                                      '<td style="padding-top:0px; padding-left:0px; color:#333;">' +
                                                        '<a style="color:#333;text-decoration:none;" class="js-agent-name" target="_blank"></a></td>' +
                                                    '</tr>' +

                                                     '<tr class="js-agent-titletr">'+
                                                        '<td class="js-agent-title" style="padding-top:3px; padding-left:0px; color:#333;"></td>' +
                                                    '</tr>'+
                                                 
                                                    '<tr>'+
                                                        '<td style="padding-top:2px; padding-left:0px; color:#333;" class="js-agent-phoneM"></td>' +
                                                    '</tr>'+
                                                    '<tr class="js-agent-phoneOtr">'+
                                                        '<td style="padding-top:2px; padding-left:0px;color:#333;" class="js-agent-phoneO"></td>' +
                                                    '</tr>'+

                                                    '<tr>'+
                                                        '<td style="padding-top:3px; padding-left:0px; color:#333;" class="js-agent-email"></td>' +
                                                    '</tr>'+
                                                    '<tr>'+
                                                        '<td style="padding-top:3px; padding-left:0px; color:#333;">'+
                                                        '<a class="js-website" href="" style="text-decoration:none;color:#333;"></a>'+
                                                        '</td>' +
                                                    '</tr>'+
                                                    
                                                    '<tr>'+
                                                      '<td style="padding-top:2px; padding-left:0px; font-size:12px; color:#333;" class="js-agent-description"></td>' +
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                    '</table>'+
                                  '</td>'+
                                '</tr>'+
                            '</table>'+
                        '</td>' +  
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+

              '<tr class="mycolumn2" >'+
                  '<td class="two-column2" width="100%" valign="top" style="padding:10px 20px 20px; color: #333;">'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                      '<tr>'+
                        '<td valign="top" width="50%" style="padding-right:5px">'+
                            '<table border="0" cellpadding="0" cellspacing="0">'+
                                
                                '<tr>' +
                                  '<td>' +
                                    '<table class="js-agent-layout" border="0" cellpadding="0" cellspacing="0">' +
                                        '<tr>' +
                                            '<td class="js-agent-photo" width="80" height="102" style="padding:0 10px 0 0" valign="top"></td>' +
                                            '<td class="js-agent-details" valign="top" align="left" style="font-size:14px;">' +
                                                '<table border="0" cellpadding="0" cellspacing="0">' +
                                                    '<tr>' +
                                                      '<td style="padding-top:0px; padding-left:0px; color:#333;">' +
                                                        '<a style="color:#333; text-decoration:none;" class="js-agent-name" target="_blank"></a></td>' +
                                                    '</tr>' +
                                                    
                                                    '<tr>'+
                                                        '<td class="js-agent-title" style="padding-top:3px; padding-left:0px; color:#333;"></td>' +
                                                    '</tr>'+

                                                    '<tr>'+
                                                        '<td style="padding-top:3px; padding-left:0px; color:#333;" class="js-agent-email"></td>' +
                                                    '</tr>'+
                                                    '<tr>'+
                                                        '<td style="padding-top:2px; padding-left:0px; color:#333;" class="js-agent-phoneM"></td>' +
                                                    '</tr>'+
                                                    '<tr>'+
                                                        '<td style="padding-top:2px; padding-left:0px;  color:#333;" class="js-agent-phoneO"></td>' +
                                                    '</tr>'+
                                                    '<tr>'+
                                                        '<td style="padding-top:2px; padding-left:0px;">'+
                                                        '<a class="js-website" href="" style="text-decoration:none;color:#333;"></a>'+
                                                        '</td>' +
                                                    '</tr>'+
                                                    '<tr>'+
                                                      '<td style="padding-top:2px; padding-left:0px; font-size:12px; color:#333;" class="js-agent-description"></td>' +
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                    '</table>'+
                                  '</td>'+
                                '</tr>'+
                            '</table>'+
                        '</td>' +                              
                        '<td valign="top" width="50%" style="padding-left:5px; font-size:14px; color: #333">'+
                          '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                            '<tr>'+
                              '<td valign="top" >' +
                                '<table align="right" border="0" cellpadding="0" cellspacing="0">' +
                                  '<tr>'+
                                    '<td align="right" class="js-property-description" style="font-size:13px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: rgb(0, 43, 94);text-align:justify"></td>' +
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

              '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background" style="color:#FFFFFF;">'+
                  '<td class="js-footer2 js-footer-list" valign="top" style="padding: 20px 20px 25px; font-size:13px; text-align:center"></td>' +
              '</tr>'+
          '</table>'+
      '</td>'+ 
    '</tr>'+
  '</table>'
}