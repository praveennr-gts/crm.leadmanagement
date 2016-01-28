var template = {
   "documenttype":"flyer",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
   "imageasbackground": true,
   "multipleagents": false,
   "newtypemenu": true,
   "pdfsettings": {
      "page-height" : "5.63in",
      "page-width" : "8.63in",
      "page-count" : 2
   },
   "wordsnumber": 150, 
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
                 { "id":0, "active":true , "class":"js-agent-change", "type":"agent", "name":"listing agent 1"},
                 { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"listing agent 2"},
                 { "id":2, "active":false, "class":"js-agent-change", "type":"agent", "name":"current agent"}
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
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;

        me.addAgentData(agentData);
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

        me.companyLogo(me.agentData, ".js-header-logo", "white");
        me.companyLogo(me.agentData, ".js-second-logo", "black");

         if (agentData.IdWebsite == 525) {
           main.find($(".js-header-address")).css("color","#000");
         }

        //compare and check the agent to make the logged user 
        //add it last in the adddata
        me.checkAgentData(me.template.multipleagents);
        
        
   },

   generateTemplateContent : function(me){
        var mainTable = $(".js-main-table:visible");
        var flyer = false;

        mainTable.after('<div class="js-final-template js-remove-main final-template">' + mainTable.parent().clone().html() + '</div>');
        var source = $(".js-final-template");

        //custom image handling for image flyer
        if (source.find($(".js-agent-photo")).html() == ''){
            source.find($(".js-agent-photo")).remove();
        };

        if (me.StepOne.selectedDocumentType == "0") {
            //default width for email template is 640
            var mainImageWidth = 640,
                mainImageHeight = 400;

            source.find($(".js-multiple-page")).attr({"width": mainImageWidth,
                                                      "height": "auto" });
            var url = me.generateImage(mainImageWidth, mainImageHeight, source.find($(".js-big-image > div")).attr("originalImage"), false);
            source.find($(".js-big-image"))
            .empty()
            .append('<img class="js-dropped-image" width="' + mainImageWidth + '" height="' + mainImageHeight + '" src="' + url + '"></img>')
            .attr("height", mainImageHeight);

            this.handleLogo(source.find($(".js-header-logo img")));
            this.handleLogo(source.find($(".js-second-logo img")));
        };

        me.resizeAgentImage();
        me.templateContent = source.html();
   },

   handleLogo : function(el){
        var logoMaxWidth = 280;
        //change svg to png, compatibility reasons
        if (el.attr("src")) {
            el.attr("src", el.attr("src").substr(0, el.attr("src").lastIndexOf(".")) + ".png");
        }
        //process logo
        if (el.width() > logoMaxWidth) {
            var newHeight = (el.height() / el.width()) * logoMaxWidth;
            el.attr("height", Math.floor(newHeight));
        };
   },
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" width="1124" border="0" cellpadding="0" cellspacing="0">'+
      '<tr>'+
        '<td>' +
        '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
          '<tr>' +
          '<td valign="top">' +
            '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
            '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E"> <td valign="middle" style="padding: 20px;"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="font-size:15px; height:100px"> <td class="js-header-address" valign="middle" width="50%" align="left" style="border:none;color:#FFFFFF;"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="border:none;color:#FFF"> <td>Recently Sold Over Asking With Multiple Offers</td></tr><tr style="border:none;color:#FFF"> <td>185 Via Lerida, Greenbrae</td></tr></table> </td><td class="js-header-logo" valign="middle" width="50%" align="right" style="border:none;color:#FFFFFF;"></td></tr></table> </td></tr>' + 
            '<tr>'+
              '<td class="js-drop-zone js-big-image" valign="middle" height="593" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' + 
            '</tr>' +
            '</table>' +
          '</td>' +
          '</tr>' +
        '</table>' +
        '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="1" active="false" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
          '<tr>' +
          '<td valign="top">' +
            '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
              '<tr><td><table width="100%" border="0" cellspacing="0" cellpadding="0"> <tr> <td width="50%" style="padding: 20px 0; vertical-align:top"> <table  width="100%" border="0" cellspacing="0" cellpadding="0" style="border-right: 1px dashed #002B5E">' + 
              '<tr> <td class="js-property-price" style="padding:10px 20px; color: #002B5E; font-size: 16px;"></td></tr>'+
              '<tr> <td  style="padding:10px 20px; color: #002B5E; font-size: 16px;"> <div class="js-property-description"></div><br><a class="js-property-details" modifier-type="text" style="color: #002B5E; text-decoration:none;" href=""></a></td></tr>' + 
              '<tr> <td style="padding:10px 20px; color: #002B5E; font-size: 16px;"> <table width="100%" border="0" cellspacing="0" cellpadding="0">' +
                '<tr> <td class="js-agent-photo"></td></tr>' +
                '<tr> <td class="js-agent-name" style="color: #002B5E; font-size: 16px; padding-top:5px;"></td></tr>' + 
               
                 '<tr>'+
                    '<td class="js-agent-title js-hidden-empty" style="color:#002B5E; font-size: 16px; display: none;"></td>' +
                '</tr>'+

                '<tr> <td class="js-agent-phoneM" style="color: #002B5E; font-size: 16px;"></td></tr>' + 
                '<tr> <td class="js-agent-phoneO" style="color: #002B5E; font-size: 16px;"></td></tr>' + 
                '<tr> <td class="js-agent-email" style="color: #002B5E; font-size: 16px;"></td></tr>' +
                '</table> </td></tr></table> </td>' + 
                '<td width="50%" style="padding: 20px 0; vertical-align:top">' + 
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0"> <tr> <td class="js-second-logo js-theme-modifier" modifier-type="text" style="padding:10px 0 10px 20px; color: #002B5E"></td></tr></table> </td></tr></table> </td></tr>' +
            '</table>' +
          '</td>' +
          '</tr>' +
        '</table>' + 
        '</td>' +
        '</tr>' + 
        '</table>' +
        '</td>' +
        '</tr>' +
   '</table>'
}