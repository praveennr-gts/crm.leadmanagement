var template = {
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                  // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                    // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,         // for layouts with multiple agents (value: true or false)
  "newtypemenu": true,            // use of another method to generate the menu
  "pdfsettings": {
    "page-height" : "11.13in",   //1449px
    "page-width" : "8.63in",     //1124px
    "page-count" : 1
  },
   //"wordsnumber":120, this was removed; some text sections have an attribute called "words" or the attribute is missing if the text has only one row and ellipsis
  sections:[
     {
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"image", "name":"option 1"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"option 2"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"image", "name":"option 3"},
                 { "id":3, "active":false, "class":"js-activate-suboption", "type":"image", "name":"option 4"},
                 { "id":4, "active":false, "class":"js-activate-suboption", "type":"image", "name":"option 5"},
                 { "id":5, "active":false, "class":"js-activate-suboption", "type":"image", "name":"option 6"}
              ]
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"full width column"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"column & bulleted list"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"text", "name":"bulleted list"}
              ]
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"one agent"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent simple"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"2 agents"},
                 { "id":3, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"2 agents simple"},
                 { "id":4, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"3 agents"},
                 { "id":5, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"3 agents simple"}
              ]
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     }
  ],
  changeTextLayout : function(layout, documentType, me) {
    var section = me.modal.find(".js-text:visible");

    switch (layout) {
      case "0":
            var options = {
               section:  {id: 2, text: me.getEditorText({id: 2, words: 120}), words: 120, wordsPerLine: 20, }
            }; 
            me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
            var options = {
               section1: {id: 2, text: me.getEditorText({id: 2, words: 70}), words: 70 , wordsPerLine: 12},
               section2: {id: 4, text: me.getEditorText({id: 4, words: 50}), words: 50 , wordsPerLine: 3 }
            };
            me.renderSection(section, "#textlayout2", options, "text");
      break;
      case "2":
            var options = {
               section: {id: 5, text: me.getEditorText({id: 5, words: 120}), words: 140 , wordsPerLine: 5 }
            };
            me.renderSection(section, "#textlayout3", options, "text");
      break;
    }
  },
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [550, 1124, 230, 372]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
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
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "3":
            var size = [784, 560, 390, 560]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 2px 4px'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '2px 0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "4":
            //          H  , W   , h  , w 
            var size = [784, 720, 258, 400]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 0   4px'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '5px 0 5px 4px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '0   0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "5":
            //          H  , W   , h  , w 
            var size = ['', '', 390, 560]; 
            var images = me.renderImage(size);
            var options = {
              left:  { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '0   2px 2px   0'},
                                {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '2px 2px 0     0'}]
                     },
              right: { images: [{height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '0   0   2px   2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '2px 0   0     2px'}]
                     }
            };
            me.renderSection(section, "#imagelayout3", options);
        break;
    }
  },
  addData : function(me, data){
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");

      me.template.addAgentData(me);
      me.addCustomDetails(listingData);
      me.newTextEditor(listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""), main.find($(".js-new-edit")));
      me.companyLogo(me.agentData, ".js-header-logo", "white", "400","90px");
  },
  addAgentData : function (me) {
    var section = me.modal.find(".js-agents:visible");
    //use as default the listing agent data (if that is available)
    //we should add options to let the user choose which agent info to select
    var d = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : me.agentData;
    var n = d.length, i;

    var el = me.modal.find(".js-activate-suboption[element='agent']:visible");
    //based on the number of agents we hide the unavailable options
    for (i = 0; i < el.length; i++){
      if (i >= n*2){
        $(el[i]).hide();
      }
    };

    var options = {
       sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary, title: d[0].AgentTitle, email: d[0].AgentEmail, url:   d[0].AgentUrl,
                          image: me.generateImage(130, 145, d[0].AgentPhoto), width: "100%" }, 
                  right: false }
    }; 
    me.renderSection(section, "#agentlayout1", options, "agent");
  },
  changeAgentLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-agents:visible");
    var d = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : me.agentData;
    switch (layout) {
        case "0":
          var options = {
           sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary, title: d[0].AgentTitle, email: d[0].AgentEmail, url:   d[0].AgentUrl,
                              image: me.generateImage(130, 145, d[0].AgentPhoto), width: "100%" }, 
                      right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "1":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary, title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                                   image: false, width: "100%"},
                           right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "2":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary, title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                                  image: me.generateImage(130, 145, d[0].AgentPhoto), width: 532},
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary, title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                                  image: me.generateImage(130, 145, d[1].AgentPhoto), width: 532}}
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "3":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary, title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                                  image: false, width: 532},
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary, title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                                  image: false, width: 532}}
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "4":
          var options = {
           sections: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary, title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                       image: me.generateImage(95, 115, d[0].AgentPhoto), width: 355},
                      {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary, title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                       image: me.generateImage(95, 115, d[1].AgentPhoto), width: 354},
                      {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary, title: d[2].AgentTitle, email: d[2].AgentEmail, url:   d[2].AgentUrl,
                       image: me.generateImage(95, 115, d[2].AgentPhoto), width: 355}]
          }; 
          me.renderSection(section, "#agentlayout2", options, "agent");
        break;
        case "5":
          var options = {
           sections: { left: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary, title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                              image: false, width: 355 },
                             {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary, title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                              image: false, width: 354},
                             {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary, title: d[2].AgentTitle, email: d[2].AgentEmail, url: d[2].AgentUrl,
                              image: false, width: 355}], 
                       right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
    }
  },
 "html":'<style>' + 
 '@font-face { font-family: "BentonSans-Book"; ' + 
    'src: url("../includes/js/templates/components/fonts/BentonSans/BentonSans-Book.woff") format("woff"),' + 
         'url("../includes/js/templates/components/fonts/BentonSans/BentonSans-Book.ttf")  format("truetype"); }' +
  '@font-face { font-family: "BentonSans-Medium"; ' + 
    'src: url("../includes/js/templates/components/fonts/BentonSans/BentonSans-Medium.woff") format("woff"),' + 
         'url("../includes/js/templates/components/fonts/BentonSans/BentonSans-Medium.ttf")  format("truetype"); }</style>' +
  '<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
        '<table bgcolor="#FFF" class="js-main-container" width="1124" height="1449" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                '<td valign="middle" style="padding: 15px 30px;">'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr style="font-size:14px;">'+
                          '<td align="left" width="40%">'+
                            '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                              '<tr>'+
                              '<td class="js-header-address" valign="middle" width="100%" align="left" style="font-size: 20pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; border:none;color:#FFFFFF;"></td>'+
                              '</tr>'+
                             '</table>'+
                          '</td>'+
                          '<td class="js-header-logo" valign="middle" width="60%" height="90" align="right" style="border:none;color:#FFFFFF;">'+
                          '</td>'+
                        '</tr>'+
                    '</table>'+
                '</td>'+
            '</tr>'+

            '<tr class="js-images">'+
                '<td valign="top">'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+
                            '<td class="js-drop-zone js-big-image" height="550" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                'Drop image here'+
                            '</td>'+
                        '</tr>'+
                        '<tr>'+
                            '<td valign="top">'+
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
                '<td width="100%" style="vertical-align:top; padding:0 30px;">'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                    '<tr>'+ 
                      '<td valign="top" width="745" style="color: #002B5E; font-weight:500; font-size: 23pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 10px 0 0 0;" valign="right">'+ 
                        '<div data-id="0" edit-align="left" class="js-header-address js-new-edit" style="overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></div>' +

                      '</td>'+ 
                      '<td valign="top" width="319" style="color: #002B5E; font-weight:500; font-size: 23pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 10px 0 0 0;" valign="right" align="right">' + 
                        '<div data-id="1" edit-align="right" class="js-property-price js-new-edit" style="overflow: hidden; text-overflow: ellipsis; width: 319px; white-space: nowrap;"></div>' +
                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>'+ 
            '</tr>'+

            '<tr class="js-text">'+
              '<td width="100%" height="190">'+
                '<table border="0" cellpadding="0" cellspacing="0">'+
                  '<tr>'+ 
                    '<td width="100%" valign="top" style="padding:15px 30px; line-height: 18pt; font-size: 13pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: rgb(0, 43, 94); text-align:justify;">' + 
                      '<div style="height:160px;" data-id="2" type="property-description" words="120" wpl="20" class="js-new-edit"></div>' + 
                    '</td>'+
                  '</tr>' + 
                '</table>' +
              '</td>' +
            '</tr>' +

            '<tr>' +
              '<td style="vertical-align:top; padding:0 30px;" width="1064">' +
                '<div data-id="3" edit-align="left" class="js-new-edit" style="color: #002B5E; font-size: 21pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; width: 1064px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">www.deckerbullocksir.com</div>' + 
              '</td>' +
            '</tr>' +

            '<tr class="js-agents"></tr>'+

            '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background" style="color:#FFFFFF; height: 70px;">'+
                '<td valign="top" style="padding: 20px 25px; font-size:7.8pt; text-align:justify; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">This material is based upon information which we consider reliable, but ­because it is supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes, including price or withdrawal without notice. ©MMXVI Sotheby’s ­International Realty Affiliates LLC. An Equal Housing Opportunity Company. Each Office is Independently Owned and Operated.</td>' +
            '</tr>'+
          '</table>'+
      '</td>'+ 
    '</tr>'+
  '</table>'
}