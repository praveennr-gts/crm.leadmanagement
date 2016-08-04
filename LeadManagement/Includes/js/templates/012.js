var template = {                   
  "version": 1.2,                  //version 1.2; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "17.13in",     //height per page 1031px - 4 pages //after refactoring 1)1027px, 2)1028px 3)1027px 4)1028px
    "page-width" : "11.13in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.otf'}],
  "sections":[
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
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"image", "name":"4 pictures"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"5 pictures"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"image", "name":"3 pictures"},
                 { "id":3, "active":false, "class":"js-activate-suboption", "type":"image", "name":"2 pictures"},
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
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"10pt with 13pt leading"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"8pt with 11pt leading (big)"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"text", "name":"2 Columns"},
                 { "id":3, "active":false, "class":"js-activate-suboption", "type":"text", "name":"Bulleted list"},
                 { "id":4, "active":false, "class":"js-activate-suboption", "type":"text", "name":"8pt with 11pt leading (small)"}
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
              "layouts": false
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
  changeTextLayout : function(layout, documentType, me) {
    var section = me.modal.find(".js-text:visible");

    switch (layout) {
      case "0":
            var options = {
               text0:  {id: 7, text: me.getEditorText({id: 7, words: 120}), words: 120, wordsPerLine: 20, lineHeight: 18, fontSize: 14}
            }; 
            me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
            var options = {
               text0:  {id: 7, text: me.getEditorText({id: 7, words: 120}), words: 120, wordsPerLine: 20, lineHeight: 16, fontSize: 12}
            }; 
            me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "2":
            var options = {
               text1: {id: 7, text: me.getEditorText({id: 7, words: 50}), words: 50 , wordsPerLine: 5, lineHeight: 18, fontSize: 14},
               text2: {id: 8, text: me.getEditorText({id: 8, words: 50}), words: 50 , wordsPerLine: 3, lineHeight: 18, fontSize: 14}
            };
            me.renderSection(section, "#textlayout2", options, "text");
      break;
      case "3":
            var options = {
               text0:  {id: 9, text: me.getEditorText({id: 9, words: 120}), words: 120, wordsPerLine: 20, lineHeight: 18, fontSize: 14}
            }; 
            me.renderSection(section, "#textlayout3", options, "text");
      break;
      case "4":
            var options = {
               text0:  {id: 7, text: me.getEditorText({id: 7, words: 80}), words: 80, wordsPerLine: 20, lineHeight: 16, fontSize: 12}
            }; 
            me.renderSection(section, "#textlayout1", options, "text");
      break;
    }
  },
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    //the images section containes other sections as property description and agent data so
    //we to keep those sections to add them back after new image layout is added
    me.storeImages();
    me.storeSectionToKeep();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [475, 632, 300, 413]; 
            var images = me.renderImage(size);
            var options = {
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '24px 12px 24px 24px', containerwidth: '449'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '24px 12px 24px 12px', containerwidth: '437'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '24px 24px 24px 12px', containerwidth: '449'}] 
                      },
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
            };
            me.renderSection(section, "#imagelayout1", options, "image");
            me.addSectionToKeep();
        break;
        case "1":
            var size = [475, 632, 300, 303]; 
            var images = me.renderImage(size);
            var options = {
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '24px 12px 24px 24px', containerwidth: '340'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '24px 12px 24px 12px', containerwidth: '327'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '24px 12px 24px 12px', containerwidth: '327'},
                                {height: size[2], width: size[3], url: images[4], urlO: me.cachedImages[4], padding: '24px 24px 24px 12px', containerwidth: '340'}] 
                      },
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
            me.addSectionToKeep();
        break;
        case "2":
            var size = [799, 632, 300, 303]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '24px 12px 24px 12px', containerwidth: '327'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '24px 24px 24px 12px', containerwidth: '340'}] 
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
            me.addSectionToKeep();
        break;
        case "3":
            var size = [799, 632, 300, 631]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '24px 24px 24px 12px', containerwidth: '100%'}] }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
            me.addSectionToKeep();
        break;
    }
  },
  addData: function(me, data) {
    var listingData = me.listingData;
    var agentData = (data != undefined) ? data : me.agentData;
    var main = $(".js-main-table:visible");

    //Todo this for CLM-2036
      el = main.find(".js-property-address1");
      el.text(listingData.Address+ ', ' +listingData.AddrCity+ ', '+ listingData.AddrStateAbbr + ' '+listingData.AddrZip);


    me.template.addAgentData(me);
    me.addCustomDetails(listingData);
    me.companyLogo(me.agentData, ".js-header-logo", "white", "400","90px");
  },
  addAgentData : function (me) {
    var section = me.modal.find(".js-agents:visible");
    //use as default the listing agent data (if that is available)
    //we should add options to let the user choose which agent info to select
    var d = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : [me.agentData];
    var n = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? d.length *2 : d.length, i;

    var el = me.modal.find(".js-activate-suboption[element='agent']");
    //based on the number of agents we hide the unavailable options
    for (i = 0; i < el.length; i++){
      if (i >= n){
        $(el[i]).hide();
      }
    };

    var options = {
       sections: { left: { name:'', phone:'', title:'', email: '', url: '', image: '', width: "50%" },
                   right: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, url:   d[0].AgentUrl,
                            image: (d[0].AgentPhoto == undefined || d[0].AgentPhoto == '') ? false : me.generateImage(120, 145, d[0].AgentPhoto, true), width: "50%" } 
                   }
    }; 
    me.renderSection(section, "#agentlayout1", options, "agent");
  },
  changeAgentLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-agents:visible");
    var d = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : me.agentData;
    switch (layout) {
        case "0":
          var options = {
             sections: { left: { name:'', phone:'', title:'', email: '', url: '', image: '', width: "50%" },
                         right: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, url:   d[0].AgentUrl,
                                  image: (d[0].AgentPhoto == undefined || d[0].AgentPhoto == '') ? false : me.generateImage(120, 145, d[0].AgentPhoto, true), width: "50%" } 
                         }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "1":
          var options = {
             sections: { left: { name:'', phone:'', title:'', email: '', url: '', image: '', width: "50%" },
                         right: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, url:   d[0].AgentUrl,
                                  image: false, width: "50%" } 
                         }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "2":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                                  image: me.generateImage(120, 145, d[0].AgentPhoto, true), width: "50%"},
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                                  image: me.generateImage(120, 145, d[1].AgentPhoto, true), width: "50%"}}
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "3":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                                  image: false, width: "50%"},
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                                  image: false, width: "50%"}}
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "4":
          var options = {
           sections: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                       image: me.generateImage(95, 115, d[0].AgentPhoto, true), width: 355},
                      {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                       image: me.generateImage(95, 115, d[1].AgentPhoto, true), width: 354},
                      {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary.replace(/\+1/g,""), title: d[2].AgentTitle, email: d[2].AgentEmail, url:   d[2].AgentUrl,
                       image: me.generateImage(95, 115, d[2].AgentPhoto, true), width: 355}]
          }; 
          me.renderSection(section, "#agentlayout2", options, "agent");
        break;
        case "5":
          var options = {
           sections: { left: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, url: d[0].AgentUrl,
                              image: false, width: 355 },
                             {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail, url: d[1].AgentUrl,
                              image: false, width: 354},
                             {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary.replace(/\+1/g,""), title: d[2].AgentTitle, email: d[2].AgentEmail, url: d[2].AgentUrl,
                              image: false, width: 355}], 
                       right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
    }
  },
  textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = el.html();

        content = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");
        var html ='<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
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

       // if(main.find(".js-message"))
       //   content = me.limitWords(content, me.template.wordsnumber);

        el.empty().html(content + me.editTextButton);
          $(".js-edit-box").remove();
        });
   },
"html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
  '<tr>' +
    '<td>' +
      '<table bgcolor="#FFF" class="js-main-container" align="center" width="1335" border="0" cellpadding="0" cellspacing="0">'+
        '<tr>'+
          '<td valign="top">' +
            // #page 1
            '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr class="js-rotate-page">' +
                '<td valign="top">' +

                  '<table style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF;display:block;" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
                    '<tr class="js-images">' +
                      '<td valign="top">' +

                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr>'+
                            '<td class="js-small-image" width="449" style="padding: 24px 12px 24px 24px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                            '</td>'+
                            '<td class="js-small-image" width="437" style="padding: 24px 12px 24px 12px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                            '</td>'+
                            '<td class="js-small-image" width="449" style="padding: 24px 24px 24px 12px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                            '</td>'+
                          '</tr>'+
                        '</table>'+

                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr>'+
                            '<td width="50%" valign="top" style="padding:0 12px 9px 24px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                    '<tr>'+
                                        '<td class="js-big-image js-drop-zone" height="475" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                            'Drop image here'+
                                        '</td>'+
                                    '</tr>'+
                                    '<tr class="js-keep-section" data-id="0">'+
                                      '<td width="100%" valign="top" style="padding:5px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+   
                                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                          '<tr>'+
                                            '<td valign="top" width="70%" style="font-size: 19pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;" align="left">' +
                                              '<div data-id="5" edit-align="left" class="js-new-edit" style="color: #002B5E; margin: 10px 0 0 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; float:left;">www.deckerbullocksir.com</div>' + 
                                            '</td>' +
                                            '<td class="js-edit-text edit-text" type="custom" valign="top" width="30%" style="color: #002B5F;font-size: 19pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;" align="right">' + 
                                              '<div style="margin: 10px 0 0 0;" class="js-property-price"></div>' +
                                            '</td>'+
                                          '</tr>'+
                                        '</table>'+
                                      '</td>'+
                                    '</tr>'+  
                                '</table>'+
                            '</td>'+

                            //this section should be kept when changing image layouts
                            '<td class="js-keep-section" data-id="1" width="50%" valign="top" style="padding:0 24px 17px 12px; color: #002B5F;">'+
                                '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr class="js-text">' +
                                  '<td width="100%">' +
                                    '<table border="0" cellpadding="0" cellspacing="0">' +
                                      '<tr>'+ 
                                        '<td width="100%" valign="top" height="290" style="line-height: 18pt; font-size: 14pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: rgb(0, 43, 94); text-align:left;">' + 
                                          '<div data-id="7" type="property-description" words="120" wpl="20" class="js-new-edit"></div>' + 
                                        '</td>'+
                                      '</tr>' + 
                                    '</table>' +
                                  '</td>' +
                                '</tr>' +
                                '<tr class="js-agents"></tr>'+
                                '</table>'+ 
                            '</td>'+

                          '</tr>'+ 
                        '</table>'+

                      '</td>' +
                    '</tr>' +
                    //footer: nothing to do here
                    '<tr>' +
                      '<td valign="top">' +
                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                              '<td valign="middle" style="padding: 15px 30px 15px;">'+
                                  '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                      '<tr style="font-size:16px;">'+
                                          '<td valign="middle" width="50%" align="left" style="border:none; color: rgba(255, 255, 255, 0.8); font-size:8pt; line-height: 10pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                          '<span>This material is based upon information which we consider reliable, but because it has been supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions andchanges including price or withdrawal without notice. ©MMXVI Sotheby\'s International Realty Affiliates LLC. All Rights Reserved.Sotheby\'s International Realty is a licensed trademark to Sotheby\'s International Realty Affiliates LLC. An Equal Opportunity Company.Equal Housing Opportunity. Each Office is Independently Owned and Operated. If your property is listed with a real estate broker, please disregard. It is not our intention to solicit the offerings of other real estate brokers. We are happy to work with them and cooperate fully.</span>'+
                                          '</td>'+
                                          '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;">'+
                                          '</td>'+
                                      '</tr>'+
                                  '</table>'+
                              '</td>'+
                            '</tr>'+
                        '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</table>'+

                '<td>'+
              '</tr>'+
            '</table>'+
            // /page 1

            // #page 2
            '<table class="js-multiple-page multiple-page" active="true" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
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
                  '<table width="100%" height="134" class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E" style="background-color: #002B5E;" align="center" border="0" cellpadding="0" cellspacing="0">'+
                    '<tr>'+
                      '<td width="80%" valign="middle" style="padding: 16px 0px 16px 30px;">'+
                        '<table  width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>'+
                            '<td class="js-edit-text edit-text" type="custom" valign="middle" width="100%" align="left" style="font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:25pt; color:#FFFFFF;">'+
                              '<div class="js-property-address1" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:920px;"></div>' +
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="js-edit-text edit-text" type="custom" valign="middle" width="100%" align="left" style="font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:22pt; color:#FFFFFF; color: rgba(255, 255, 255, 0.5);">'+
                              '<div class="js-property-address1"  style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:920px;"></div>' +
                            '</td>'+
                          '</tr>'+
                        '</table>'+
                      '</td>'+

                      '<td width="20%" valign="middle" style="padding: 16px 30px 16px 0px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>'+
                            '<td class="js-header-logo" valign="top" width="100%" height="100" align="right" style="color:#FFFFFF;"></td>'+
                          '</tr>'+
                        '</table>'+
                      '</td>'+

                    '</tr>'+
                  '</table>'+
                '</td>'+ 
              '</tr>'+
            '</table>'+
            // /page 2

            // #page 3
            '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFFFFF" page-number="1" active="false" align="center" bgcolor="#FFFFFF" width="100%" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr>' +
                '<td valign="top">' +
                  '<table border="0" cellpadding="0" cellspacing="0" width="1335" >' +

                    '<tr>' +
                      '<td valign="top">' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%" >' +

                          '<tr style="border:0;">' +
                            '<td style="border:0; margin: 5px 0;">' +
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr>' +
                                  '<td width="50%" style="padding: 24px 12px 12px 24px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
                                      '<tr>' +
                                        '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                      '</tr>' +
                                    '</table>' +
                                  '</td>' +

                                  '<td width="50%" style="border:0; padding: 24px 24px 12px 12px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
                                      '<tr>' +
                                        '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                      '</tr>' +
                                    '</table>' +
                                  '</td>' +
                                '</tr>' +
                              '</table>' +
                            '</td>' +
                          '</tr>' +

                          '<tr style="border:0;">' +
                            '<td style="border:0; margin: 5px 0;">' +
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr>' +
                                  '<td width="50%" style="padding: 12px 12px 24px 24px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
                                      '<tr>' +
                                        '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                      '</tr>' +
                                    '</table>' +
                                  '</td>' +

                                  '<td width="50%" style="border:0;padding: 12px 24px 24px 12px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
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

                  '</table>' +
                '</td>' +
              '</tr>' +  
            '</table>'+
            // /page 3

            // #page 4
            '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" active="false" align="center" bgcolor="#FFF" width="100%" border="0" cellpadding="0" cellspacing="0">' +
              '<tr>'+ 
                '<td valign="top">'+
                  '<table width="100%" height="234" border="0" cellspacing="0" cellpadding="0">'+ 
                    '<tr>'+ 
                      '<td valign="top"  width="100%"  style="padding: 24px 0 11px; vertical-align:top;">'+
                        '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                          '<tr>'+ 
                            '<td class="js-edit-text edit-text" type="custom" valign="top" width="100%" align="center" style="color: #002B5E; padding:0 24px 12px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:25pt;">'+
                              '<div class="js-property-address1" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:1200px;"></div>' +
                            '</td>'+
                          '</tr>'+
                          '<tr>'+ 
                            '<td width="100%" valign="top" height="140" style="padding:0 24px 12px; line-height: 18pt; font-size: 14pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: rgb(0, 43, 94); text-align:left;">' + 
                              '<div data-id="3" type="property-description" words="100" wpl="20" class="js-new-edit"></div>' + 
                            '</td>'+ 
                          '</tr>' + 
                        '</table>' +
                      '</td>'+ 
                    '</tr>' + 
                  '</table>' +
                '</td>' +
              '</tr>' + 
              '<tr>'+ 
                '<td valign="top" style="padding: 0 24px 24px 24px">'+
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+ 
                      '<tr>' + 
                        '<td class="js-big-image js-drop-zone" width="100%" height="769" bgcolor="#DDD" align="center" style="vertical-align:middle; color:#FFFFFF; font-size:12px;">'+
                          'Drop image here'+
                        '</td>'+  
                      '</tr>'+
                    '</table>' +
                '</td>' +
              '</tr>' + 
            '</table>' +
            // /page 4
          '</td valign="top">' +
        '</tr>'+
      '</table>' +
    '<td>' +
  '</tr>' + 
'</table>'
}