var template = {
   "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": true,
   "multipleagents": false, 
   "wordsnumber": 120,         // for layouts with multiple agents (value: true or false)
   "pdfsettings": {
      "page-height" : "5.63in",
      "page-width" : "8.63in",
      "page-count" : 2
   },
    "wordsnumber": 235, 
   sections:[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo right"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo left"}
              ]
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
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"wide", "wordsnumber":120},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"narrow", "wordsnumber":75}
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
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"Two Agents"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"One Agent"}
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
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"footer", "name":"centered"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"footer", "name":"left aligned"}
              ]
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
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;

         el = main.find(".js-property-address1");
    el.text(listingData.Address+ ', ' +listingData.AddrCity);

        //me.addAgentData(agentData);
        me.addCustomDetails(listingData);

        main.find($(".js-property-details")).text("Visit " + listingData.SeoURL);

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.propertyDetail = data;

        if (me.StepOne.currentDocument == 0 && me.template.wordsnumber != undefined) {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + 
                                                                me.limitWords(data, me.template.wordsnumber) + 
                                                          '</div>');
        } else {
            main.find($(".js-property-description")).html(data);
        };

         el = main.find(".js-header-title");
        (agentData.AgentTitle != '' && agentData.AgentTitle != null) ? el.text(agentData.AgentTitle) : el.empty();

      el = main.find(".js-AgentAddressHTML");
        (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null) ? el.html(agentData.AgentAddressHTML) : el.empty();

      el = main.find(".js-property-addressdisp");
         if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) el.text(listingData.AddrDisplay);

          el = main.find(".js-property-addresscity");
         if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);

       el = main.find(".js-header-address");
          if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
        
        el = main.find(".js-mlsid");
        if (listingData.IdMLS != '' && listingData.IdMLS != null && listingData.IdMLS !=0  && listingData.IdMLS !='0') el.text("MLS " + listingData.IdMLS);


         el = main.find(".js-listingid");
        if (listingData.Price != '' && listingData.Price != null && listingData.Price != 0 ) el.text("Listed at " +listingData.Price+" FS");

      el = main.find(".js-property-city");
        if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);
      el = main.find(".js-property-bath");
        if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.text(listingData.BathsCombined + ' Bath ');
      el = main.find(".js-property-bed");
        if (listingData.Bedroom != '' && listingData.Bedroom != null) el.text(listingData.Bedroom + ' Bedroom ');

         el = main.find(".js-property-interiorarea");
        if (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null) el.text(listingData.SqFeetInteriorDisplay);
        else
          el.text(0);
        
        el = main.find(".js-agent-title");
        (data.AgentTitle != '' && data.AgentTitle != null) ? el.text(data.AgentTitle) : el.empty();

    var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".js-agent-website");
        el.empty();
        (data.WebsiteURL != '' && el != undefined && data.WebsiteURL != null)? el.append(data.WebsiteURL).attr("href", 'http://' + data.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

         el = main.find(".js-website");
        el.empty();
        (agentData.AgentUrl != '' && el != undefined && agentData.AgentUrl != null)? el.append(agentData.AgentUrl).attr("href", agentData.AgentUrl): el.remove();

        el = main.find(".js-property-url");
        el.append('<div data-id="5" edit-align="left" class="js-new-edit " style=" margin: 10px 0 0 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; float:left;">'+parser.hostname+'</div>');

        me.companyLogo(me.agentData, ".js-header-logo", "white","180");
        me.companyLogo(me.agentData, ".js-second-logo", "black","200");

        // $('.js-header-logo img').attr('width','180');
        $('.js-header-logo img').css('margin','0 10px');
        me.template.addAgentData(me, 0)
   },
    textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '';

        content = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");

        var html = '' +
            '<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
                '<div class="wrap-btn">' +
                    '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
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
          el.empty().html(content + me.editTextButton);
          $(".js-edit-box").remove();
        });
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
        console.log(agentData);
        generateAgentData(main.find($(".js-left-agent")), agentData);
        main.find(".js-right-agent").css("visibility", "hidden").addClass("js-hidden-empty");
        $(".js-activate-suboption[element='agent']").parent().hide();
        $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
      };

      function generateAgentData(mainEl, data){
        el = mainEl.find(".photo");
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-photo");
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
        el = mainEl.find(".js-agent-email");
        (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
        el = mainEl.find(".js-agent-phoneM");
        (data.AgentPhonePrimary != '' && data.AgentPhonePrimary != null) ? el.text(data.AgentPhonePrimary) : el.empty();

      };
      
   },
   changeAgentLayout : function (layout, documentType) {
      var photo = $(".js-agent-photo:visible");
      var details = $(".js-agent-details:visible");
      var right = $(".js-right-agent");
      var left = $(".js-left-agent");

      switch (layout) {
          case "0":
              photo.before(details);
              right.css("visibility", "visible").removeClass("js-hidden-empty");
              break;
          case "1":
              details.before(photo);
              right.css("visibility", "hidden").addClass("js-hidden-empty");
              break;
      }
    },

   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
      '<tr>'+
        '<td>' +
            ' <table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" width="1124" height="733" align="center" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A">'+
            ' <tbody>'+  
              ' <tr height="549">'+
                '<td valign="top">' +
                    '<table style="border:none;" bgcolor="#FFF" width="100%" align="center" cellpadding="0" cellspacing="0">'+
                    '<tr>'+
                      '<td valign="top">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0" width="1124">'+
                          '<tr>'+
                            '<td class="js-big-image js-drop-zone" height="569" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                              'Drop image here'+
                            '</td>'+
                          '</tr>'+
                        '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              ' <tr>'+
              ' <td width="40%">'+
              ' <table style="border:none;background-color:#00295C" cellspacing="0" cellpadding="0" width="100%">'+
              ' <tr>'+
                ' <td height="159" style="background-color:#00295C">'+
                '<table style="border:none;" class="js-left-agent" cellspacing="0" cellspacing="0" width="100%">' +
                '<tr>' +
                    '<td class="js-edit-text edit-text" position="custom" type="custom" align="left" style="text-align:left;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; padding-left:30px; font-size: 38px; color:#ffffff; border:none;" valign="top">' +
                        '<div class="js-agent-name"></div>' +
                       '</td>' + 
                       '</tr>' + 
                '<tr>'+ 
                    '<td class="js-edit-text edit-text" position="custom" type="custom"  style="color: #ffffff; font-weight:500; font-size: 28px; border:none; padding-left:30px" align="left"><div class="js-property-address1"></div>'+ 
                    '</td>'+ 
                   '</tr>'+      
                  '</table>' +
                  '</td>'+
                    ' <td width="20%">'+
                  ' <table style="border:none;" cellspacing="0" cellpadding="0" width="100%">'+
                   ' <tr>'+            
                    ' <td width="100%" valign="bottom" align="middle" style="opacity:0.6">'+
                    ' <p style="margin-top:-140px;"><img src="https://s3.amazonaws.com/gtsmedia/[60f12ce0-6c46-4ad6-b9ae-7c1a714b4df2]JUST-SOLD.png" title="JUST-SOLD.png" width="210px" /> </p>'+
                     '</td>'+
                      '</tr>'+
                      '</table>'+
                      '</td>'+
                      '<td valign="middle" style="padding-right:50px" width="40%">'+
                      '<table cellspacing="0" cellpadding="0" width="100%">'+
                      '<tr>'+
                    ' <td align="right">'+
                   '  <img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/GroupOne_Logo.png" width="300px" />'+
                ' </td>'+
              ' </tr>'+
                  ' </table>'+
                  ' </td>'+
                    ' </tr>'+
                     '  </table>'+
                ' </td>'+
              ' </tr>'+
            '</tbody>'+
           '</table>'+

          ' <table class="js-multiple-page multiple-page" page-number="1" active="false" width="100%" height="733" align="center" style="background-color:#FFF; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A">'+
              ' <tbody>'+
              ' <tr>'+
                '<td valign="top">' +
          '<table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">' +
                              '<tr>' +
                '<td valign="top" width="100%" style="padding-top:20px">' +
                  '<table align="left" width="100%" border="0" cellpadding="0" cellspacing="0" >' +
                      '<tr>' +
                          '<td class="js-left-agent" align="left" style="padding-left:20px">' +
                              '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                  '<tr>' +
                                      '<td valign="top" class="js-agent-photo" align="left"></td>' +
                         ' <td valign="top" style="padding-left:10px">' +
                         '<img src="https://s3.amazonaws.com/gtsmedia/[b4b3d6f1-5f0f-411b-a57f-73c8b415983e]logop.jpg" title="logop.jpg" width="120px" />'+
                            '<p class="js-AgentAddressHTML" style="margin-left:5px;margin-top:10px;color:#57585A;font-size:16px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></p>'+
                          '</td>' +
                          '</tr>' +
                          '</table>' +
                          '</td>' +
                      '</tr>' +
                  '</table>' +
                      ' </tbody>'+
                 ' </table>'+
                ' <tr>'+
                ' <td height="195" style="padding-left:20px;padding-top:20px">'+
                ' <table width="100%" border="0" cellspacing="0" cellpadding="0" >'+
                  ' <tbody>'+
                    ' <tr>'+           
                       ' <td width="80%" style="padding-left:10px; color:#57585A; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;font-size:28px;color:#00295C;text-decoration:underline"><p>JUST SOLD</p></td>'+
                       ' </tr>'+
                            ' <tr>'+
                        ' <td class="js-edit-text edit-text" type="custom" valign="top" align="left" style="line-height: 2em;color:#3E3E3F;font-size:20px; padding-left:20px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">&#9632; I would love to help you sell too <br> &#9632; No-obligation market analysis<br/> &#9632; Professional prep &amp; staging <br/> &#9632; Professional listing photos <br/> &#9632; Local Realtor for over a decade'+
                            // ' <ul style="list-style-type:square;">'+
                            //  ' <li style="margin-top:5px">I would love to help you sell too</li>'+
                            //      ' <li style="margin-bottom:5px">No-obligation market analysis</li>'+
                            //      ' <li style="margin-bottom:5px"> Professional prep &amp; staging</li>'+
                            //      ' <li style="margin-bottom:5px"> Professional listing photos</li>'+
                            //     '  <li>Local Realtor for over a decade</li>'+
                            //   ' </ul>'+
                              // ' </p>'+
                        ' </td>'+
                      ' </tr>'+
                    ' </tbody>'+
                  ' </table>'+
                ' </td>'+
              ' </tr>'+
                 '<tr>' +
                    '<td valign="top" style="padding-top:40px;padding-left:20px">'+
                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                          '<tr>' +
                            '<td valign="top" class="js-left-agent" width="50%" style="padding-left:10px;">' +
                              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                '<tr>' +
                                  '<td class="left" align="left" valign="top" width="auto>' +
                                  '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                  '<tr>' +
                                  '<td class="js-edit-text edit-text" type="custom" class="js-font" style="font-weight:bold; font-size: 24px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#002B5E;padding-bottom:10px;">' +
                                    '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 24px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;><span>&#160;</span></div>' +
                                    '</td>' +
                                    '</tr>' +
                                    '<tr>' +
                                   '<td class="js-edit-text edit-text" type="custom" class="js-font" style="color: #333; font-size: 17px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">' +
                                     '<div class="js-agent-title" style="color: #333; font-size: 17px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-bottom:5px"><span>&#160;</span></div>' +
                                      '</td>' +
                                    '</tr>' +

                                    '<tr>' +
                                     '<td class="js-edit-text edit-text" type="custom" class="js-font" style="color: #333; font-size: 17px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-bottom:10px">' +
                                    '<div style="color: #333; font-size: 17px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">phone <span class="js-agent-phoneM"></span></div>' +
                                     '</td>' +
                                    '</tr>' +
                                    
                                     '<tr>' +
                                     '<td class="js-edit-text edit-text" type="custom" class="js-font" style="color: #333; font-size: 17px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">' +
                                     '<table>' +
                                     '<tr>' +
                                     '<td>' +
                                    '<div style="color: #333; font-size: 17px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">email </div>' +
                                    '</td>' +
                                    '<td>' +
                                    '<div class="js-agent-email"></div>' +
                                    '</td>' +
                                    '</tr>' +
                                    '</table>' +
                                     '</td>' +
                                    '</tr>' +

                                     '<tr>' +
                                     '<td class="js-edit-text edit-text" type="custom" class="js-font" style="color: #333; font-size: 17px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">' +
                                     '<table style="margin-top:10px">' +
                                    ' <tr>' +
                                     '<td>' +
                                    '<div style="color: #333; font-size: 17px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">Web <span class="js-website"></span></div>' +
                                    '</td>' +
                                    '</tr>' +
                                    '</table>' +
                                  '</td>' +
                                  '</tr>' +
                                  '</table>' +
                                  '</td>' +
                                '</tr>' +
                              '</table>' + 
                            '</td>' + 
                '</tr>'+
                ' <tr>'+
                  '<td style="padding-left: 17px;">'+
                    '<table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">' +
                  '<tr>' +
                  '<td valign="top" width="100%">' +
                    '<table align="left" border="0" cellpadding="0" cellspacing="0" >' +
                        '<tr>' +
                            '<td align="left">' +
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                    '<tr>' +
                                    '<td valign="top"><img src="https://s3.amazonaws.com/gtsmedia/[5861391d-c2d0-40da-8132-2a5cefbf0502]132.jpg" title="132.jpg" width="30px" /></td>' +
                                        '<td valign="top" align="left" style="font-size:16px;padding-left:10px">If your property is listed with a real estate broker, please disregard. It is not our intention to solicit the offerings of other real estate brokers. We are happy to work with them and fully cooperate. Each office is independently owned and operated.</td>' +
                                    '</tr>' +
                                '</table>' +
                            '</td>' +
                        '</tr>' +
                    '</table>' +
                '</td>' +
                '</tr>'+
              ' </table>' +
              '</td>'+
            ' </tr>'+ 
           ' </table>'+
      ' </td>'+ 
    ' </tr>'+
  '</table>' +
      
    '</td>' +
   '</tr>' +
  '</table>'
}