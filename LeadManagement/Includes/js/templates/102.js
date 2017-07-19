//Warburg Listing Showsheet
var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "pdfsettings": { //resolution 130.5
    "page-height" : "6.13in",    
    "page-width" : "8.63in",     
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'Sentinel', file: 'Sentinel-Book.ttf'}],
  "supportForAgentCustomization": false,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position
    "agentbigimage":  'content1',
    "agentfirstname": 'content2',
    "agentname":      'content3',
    "agent":          'content4'
  },
  //-------------render--------------
  render : function (me) {
    //me.currentSelectedAgent = A1;
    me.currentSelectedAgent = me.agentData;
    me.template.generateText(me);
    //load each section
    me.template.changeAgentBigImage("0", me, true);  
    me.template.changeAgentFirstName("0", me, true);  
    me.template.changeAgentName("0", me, true); 
    me.template.changeAgentLayout("0", me, true);
  },
  generateText : function(me){
    me.textEditorCollection = [{
      'id': 0,
      'width': 480,
      'text': me.currentSelectedAgent.AgentNameFirst,
      'type': "single-row"
    },{
      'id': 1,
      'width': 300,
      'height': 100,
      'text': 'WE’RE PROUD<br> TO ANNOUNCE',
      'type': "multiple-row"
    },{
      'id': 2,
      'width': 300,
      'height': 380,
      'text1': me.textRemoveHTMLTags("me.listingData.CommentsLong", "property-description"),
      'text': 'Laut ium ventis ventis eos consequi aut praturit om nis mo ditat endeliq uiatia met aliquat ectisci mporeror aspissi uta volorro quaturi busanime velesequatis et omniti rem. Volupture plam a doloreseque di corisinciis ex et latem rent odis samus, aspis re volecta turecullaut et ratis et ut.' +
      'Oluptatu In conse veliquid molupta tecaerum sant aut voloristibus id eum aspitatquas etur doloreseque di corisinciis ex et latem rent odis samus, aspis re volecta turecullaut et ratis et ut. Oluptatu In conse veliquid molupta sant aut. <br><br>' +
      'Oluptatu In conse veliquid molupta tecaerum. Oluptatu In conse veliquid molupta sant aut.',
      'type': "property-description"
    }];
  },
  //-------------sections--------------
  changeAgentBigImage : function(layout, me, add){
    var section = (add == true) ? true : me.iframe.find(".js-agent-image"); 

    var imageWidth = 970,
        imageHeight = 530;

    var options = {
                'AgentPhoto': me.generateImage(imageWidth, imageHeight, me.currentSelectedAgent.AgentPhoto, true),
                'imageWidth': imageWidth,
                'imageHeight': imageHeight
    };
    me.renderSection(section, "#agentbigimagelayout1", options, "agentbigimage");
  },
  changeAgentFirstName : function(layout, me, add){
    var section = (add == true) ? true : me.iframe.find(".js-first-name"); 

    var options = {
      'AgentNameFirst': me.textEditorCollection[0],
      'text0': 'TEAM'
    };

    me.textEditorCollection[0].text = me.currentSelectedAgent.AgentNameFirst;

    me.renderSection(section, "#agentfirstnamelayout1", options, "agentfirstname");
  },
  changeAgentName : function(layout, me, add){
    var section = (add == true) ? true : me.iframe.find(".js-agent-name"); 

    var options = {
      'text1': me.textEditorCollection[1],
      'text2': me.textEditorCollection[2],
      'AgentName': me.currentSelectedAgent.AgentName 
    };
    me.renderSection(section, "#agentnamelayout1", options, "agentname");
  },
  changeAgentLayout : function (layout, me, add) {
    var section = (add == true) ? true : me.iframe.find(".js-agent"),

        imageWidth = 156,
        imageHeight = 130,

        options = {
           'agent': { 'Agent1': {'data': me.currentSelectedAgent,'AgentPhoto': me.generateImage(imageWidth, imageHeight, me.currentSelectedAgent.AgentPhoto, true), 'imageWidth': imageWidth,'imageHeight': imageHeight},
                     'Agent2': {'data':me.currentSelectedAgent2,'AgentPhoto': me.generateImage(imageWidth, imageHeight, me.currentSelectedAgent2.AgentPhoto, true), 'imageWidth': imageWidth,'imageHeight': imageHeight} 
                    }  
        };

    if (!add){
      //we add new picture and name when another agent is selected
      me.template.changeAgentBigImage("0", me, false);  
      me.template.changeAgentFirstName("0", me, false);  
      me.template.changeAgentName("0", me, false); 
    };

    me.renderSection(section, "#agentlayout1", options, "agent"); 
  }
}