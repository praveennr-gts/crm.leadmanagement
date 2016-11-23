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
    "page-height" : "5.63in",     //732px
    "page-width" : "17.13in",     //2227px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true, 
  "fonts": [{name: 'CenturyGothic', file: 'century-gothic.ttf'}],
  "custompreview": true,          //this document needs to preview 2 pages per line and the pdf file should have 2 pages per line
  "pageperview": 2,
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent":{
        "active":true,
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent"},
            {"id":1, "active":false, "name":"current agent"}
          ]
        }
      },
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content2',
    "agent": 'content3'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0,0,0]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1
    }; 
    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.AddrDisplay,
      'type': "single-row"
    }, {
      'id': 1,
      'text': me.listingData.AddrDisplay+', '+me.listingData.AddrCity,
      'type': "single-row"
    }, {
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '13pt',
      'lineHeight': '2'
    }, {
      'id': 3,
      'text': 'www.rodeore.com',
      'type': "single-row"
    }];

    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true); 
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
      text0: me.textEditorCollection[0],
      text1: me.textEditorCollection[1],
      text2: me.textEditorCollection[2],
      text3: me.textEditorCollection[3]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add){
    // layout = parseInt(layout);
      var section = (add == true) ? true : me.modal.find(".js-agent:visible"),
        p = me.currentTemplateParams,
        WebsiteURL = p.DefaultAgent.WebsiteURL;
    switch (layout){
      case "0":
        me.agentScheme[2] = 0;
        A = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
        var options = {
          "agent": me.template.agentOptions(me, A, WebsiteURL, true, 150, 150, 0, 400),
          'logo': { 'url': p.LogoURL}
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
      break;
      case "1":
        me.agentScheme[2] = 1;
        A = p.DefaultAgent;
        var options = {
          "agent": me.template.agentOptions(me, A, WebsiteURL, true, 150, 150, 0, 400),
          'logo': { 'url': p.LogoURL}
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
      break;
    };
  },
  agentOptions: function(me, agent, WebsiteURL, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary, 
        'title': agent.AgentTitle, 
        'email': WebsiteURL, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  }
}