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
    "page-height" : "8.63in",     //1124
    "page-width" : "11.13in",     //1449
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "fonts": [{name: 'MinionPro', file: 'MinionProRegular.otf'},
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
    "pageagentone":'content3'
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
        'height': 290
      },{
        'id': 3,
        'text': me.listingData.websiteURL,
        'type': "single-row",
        'height': 47
      },{
        'id': 4,
        'text': me.agentData.AgentEmail,
        'type': "single-row",
        'height': 47
      }
    ];

    //load each section
    me.template.PageOneImageOne(me);
    me.template.PageTwoImageOne(me);
  },
  //-------------sections--------------
  PageOneImageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 956, "width": 1449 },
      "Text0": me.textEditorCollection[0],
      "Text1": me.textEditorCollection[1],
      "Logo": { "url": p.LogoURL, "width": 359, "height" : 70 }
    };
    me.renderSection(true, null, options, "pageoneimageone");
  },
  PageTwoImageOne : function (me){
    var p = me.currentTemplateParams;
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
    var showImage = true;
    me.storeImages();
    me.storeSectionToKeep();
    //          H  , W   , h  , w 
    var size = [351, 635, 279, 413]; 
    var images = me.renderImage(size);
    var options = {
      "small": { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '65px 33px 33px 65px'},
                                  {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '65px 33px 33px 0px'},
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
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
    var showImage = true;

    //the images section containes other sections as property description and agent data so
    //we to keep those sections to add them back after new image layout is added
    me.storeImages();
    me.storeSectionToKeep();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [279, 635, 279, 413]; 
            var images = me.renderImage(size);
            var options = {
              "small": { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '65px 33px 33px 65px'},
                                  {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '65px 33px 33px 0px'},
                                  {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '65px 65px 33px 0px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
            me.addSectionToKeep();
        break;
        case "1":
            //          H  , W   , h  , w 
            //var size = [279, 635, 276, 643,'',627]; 
            var size = [279, 635, 279, 413]; 
            var images = me.renderImage(size);
            var options = {
              "small": { images: [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1], padding: '65px 33px 33px 65px'},
                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2], padding: '65px 65px 33px 0px'}] 
                      }        
            };
            me.renderSection(section, "#imagelayout1", options, "image");
            me.addSectionToKeep();
        break;
    }
  },
  changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        layout = parseInt(layout);

      var showingAgent = function(){
        showShowingAgentText ? 
            $.extend(agentData[id], {'ShowingAgent': true}) :
            $.extend(agentData[id], {'ShowingAgent': false});
      };

      if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
      if (action=="content") me.selectedAgentContent = layout;

      if (id != undefined){
        if (selectedAgentData != undefined) {
          $.extend(selectedAgentData, { 'AgentName': selectedAgentData.AgentNameFirst +' '+ selectedAgentData.AgentNameLast });
          agentData[id] = selectedAgentData;
        };
        showingAgent();
      };

      var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
      switch (parseInt(me.selectedAgentLayout)) {
          case 0:
            options = { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 80, 102, 0, "50%") 
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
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
          break;
      }
      me.addAgentEditButtons();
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
  }
}