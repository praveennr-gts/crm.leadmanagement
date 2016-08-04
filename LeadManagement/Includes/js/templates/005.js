//height per page 1031px
var template = {
   "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "wordsnumber":95, 
   "imageasbackground": true,
   "multipleagents": true,         // for layouts with multiple agents (value: true or false)
   "pdfsettings": {
      "page-height" : "17.13in",
      "page-width" : "11.13in",
      "page-count" : 2
   },
  "hasLayoutsInComponentsFolder": false,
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
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"two agents"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent"}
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

        //add logo
        me.companyLogo(me.agentData, ".js-header-logo", "white", "400px");
        
        //add title
        
        el = main.find(".js-property-addressdisp");
        if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) el.text(listingData.AddrDisplay);

        el = main.find(".js-header-address");
        if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
       
        el = main.find(".js-property-price");
        if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);
       
      
      el = main.find(".js-property-url");
      if ( agentData.WebsiteURL != '' &&  agentData.WebsiteURL != null) el.text( agentData.WebsiteURL);

      //add property description
      if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
          var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
          me.flyerContent.propertyDetail = data;
          me.flyerContent.multipleEdits = [{ id: 0, data: data }, { id: 1, data: data }];
          main.find($(".js-property-description[data-id='0']")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber + 50) + '</div>');
          main.find($(".js-property-description[data-id='1']")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
      };
      

       if (agentData.IdWebsite == 533) {
           main.find($(".js-header-address")).css("color","#fff");
         }

      me.template.addAgentData(me, 0);
    },

   addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");

      //TODO: rdumitrescu review and refactor
      if (me.agentDataCustom.length > 1 && layout == 0){
        generateAgentData(main.find(".js-left-agent"), me.agentDataCustom[0]);
        generateAgentData(main.find(".js-right-agent"), me.agentDataCustom[1]);
        if ($(".js-activate-suboption[layout='0'][element='agent']").attr("active") != undefined){
          main.find(".js-right-agent").css("visibility", "visible").removeClass("js-hidden-empty");
        };
        $(".js-activate-suboption[element='agent']").parent().show();
        $(".js-not-available").remove();
      } else {
        var agentData = (me.agentDataCustom != '' && layout == 0) ? me.agentDataCustom[0] : me.agentData;
        generateAgentData(main.find($(".js-left-agent")), agentData);
        main.find(".js-right-agent").css("visibility", "hidden").addClass("js-hidden-empty");
        $(".js-activate-suboption[element='agent']").parent().hide();
        $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
      };

      function generateAgentData(mainEl, data){
        el = mainEl.find(".photo");
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 100).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
        el = mainEl.find(".js-agent-email");
        (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
        el = mainEl.find(".js-agent-phoneM");
        (data.AgentPhonePrimary != '' && data.AgentPhonePrimary != null) ? el.text(data.AgentPhonePrimary) : el.empty();
      };

   },
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" align="center" width="1335" border="0" cellpadding="0" cellspacing="0">'+
      '<tr>'+
        '<td valign="top">' +
          '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" active="true" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
                  '<tr>' +
                    '<td valign="top">' +
                         '<div class="rotate" style="width:100%; -moz-transform: rotate(180deg); -webkit-transform: rotate(180deg); -ms-transform: rotate(180deg);-o-transform: rotate(180deg); transform: rotate(180deg);">'+
                            
                             '<table align="center" border="0" cellpadding="0" cellspacing="0" width="1335">' +
                                '<tr>'+
                                    '<td align="center" class="" width="33.3%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 30px 10px 30px 30px;">'+
                                        '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                            '<tr>'+
                                                '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                            '</tr>'+
                                        '</table>'+
                                      '</td>'+
                                      '<td align="center" class="" width="33.3%" style="padding: 30px 10px 30px 10px;">'+
                                          '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                              '<tr>'+
                                                  '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                              '</tr>'+
                                          '</table>'+
                                      '</td>'+
                                      '<td align="center" class="" width="33.3%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 30px 30px 30px 10px">'+
                                          '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                              '<tr>'+
                                                  '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                              '</tr>'+
                                          '</table>'+
                                      '</td>'+
                                '</tr>'+
                              '</table>'+

                              '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr style="padding:10px 30px 5px;" >'+
                                  '<td width="50%" valign="top" style="padding:0 10px 20px 30px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                          '<tr>'+
                                              '<td class="js-big-image js-drop-zone" height="475" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                  'Drop image here'+
                                              '</td>'+
                                          '</tr>'+
                                          '<tr>'+
                                            '<td width="50%" valign="top" style="padding:5px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+   
                                              '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                                '<tr>'+
                                                  '<td width="50%" class="js-property-url" style="padding:1px 10px 2px 10px; color: #002B5F; font-weight:400; font-size: 24px;" valign="middle" align="left">'+
                                                  '</td>'+
                                                  '<td width="50%" class="js-property-price" style="padding:1px 10px 2px 10px; color: #002B5F; font-weight:400; font-size: 25px;" valign="middle" align="right">'+
                                                  '</td>'+
                                                '</tr>'+
                                              '</table>'+
                                            '</td>'+
                                          '</tr>'+  
                                      '</table>'+
                                  '</td>'+
                                  '<td width="50%" valign="top" style="padding:0 30px 20px 10px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #002B5F;font-size: 16px;text-align:justify;">'+
                                      '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                          '<tr>'+
                                             '<td class="js-property-description" data-id="0" style="color: #002B5F;text-align:justify; padding:0 0 20px;"></td>'+ 
                                          '</tr>'+

                                          '<tr>'+
                                            '<td width="100%" style="padding:20px;">' +
                                              '<table class="js-left-agent" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                                                  '<tr>' +
                                                      '<td style="padding:0 10px 0 0;" align="left" valign="middle">' +
                                                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                              '<tr>' +
                                                                  '<td class="photo" align="left" valign="middle" style=" border-style: solid; border-color: #002B5F;border-width: 3px;" height="130"></td>' +
                                                              '</tr>' +
                                                          '</table>' +
                                                      '</td>' +
                                                      '<td class="js-font" align="left" style="text-align:left;" valign="middle">' +
                                                          '<div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 17px; color:#002B5F;"></div>' +

                                                           '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 15px; color: #002B5F;display: none;"></div>' +

                                                          '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 15px; color: #002B5F;"></div>' +
                                                          '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:14px; color: #002B5F; word-break: break-word;"></div>' +
                                                      '</td>' +
                                                  '</tr>' +
                                              '</table>' +

                                               '<table class="js-right-agent" style="padding-left:20px;" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                                                  '<tr>' +                                      
                                                  '<td class="js-font" align="right" style="padding-right: 10px;text-align:right;" valign="middle" >' +
                                                          '<div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 17px; color:#002B5F;"></div>' +

                                                          '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 15px; color: #002B5F;display: none;"></div>' +
                                                          
                                                          '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 15px; color: #002B5F;"></div>' +
                                                          '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 14px; color: #002B5F; word-break: break-word;"></div>' +
                                                      '</td>' +
                                                      '<td style="padding:0 10px 10px 0 0;" align="left" valign="middle">' +
                                                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                              '<tr>' +
                                                                  '<td class="photo" align="left" valign="middle" style=" border-style: solid; border-color: #002B5F;border-width: 3px;" height="130"></td>' +
                                                              '</tr>' +
                                                          '</table>' +
                                                      '</td>' +
                                                  '</tr>' +
                                              '</table>' +
                                          '</td>' +


                                          '</tr>'+
                                       '</table>'+ 
                                  '</td>'+
                              '</tr>'+ 
                            '</table>'+

                             '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                                      '<td valign="middle" style="padding: 15px 30px 15px;">'+
                                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                              '<tr style="font-size:16px;">'+
                                                  '<td class="js-header-address" valign="middle" width="50%" align="left" style="border:none;color:#788CB0;">'+
                                                  '</td>'+
                                                  '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;">'+
                                                  '</td>'+
                                              '</tr>'+
                                          '</table>'+
                                      '</td>'+
                                  '</tr>'+
                              '</table>'+

                        '</div>'+                     
          '</table>' + 
          '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
                  '<tr>'+
                      '<td>'+
                          '<table bgcolor="#FFF" width="1335" align="center" border="0" cellpadding="0" cellspacing="0">'+

                              '<tr>'+
                                  '<td valign="top">'+
                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                          '<tr>'+
                                              '<td class="js-big-image js-drop-zone" height="893" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                  'Drop image here'+
                                              '</td>'+
                                          '</tr>'+
                                      '</table>'+
                                  '</td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                    '</tr>'+

                    '<tr>'+
                      '<td>'+
                          '<table bgcolor="#FFF" width="100%" align="center" border="0" cellpadding="0" cellspacing="0">'+

                               '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                                  '<td valign="middle" style="padding: 15px 30px 15px;">'+
                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                          '<tr style="font-size:16px;">'+
                                              '<td class="js-header-address" valign="middle" width="50%" align="left" style="border:none; color:#788CB0;"></td>'+
                                              '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;">'+
                                              '</td>'+
                                          '</tr>'+
                                      '</table>'+
                                  '</td>'+
                              '</tr>'+

                          '</table>'+
                      '</td>'+ 
                  '</tr>'+

               '</td>'+
            '</tr>'+
        '</table>'+

         '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" page-number="1" active="false" align="center" bgcolor="#FFF" width="100%" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr>' +
                   '<td valign="top">' +
                     
                      '<table border="0" cellpadding="0" cellspacing="0" width="1335" >' +
                         '<tr>' +
                           '<td valign="top" style="padding-bottom:1px;">' +
                               '<table border="0" cellpadding="0" cellspacing="0" width="100%" >' +
                                  '<tr style="border:0;background-color:#FFF">' +
                                    '<td style="border:0;margin: 5px 0;">' +
                                        '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFFFFF" style="background-color:#FFF">' +
                                            '<tr>' +
                                                '<td class="" width="50%" style="padding: 30px 15px 15px 30px;">' +
                                                     '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="470" width="100%">' +
                                                        '<tr>' +
                                                            '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                                            '</td>' +
                                                        '</tr>' +
                                                      '</table>' +
                                                '</td>' +
                                               '<td class="" width="50%" style="border:0; padding: 30px 30px 15px 15px;">' +
                                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="470" width="100%">' +
                                                        '<tr>' +
                                                             '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                                             '</td>' +
                                                        '</tr>' +
                                                    '</table>' +
                                                '</td>' +
                                            '</tr>' +
                                        '</table>' +
                                    '</td>' +
                                '</tr>' +

                                 '<tr style="border:0;background-color:#FFF">' +
                                    '<td style="border:0;margin: 5px 0;">' +
                                        '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFF" style="background-color:#FFF">' +
                                            '<tr>' +
                                                '<td class="" width="50%" style="padding: 15px 15px 30px 30px;">' +
                                                     '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="470" width="100%">' +
                                                        '<tr>' +
                                                            '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                                            '</td>' +
                                                        '</tr>' +
                                                     '</table>' +
                                                '</td>' +
                                                 '<td class="" width="50%" style="border:0;padding: 15px 30px 30px 15px;">' +
                                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="470" width="100%">' +
                                                        '<tr>' +
                                                            '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                                        '</tr>' +
                                                 '</table>' +
                                                '</td>' +
                                            '</tr>' +
                                        '</table>' +
                                    '</td>' +
                                '</tr>' +                       
                        '</table>' +
                  '</td>' +
              '</tr>' +  
            '</td>'+ 
          '</tr>'+
        '</table>'+
      '</td>'+ 
    '</tr>'+
        '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" active="false" align="center" bgcolor="#FFF" width="100%" border="0" cellpadding="0" cellspacing="0">' +
          '<tr>'+ 
            '<td valign="top">'+
              '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+ 
                '<tr>'+ 
                  '<td valign="top"  width="100%"  style="padding: 20px 0 11px; vertical-align:top;">'+
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                      '<tr>'+ 
                        '<td class="js-property-addressdisp "style="padding:10px 30px; color: #002B5E; font-weight:bold; font-size: 30px;" valign="middle" align="center"></td>'+ 
                      '</tr>'+
                      '<tr >'+ 
                        '<td valign="middle" height="150" style="padding:10px 30px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #002B5F;font-size: 20px;text-align:justify;">'+
                          '<div valign="middle" class="js-property-description" data-id="1" style="min-height:150px;vertical-align:middle;margin:0;"></div>'+
                        '</td>'+ 
                      '</tr>' + 
                    '</table>' +
                  '</td>'+ 
                '</tr>' + 
              '</table>' +
            '</td>' +
          '</tr>' + 
          '<tr>'+ 
                '<td valign="top" style="padding: 0 30px 30px 30px">'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+ 
                    '<tr>' + 
                      '<td class="js-big-image js-drop-zone" width="100%" height="740" bgcolor="#DDD" align="center" style="vertical-align:middle;color:#FFFFFF; font-size:12px;">'+
                      'Drop image here'+
                      '</td>'+  
                    '</tr>'+
                  '</table>' +
                '</td>' +
           '</tr>' + 
        '</table>' +
        '</table>' +
        '<td>' +
        '</tr>' + 
'</table>'
}