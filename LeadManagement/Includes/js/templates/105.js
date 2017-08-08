var template = {                   
  "version": 2.1,                  //version 1.2; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "17.13in",     //1124
    "page-width" : "11.13in",     //1449
    "page-count" : 4
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "fonts": [{name: 'MinionPro', file: 'MinionPro-Regular.ttf'},
            {name: 'GillSansMT', file: 'GillSansLight.ttf'}],
  "menu": {
      "header":false,
      "image":{
        "active":true,
        "availableOnPage": 2,
        "layouts":[
          {"id":0, "active":true ,  "name":"4 images"},
          {"id":1, "active":false , "name":"3 images"}
        ]
      },
      "text":false,
      "agent": {
        "active":false,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-only"}
          ]
        }
      },
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "pageoneimageone":'content1',
    "pagetwoimageone":'content2',
    "image":          'content2',
    "pagethreeimageone":'content3'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [
      {
        'id': 0,
        'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
        'type': "single-row"
      },{
        'id': 1,
        'text': me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr,
        'type': "single-row"
      },{
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
        'height': 286
      },{
        'id': 3,
        'text': me.listingData.websiteURL,
        'type': "single-row",
        'height': 51
      },{
        'id': 4,
        'text': me.agentData.AgentEmail,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': "Subhead is Positioned Here",
        'type': "single-row",
        'height': 47
      },{
        'id': 6,
        'text': "371 Characters, 56 Words. This private, sprawling compound nestled in a quiet valley off Sil-verado Trail was purchased in 2009 and fully renovated into a remarkably flexible property-intimate for its owners but grand enough for large-scale entertaining. With approximately 4.65 acres and a total of eight bedrooms across two buildings, the property offers refined wine.",
        'type': "property-description",
        'height': 47
      }
    ];

    //load each section
    me.template.PageOneImageOne(me);
    me.template.PageTwoImageOne(me);
    me.template.PageThreeImageOne(me);
  },
  //-------------sections--------------
  PageOneImageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 947, "width": 1449 },
      "Text0": me.textEditorCollection[0],
      "Text1": me.textEditorCollection[1],
      "Logo": { "url": p.LogoURL, "width": 359, "height" : 70 }
    };
    me.renderSection(true, null, options, "pageoneimageone");
  },
  PageThreeImageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 947, "width": 1449 },
      "text5": me.textEditorCollection[5],
      "text6": me.textEditorCollection[6]
    };
    me.renderSection(true, null, options, "pagethreeimageone");
  },
  PageTwoImageOne : function (me){
    var p = me.currentTemplateParams;
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData];
    var showImage = true;
    me.storeImages();
    me.storeSectionToKeep();
    //          H  , W   , h  , w 
    var size = [351, 635, 274, 415]; 
    var images = me.renderImage(size);
    var options = {
      "small": { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '65px 0px  33px 65px'},
                          {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '65px 34px 33px 34px'},
                          {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '65px 65px 33px 0px'}] 
                      }, 
      "IMAGE": { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
      "text2": me.textEditorCollection[2],
      "text3": me.textEditorCollection[3],
      "agent": me.template.agentOptions(me, agentData[0], showImage, 130, 145, 0, "100%"),
      "logo" : { "url": me.currentTemplateParams.LogoURL,  "width": 359, "height" : 70 }
    };
   
    me.renderSection(true, null, options, "pagetwoimageone");
    me.addSectionToKeep();
  },
  changeImageLayout: function (layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible");
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData];
    var showImage = true;

    //the images section containes other sections as property description and agent data so
    //we to keep those sections to add them back after new image layout is added
    me.storeImages();
    me.storeSectionToKeep();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [351, 635, 274, 415]; 
            var images = me.renderImage(size);
            var options = {
              "small": { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '65px 0px  33px 65px'},
                                  {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '65px 34px 33px 34px'},
                                  {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '65px 65px 33px 0px'}] 
                              }, 
            };
            me.renderSection(section, "#imagelayout1", options, "image");
            me.addSectionToKeep();
        break;
        case "1":
            //          H  , W   , h  , w 
            var size = ['', '', 274, 635]; 
            var images = me.renderImage(size);
            var options = {
                "small": {
                    images: [{
                            height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '65px 33px 33px 65px'
                        },
                        {
                            height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '65px 65px 33px 10px'
                        }
                    ]
                },
            };
            me.renderSection(section, "#imagelayout1", options, "image");
            me.addSectionToKeep();
        break;
    }
  },
  changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout);

      if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
      if (action=="content") me.selectedAgentContent = layout;

      var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
      switch (parseInt(me.selectedAgentLayout)) {
          case 0:

            options = { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 80, 102, 0, "50%") 
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            me.modal.find(".js-edit-text:visible").append(me.editTextButton);
            me.bindEditButtonEvent();
          break;
          case 1:
            options = {
                left: { 
                  "agent": me.template.agentOptions(me, agentData[0], showImage, 80, 102, 0, "50%") 
                },
                right: { 
                  "agent": me.template.agentOptions(me, agentData[1], showImage, 80, 102, 1, "50%") 
                }
            }; 
            me.renderSection(section, "#agentlayout2", options, "agent");
            me.modal.find(".js-edit-text:visible").append(me.editTextButton);
            me.bindEditButtonEvent();
          break;
      }
      //me.addAgentEditButtons();
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': "m: "+agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'phoneOffice': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'AdvertiserName':"Golden Gate Sotheby's International Realty",
        'address':agent.AgentAddressHTML.replace(/<br\s*\/?>/gi,'\n'),
        'title': agent.AgentTitle, 
        'email': "e: "+agent.AgentEmail, 
        'websiteURL': "w: "+agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth
      }
    };
    return modifier(agent);
  },
  textEditor: function(e, me) {
    var el = $(e.currentTarget),
      content = '',
      listingData = me.listingData;

      var clssName = "."+el.data("value");
    var x = [],
      y = ["Name" , "AdvertiserName", "Address", "Phone", "email", "websiteURL", "title"],
      i;

    // $.each($(".js-agent-details tr"), function(index, value) {

    //   y[index] = $(value).find("td:first-child").find("div").first().text();
    // });

    var count = 0;
    $.each($(clssName+" tr"), function(index, value) {
     $(value).find("td").each(function(index1, value1) {
        $(value1).find("div").each(function(index2, value2) {          
          x[count] = $(value2).text();
          //alert(count +"- "+ $(value2).text())
          count++;
        });
      });
    });

    for (i = 0; i < x.length; i++) {
      content += '<div width="100%"><input style="width:100%;" placeholder="' + y[i] + '" type="text" value="' + x[i] + '"/></div>';
    };

    var html = '' +
      '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
      '<div class="wrap-btn">' +
      '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
      '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
      '</div>' 
    '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
      $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function() {
      $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function() {
      $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function() {
      var content = '',
        i = 0,
        j = 0,
        x = [],
        y = [],
        color;
      $.each($(".js-editing-textarea > div"), function(index, value) {
          x[index] = $(value).find('input').val();
      });
      $(".js-edit-box").remove();
      
      content = "<tr>"+
                  "<td align=left valign=top>"+  
                    "<div style='word-break:break-word; color:#000; font-weight: bold; font-size: 20px; line-height:21px; font-family: MinionPro;'>"+x[0]+"</div>"+
                    "<div style='word-break:break-word; color:#333333;font-weight: normal; font-size: 19px; line-height:20px; font-family: MinionPro;'>"+x[1]+"</div>"+
                   " <div style='word-break:break-word; color:#333333 ;font-size: 17px; line-height:19px; font-family: MinionPro;'>"+x[2]+"</div>"+
                 " </td>"+
                "</tr> "+
                "<tr>"+
                  "<td align=left valign=bottom style='padding-top:21px;'>"+
                    "<div style='word-break:break-word; color:#333333 ; font-size:17px; line-height:19px; font-family: MinionPro;'>"+x[3]+"</div>"+
                    "<div style='word-break:break-word; color:#333333 ; font-size:17px; line-height:19px; font-family: MinionPro; padding-top:0px;word-spacing: 5px;'>"+x[4]+"</div>"+
                    "<div style='word-break:break-word; color:#333333 ; font-size:17px; line-height:19px; font-family: MinionPro;'>"+x[5]+"</div>"+
                    "<div style='word-break:break-word; color:#333333 ; font-size:17px; line-height:19px; font-family: MinionPro;position:relative;top:2px;left:19px;'>"+x[6]+"</div>"+
                  "</td>"+
                "</tr>";
      $(clssName+" tbody").empty().html(content);
    });

   
    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}