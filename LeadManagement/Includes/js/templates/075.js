var template = {                   
  "version": 2.1,                  //version 2.1; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "5.63in",     
    "page-width" : "8.63in",
    "page-count" : 2
  },
   "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Bold', file: 'BentonSans-Bold.otf'},
            {name: 'BentonSans-Light', file: 'BentonSans-Light.otf'},
            {name: 'MercuryDisplayBold', file: 'MercuryDisplayBold.otf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image": false,
      "text": false,
      "agent": {
        "active": true,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"}
          ]
        }
      },
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "image":  'content2',
    "text":   'content3',
    "agent":  'content3',
    "custom": 'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.AddrCity,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
      'text': 'Offered at ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text': AD.AgentAddressHTML + '<br>' + AD.AgentPhoneOffice + '<br>' + AD.AgentUrl,
      'type': "property-description"
    }, {
      'id': 5,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 6,
      'text': me.listingData.AddrCity,
      'type': "single-row"
    },{
      'id': 7,
      'text': "JUST LISTED",
      'type': "single-row"
    }];
    //load each section
    // me.template.changeImageLayout("0", me, true); 
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("0", me, true, "layout"); //agent layout has the description text
    me.template.customTextLayout(me);
  },

  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'logo': { 'url': p.LogoURLWhite}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;
    me.storeImages();
    //          H  , W   
    // var size = [585, 1074]; 
    var size = [584, 695, 290, 375]; 
    var images = me.renderImage(size);
    var options = {
      'title': me.textEditorCollection[7],
      'small': { 
        images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[0], containerwidth: size[3]+2, padding: '0 0 2px'},
                {height: size[2]+1, width: size[3], url: images[2], urlO: me.cachedImages[1], containerwidth: size[3]+2, padding: '2px 0 0' }
                ]
              },
      'big': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[2]+2}
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    var options = {
      'text5': me.textEditorCollection[5],
      'text6': me.textEditorCollection[6],
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"),
        options, agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout), showTitle;

    switch (parseInt(layout)) {
      case 0:
        options = {
          "agent": me.template.agentOptions(me, agentData[0], true, 90, 130, 0, "100%") 
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
        break;
      case 1:
        options = {
          "leftAgent": me.template.agentOptions(me, agentData[0], false, 80, 120, 0, "50%"),
          "rightAgent": me.template.agentOptions(me, agentData[1], false, 80, 120, 1, "50%")
        }; 
        me.renderSection(section, "#agentlayout2", options, "agent");
        break;
    }
  },

  customTextLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { "url": p.LogoURLDark},
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },

  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      console.log(agent.AgentPhoto)
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url'  : agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return modifier(agent);
  }
}