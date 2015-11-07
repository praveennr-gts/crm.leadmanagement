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
   "wordsnumber": 130, 
   "layouts":[
      {
         "name":"header",
         "layouts":''
      },{
         "name":"image",
         "layouts":''
      },{
         "name":"text",
         "layouts":''
      },{
         "name":"agent",
         "layouts":'',
         "content":[
            {
               "id":0,
               "name":"standard a"
            },
            {
               "id":1,
               "name":"standard b"
            }
         ]
      },{
         "name":"footer",
         "layouts":''
      },{
         "name":"theme",
         "layouts":''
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

     el = main.find(".js-property-address");
    if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
       
    el = main.find(".js-message");
    me.flyerContent.propertyDetail = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");

    me.companyLogo(me.agentData, ".js-header-logo", "white",'400px');
   //me.companyLogo(me.agentData, ".js-second-logo", "black");

        //compare and check the agent to make the logged user 
        //add it last in the adddata
        me.checkAgentData(me.template.multipleagents);
        

   },
   textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '';

        content = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");

        var html = '' +
            '<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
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
            var mainImageWidth = 1124,
                mainImageHeight = 733;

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
         '<table class="js-multiple-page multiple-page" page-number="0" active="true" width="1124" height="733" border="0" cellpadding="0" cellspacing="0" style="background-color: #4CB9D4;">' + 
                  '<tr>' +
                     '<td class="js-big-image js-drop-zone" align="center" width="100%" height="100%" style="font-family:&#39;Fjalla One&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;" bgcolor="#DDD">Drop image here'+
                    '</td>'+
                    '<td>'+
                      '<div align="center" style="position:absolute; top: 45px; left:26%; color:#FFFFFF; font-size:115px; border-color:white; border-style: dotted;border-width: 3px 0;font-family: &#39;Roboto Condensed&#39;;">JUST<span style="font-family: &#39;Playfair Display SC&#39;;font-weight:bold;">SOLD</span>'+ 
                      '</div>'+
                      
                      '<div class="js-header-logo"  style="position:absolute; top:588px; left:32%;" align="center" width="100%">'+
                      '</div>'+ 
                  '</td>'+
                '</tr>' +
              '</table>' +
                
    '<table class="js-multiple-page multiple-page" page-number="1" active="false" align="center" width="1124" height="733" border="0" cellpadding="0" cellspacing="0"  style="background-color: #FFFFFF;">' + 
        '<tr>' +
          '<td valign="top" style="padding:45px;">' +

            '<table align="left" border="0" cellpadding="0" cellspacing="0" width="50%" height="100%" style="float:left;"> ' +
              
               '<tr>' +
                 '<td valign="top" height="60%">' +
                    
                    '<div style="padding:0 0 10px 0;color:#4CB9D4;ffont-family:&#39;signika&#39;;font-weight:700; font-size:35px;border-bottom: 2px solid #000000;">JUST SOLD !'+
                    '</div>'+
                  
                   
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                        '<tr>'+ 
                          '<td width="100%" class="js-property-address" style="padding:10px 0; color: #000000; font-family: &#39;Open Sans Condensed&#39;;font-weight:lighter 200; font-size: 24px;" valign="middle" align="left"></td>'+ 
                        '</tr>'+
                        '<tr>'+ 
                          '<td width="100%" style="padding:5px 0 10px; font-family: &#39;Open Sans Condensed&#39; font-weight:lighter 300; color: #000000; font-size: 17px; text-align:left;word-spacing: 0;">'+
                            '<div class="js-message js-edit-text edit-text" data-type="custom">'+
                            '<span>I am pleased to announce my recent sale of </span>'+
                            '<span class="js-property-address"></span>'+
                            '<span>! with my assistance you too can have a similarly smooth and successful transaction.Please don\'t hesitate to contact me with any questions about this safe, as well as any others in the area.<p>We are still very much in a seller\'s market, with limited inventory, and it would be my pleasure to help you capitalize on this! Now just might be the time to be opportunistic.. </p><p>Thank you!</p></span>'+
                            '</div>'+
                          '</td>'+ 
                       '</tr>' + 
                     '</table>' +

                '</td>' +
              '</tr>' +


           '<tr>'+
              '<td valign="top" height="102">' +
                 '<table align="left" border="0" cellpadding="0" cellspacing="0" width="100%" height="100%">' +
                      '<tr>' +
                            '<td class="js-agent-photo" align="left" valign="top">' +
                            '</td>' +
                            '<td valign="middle" class="js-font" style="float:left;font-family: &#39;Open Sans Condensed&#39; font-weight:lighter 300; color: #000; font-size: 16px; text-align:left; padding-left:1%;">' +
                                '<div class="js-agent-name" style="font-size:18px; font-family:&#39;signika&#39;; font-weight:700;"></div>' +
                                '<div class="js-agent-title js-hidden-empty" style="display: none;"></div>' +
                                '<div class="js-agent-phoneM"></div>' +
                                '<div class="js-agent-phoneO"></div>' +
                                '<div class="js-agent-email"></div>' +
                            '</td>' +
                        '</tr>' +
                    '</table>' +                              
                '</td>' +
            '</tr>' +

         '<tr>'+
            '<td valign="bottom" height="10%">'+
              '<table align="left" width="100%" border="0" cellpadding="0" cellspacing="0">'+
                 '<tr>'+
                    '<td class="js-second-logo1" width="100%" align="left"><span style="color:#8E908F;font-size:22px;font-family:&#39;signika&#39;;font-weight:700;">ASK</span><span style="color:#4CB9D4;font-size:22px;font-family:&#39;signika&#39;;font-weight:700;">ELLIMEN.COM</span>'+
                    '</td>'+
                '</tr>'+
              '</table>'+
            '</td>'+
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