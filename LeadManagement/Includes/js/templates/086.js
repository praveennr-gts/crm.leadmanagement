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
    "page-height" : "6in",     
    "page-width" : "11in",
    "page-count" : 2
  },
  "compatibleWithPM2": true, 
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position
    "text":   'content5',
    "agent":  'content3',
    "custom": 'content4'
  },
  //-------------render--------------
  render : function (me, selector) {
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


    var sqft = 'Approx. ' + me.listingData.SqFeetInteriorDisplay + ' sf living area' + ' + ' + me.listingData.SqFeetInteriorDisplay +' sf lanai' 

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Bedroom + ' ' + 'bedrooms' +' '+ '|' + ' ' + me.listingData.BathsFull + ' ' + 'baths',
      'type': "single-row"
    },{
      'id': 1,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 2,
      'text': 'Listed at ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 3,
      'text':  sqft,
      'type': "single-row"
    }, {
      'id': 4,
      'text': 'JUST LISTED! ',
      'type': "single-row"
    }, {
      'id': 5,
      'text':  me.listingData.Address,
      'type': "multiple-row"
    }, {
      'id': 6,
      'text': 'MLS' + ' ' + me.listingData.IdMLS,
      'type': "single-row"
    }, {
      'id': 7,
      'text': 'Call Cheryl or Dianne today for a personal showing.',
      'type': "single-row"
    }, {
      'id': 8,
      'text': 'Help us find your new neighbor. You know the benefits of owning a home in Hawaii Kai better than anyone. so please share this with anyone you know who may be looking for a home in this neighborhood.',
      'type': "multiple-row"
    }, {
      'id': 9,
      'text': 'We take pride in artfully uniting extraordinary lives with extraordinary properties®.',
      'type': "multiple-row"
    },{
      'id': 10,
      'text': AD.AgentAddressHTML,
      'type': "multiple-row"
    },{
      'id': 11,
      'text': 'How'+' \xa0'+'can we help you reach your real estate goals?',
      'type': "multiple-row"
    }];
    //load each section
    me.template.changeTextLayout("0", me, true, selector); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("0", me, true, "layout", selector); //agent layout has the description text
    me.template.customTextLayout(me);
  },

  //-------------sections-------------
  changeTextLayout : function(layout, me, add, selector) {
    var section = (add == true) ? true : selector.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    var options = {
      'text4': me.textEditorCollection[4],
      'text5': me.textEditorCollection[5],
      'text6': me.textEditorCollection[6],
      'text7': me.textEditorCollection[7],
      'text3': me.textEditorCollection[3],
      'text1': me.textEditorCollection[1],
      'text2': me.textEditorCollection[2],
      'text0': me.textEditorCollection[0],
      'logo': { 'url': p.LogoURLWhite}
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function (layout, me, add, action, selector) {
    var section = (add == true) ? true : selector.find(".js-agents:visible"),
        options, agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout), showTitle;

    switch (parseInt(layout)) {
      case 0:
        options = {
          'text4': me.textEditorCollection[4],
          'text5': me.textEditorCollection[5],
          'text3': me.textEditorCollection[3],
          'text2': me.textEditorCollection[2],
          'text0': me.textEditorCollection[0],
          'text8': me.textEditorCollection[8],
          'text9': me.textEditorCollection[9],
          'text11': me.textEditorCollection[11],
          "agent": me.template.agentOptions(me, agentData[0], true, 85, 120, 0, "100%") 
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
        break;
    }
  },

  customTextLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { "url": p.LogoURLDark},
      "text10": me.textEditorCollection[10]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },

  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': agent.AgentDesignation + ' | ' + agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url'  : agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true),
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return modifier(agent);
  }
}