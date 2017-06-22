//Warburg Listing Showsheet
var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": false,
  "pdfsettings": { //resolution 130.2
    "page-height" : "2.13in",    //1059px
    "page-width" : "3.63in",      //668px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "agent":'content1'
  },
  //-------------render--------------
  render : function (me) {
    //me.currentSelectedAgent = A1;
    me.currentSelectedAgent = me.agentData;
    me.template.generateText(me);
    //load each section
    me.template.changeAgentLayout("0", me, true, "source"); 
  },
  generateText : function(me){
    me.textEditorCollection = [{
      'id': 0,
      'width': 225,
      'text': me.currentSelectedAgent.AgentName,
      'type': "single-row"
    },{
      'id': 1,
      'width': 225,
      'height': 18,
      'mandatory': true,
      'text': me.currentSelectedAgent.AgentTitle,
      'type': "single-row"
    },{
      'id': 2,
      'width': 225,
      'text': me.currentSelectedAgent.AgentPhoneMobile != null ? 'C: '+ me.currentSelectedAgent.AgentPhoneMobile.replace(/\+1/g,"") + '<br>' : ''+ 'O: '+ me.currentSelectedAgent.AgentPhoneOffice.replace(/\+1/g,"") + '<br>' + me.currentSelectedAgent.AgentUrl + '<br>' + me.currentSelectedAgent.AgentEmail,  
      'type': "multiple-rows"
    }];
  },
  //-------------sections--------------
  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.iframe.find(".js-agent"), conditions; 

    switch (action){
      case "source":
        modifier = function(agent){
          var imageWidth = 85,
              imageHeight = 124;

          me.template.generateText(me);
          var options = {
                'text0': me.textEditorCollection[0],
                'text1': me.textEditorCollection[1],
                'text2': me.textEditorCollection[2],
                'AgentPhoto': me.generateImage(imageWidth, imageHeight, me.currentSelectedAgent.AgentPhoto, true),
                'imageWidth': imageWidth,
                'imageHeight': imageHeight
          };
          me.renderSection(section, "#agentlayout1", options, "agent"); 
        };
        modifier(me.currentSelectedAgent);
      break;
    }
  }
}