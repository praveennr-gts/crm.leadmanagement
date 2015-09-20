var template = {
   "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": false,
   "multipleagents": false,         // for layouts with multiple agents (value: true or false)
   "pdfsettings": {
      "page-height" : "11.13in",
      "page-width" : "8.63in",
      "page-count" : 1
   },
   "wordsnumber":90,
   "layouts":[
      {
         "name":"header",
         "layouts":''
      },{
         "name":"image",
         "layouts":[
            {
               "id":0,
               "name":"4 images"
            },
            {
               "id":1,
               "name":"3 images"
            }
         ]
      },{
         "name":"text",
         "layouts":[
            {
               "id":0,
               "name":"One Column",
               "wordsnumber":90
            },
            {
               "id":1,
               "name":"Two Column",
               "wordsnumber":90
            }
         ]
      },{
         "name":"agent",
         "layouts":[
            {
               "id":0,
               "name":"default",
               "wordsnumber":60
            },
            {
               "id":1,
               "name":"custom",
               "wordsnumber":40
            }
         ]
      },{
         "name":"footer",
         "layouts":''
      },{
         "name":"theme",
         "layouts":[
            {
               "id":0,
               "name":"marine blue"
            },
            {
               "id":1,
               "name":"burgundy"
            },
            {
               "id":2,
               "name":"wine berry"
            }
         ]
      }
   ],
    changeTextLayout : function(layout, documentType) {
      var oneColumn = $(".one-column");
      var towColumn = $(".two-column");
      switch (layout) {
        case "0":
          oneColumn.css("display", "block");
          towColumn.css("display", "none");
          this.informer(type, layout);
          break;
        case "1":
          oneColumn.css("display", "none");
          towColumn.css("display", "block");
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

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.propertyDetail = data;

        if (me.StepOne.currentDocument == 0 && me.template.wordsnumber != undefined) {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        } else {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + data + '</div>');
        };


        if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) {
          main.find(".js-property-addressdisp").html(listingData.AddrDisplay);
        }

        el = main.find(".js-property-price");
          if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);

        me.companyLogo(me.agentData, ".js-header-logo", "white", "500");
        me.companyLogo(me.agentData, ".js-second-logo", "black", "500");

          //main.find($(".edit-text")).append('<div class="js-button-edit placeholder"><span class="text" title="Edit Text"><i class="icon-pencil"></i></span></div>');

        //add agent details
       me.addAgentData(agentData);
       // me.template.addAgentData(me, 0);
    },

 
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
      '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" width="1124" align="center" border="0" cellpadding="0" cellspacing="0">'+

                '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                    '<td valign="middle" style="padding: 20px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr style="font-size:14px;">'+
                              '<td align="left"  width="50%">'+
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                  '<tr>'+
                                  '<td class="js-property-address1" valign="middle" width="100%" align="left" style="font-size:28px;border:none;color:#FFFFFF;"></td>'+
                                  '</tr>'+
                                  '<tr>'+
                                  '<td class="js-property-address2" valign="middle" width="100%" align="left" style="font-size:28px;border:none;color:#FFFFFF;"></td>'+
                                 '</tr>'+
                                 '</table>'+
                              '</td>'+
                                '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;">'+
                                '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr class="js-images">'+
                    '<td valign="top">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                                '<td class="js-drop-zone js-big-image" height="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                    'Drop image here'+
                                '</td>'+
                            '</tr>'+
                            '<tr>'+
                                '<td valign="top">'+
                                    '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                        '<tr>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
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
                    '<td width="100%" style="vertical-align:top">'+
                      '<table class="js-theme-modifier" modifier-type="border" width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                        '<tr>'+ 
                          '<td class="js-property-addressdisp js-theme-modifier" valign="top" modifier-type="text" style="width:80%;  float: left; color: #002B5E; font-weight:500; font-size: 30px;padding: 10px 0 0 30px;" valign="right"></td>'+ 
                          '<td class="js-property-price js-theme-modifier" valign="top"  modifier-type="text" style="float: right; width: 20%; color: #002B5E;  font-weight:500; font-size: 30px;padding: 10px 30px 0 0;" valign="right" align="right"></td>'+
                        '</tr>'+
                      '</table>' +
                    '</td>'+ 
                '</tr>'+

                '<tr class="js-agent" height="0">'+
                    '<td class="two-column" height="335" width="100%" valign="top" style="padding:0 20px 20px; font-size:16px; color: #333;display:none">'+
                      '<table border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+
                          '<td valign="top" width="50%" style="padding:10px">'+
                              '<table border="0" cellpadding="0" cellspacing="0">'+
                                  
                                  '<tr>' +
                                    '<td>' +
                                      '<table class="js-agent-layout" border="0" cellpadding="0" cellspacing="0">' +
                                          '<tr>' +
                                              '<td class="js-agent-photo" width="80" height="102" style="padding:0 10px 0 0" valign="top"></td>' +
                                              '<td class="js-agent-details" valign="top" align="left">' +
                                                  '<table border="0" cellpadding="0" cellspacing="0">' +
                                                      '<tr>' +
                                                        '<td style="padding-top:5px; padding-left:3px; font-size:15px; color:#333;">' +
                                                          '<a style="color:#002B5E; font-weight:bold; text-decoration:none;" class="js-agent-name js-theme-modifier" modifier-type="text" target="_blank"></a></td>' +
                                                      '</tr>' +
                                                      '<tr>'+
                                                          '<td style="padding-top:5px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-email"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                          '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-phoneM"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                          '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-phoneO"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                        '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-description"></td>' +
                                                      '</tr>'+
                                                  '</table>'+
                                              '</td>'+
                                          '</tr>'+
                                      '</table>'+
                                    '</td>'+
                                  '</tr>'+
                              '</table>'+
                          '</td>' +                              
                          '<td valign="top" width="50%" style="padding:10px; font-size:16px; color: #333">'+
                            '<table border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                '<td valign="top" style="padding:0px">' +
                                  '<table class="js-text"  align="right" border="0" cellpadding="0" cellspacing="0">' +
                                    '<tr>'+
                                      '<td align="right" class="js-property-description" style="font-size:16px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: rgb(0, 43, 94);text-align:justify"></td>' +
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
                  '<td class="one-column" width="100%" >'+
                    '<table border="0" cellpadding="0" cellspacing="0">'+
                      '<tr>'+ 
                        '<td width="100%" height="130" class="js-theme-modifier" modifier-type="text" style="padding:10px 30px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: rgb(0, 43, 94);font-size: 16px;text-align:justify;"> <div class="js-property-description" style="vertical-align:middle;overflow:hidden;"></div></td>'+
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
                                                        '<table border="0" cellpadding="0" cellspacing="0">' +
                                                            '<tr>' +
                                                              '<td style="padding-top:5px; padding-left:3px; font-size:15px; color:#333;">' +
                                                                '<a style="color:#002B5E; font-weight:bold; text-decoration:none;" class="js-agent-name js-theme-modifier" modifier-type="text" target="_blank"></a></td>' +
                                                            '</tr>' +
                                                            '<tr>'+
                                                                '<td style="padding-top:5px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-email"></td>' +
                                                            '</tr>'+
                                                            '<tr>'+
                                                                '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-phoneM"></td>' +
                                                            '</tr>'+
                                                            '<tr>'+
                                                                '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-phoneO"></td>' +
                                                            '</tr>'+
                                                            '<tr>'+
                                                              '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-description"></td>' +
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
                    '<td class="js-footer" valign="top" style="padding: 20px 20px 25px; font-size:15px; text-align:center"></td>' +
                '</tr>'+
            '</table>'+
        '</td>'+ 
      '</tr>'+
    '</table>'
}