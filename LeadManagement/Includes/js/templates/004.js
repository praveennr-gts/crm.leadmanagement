//Show Sheet
var template = {
   "documenttype":"flyer",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
   "imageasbackground": true,
   "multipleagents": false,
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
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"all"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"listing price only"}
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
      var price = $(".js-property-price");
      var tax = $(".js-property-taxes");
      var commonCharges = $(".js-property-commonCharges");
      var type = "text";

      switch (layout) {
        case "0":
          tax.css("display", "block");
          price.css("width", "33.33%");
          commonCharges.css("display", "block");
          this.informer(type, layout);
          break;
        case "1":
          tax.css("display", "none");
          price.css("width", "100%");
          commonCharges.css("display", "none");
          this.informer(type, layout);
          break;
        }
      },
    addData : function (generateBrochure, data) {
      var listingData = generateBrochure.listingData;
      var agentData = (data != undefined) ? data : generateBrochure.agentData;
      var main = $(".js-main-table:visible");
      var el = undefined;
      var me = generateBrochure;

      me.addAgentData(agentData);
      me.addCustomDetails(listingData);

      main.find($(".js-property-details")).text("Visit " + listingData.SeoURL);

      el = main.find(".js-property-address");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
   
      el = main.find(".js-property-addressTitle");
       (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay): el.remove();  
      //listingData.AddrCountry+' '+
      el = main.find(".js-property-addresszip");
         var AddrCity = "",AddrStateAbbr="";
        if(listingData.AddrZip != '' && listingData.AddrZip != null){
          if(listingData.AddrCity != '' && listingData.AddrCity != null)
            AddrCity = listingData.AddrCity ;
          if(listingData.AddrStateAbbr != '' && listingData.AddrStateAbbr != null)
            AddrStateAbbr = listingData.AddrStateAbbr ;
           el.text( AddrCity +","+AddrStateAbbr+", "+listingData.AddrZip);
        }

      el = main.find(".js-property-neighborhood");
         (listingData.Neighborhood != '' && listingData.Neighborhood != null) ? el.text(listingData.Neighborhood) : el.remove();

      el = main.find(".js-property-price");
       (listingData.Price != '' && listingData.Price != null) ? el.text('Price : ' + listingData.Price) : el.remove();

      el = main.find(".js-property-taxes");
       (listingData.RealEstateTaxAnnual != '' && listingData.RealEstateTaxAnnual != null) ? el.text('Taxes : ' + listingData.RealEstateTaxAnnual) : el.remove();

      el = main.find(".js-property-commonCharges");
       (listingData.MonthlyCCMaintainence != '' && listingData.MonthlyCCMaintainence != null) ? el.text('Common Charges : ' + listingData.MonthlyCCMaintainence) : el.remove();

        //add property description
        // var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
        //     me.flyerContent.propertyDetail = data;

        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
            me.flyerContent.propertyDetail = data;
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        };

        /*if (me.StepOne.currentDocument == 0 && me.template.wordsnumber != undefined) {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        } else {*/
            // main.find($(".js-property-description")).html(data);
        //};   
  
       var divheight = $(".js-property-description").height(); 
       var lineheight = $(".js-property-description").css('line-height').replace("px","");
      // alert(Math.round(divheight/parseInt(lineheight)));
      if(Math.round(divheight/parseInt(lineheight)) > 9) {
        var desctextarr = $(".js-property-description").html().split('<br>');
        var desctext = "";
        for (var i = 0; i <= 9; i++)
        {
          desctext = desctext+" "+desctextarr[i];
        }
        main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">'+desctext+'</div>');
      } else {
          main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">'+data+'</div>');
        }

        if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) {
          main.find(".js-property-addressdisp").html('<div class="js-edit-text edit-text" position="custom" type="custom">' + listingData.AddrDisplay + '</div>');
        }

       me.companyLogo(me.agentData, ".js-header-logo", "black");
      // companyLogo(me.agentData, ".js-second-logo", "black");

         main.find($(".js-header-logo img").attr("height", "120px"));
       // main.find($(".js-second-logo img").attr("height", "120px"));
   },
   changeThemeLayout: function (layout,me) {
       
        var main = $(".js-main-table:visible");
        var backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']"),
            blue      = '#002B5E',
            burgundy  = '#791029',
            wineberry = '#4F1E42';

        switch (layout) {
            //marine blue
            case "0":
                backgroundModifier.attr("bgcolor", blue).css("background-color", blue);
                textModifier.css("color", blue);
                borderModifier.css("border-color", blue);
               me.companyLogo(me.agentData, ".js-header-logo", "white"); 
                main.find($(".js-header-logo img").attr("height", "120px"));
                break;
            //burgundy
            case "1":
                backgroundModifier.attr("bgcolor", burgundy).css("background-color", burgundy);
                textModifier.css("color", burgundy);
                borderModifier.css("border-color", burgundy);
                me.companyLogo(me.agentData, ".js-header-logo", "white"); 
                 main.find($(".js-header-logo img").attr("height", "120px"));
                break;
            //wine berry
            case "2":
                backgroundModifier.attr("bgcolor", wineberry).css("background-color", wineberry);
                textModifier.css("color", wineberry);
                borderModifier.css("border-color", wineberry);
                me.companyLogo(me.agentData, ".js-header-logo", "white"); 
                 main.find($(".js-header-logo img").attr("height", "120px"));
                break;

        }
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
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
        '<tr>'+
          '<td>' +
            '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" page-number="0" active="true" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
                  '<tr>' +
                    '<td valign="top">' +
                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                           '<tr class="js-theme-modifier" modifier-type="background"> <td valign="middle" style="padding: 20px;"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:15px;"> <td class="js-header-logo" valign="middle" width="100%" align="center" style="border:none;"></td></tr>'+
                         '</table>' + 
                      '</td>' + 
                    '</tr>' + 
               '</table>' +
               '<table align="right" border="0" cellpadding="0" cellspacing="0" width="1124">' +
                   '<tr>'+
                      '<td align="right" class="js-big-image" width="48%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 4px 2px 0 10%;">'+
                          '<table align="right"  border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="410" width="100%">'+
                              '<tr>'+
                                  '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;">Drop image here</td>'+
                             '</tr>'+
                          '</table>'+
                        '</td>'+
                        '<td align="left" class="js-big-image" width="48%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 4px 10% 0 2px;">'+
                            '<table align="left" border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="410" width="100%">'+
                                '<tr>'+
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;">Drop image here</td>'+
                                '</tr>'+
                            '</table>'+
                        '</td>'+     
                      '</tr>' +
                  '</table>' +
                 '<table valign="middle" align="center" border="0" cellpadding="0" cellspacing="0" width="100%" style="padding:0;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #142EA2; font-size: 28px;">' +
                   '<tr>'+
                     '<td><div width="100%" class="js-property-addressTitle" modifier-type="text" style="padding:0; color: #000000; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 33px;line-height:35px; font-weight:400;" valign="middle" align="center"></div>'+
                     '<div width="100%" class="js-property-address" modifier-type="text" style="padding-top: 3px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #002B5E; font-size: 24px;line-height:25px;" valign="middle" align="center"></div>'+
                     '<div width="100%" class="js-property-addresszip" modifier-type="text" style="padding-top: 3px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #002B5E; font-size: 22px;line-height:23px;" valign="middle" align="center"></div></td>'+
                   '</tr>' +
               '</table>' +
            '</td>' +
        '</tr>' +
     '</table>' +
        
    '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;background-color:#FFF" page-number="1" active="false" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
        '<tr>' +
          '<td valign="top">' +
            '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
              '<tr class="js-theme-modifier" modifier-type="background"> <td valign="middle" style="padding: 20px;"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="font-size:15px;"> <td class="js-header-logo" valign="middle" width="100%" align="center" style="border:none;color:#FFFFFF;"></td></tr></table> </td></tr>' + 
               '</table>' +
                  '<table align="center" width="1124" border="0" cellspacing="0" cellpadding="0">'+
                      '<tr>'+
                        '<td align="center" class="js-small-image" width="33.3%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 5px 20px 0 30px;">'+
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                '<tr>'+
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                '</tr>'+
                            '</table>'+
                          '</td>'+
                          '<td align="center" class="js-small-image" width="33.3%" style="padding: 5px 20px 0 10px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                          '</td>'+
                          '<td align="center" class="js-small-image" width="33.3%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 5px 30px 0 10px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                          '</td>'+
                      '</tr>'+
                  '</table>'+
                  '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                    '<tr>'+ 
                      '<td>'+ 
                        '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+ 
                          '<tr>'+ 
                            '<td width="50%" style="padding: 5px 0; vertical-align:top">'+
                              '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                                  '<tr>'+ 
                                    '<td width="100%" class="js-property-addressdisp" style="padding:5px 10px 0 10px; color: #002B5E; font-weight:500; font-size: 28px;" valign="middle" align="center"></td>'+ 
                                  '</tr>'+
                                  '<tr>'+ 
                                    '<td width="100%" style="padding:5px 10px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;line-height:16px;font-size: 15px;text-align:center;"> <div class="js-property-description"></div></td>'+ 
                                  '</tr>' + 
                                '</table>' +
                           '</td>'+ 
                        '</tr>'+
                        '<tr>'+
                          '<td width="100%" style="padding: 5px 0; vertical-align:top">'+
                            '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                              '<tr>'+ 
                                '<td class="js-property-price" style="float: left;width: 33.33%; color: #000; font-weight:bold; font-size: 25px;" valign="middle" align="center"></td>'+
                                '<td class="js-property-commonCharges" style="display: block;float: left;width: 33.33%; color: #000; font-weight:bold; font-size: 25px; " valign="middle" align="center"></td>'+
                                '<td class="js-property-taxes" style="display: block;float: left;width: 33.33%; color: #000; font-weight:bold; font-size: 25px;" valign="middle" align="center"></td>'+
                              '</tr>'+
                            '</table>' +
                          '</td>'+ 
                        '</tr>'+
                        //agent-detail
                        '<tr>'+
                          '<td style="padding:0 20px;">' +
                              '<table border="0" cellpadding="0" cellspacing="0" width="40%">' +
                                  '<tr>' +
                                      '<td style="text-align: right;" valign="top">' +
                                          '<table border="0" cellpadding="0" cellspacing="0">' +
                                              '<tr>' +
                                                '<td class="js-agent-photo" align="right"></td>' +
                                              '</tr>' +
                                          '</table>' +
                                      '</td>' +
                                      '<td valign="middle" class="js-font" style=" color: #000;text-align:left; padding-left:1%;">' +
                                          '<div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px; color: #000;"></div>' +

                                           '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px;  color: #000; display: none;"></div>' +
                                           
                                          '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px;  color: #000;"></div>' +
                                          '<div class="js-agent-phoneO" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px;  color: #000;"></div>' +
                                          '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px; color: #000; word-break: break-word;"></div>' +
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
      '</tr>' +
        '</table>' +
        '</td>' +
        '</tr>' +
   '</table>'
}