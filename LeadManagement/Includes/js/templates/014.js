var template = {                   
  "version": 2.1,                  
  "documenttype":"flyer",          
  "templayouts": { 
    "agent": 0,                   
    "text": 0                      
  },
  "imageasbackground": true,
  "multipleagents": true,          
  "pdfsettings": {
    "page-height" : "8.63in",     
    "page-width" : "11.13in", //1335px 
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Medium', file: 'BentonSans-Medium.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image":{
        "active":true,
        "availableOnPage": 2,
        "layouts":[
          {"id":0, "active":true ,  "name":"4 images"},
          {"id":1, "active":false , "name":"5 images"},
          {"id":2, "active":false , "name":"3 images"},
          {"id":3, "active":false , "name":"2 images"}
        ]
      },
      "text":{
        "active":false,
        "availableOnPage": 2,
        "layouts":[
          {"id":0, "active":true ,  "name":"10pt with 13pt leading"},
          {"id":1, "active":false , "name":"8pt with 11pt leading (big)"},
          {"id":2, "active":false , "name":"2 Columns"},
          {"id":3, "active":false , "name":"Bulleted list"},
          {"id":4, "active":false , "name":"8pt with 11pt leading (small)"}
        ]
      },
      "agent": {
        "active":false,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"one agent"},
            {"id":1, "active":false, "name":"2 agents"},
            {"id":2, "active":false, "name":"3 agents"}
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
    "image":          'content1',
    "footer":         'content1',
    "imagepagetwo":   'content2',
    "header":         'content2'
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
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': 'www.deckerbullocksir.com',
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 3,
      'text': "• <br>• <br>• <br>• <br>• <br>• <br>",
      'type': "bulleted-list",
      'fontSize': 14,
      'lineHeight': 18
    },{
      'id': 4,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 5,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 6,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 7,
       'text': '',
      'type': "multiple-row"
    }];

    //load each section
    me.template.changeImageLayout("0", me, true); 
    me.template.changeFooterLayout("0", me, true);
    me.template.pageTwoImageLayout(me);
    me.template.changeHeaderLayout(me);
  },
  //-------------sections--------------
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
          var size = [448, 599, 290, 389]; 
          var images = me.renderImage(size);
          var options = {
            "small": { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '50px 15px 30px 54px', containerwidth: '458'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '50px 15px 30px 15px', containerwidth: '419'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '50px 54px 30px 15px', containerwidth: '458'}] 
                    },
            "IMAGE": { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
            "text0": me.textEditorCollection[0],
            "text1": me.textEditorCollection[1],
            "text2": me.textEditorCollection[2],
            "agent": me.template.agentOptions(me, agentData[0], showImage, 100, 120, 0, "100%") 
          };
          me.renderSection(section, "#imagelayout1", options, "image");
          me.addSectionToKeep();
      break;
      case "1":
          var size = [448, 599, 290, 284]; 
          var images = me.renderImage(size);
          var options = {
            small: { images: [{height: size[2], width: size[3],   url: images[1], urlO: me.cachedImages[1], padding: '50px 15px 30px 54px', containerwidth: '353'},
                              {height: size[2], width: size[3],   url: images[2], urlO: me.cachedImages[2], padding: '50px 15px 30px 15px', containerwidth: '314'},
                              {height: size[2], width: size[3],   url: images[3], urlO: me.cachedImages[3], padding: '50px 15px 30px 15px', containerwidth: '314'},
                              {height: size[2], width: size[3]+1, url: images[4], urlO: me.cachedImages[4], padding: '50px 54px 30px 15px', containerwidth: '354'}] 
                    },
            IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] }
          };
          me.renderSection(section, "#imagelayout1", options, "image");
          me.addSectionToKeep();
      break;
      case "2":
          var size = [768, 599, 290, 284]; 
          var images = me.renderImage(size);
          var options = {
            IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
            small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '50px 15px 30px 15px', containerwidth: '314'},
                              {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '50px 54px 30px 15px', containerwidth: '354'}] 
                    }
          };
          me.renderSection(section, "#imagelayout2", options, "image");
          me.addSectionToKeep();
      break;
      case "3":
          var size = [768, 599, 290, 599]; 
          var images = me.renderImage(size);
          var options = {
            IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
            small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '50px 54px 30px 15px', containerwidth: '100%'}] }
          };
          me.renderSection(section, "#imagelayout2", options, "image");
          me.addSectionToKeep();
      break;
    }
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");

    switch (layout) {
      case "0":
        me.textEditorCollection[2].fontSize = 14;
        me.textEditorCollection[2].lineHeight = 18;
        var options = {
          "text2": me.textEditorCollection[2]
        }; 
        me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
        me.textEditorCollection[2].fontSize = 12;
        me.textEditorCollection[2].lineHeight = 16;
        var options = {
          "text2": me.textEditorCollection[2]
        };
        me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "2":
        me.textEditorCollection[2].fontSize = 14;
        me.textEditorCollection[2].lineHeight = 18;
        var options = {
          "text2": me.textEditorCollection[2],
          "text3": me.textEditorCollection[3]
        };
        me.renderSection(section, "#textlayout2", options, "text");
      break;
      case "3":
        var options = {
          "text3": me.textEditorCollection[3]
        }; 
        me.renderSection(section, "#textlayout3", options, "text");
      break;
      case "4":
        me.textEditorCollection[2].fontSize = 12;
        me.textEditorCollection[2].lineHeight = 16;
        var options = {
          "text2": me.textEditorCollection[2]
        };
        me.renderSection(section, "#textlayout1", options, "text");
      break;
    }
  },
  changeFooterLayout: function(layout, me, add){
    me.renderSection(add, null, { "logo": { "url": me.currentTemplateParams.LogoURL}}, "footer");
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
              "agent": me.template.agentOptions(me, agentData[0], showImage, 100, 120, 0, "50%") 
            };

            me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case 1:
            options = {
                left: { 
                  "agent": me.template.agentOptions(me, agentData[0], showImage, 100, 120, 0, "50%") 
                },
                right: { 
                  "agent": me.template.agentOptions(me, agentData[1], showImage, 100, 120, 1, "50%") 
                }
            }; 
            me.renderSection(section, "#agentlayout2", options, "agent");
          break;
          case 2:
            options = {
              sections: [{
                "agent": me.template.agentOptions(me, agentData[0], showImage, 95, 115, 0, 355)
              },{
                "agent": me.template.agentOptions(me, agentData[1], showImage, 95, 115, 1, 354)
              },{
                "agent": me.template.agentOptions(me, agentData[2], showImage, 95, 115, 2, 355)
              }]
            }; 
            me.renderSection(section, "#agentlayout3", options, "agent");
          break;
      }
      me.addAgentEditButtons();
    },
  pageTwoImageLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 896, "width": 1335 }
    };
    me.renderSection(true, null, options, "imagepagetwo");
  },
  changeHeaderLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      'text4': me.textEditorCollection[4],
      'text5': me.textEditorCollection[5],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(true, null, options, "header");
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    // var imageWidth = 100,
    //     imageHeight = 120;

    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'image': agent.AgentPhoto,//(agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true,'','',true),
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return modifier(agent);
  }
}
