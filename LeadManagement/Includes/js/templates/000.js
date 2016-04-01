// Property Flyer
var template = {
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,         // for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "wordsnumber":90,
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
     }
  ],
    changeTextLayout : function(layout, documentType) {
      var oneColumn = $(".one-column");
      var towColumn = $(".two-column");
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
    /*addData: function(generateBrochure, data) {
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
       me.template.addAgentData(me, 0);
    },*/
/*
    addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");
      var leftEl = main.find(".js-left-agent");
      var rightEl = main.find(".js-right-agent");
      var el = $(".js-activate-suboption[element='agent']");

      if (me.agentDataCustom.length > 1 && layout == 0){
        generateAgentData(leftEl, me.agentDataCustom[0]);
        generateAgentData(rightEl, me.agentDataCustom[1]);

        if ($(".js-activate-suboption[layout='0'][element='agent']").attr("active") != undefined){
          rightEl.css("visibility", "visible").removeClass("js-hidden-empty");
        };
        el.parent().show();
        $(".js-not-available").remove();
      } else {
        var agentData = (me.agentDataCustom != '' && layout == 0) ? me.agentDataCustom[0] : me.agentData;
        generateAgentData(leftEl, agentData);
        rightEl.css("visibility", "hidden").addClass("js-hidden-empty");
        el.parent().hide();
        $(el[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
      };

      function generateAgentData(mainEl, data){
        var el = mainEl.find(".photo");
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 80).html("<img src='" + me.generateImage(80, 102, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        var x = ['.js-agent-name', '.js-agent-title', '.js-agent-email', '.js-agent-phoneM'];
        var y = [data.AgentName, data.AgentTitle, data.AgentEmail, data.AgentPhonePrimary];
        for (i=0; i<x.length; i++){
          var el = mainEl.find(x[i]);
          (y[i] != '' && y[i] != null) ? el.text(y[i]) : el.empty();
        }
      };
    },*/
    addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");
      console.log(me.agentDataCustom.length);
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
      '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" width="1124" height="1449" align="center" border="0" cellpadding="0" cellspacing="0">'+
              '<tr><td>' +
                  '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" align="center" bgcolor="#FFF" width="1124" border="0" cellpadding="0" cellspacing="0">' + 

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
                        '<td width="100%" style="vertical-align:top; padding:0 30px;">'+
                          '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                            '<tr>'+ 
                              '<td class="js-property-addressdisp" valign="top" style="width:70%;  float: left; color: #002B5E; font-weight:500; font-size: 30px;padding: 10px 0 0 0;" valign="right"></td>'+ 
                              '<td class="js-property-price" valign="top" style="float: right; width: 30%; color: #002B5E;  font-weight:500; font-size: 30px;padding: 10px 0 0 0;" valign="right" align="right"></td>'+
                            '</tr>'+
                          '</table>' +
                        '</td>'+ 
                    '</tr>'+

                    '<tr class="js-agent" height="0">'+
                        '<td class="two-column" height="309" width="100%" valign="top" style="padding:0 20px 20px; font-size:16px; color: #333;display:none">'+
                          '<table border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                              '<td valign="top" width="50%" style="padding:10px">'+
                                  '<table border="0" cellpadding="0" cellspacing="0">'+
                                      '<tr>' +
                                        '<td>' +
                                          '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                                            '<tr>' +
                                            // Left agent
                                              '<td class="js-left-agent" width="50%" style="padding-left:10px">' +
                                                '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                                  '<tr>' +
                                                    '<td align="left" class="photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                                                    '<td class="left" align="left" valign="top" width="auto" style="padding-left:6px">' +
                                                        '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                        '<div  class="js-agent-title js-hidden-empty"  style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></div>'+
                                                        
                                                        '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                        '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                        '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                    '</td>' +
                                                  '</tr>' +
                                                '</table>' + 
                                              '</td>' + 
                                            // Right Agent
                                              '<td class="js-right-agent" width="50%" style="text-align:right; padding-right:10px" width="290">'+
                                                '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                                  '<tr>' +
                                                    '<td align="right" valign="top" width="auto" style="padding-right:6px">' +
                                                        '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                         '<div  class="js-agent-title js-hidden-empty"  style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></div>'+
                                                        '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                        '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                        '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                    '</td>' +
                                                    '<td align="right" class="photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                                                  '</tr>' +
                                                '</table>' + 
                                              '</td>' +
                                            '</tr>' +
                                          '</table>' +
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
                            '<td width="100%" height="130" style="padding:10px 30px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: rgb(0, 43, 94);font-size: 16px;text-align:justify;"> <div class="js-property-description" style="vertical-align:middle;overflow:hidden;"></div></td>'+
                          '</tr>' + 
                          '<tr>'+
                            '<td valign="top" height="179" style="padding:10px 30px;">'+
                              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                                '<tr>' +
                                  '<td class="js-left-agent" width="50%" style="padding-left:10px;">' +
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                      '<td valign="top">' +
                                      '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                        '<td align="left" class="photo" valign="top" width="80" height="102" style="padding-right:10px;position:absolute;"></td>' +
                                        '</tr>' +
                                        '</table>' +
                                        '</td>' +
                                        '<td>' +
                                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                        '<tr>' +
                                        '<td class="left" align="left" valign="top" width="auto" style="padding-left:105px">' +
                                          '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                           '<div class="js-agent-title js-hidden-empty" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                        '</tr>' +
                                        '</table>' +
                                        '</td>' +
                                      '</tr>' +
                                    '</table>' + 
                                  '</td>' + 
                                  '<td class="js-right-agent" width="50%" style="text-align:right; padding-right:125px" width="290">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                        '<td align="right" valign="top" width="auto" style="padding-right:6px">' +
                                          '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                           '<div class="js-agent-title js-hidden-empty" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                        '<td align="right" class="photo" valign="top" width="80" height="102" style="padding-right:40px;position:absolute"></td>' +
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

                    '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background" style="color:#FFFFFF; height: 65px;">'+
                        '<td class="js-footer" valign="top" style="padding: 20px 20px 25px; font-size:15px; text-align:center"></td>' +
                    '</tr>'+
                    '</table>'+
                  '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="1" align="center" bgcolor="#FFF" width="100%" height="1449" border="0" cellpadding="0" cellspacing="0">' + 
                    '<tr>'+
                      '<td align="center" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                          '<table border="0" cellpadding="0" cellspacing="0" height="1449" width="1124">'+
                              '<tr>'+
                                  '<td valign="middle" class="js-big-image js-drop-zone js-floor-plan" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                              '</tr>'+
                          '</table>'+
                        '</td>'+
                     '</tr>' +
                  '</table>' + 
              '</td></tr>' +
            '</table>'+
        '</td>'+ 
      '</tr>'+
    '</table>'
}