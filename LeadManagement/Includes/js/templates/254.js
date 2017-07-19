var template = {                   
  "version": 2.1,                  //version 2.1; 
  "documenttype":"newsletter",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                  //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,       //for layouts with multiple agents(value: true or false)
  "logocolor": 'white',        
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'MercuryDisplay-Bold', file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MercuryDisplay-Roman', file: 'Mercury_Display_Roman_SC.ttf'},
            {name: 'BentonSans-Bold', file: 'BentonSans-Bold.otf'},
            {name: 'BentonSans-Book', file: 'BentonSans-Book.otf'}],
  "menu": {
    "image": false,
    "text":false,
    "agent": false,
    "footer":false,
    "theme": false,
    "page": false,
  },

  "config": { //each section is inserted inside the base html at a specific position
    "pageone":   'content1'
  },
  //-------------render--------------
render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'broker': me.agentData.BrokerName,
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    };

    //load agentScheme array with the initial settings - this should be custom for every theme 
    if (A2 != false) {
      me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
      A1.AgentTitle != void 0 || A2.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
      me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
    } else {
      if (A1 != false) {
        A1.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1;
        me.agentScheme[2] = 0;
      } else {
        AD.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1;
        me.agentScheme[2] = 1;
      }
    };

    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': 19,
      'lineHeight':23,
      'width':600,
      'color':"#000",
      'mandatory': false
    },
    {
      'id': 1,
      'text': me.listingData.Price,
      'type': "single-row"
    },
    {
      'id': 2,
      'text': me.listingData.Address,
      'type': "single-row",
      'mandatory': false
    },
    {
      'id': 3,
      'text': me.listingData.OpenHouseDate,
      'type': "single-row",
      'mandatory': false
    },
    {
      'id': 4,
      'text': me.listingData.OpenHouseTime,
      'type': "single-row",
      'mandatory': false
    },
    {
      'id': 5,
      'text': me.listingData.Bedroom + " BEDS",
      'type': "single-row",
      'mandatory': false
    },
    {
      'id': 6,
      'text': me.listingData.BathsFull + " BATHS",
      'type': "single-row",
      'mandatory': false
    },
    {
      'id': 7,
      'text': me.listingData.SqFeetInteriorDisplay + " Approx SF",
      'type': "single-row",
      'mandatory': false
    },
    {
      'id': 8,
      'text': me.listingData.AddrDisplay,
      'type': "single-row",
      'mandatory': false
    }];

    //load each section
    me.template.pageOne(me);
},
  pageOne : function(me) {
    var p = me.currentTemplateParams;
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData];
    console.log(me.agentData);

    var options = {
      "agent": me.template.agentOptions(me, agentData[0], true, 441, 200, 0, "100%"),
      "desc": me.textEditorCollection[0],
      "price": me.textEditorCollection[1],
      "addr": me.textEditorCollection[2],
      "addrDisp": me.textEditorCollection[8],
      "date": me.textEditorCollection[3],
      "time": me.textEditorCollection[4],
      "bed": me.textEditorCollection[5],
      "bath": me.textEditorCollection[6],
      "sqft": me.textEditorCollection[7]
     };
    me.renderSection(true, null, options, "pageone");
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""),  
        'phoneOffice': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'AdvertiserName':agent.AdvertiserName,
        'address':agent.AgentAddressHTML.replace(/,/g, ''),
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'websiteURL': agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, false, true),
        'width': containerWidth
      }
    };
    return modifier(agent);
  }
}