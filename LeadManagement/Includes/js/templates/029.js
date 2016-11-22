var template = {                   
  "version": 2.1,                  //version 
  "documenttype": "flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": false,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "4.13in",     //537px
    "page-width" : "16.63in",     //2162px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'TrajanBold', file: 'TrajanBold.ttf'},
            {name: 'MyriadPro-Light', file: 'MyriadPro-Light.otf'},
            {name: 'MyriadPro-Regular', file: 'MyriadPro-Regular.otf'},
            {name: 'MyriadPro-Cond', file: 'MyriadPro-Cond.otf'}],
  "supportForAgentCustomization": false,
  "custompreview": true,          //this document needs to preview 2 pages per line and the pdf file should have 2 pages per line
  "pageperview": 3,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content2',
    "footer": 'content3',
    "agent": 'content4',
    "textonepagefive": 'content5'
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
      'text': 'Encino',
      'type': "single-row"
    }, {
      'id': 1,
      'text': me.listingData.Address+ ', ' + me.listingData.AddrCity,
      'type': "single-row"
    }, {
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '15pt',
      'lineHeight': '1.2'
    }, {
      'id': 3,
      'text': 'propertywebsite.com',
      'type': "single-row"
    }];

    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeTextLayout("0", me, true);
    me.template.changeFooterLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true);
    me.template.textOnePageFive(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
        p = me.currentTemplateParams;
    var options = {
      text0: me.textEditorCollection[0],
      text1: me.textEditorCollection[1],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeTextLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-text:visible"),
        p = me.currentTemplateParams;
    var options = {
      text0: me.textEditorCollection[1],
      // text1: me.textEditorCollection[1],
      text2: me.textEditorCollection[2],
      // text3: me.textEditorCollection[3]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeFooterLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-footer:visible"),
        p = me.currentTemplateParams,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
    var options = {
      'address': p.Listing.AddrDisplay,
      'addressCity': p.Listing.AddrCity,
      "agent": agentData[0].AgentName,
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },
  changeAgentLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"),
        p = me.currentTemplateParams,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        WebsiteURL = p.DefaultAgent.WebsiteURL;
    var options = {
      "agent": me.template.agentOptions(me, agentData[0], WebsiteURL, true, 110, 120, 0, 400),
      'logo': { 'url': p.LogoURL}
    };
    console.log(options);
    me.renderSection(section, "#agentlayout1", options, "agent");
  },
  agentOptions: function(me, agent, WebsiteURL, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url': WebsiteURL,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  },
  textOnePageFive : function(me){
    var options = {
      "text1": me.textEditorCollection[0]
    };
    me.renderSection(true, null, options, "textonepagefive");
  }
}