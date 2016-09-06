var template = {
  "version": 1.3,                  //version 1.1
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
  "hasLayoutsInComponentsFolder": true,
  "wordsnumber": 180, 
  "supportForAgentCustomization": true,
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
      "subsections":false
   },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           },
           {
              "title":"content",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"standard a", "action":"content"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"standard b", "action":"content"}
              ]
           }
        ],
        "name": "agent"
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
  addData : function (generateBrochure, data) {
    var listingData = generateBrochure.listingData;
    var agentData = (data != undefined) ? data : generateBrochure.agentData;
    var main = $(".js-main-table:visible");
    var el = undefined;
    var me = generateBrochure;

    me.template.addAgentData(me);
    me.addCustomDetails(listingData);

    //Todo this for CLM-2036
    el = main.find(".js-property-address1");
    el.text(listingData.Address+ ', ' +listingData.AddrCity+ ', '+ listingData.AddrStateAbbr + ' '+listingData.AddrZip);

    el = main.find(".js-property-addrdisplay");
      (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.html(listingData.AddrDisplay): el.remove();

    el = main.find(".js-property-address");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address+" ");

    el = main.find(".js-property-addresszip");
      if (listingData.AddrZip != '' && listingData.AddrZip != null) el.text(listingData.AddrCountry+' '+listingData.AddrZip);

    el = main.find(".js-AgentAddressHTML");
      (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null) ? el.html(agentData.AgentAddressHTML) : el.empty();

    if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
      var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
      me.flyerContent.propertyDetail = data;
      main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
    };

    //95px - 20% = 76
    me.companyLogo(me.agentData, ".js-header-logo", "white","400","76px");
    me.companyLogo(me.agentData, ".js-second-logo", "white",'250px');
  },
  addAgentData : function (me) {
    var section = me.modal.find(".js-agents:visible"),
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : [me.agentData], //use as default the listing agent data (if that is available)
        options = { 
          "agent": me.template.agentOptions(me, agentData[0], false, 80, 102, 0) 
        };
    me.renderSection(section, "#agentlayout1", options, "agent");
  },
  changeAgentLayout : function (layout, documentType, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        layout = parseInt(layout);

    var showingAgent = function(){
      showShowingAgentText ? 
          $.extend(agentData[id], {'ShowingAgent': true}) :
          $.extend(agentData[id], {'ShowingAgent': false});
    };

    if (action=="content") me.selectedAgentContent = layout;

    if (id != undefined){
      if (selectedAgentData != undefined) {
        $.extend(selectedAgentData, { 'AgentName': selectedAgentData.AgentNameFirst +' '+ selectedAgentData.AgentNameLast });
        agentData[id] = selectedAgentData;
      };
      showingAgent();
    };

    var showTitle = (parseInt(me.selectedAgentContent) == 0) ? false : true;
    switch (parseInt(me.selectedAgentLayout)) {
        case 0:
          options = { 
            "agent": me.template.agentOptions(me, agentData[0], showTitle, 80, 102, 0) 
          };
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
    }
    me.addAgentEditButtons();
  },
  agentOptions: function(me, agent, showTitle, imageWidth, imageHeight, id){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': showTitle ? agent.AgentTitle : false, 
        'email': agent.AgentEmail, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '') ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true)
      }
    };
    return modifier(agent);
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
     '<table bgcolor="#FFF" class="js-main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
       '<tr>'+
         '<td>' +
          //1st page
           '<table class="js-multiple-page multiple-page" page-number="0" active="true" width="1124" height="733" border="0" cellpadding="0" cellspacing="0" style="background-color: #4CB9D4;">' + 
                '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                    '<td valign="middle">'+
                        '<table width="99%" border="0" cellpadding="0" cellspacing="0" style="height:110px;">'+
                            '<tr>'+
                               '<td align="left" width="70%">' +                                                 
                                  '<table class="js-property-details" width="100%" border="0" cellspacing="0" cellpadding="0">' +  
                                      '<tr>'+ 
                                        '<td  class="js-edit-text edit-text" type="custom" width="100%" style="font-size: 22px;padding:0px 20px 10px; font-family:sans-serif; color: #FFF; text-align:left;">'+
                                          '<div class="js-property-addrdisplay">'+
                                          '</div>'+
                                        '</td>'+ 
                                     '</tr>' + 
                                     '<tr>'+ 
                                        '<td class="js-edit-text edit-text" type="custom" width="100%" style="font-size: 16px;padding:0px 20px 10px; font-family:sans-serif; color: #FFF; text-align:left;">'+
                                          '<div class="js-property-address1">'+
                                          '</div>'+
                                        '</td>'+ 
                                     '</tr>' + 
                                  '</table>' +
                                '</td>' +
                                '<td class="js-header-logo" valign="middle" align="right" style="border:none;color:#FFFFFF;">'+
                                '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr>' +
                   '<td class="js-big-image js-drop-zone" valign="middle" align="center" width="100%" height="100%" style="color:#FFFFFF; font-size:15px;" bgcolor="#DDD">Drop Images Here'+
                   '</td>'+
                '</tr>' +

            '</table>' +
            //1st page end
                
            //2nd page
             '<table class="js-multiple-page multiple-page" page-number="1" active="false" align="center" width="1124" height="733" border="0" cellpadding="0" cellspacing="0"  style="background-color: #FFFFFF;">' + 
               '<tr>' +
                 '<td valign="top" style="padding:45px;">' +

                    //1st half
                    '<table align="left" border="0" cellpadding="0" cellspacing="0" width="50%" height="100%" style="float:left;border-right:2px dotted #000000;padding-right:5px;"> ' +
                      
                         '<tr>' +
                           '<td valign="top">' +
                                                 
                              '<table width="95%" border="0" cellspacing="0" cellpadding="0" >' +  
                                  '<tr>'+ 
                                    '<td width="100%" style="padding:5px 0 10px; font-family:sans-serif;font-weight:lighter 300; color: #002B5E; font-size: 17px; text-align:left;word-spacing: 0;text-align:justify">'+
                                      '<div class="js-property-description">'+
                                      '<span>Click here to Edit-Text</span>'+
                                      '</div>'+
                                    '</td>'+ 
                                 '</tr>' + 
                               '</table>' +

                          '</td>' +
                        '</tr>' +

                         '<tr>'+
                          '<td valign="bottom">'+
                            '<table align="left" width="95%" border="0" cellpadding="0" cellspacing="0">'+
                                '<tr class="js-agents"></tr>'+
                                '<tr>'+
                                  '<td width="100%" align="left" style="font-family:sans-serif;color: #002B5E; font-size: 10px; letter-spacing: 0.9px;text-align:justify;">This material is based upon information which we consider reliable, but because it has been supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes including price or withdrawal without notice. ©MMXVI Sotheby\'s International Realty Affiliates LLC. All Rights Reserved. Sotheby\'s International Realty is a licensed trademark to Sotheby\'s International Realty Affiliates LLC. An Equal Opportunity Company.  Equal Housing Opportunity. Each Office is Independently Owned and Operated. If your property is listed with a real estate broker, please disregard. It is not our intention to solicit the offerings of other real estate brokers. We are happy to work with them and cooperate fully. If your home is currently listed with another agent this is not intended as a solicitation.'+
                                  '</td>'+
                              '</tr>'+
                          '</table>'+
                         '</td>'+
                       '</tr>' + 

                      '</table>' + 
                      //1st half end

                      //2nd half
                      '<table border="0" cellpadding="0" cellspacing="0" width="50%" height="100%" style="float:left;padding-left:10px;"> ' +
                         
                         '<tr>' +
                            '<td valign="middle" align="left" style="height:85px;padding-left:8px;">' +
                               '<table border="0" cellpadding="0" cellspacing="0">'+
                                  '<tr>'+
                                      '<td class="js-second-logo" valign="middle" style="padding:15px;background-color: #002B5E;">'+
                                      '</td>'+
                                  '</tr>'+
                                '</table>'+
                            '</td>'+
                         '</tr>'+ 

                         '<tr>'+
                           '<td valign="top" class="js-edit-text edit-text" type="custom" style="font-family:sans-serif; color: #002B5E; font-size: 20px; text-align: left; padding:5px 5px 5px 30px;min-height:60px;height:60px;padding-left:5px;" >'+
                             '<div width="100%" class="js-AgentAddressHTML" ></div>'+
                           '</td>'+
                         '</tr>' +

                          '<tr>' +
                           '<td valign="top">' +
                                                 
                              '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                                  '<tr>'+ 
                                    '<td width="100%" style="padding:5px 0 10px; font-family:sans-serif;font-weight:lighter 300; color: #002B5E; font-size: 17px; text-align:left;word-spacing: 0;padding-left:8px;text-align:justify">'+
                                      '<div>'+
                                      '</div>'+
                                    '</td>'+ 
                                 '</tr>' + 
                               '</table>' +

                          '</td>' +
                        '</tr>' +

                      '</table>' + 
                      //2nd half end

                  '</td>' +
                '</tr>' +
              '</table>' + 
              //2nd page end

         '</td>' +
        '</tr>' +
      '</table>' + 
    '</td>' +
  '</tr>' +
'</table>'
}