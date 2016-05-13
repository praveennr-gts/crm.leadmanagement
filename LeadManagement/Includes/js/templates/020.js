//Warburg Listing Showsheet
var template = {
  "version": 1.2,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "pdfsettings": {
    "page-height" : "11in",   //1449px
    "page-width" : "8.63in",     //1124px
    "page-count" : 2
  },
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},{name: 'FreigSanMedSC', file: 'FreigSanMedSC.otf'}],
   "wordsnumber": 270, 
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
              "layouts": false
           }
        ]
     },
     {//agent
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
           },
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
     }
    ],
  addData: function(me, data) {
    var listingData = me.listingData;
    var agentData = (data != undefined) ? data : me.agentData;
    var main = $(".js-main-table:visible");
    var el = undefined;
    //Todo this for CLM-2036
    if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
            me.flyerContent.propertyDetail = data;
            main.find($(".js-property-description")).html('<div>' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        };
         el = main.find(".js-header-address1");
        el.empty();
        ((listingData.Neighborhood != '' && listingData.Neighborhood != null) || (listingData.AddrCity != '' && listingData.AddrCity != null) || (listingData.AddrStateAbbr != '' && listingData.AddrStateAbbr != null)) ? el.text( listingData.Neighborhood +', '+listingData.AddrCity +', '+ listingData.AddrStateAbbr) : el.empty();

        el = main.find(".js-header-address2");
        el.empty();
        (listingData.Address != '' && listingData.Address != null) ? el.text( listingData.Address) : el.empty();

        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();

        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();
        
        el = main.find(".js-property-mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text(listingData.IdMLS) : el.empty();
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsFull != '' && listingData.BathsFull != null) ? el.text( listingData.BathsFull) : el.empty();
        
        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty(); 
        
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay): el.text("0"); 

        el = main.find(".js-property-cc");
        el.empty();
        (listingData.MonthlyCCMaintainence != '' && listingData.MonthlyCCMaintainence != null) ? el.text( listingData.MonthlyCCMaintainence) : el.text('$ 0');
        
        el = main.find(".js-property-propertyType");
        el.empty();
        (listingData.DecodePropertyType != '' && listingData.DecodePropertyType != null) ? el.text( listingData.DecodePropertyType) : el.empty();

        el = main.find(".js-property-address1");
        el.text(listingData.Address+ ', ' +listingData.AddrCity+ ', '+ listingData.AddrStateAbbr + ' '+listingData.AddrZip);
        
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
    var n = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? d.length *2 : d.length, i;
    var el = me.modal.find(".js-activate-suboption[element='agent']");
    //based on the number of agents we hide the unavailable options
    for (i = 0; i < el.length; i++){
      if (i >= n){
        $(el[i]).hide();
      }
    };

    var options = {
       sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                          image: (d[0].AgentPhoto == undefined || d[0].AgentPhoto == '') ? false : me.generateImage(130, 145, d[0].AgentPhoto, true), width: "100%" }, 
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
           sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                              image: me.generateImage(130, 145, d[0].AgentPhoto, true), width: "100%" }, 
                      right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "1":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                                   image: false, width: "100%"},
                           right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "2":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, 
                                  image: me.generateImage(130, 145, d[0].AgentPhoto, true), width: 532},
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                                  image: me.generateImage(130, 145, d[1].AgentPhoto, true), width: 532}}
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "3":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                                  image: false, width: 532},
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                                  image: false, width: 532}}
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "4":
          var options = {
           sections: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                       image: me.generateImage(95, 115, d[0].AgentPhoto, true), width: 355, container: 95},
                      {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                       image: me.generateImage(95, 115, d[1].AgentPhoto, true), width: 354, container: 95},
                      {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary.replace(/\+1/g,""), title: d[2].AgentTitle, email: d[2].AgentEmail,
                       image: me.generateImage(95, 115, d[2].AgentPhoto, true), width: 355, container: 95}]
          }; 
          me.renderSection(section, "#agentlayout2", options, "agent");
        break;
        case "5":
          var options = {
           sections: { left: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                              image: false, width: 355 },
                             {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                              image: false, width: 354},
                             {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary.replace(/\+1/g,""), title: d[2].AgentTitle, email: d[2].AgentEmail,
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
            content = '';

        content = el.text().replace(/<br\s*[\/]?>/gi, "\n");

        var html = '' +
            '<div class="js-edit-box edit-box small" style="min-height: 120px;">' +
                '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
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
            var text = $(".js-editing-textarea").val().replace(/\r\n|\r|\n/g , "<br>");
            el.text(text);
            $(".js-edit-box").remove();
        });
    },

"html": '<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
  '<tr>' +
    '<td>' +
      '<table bgcolor="#FFF" class="js-main-container" width="1124" border="0" cellpadding="0" cellspacing="0">'+
        '<tr><td>' +
            '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" align="center" bgcolor="#FFF" width="100%" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr>' +
                '<td valign="top">' +
                  '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                    '<tr><td valign="middle" height="105"></td></tr>'+
                    '<tr >'+
                      '<td class="js-header-logo" valign="middle" height="100"  align="middle" style="border:none;color:#FFFFFF;"></td>'+
                    '</tr>' + 
                    '<tr><td valign="middle" height="50"></td></tr>'+
                    '<tr>'+
                      '<td align="center" valign="top" style="padding:55px">'+
                        '<table bgcolor="#fff" valign="top" align="center" border="0" cellpadding="0" cellspacing="0" style="position:relative" width="100%">'+
                          '<tbody>'+
                            '<tr>'+
                              '<td class="js-drop-zone js-big-image" valign="top" height="1025" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:16px;">Drop image here</td>' + 
                            '</tr>'+
                              '<td style="background: rgba(0, 0, 0, 0.7);color:#FFFFFF; font-size:35px;padding: 25px 0px 25px 0px;position: absolute;bottom: 10%;width: 100%;display:block;line-height:20pt">'+
                                 '<div data-id="0" style="color:#FFFFFF; font-size:28px;display:block;padding-left:40px;font-family:FreigTexProBook" class="js-header-address1 js-new-edit">'+
                                 '</div>'+
                                 '<div data-id="1" style="color:#FFFFFF; font-size:55px;display:block;padding-left:40px;font-family:FreigTexProBook;line-height: 35pt;" class="js-header-address2 js-new-edit">'+
                                '</div>'+
                                '</td>'+
                            '</tr>'+
                          '</tbody>'+
                        '</table>'+
                      '</td>'+
                    '</tr>' +
                  '</table>' +
                '</td>' +
              '</tr>' +
            '</table>' +
            '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="1" active="false" align="center" bgcolor="#FFF" width="100%" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr><td valign="middle" height="100"></td></tr>'+
              '<tr>' +
                '<td valign="top" width="100%">' +
                  '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                    '<tr>'+
                      '<td width="65%" style="padding:50px 50px 0" valign="top" >'+
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%" >' +
                          '<tr>'+
                            '<td class="js-drop-zone js-big-image" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;height:550px;">Drop Image here</td>' +
                          '</tr>'+
                          '<tr><td valign="middle" height="10"></td></tr>'+
                          '<tr>'+
                            '<td class="js-drop-zone js-big-image" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;height:325px;">Drop Image here</td>' +
                          '</tr>'+
                          '<tr><td valign="middle" height="20"></td></tr>'+
                          '<tr bgcolor="#796F6E"><td valign="middle" height="3"></td></tr>'+
                          '<tr><td valign="middle" height="20"></td></tr>'+
                        '</table>' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%" >' +
                          '<tr class="js-agents"></tr>'+
                          '<tr><td valign="middle" height="10"></td></tr>'+
                          // '<tr ><td valign="bottom" style="font-family:FreigTexProBook;font-size:45px;color:#796F6E">Your view is our command.</td></tr>'+
                        '</table>' +
                      '</td>'+
                      '<td width="35%" style="padding:50px 50px 0 0" valign="top">'+
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr>'+
                            '<td align="right" class="js-property-description js-edit-text edit-text" style="font-size:16px;font-family:FreigTexProBook;color: #796F6E;text-align:left"></td>' +
                          '</tr>'+
                          '<tr><td valign="middle" height="10"></td></tr>'+
                          '<tr>'+
                            '<td align="right" style="font-size:12px;font-family:FreigSanMedSC;color: #796F6E;text-align:center;text-transform: uppercase;">'+
                              '<table border="0" cellpadding="3" cellspacing="3" width="100%">' +
                                '<tr bgcolor="#796F6E" height="20">'+
                                  '<td style="font-size:12px;color:#fff;padding: 10px;text-align:center;width:50%" > Bedroom</td>'+
                                  '<td style="font-size:12px;color:#fff;padding: 10px;text-align:center;width:50%"> Baths</td>'+
                                '</tr>'+
                                '<tr bgcolor="#958A88" height="100" style="font-size:60px">'+
                                  '<td style="font-family:FreigTexProBook;color:#fff;padding: 10px;text-align:center;width:50%" class="js-property-bedroom"></td>'+
                                  '<td style="font-family:FreigTexProBook;color:#fff;padding: 10px;text-align:center;width:50%" class="js-property-bathroom"> </td>'+
                                '</tr>'+
                                '<tr bgcolor="#796F6E" height="20">'+
                                  '<td style="font-size:12px;color:#fff;padding: 10px;text-align:left;width:50%width:50%" >Price</td>'+
                                  '<td style="font-family:FreigTexProBook;color:#fff;padding: 10px;text-align:left;" class="js-property-price"></td>'+
                                '</tr>'+
                                '<tr bgcolor="#958A88" height="20">'+
                                  '<td style="font-size:12px;color:#fff;padding: 10px;text-align:left;width:50%">common chgs.</td>'+
                                  '<td style="font-family:FreigTexProBook;color:#fff;padding: 10px;text-align:left;width:50%" class="js-property-cc"> </td>'+
                                '</tr>'+
                                '<tr bgcolor="#796F6E" height="20">'+
                                  '<td style="font-size:12px;color:#fff;padding: 10px;text-align:left;width:50%" >Type</td>'+
                                  '<td style="font-family:FreigTexProBook;color:#fff;padding: 10px;text-align:left;width:50%" class="js-property-propertyType"></td>'+
                                '</tr>'+
                                '<tr bgcolor="#958A88" height="20">'+
                                  '<td style="font-size:12px;color:#fff;padding: 10px;text-align:left;width:50%">sq. feet</td>'+
                                  '<td style="font-family:FreigTexProBook;color:#fff;padding: 10px;text-align:left;width:50%" class="js-property-sqft"> </td>'+
                                '</tr>'+
                                '<tr bgcolor="#796F6E" height="20">'+
                                  '<td style="font-size:12px;color:#fff;padding: 10px;text-align:left;width:50%" > mls</td>'+
                                  '<td style="font-family:FreigTexProBook;color:#fff;padding: 10px;text-align:left;width:50%" class="js-property-mls"></td>'+
                                '</tr>'+
                                '<tr><td valign="middle" height="20"></td></tr>'+
                                
                              '</table>' +
                            '</td>' +
                          '</tr>'+
                        '</table>' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr><td valign="middle" height="50"></td></tr>'+
                          '<tr>'+
                            // '<td valign="bottom" class="js-header-logo" valign="middle" width="200" align="left" style="border:none;color:#E35857;"></td>'+
                          '</tr>' +
                        '</table>' +
                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>' +
              '</tr>' +
              '<tr>'+
                '<td valign="top" width="100%">' +
                  '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                    '<tr>'+
                      '<td width="65%" style="padding: 5px 50px 25px 50px;" valign="top" >'+
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%" >' +
                          // '<tr class="js-agents"></tr>'+
                          // '<tr><td valign="middle" height="10"></td></tr>'+
                          '<tr ><td valign="bottom" style="font-family:FreigTexProBook;font-size:45px;color:#796F6E">Your view is our command.</td></tr>'+
                        '</table>' +
                      '</td>'+
                      '<td width="35%" style="padding: 5px; 50px; 25px; 0;" valign="top">'+
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr>'+
                            '<td valign="bottom" class="js-header-logo" valign="middle" width="200" align="left" style="border:none;color:#E35857;"></td>'+
                          '</tr>' +
                        '</table>' +
                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>' +
              '</tr>'+
              '<tr>'+
                '<td width="100%" valign="top"  style="padding:0 50px;font-family:FreigTexProBook;font-size:10px;color:#796F6E">Warburg Realty Partnership LTD, as the Exclusive Agent, represents the seller of this property. All information in this document is from sources deemed reliable but is subject to errors, omissions, or changes without prior notice. No representation is made as to the accuracy of any information, including, without limitation, any description, amenities, floor plans, measurements or square footage. All information should be independently confirmed and any reliance is solely at buyer’s own risk. Real estate brokers and salespeople affiliated with Warburg Realty are independent contractors and are not employees of Warburg Realty. Equal Housing Opportunity</td>'+
              '</tr>'+
            '</table>' + 
        '</td></tr>' + 
      '</table>' +
    '</td>' +
  '</tr>' +
'</table>'
}