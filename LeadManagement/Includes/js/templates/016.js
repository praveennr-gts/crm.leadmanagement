var template = {                   
  "version": 1.2,                  //version 1.2 (REVIEW NEEDED)
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",     //1449px
    "page-width" : "8.63in",       //1124px
    "page-count" : 1
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.otf'}],
   //"wordsnumber":120, this was removed; some text sections have an attribute called "words" or the attribute is missing if the text has only one row and ellipsis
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
              "layouts":[
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"image", "name":"1 image"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"3 images"},
                 { "id":0, "active":true, "class":"js-activate-suboption", "type":"image", "name":"4 images"}
              ]
           }
        ]
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":''
           }
        ]
     },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true, "class":"js-activate-suboption", "type":"agent", "name":"two agents"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent"}
              ]
           },
           {
              "title":"content",
              "layouts":[
                 { "id":0, "active":true, "class":"js-agent-content", "type":"agent", "name":"standard a"},
                 { "id":1, "active":false, "class":"js-agent-content", "type":"agent", "name":"standard b"}
              ]
           },
           {
              "title":"source",
              "layouts":[
                 { "id":0, "active":true, "class":"js-agent-change", "type":"agent", "name":"listing agent"},
                 { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"current agent"}
              ]
           }
        ]
     },,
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
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [550, 1124, 230, 372]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0]},
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 2px 0 2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '4px 0   0 2px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [550, 1124, 230, 560]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 0   0 2px'}]
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "2":
            var size = [784, 1124, '', '']; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0]},
              //big: { images: [{height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0],padding: '30px'}] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
    }
  },
  addData : function(me, data){
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");

      //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
           // me.flyerContent.propertyDetail = data;
            //main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
           main.find($(".js-property-description")).text(me.limitWords(data, 80));
        };

        /*el = main.find(".js-property-addressDisplay");
        el.empty();
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay + " | ") : el.empty();*/
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text((listingData.Bedroom == 1) ?  listingData.Bedroom + " Bedroom " : listingData.Bedroom + " Bedrooms ") : el.empty();


        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();
                
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text((listingData.BathsCombined == 1) ?  listingData.BathsCombined + " Bathroom " : listingData.BathsCombined + " Bathrooms ") : el.empty();
       
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay + " Sf "): el.text("0 Sf "); 
        

     // me.template.addAgentData(me);
      me.addCustomDetails(listingData);
      me.companyLogo(me.agentData, ".js-header-logo", "black", "400","90px");
      me.addAgentData(agentData);
  },
 "html": '<table class="main-table js-main-table" style="background-color:#FFF;padding-left:30px" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
         '<table bgcolor="#FFF" class="js-main-container" width="1124" height="1449" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr class="js-images">'+
                '<td valign="top" >'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+
                            '<td class="js-drop-zone js-big-image" height="550" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                'Drop image here'+
                            '</td>'+
                        '</tr>'+
                        '<tr>'+
                            '<td valign="top" style="padding:0px 0px 0px 0px">'+
                                '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                    '<tr>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="230" width="100%">'+
                                                '<tr>'+
                                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="230" width="100%">'+
                                                '<tr>'+
                                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="230" width="100%">'+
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
                '<td width="100%" style="vertical-align:top; padding:0px 30px 0px 30px">'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                    '<tr>'+ 
                      '<td valign="top" width="745" style="color: #002B5E; font-size: 30px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 0px 0 0 0;" valign="right">'+ 
                        '<span class="js-property-addressDisplay" style="color:#4AB8D3;overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap; font-weight:bold"></span><span class="js-header-address" style="color:#4AB8D3;overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap; font-weight:bold"></span>' +
                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>'+ 
            '</tr>'+
            '<tr>'+ 
                '<td width="100%" style="vertical-align:top; padding:0px 30px 0px 30px;">'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                    '<tr>'+ 
                      '<td valign="top" width="745" style="border-top:1px solid #6E6F71; border-bottom:1px solid #6E6F71; font-size: 20px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 10px 0px 10px 0px;" valign="right">'+ 
                        '<span class="js-property-bedroom" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>&#8226; <span class="js-property-bathroom" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>&#8226; <span class="js-property-sqft" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>&#8226; <span class="js-property-price" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>' +

                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>'+ 
            '</tr>'+

            '<tr class="js-text">'+
              '<td width="100%" style="padding:0px 30px 0px 30px">'+
                '<table border="0" cellpadding="0" cellspacing="0">'+
                  '<tr>'+ 
                    '<td width="100%" valign="top" style="padding:0px 0px 0px 0px; line-height: 22px; font-size: 20px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #6E6F71; text-align:left;">' + 
                      '<div style="height:160px;" data-id="2" type="property-description" words="120" wpl="20" class="js-new-edit"></div>' + 
                    '</td>'+
                  '</tr>' + 
                '</table>' +
              '</td>' +
            '</tr>' +

            '<tr class="js-agents">'+
            '<td width="300" style="padding:0px 30px 0px 30px;">'+
          '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
            '<tbody>'+
              '<tr>'+
                '<td valign="top" width="50%">'+
                  '<table class="js-left-agent" width="100%" cellpadding="0" cellspacing="0" border="0">'+
                    '<tbody>'+
                      '<tr>'+
                        '<td class="js-agent-photo" style="height:120px" height="120" valign="top">'+
                        '</td>'+
                        '<td width="100%" valign="top" style="padding-left:10px;">'+
                          '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="font-size:14px">'+
                            '<tbody>'+
                              '<tr>'+
                                '<td class="js-agent-name" style="font-size:22px;color:#58BBD8;font-weight:bold">'+
                                '</td>'+
                              '</tr>'+
                              '<tr>'+
                              '<td class="js-agent-title js-hidden-empty" style="font-weight:bold; font-size: 20px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></td>'+
                            '</tr>'+
                            '<tr>'+

                            '<td class="js-agent-phoneM" style="font-size:20px"></td>'+
                            '</tr>'+
                            '<tr>'+
                             '<td class="js-agent-email" style="font-size:20px"></td>'+
                            '</tr>'+
                            '<tr>'+
                              '<td class="website" style="font-size:20px"></td>'+
                            '</tr>'+
                            '</tbody>'+
                          '</table>'+
                        '</td>'+
                      '</tr>'+
                    '</tbody>'+
                  '</table>'+
                '</td>'+
                '<td valign="top" style="padding-left:0px;align:left" width="50%">'+
                  '<table class="js-right-agent" width="100%" cellpadding="0" cellspacing="0" border="0">'+
                    '<tbody>'+
                      '<tr>'+
                        '<td valign="top">'+
                          '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                            '<tbody>'+
                              '<tr>'+
                            '<td width="100%" valign="top" style="padding-right:5px">'+
                              '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="font-size:14px">'+
                                '<tbody>'+
                                  '<tr>'+
                                    '<td class="js-agent-name" align="right" style="font-size:22px;color:#58BBD8;font-weight:bold">'+
                                    '</td>'+
                                  '</tr>'+
                                  '<tr>'+
                              '<td class="js-agent-title js-hidden-empty" align="right" style="font-size: 20px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></td>'+
                            '</tr>'+
                            '<tr>'+
                              '<td class="js-agent-phoneM" align="right" style="font-size:20px;align:right;"></td>'+
                            '</tr>'+
                            '<tr>'+
                             '<td class="js-agent-email" align="right" style="font-size:20px;align:right;align:right;"></td>'+
                            '</tr>'+
                            '<tr>'+
                              '<td class="website" align="right" style="font-size:20px;"></td>'+
                            '</tr>'+
                                '</tbody>'+
                              '</table>'+
                            '</td>'+
                            '<td class="js-agent-photo" height="120" valign="top" style="height:120px;">'+
                            '</td>'+
                          '</tr>'+
                            '</tbody>'+
                          '</table>'+
                        '</td>'+
                      '</tr>'+
                    '</tbody>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
            '</tbody>'+
          '</table>'+
        '</td>'+
        '</tr>'+
        '<tr>'+
          '<td style="padding:0px 30px 0px 30px">'+
          '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
            '<tr>'+
              '<td padding-left:0px">'+
              '<img width="100%" src="https://xcelerate-us.s3.amazonaws.com/assets/douglaselliman/DE_footer.jpg">'+
              '</td>'+
            '</tr>'+         
          '</table>'+
          '</td>'+
        '</tr>'+
  '</table>'
}