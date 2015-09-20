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
      "page-height" : "11.13in",
      "page-width" : "8.63in",
      "page-count" : 1
   },
   "layouts":[
      {
         "name":"header",
         "layouts":[
            {
               "id":0,
               "name":"logo right"
            },
            {
               "id":1,
               "name":"logo left"
            }
         ]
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
               "name":"wide",
               "wordsnumber":120
            },
            {
               "id":1,
               "name":"narrow",
               "wordsnumber":75
            }
         ]
      },{
         "name":"agent",
         "layouts":[
            {
               "id":0,
               "name":"default",
               "wordsnumber":70
            },
            {
               "id":1,
               "name":"custom",
               "wordsnumber":50
            }
         ]
      },{
         "name":"footer",
         "layouts":[
            {
               "id":0,
               "name":"centered"
            },
            {
               "id":1,
               "name":"left aligned"
            }
         ]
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

         el = main.find(".js-header-title");
        (agentData.AgentTitle != '' && agentData.AgentTitle != null) ? el.text(agentData.AgentTitle) : el.empty();


      el = main.find(".js-property-addressdisp");
         if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) el.text(listingData.AddrDisplay);

          el = main.find(".js-property-addresscity");
         if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);

       el = main.find(".js-header-address");
          if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
        
        el = main.find(".js-mlsid");
        if (listingData.IdMLS != '' && listingData.IdMLS != null) el.text("MLS " + listingData.IdMLS);

         el = main.find(".js-listingid");
        if (listingData.Price != '' && listingData.Price != null) el.text("Listed at " +listingData.Price+" FS");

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

        me.companyLogo(me.agentData, ".js-header-logo", "white","180");
        me.companyLogo(me.agentData, ".js-second-logo", "black","200");

        // $('.js-header-logo img').attr('width','180');
        $('.js-header-logo img').css('margin','0 10px');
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

            /*this.handleLogo(source.find($(".js-header-logo img")));
            this.handleLogo(source.find($(".js-second-logo img")));*/
        };

        me.resizeAgentImage();
        me.templateContent = source.html();
   },

   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
      '<tr>'+
        '<td>' +
            ' <table  class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" width="1124" height="733" align="center" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A">'+
            ' <tbody>'+
              ' <tr>'+
                ' <td style="padding-left:20px">'+
                  ' <table height="173" border="0" cellspacing="0" cellpadding="0">'+
                    ' <tbody>'+
                      ' <tr>'+            
                      ' <td width="20">'+
                        ' <p>&nbsp; </p>'+
                      ' </td>'+
                        ' <td valign="bottom" class="js-header-logo" style="background-color:#002349;padding-bottom:28px;">'+
                        ' </td>'+
                        ' <td valign="bottom" width="600" style="font-size: 42px;color: #002349;padding-left: 10px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                          ' <p> <b>JUST LISTED </b> </p>'+
                        ' </td>'+
                        ' <td valign="bottom" align="right" width="433" style="color:#57585A;padding-right:37px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                           '<p style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"> <b> <span style="font-size: 32px;" class="js-property-addresscity"> </b> </span> <br /> <span style="font-size: 23px;" class="js-header-address">  </span> <br />  <span  style="font-size: 18px; class="js-listingid">Listing 0 </span> <br />  <span style="font-size: 18px; class="js-mlsid">MLS 0 </span> </p>'+
                        ' </td>'+
                      ' </tr>'+
                    ' </tbody>'+
                  ' </table>'+
                ' </td>'+
              ' </tr>'+
              ' <tr>'+
                ' <td>&nbsp; </td>'+
             ' </tr>'+
              ' <tr>'+
                ' <td style="padding-left:20px;">'+
                ' <table height="110" border="0" cellspacing="0" cellpadding="0">'+
                  ' <tbody>'+
                    ' <tr>'+           
                       ' <td class="js-property-description" width="800" style="padding:20px 10px;text-align: justify;color:#57585A;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;font-size:18px;min-height:120px;padding-right:23px">'+
                        ' </td>'+
                       
                        ' <td valign="top" align="right" width="290" style="color:#A0A0A0;padding-right:25px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                            ' <b><div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 23px; color: #57585A;"> </div></b>'+ 
                            ' <div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px;  color: #57585A;"> </div>'+ 
                            ' <div class="js-agent-phoneO" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px;  color: #57585A;"> </div>'+ 
                        ' </td>'+

                      ' </tr>'+
                    ' </tbody>'+
                  ' </table>'+
                ' </td>'+
              ' </tr>'+
              ' <tr>'+
                ' <td >'+
                  ' <table border="0" cellspacing="0" cellpadding="0" width="1124" height="450">'+
                    ' <tbody>'+
                      ' <tr>'+
                        ' <td valign="top" height="255">'+
                          ' <table width="695" height="100%" border="0" cellspacing="0" cellpadding="0">'+
                            ' <tbody>'+
                              ' <tr>'+
                                ' <td class="js-drop-zone js-big-image" width="695" height="100%" bgcolor="#DDD" style="color:#FFFFFF; font-size:12px;background:#ddd;text-align:center">Drop image here '+ 
                                ' </td>'+
                              ' </tr>'+
                            ' </tbody>'+
                          ' </table>'+
                        ' </td>'+
                        ' <td width="10">&nbsp; </td>'+
                        ' <td>'+
                          ' <table width="419" height="100%" border="0" cellspacing="0" cellpadding="0">'+
                            ' <tbody>'+
                              ' <tr>'+
                                ' <td class="js-drop-zone js-small-image" width="424" height="48%" style="color:#FFFFFF; font-size:12px;background:#ddd;text-align:center;">Drop image here '+
                                ' </td>'+
                              ' </tr>'+
                              ' <tr>'+                              
                              ' <td height="0.5%">&nbsp; </td>'+
                              ' </tr>'+
                              ' <tr>'+                              
                                ' <td class="js-drop-zone js-small-image" width="419" height="49%" style="color:#FFFFFF; font-size:12px;background:#ddd;text-align:center;">Drop image here '+
                                ' </td>'+
                              ' </tr>'+
                            ' </tbody>'+
                          ' </table>'+
                        ' </td>'+
                      ' </tr>'+
                    ' </tbody>'+
                  ' </table>'+
                ' </td>'+
              ' </tr>'+              
            ' </tbody>'+
           ' </table>'+
           ' <table  class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="1" active="false" width="1124" height="733" align="center" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A">'+
              ' <tbody>'+
                ' <tr>'+
                ' <td valign="top" height="255">'+               
                ' <table width="100%" height="253" border="0" cellspacing="0" cellpadding="0">'+
                 ' <tbody>'+
                    ' <tr>'+
                     
                      ' <td class="js-drop-zone js-big-image" valign="middle" width="50%" height="253" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">Drop image here </td>'+  

                       ' <td style="padding-left: 11px;">'+
                        ' <table border="0" cellspacing="0" cellpadding="0">'+
                          ' <tbody>'+
                            ' <tr>'+
                              ' <td style="padding:19px" class="js-second-logo"> </td>'+
                            ' </tr>'+
                            ' <tr>'+
                              ' <td >'+
                                ' <p style="margin-left:25px;color:#57585A;font-size:14px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">4211 Waialae Avenue <br /> Kahala Mall Office Tower Suite 100 <br /> Honolulu, Hawaii 96816  </p>'+
                              ' </td>'+
                            ' </tr>'+
                          ' </tbody>'+
                        ' </table>'+
                      ' </td>'+

                      ' </tr>'+
                    ' </tbody>'+
                  ' </table>'+

                ' </td>'+
              ' </tr>'+
              ' <tr>'+
                ' <td valign="top" width="500">'+
                  ' <table  height="350" border="0" cellspacing="0" cellpadding="0">'+
                    ' <tbody>'+
                      ' <tr>'+
                        ' <td valign="top" height="150" align="center" width="500" style="font-size:14px;color:#57585A;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                           '<p style="color:#002349;font-size: 23px;">Just Listed!  <span class="js-property-addresscity"> </span> </p>'+
  '                         <p style="color:#57585A"> <span class="js-header-address"> </span> <br />  <span class="js-property-bed"> </span> |   <span class="js-property-bath"> </span> <br /> Approximately  <span class="js-property-interiorarea"> </span> sf - living area <br /> <span class="js-listingid"> </span>   </p>'+
                  ' <p> <b> <l> <i>There are many buyers looking for a home in your community. </i> </b> </l> <br />'+
                    '<l> <b> <i>Please contact me for a free market analysis and consultation. </i> </b> </l> </p> </td>'+
                      ' </tr>'+
                      ' <tr>'+
                          ' <td align="center" height="200" valign="top" style="padding:10px 20px;">'+ 
                              ' <table border="0" cellpadding="0" cellspacing="0" width="100%">'+ 
                                  ' <tr>'+ 
                                      ' <td width="100" style="text-align: right;" valign="top">'+ 
                                          ' <table border="0" cellpadding="0" cellspacing="0">'+ 
                                              ' <tr>'+ 
                                                ' <td valign="top" class="js-agent-photo" align="right"> </td>'+ 
                                              ' </tr>'+ 
                                          ' </table>'+ 
                                      ' </td>'+ 
                                      ' <td valign="middle" class="js-font" style=" color: #000;text-align:left; padding-left:1%;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;font-size:14px;">'+ 
                                          ' <div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px; color: #000;"> </div>'+ 
                                          ' <div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px;  color: #000;"> </div>'+ 
                                          ' <div class="js-agent-phoneO" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px;  color: #000;"></div>'+ 
                                          ' <div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px; color: #000; word-break: break-word;"> </div>'+ 
                                      ' </td>'+ 
                                  ' </tr>'+ 
                              ' </table>'+                               
                          ' </td>'+ 
                      ' </tr>'+ 
                    ' </tbody>'+
                  ' </table>'+
                ' </td>'+
              ' </tr>'+
            ' </tbody>'+
          ' </table>'+
        ' </td>'+ 
    ' </tr>'+
    '</table>' +
    '</td>' +
    '</tr>' +
' </table>'
}