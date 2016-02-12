var template = {
   "documenttype":"newsletter",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": false,
   "multipleagents": false,         // for layouts with multiple agents (value: true or false)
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
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"image", "name":"4 images"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"3 images"}
              ]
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
     }
    ],
    changeTextLayout : function(layout, documentType) {
      var oneColumn = $(".one-column");
      var towColumn = $(".two-column");
      var main = $(".js-main-table:visible");

      switch (layout) {
        case "0":
          oneColumn.css("display", "block");
          towColumn.css("display", "none");

          main.replace("<!--[if !mso]><!-->","");
          main.replace("<!--<![endif]-->","");

         towColumn.before("<!--[if !mso]><!-->");
         towColumn.after("<!--<![endif]-->");

          this.informer(type, layout);
          break;
        case "1":
          oneColumn.css("display", "none");
          towColumn.css("display", "block");

          main.replace("<!--[if !mso]><!-->","");
          main.replace("<!--<![endif]-->","");


         oneColumn.before("<!--[if !mso]><!-->");
         oneColumn.after("<!--<![endif]-->");

          $(".edit-text").append('<div class="js-button-edit placeholder"><span class="text" title="Edit Text"><i class="icon-pencil"></i></span></div>');
          this.informer(type, layout);
          break;
      }
    },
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

        $(".two-column").before("<!--[if !mso]><!-->");
        $(".two-column").after("<!--<![endif]-->");

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.propertyDetail = data;

            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">'+data+'</div>');

        if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) {
          main.find(".js-property-addressdisp").html(listingData.AddrDisplay);
        }

        el = main.find(".js-property-price");
          if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);

        me.companyLogo(me.agentData, ".js-header-logo", "white", "500");
        me.companyLogo(me.agentData, ".js-second-logo", "black", "500");

        //this was moved from the generate-brochure file
        el = main.find($(".js-agent-description"));
        el.empty();
        if (agentData.AgentProfile != '' && el != undefined && agentData.AgentProfile != null) {
            var data = agentData.AgentProfile.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.agentDetail = data;
            if (me.StepOne.currentDocument == 0 && me.template.layouts[3].layouts != '') {
                el.append('<div class="js-edit-text edit-text" data-type="agent">' + me.limitWords(data, me.template.layouts[3].layouts[me.template.templayouts.agent].wordsnumber) + '</div>');
            } else {
                el.append(data);
            };
        };

        //add agent details
       me.addAgentData(agentData);
       // me.template.addAgentData(me, 0);

       //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");

    if (agentData.IdWebsite == 479) {
        html =  '<td class="js-font-bottom" valign="top" style="padding: 0; font-size:14px; text-align:center;">' +
                '<div style="padding: 10px 5px; background-color:#002349; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 11px;  width:100%; color:#FFF;">KAHALA OFFICE: 4211 Waialae Avenue, Suite 100 | Honolulu, HI 96816 | t 808.735.2411 | f 808.739.4411 | www.listsothebysrealty.com</div>' +
                '<div class="js-font-small" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 10px; background-color:#FFF; color: #000; text-align:center; padding: 10px 10px;"> Each Office is Independently Owned and Operated.The above information was gathered from sources deemed reliable but is not guaranteed by LIST Sotheby&#39;s International Realty or its agents. All square footage is approximate and may not match tax office records</div>' + 
              '</td>';
        el = main.find(".js-footer2");
        el.replaceWith(html);
    }else if (agentData.IdWebsite == 525) {
          el = main.find(".js-property-address2");
            if (listingData.AddrCity != '' && listingData.AddrCity != null) 
              {
                el.text(listingData.AddrCity+", "+listingData.AddrStateAbbr+",Belize "+listingData.AddrZip);
                el.css('color','#000');
              }

         };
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
                                '<td class="js-header-logo" valign="middle" width="50%"align="right" style="border:none;color:#FFFFFF;">'+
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

                '<tr class="column2" height="0">'+
                    '<td class="two-column" width="100%" valign="top" style="padding:0 20px 20px; color: #333;display:none">'+
                      '<table border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+
                          '<td valign="top" width="50%" style="padding:10px">'+
                              '<table border="0" cellpadding="0" cellspacing="0">'+
                                  
                                  '<tr>' +
                                    '<td>' +
                                      '<table class="js-agent-layout" border="0" cellpadding="0" cellspacing="0">' +
                                          '<tr>' +
                                              '<td class="js-agent-photo" width="80" height="102" style="padding:0 10px 0 0" valign="top"></td>' +
                                              '<td class="js-agent-details" valign="top" align="left" style="font-size:14px;">' +
                                                  '<table border="0" cellpadding="0" cellspacing="0">' +
                                                      '<tr>' +
                                                        '<td style="padding-top:5px; padding-left:3px; color:#333;">' +
                                                          '<a style="color:#002B5E; font-weight:bold; text-decoration:none;" class="js-agent-name" target="_blank"></a></td>' +
                                                      '</tr>' +
                                                      
                                                      '<tr>'+
                                                          '<td class="js-agent-title js-hidden-empty" style="padding-top:3px; padding-left:3px; color:#333; display: none;"></td>' +
                                                      '</tr>'+

                                                      '<tr>'+
                                                          '<td style="padding-top:3px; padding-left:3px; color:#333;" class="js-agent-email"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                          '<td style="padding-top:2px; padding-left:3px; color:#333;" class="js-agent-phoneM"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                          '<td style="padding-top:2px; padding-left:3px;  color:#333;" class="js-agent-phoneO"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                        '<td style="padding-top:2px; padding-left:3px; font-size:12px; color:#333;" class="js-agent-description"></td>' +
                                                      '</tr>'+
                                                  '</table>'+
                                              '</td>'+
                                          '</tr>'+
                                      '</table>'+
                                    '</td>'+
                                  '</tr>'+
                              '</table>'+
                          '</td>' +                              
                          '<td valign="top" width="50%" style="padding:10px; font-size:14px; color: #333">'+
                            '<table border="0" cellpadding="0" cellspacing="0">'+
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

                '<tr class="column1">'+
                  '<td class="one-column" width="100%" >'+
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
                                                        '<td style="padding-top:5px; padding-left:3px; color:#333;">' +
                                                          '<a style="color:#002B5E; font-weight:bold; text-decoration:none;" class="js-agent-name" target="_blank"></a></td>' +
                                                      '</tr>' +

                                                       '<tr>'+
                                                          '<td class="js-agent-title js-hidden-empty" style="padding-top:3px; padding-left:3px; color:#333; display: none;"></td>' +
                                                      '</tr>'+


                                                      
                                                      '<tr>'+
                                                          '<td style="padding-top:2px; padding-left:3px; color:#333;" class="js-agent-phoneM"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                          '<td style="padding-top:2px; padding-left:3px;color:#333;" class="js-agent-phoneO"></td>' +
                                                      '</tr>'+

                                                      '<tr>'+
                                                          '<td style="padding-top:3px; padding-left:3px; color:#333;" class="js-agent-email"></td>' +
                                                      '</tr>'+
                                                      
                                                      '<tr>'+
                                                        '<td style="padding-top:2px; padding-left:3px; font-size:12px; color:#333;" class="js-agent-description"></td>' +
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

                '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background" style="color:#FFFFFF;">'+
                    '<td class="js-footer2" valign="top" style="padding: 20px 20px 25px; font-size:13px; text-align:center"></td>' +
                '</tr>'+
            '</table>'+
        '</td>'+ 
      '</tr>'+
    '</table>'
}