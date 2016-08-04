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
  "wordsnumber": false,            //when set to false we do not limit the words number; this can be false or a number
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
            "layouts":false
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

        //adding listing location 
        el = main.find(".js-property-address");
        var html = '';
        var data = [listingData.Address, listingData.AddrCity, listingData.AddrStateAbbr];
        for (i=0; i<data.length; i++){
          if (data[i] != '' && data[i] != null){
            html += (i == 0) ? data[i] : ', ' + data[i];
          }
        };
        el.html(html);

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.propertyDetail = data;

            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">'+data+'</div>');

        //listing details
        el = main.find(".js-listing-info");
        var html = '';
        var x = ['MLS Number:', 'Bedrooms:', 'Bathroom:', 'Approx. SqFt:', 'Property Type:', 'Offered at:'];
        var y = [listingData.IdMLS, listingData.Bedroom, listingData.BathsCombined, listingData.SqFeetInteriorDisplay, listingData.DecodePropertyType, listingData.Price ];
        for (i=0; i < x.length; i++){
         if (y[i] != '' && y[i] != null){
            html += '<tr><td width="50%" style="font-size: 13px; color:#6F6F71; font-weight: 600; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; padding:5px 0;">' + x[i] + '</td>' +
                        '<td width="50%" style="font-size: 13px; color:#6F6F71; font-weight: 600; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;">' + y[i] + '</tr></td>';
         }
        };
        el.empty().append(html);

        //add agent details
        me.addAgentData(agentData);

        //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");
    },
 
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
      '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" width="600" align="center" border="0" cellpadding="0" cellspacing="0">'+

                '<tr>'+
                    '<td valign="top" style="padding:20px 10px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>' +
                           '<td><img src="https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/openhouse_header.png" width="100%" /></td>'+
                          '</tr>' +  
                          '<tr>' +
                            '<td class="js-property-address" style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; color:#4DB9D5; text-transform: uppercase; font-size: 18px;"></td>' +
                          '</tr>' + 
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr class="js-images">'+
                    '<td valign="top" style="padding:0 10px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                                '<td class="js-drop-zone js-big-image" height="350" width="580" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                    'Drop image here'+
                                '</td>'+
                            '</tr>'+
                            '<tr>'+
                                '<td valign="top">'+
                                    '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                        '<tr>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="130" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="130" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="130" width="100%">'+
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
                    '<td valign="top" style="padding: 20px 10px 50px;">'+
                      '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                        '<tr>'+ 
                          '<td valign="top" width="47%" style="padding-right:3%;">' +
                            '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                              '<tr style="border-bottom: 1px solid #6F6F71;"><td style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; font-weight: 600; font-size: 13px; padding-bottom: 2px; color: #6F6F71;">DESCRIPTION</td></tr>' +
                              '<tr style="color: #6F6F71;"><td style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; padding-top: 2px; color: #6F6F71; line-height: 15px;" class="js-property-description"></td></tr>' +
                            '</table>' +
                          '</td>' +
                          '<td valign="top" width="47%" style="padding-left:3%;">' +
                            '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                              '<tr><td>' +
                                '<table height="102" bgcolor="#D4D6D5" width="100%" border="0" cellspacing="0" cellpadding="0" style="background-color:#D4D6D5;">' +  
                                  '<tr>'+ 
                                    '<td class="js-agent-photo" width="80" height="102" style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; padding:0 5px 0 0" valign="top"></td>' +
                                    '<td valign="top" style="padding-top:10px;">' +
                                      '<div class="js-agent-name" style="font-size: 14px; font-weight: bold; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; text-transform: uppercase; padding-bottom: 5px;"></div>' +

                                       '<div class="js-agent-title js-hidden-empty" style="font-size:12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; display: none;"></div>' +

                                      '<div class="js-agent-phone" style="font-size: 12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;"></div>' +
                                      '<div class="js-agent-email" style="font-size: 12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;"></div>' +
                                    '</td>' +
                                  '</tr>' +
                                '</table>' +
                              '</td></tr>' +
                              '<tr>' +
                                '<td>' +
                                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                                    '<tr style="border-bottom: 1px solid #6F6F71;"><td style="font-weight: 600; font-size: 13px; padding-bottom: 2px; padding-top:10px; color: #6F6F71;">LISTING INFO</td></tr>' +
                                    '<tr><td>' +
                                      '<table class="js-listing-info" width="100%" border="0" cellspacing="0" cellpadding="0"></table>' +
                                    '</td></tr>' +
                                  '</table>' +
                                '</td>' +
                              '</tr>' +
                            '</table>' +
                          '</td>' +
                        '</tr>'+
                      '</table>' +
                    '</td>'+ 
                '</tr>'+

                '<tr>'+
                  '<td style="padding:0 10px 30px">' +
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                      '<tr>' +
                        '<td width="60%"><span style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; color:#6F6F71; font-size: 22px; font-weight: bold;">ASK</span><span style="color:#4DB9D5; font-size: 22px; font-weight: bold;">ELLIMAN.COM</span></td>' +
                        '<td width="40%" class="js-footer-logo"></td>' +
                      '</tr>' +
                    '</table>' +
                '</tr>'+
            '</table>'+
        '</td>'+ 
      '</tr>'+
    '</table>'
}