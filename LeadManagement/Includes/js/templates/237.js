var template = {                   
  "version": 2.1,                  //version 1.2; 
  "documenttype":"newsletter",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,               //for layouts with multiple agents(value: true or false)
  "logocolor": 'black',        
   "hasLayoutsInComponentsFolder": true,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position
    "text":   'content1',
    "footer":  'content2',
    "agent":  'content3',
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
      'broker': me.agentData.BrokerName,
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
    }; 

    var agentaddress = (A1.AgentAddressHTML != null) ? A1.AgentAddressHTML : AD.AgentAddressHTML;
    var agentaddrhtml = (agentaddress.replace('<br/>',""));

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.AddrDisplay+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 2,
      'text': "www.rodeore.com",
      'type': "single-row"
    },{
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 4,
      'text':me.listingData.AdvertiserName,
      'type': "single-row"
    },{
      'id': 5,
      'text':agentaddrhtml,
      'type': "single-row"
    },{
      'id': 6,
      'text':me.listingData.AddrDisplay,
      'type': "multiple-row"
    }];

    //load each section
    me.template.changeTextLayout("0", me, true);
    me.template.changeFooterLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true);
    
  },
  //-------------sections--------------
 
  changeFooterLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-footer:visible"),
        p = me.currentTemplateParams,
        agentData = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
    var options = {
      "agent": me.template.agentOptions(me, agentData, true, 148, 171, 0, 400),
      'logo': { 'url': p.LogoURL},
      'text1': me.textEditorCollection[0]
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },
  changeTextLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;

    var options = {
      "text0": me.textEditorCollection[6],
      "text1": me.textEditorCollection[0],
      "text2": me.textEditorCollection[1],
      "text3": me.textEditorCollection[2],
      "text4": me.textEditorCollection[3]
    };
    me.renderSection(section,"#footerlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;

    var options = {
      "text5": me.textEditorCollection[4],
      "text6": me.textEditorCollection[5]
    };
    me.renderSection(section,"#footerlayout1", options, "agent");
  },
  agentOptions: function(me, agent, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName,
        'designation' : agent.AgentDesignation, 
        'phone': agent.AgentPhonePrimary, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'websiteURL': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  }
}