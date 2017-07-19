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
            {name: 'MercuryDisplay-Roman', file: 'Mercury_Display_Roman_SC.ttf'}],
  "menu": {
    "header": {
      "active": true,
      "layout": {
        "options": [
          {"id": 0, "active": true, "name": "NEW LISTING"},
          {"id": 1, "active": false, "name": "JUST LISTED"},
          {"id": 2, "active": false, "name": "CARAVAN"}
        ]
      }
    },
    "image": false,
    "text":false,
    "agent": false,
    "footer":false,
    "theme": false,
    "page": false,
  },

  "config": { //each section is inserted inside the base html at a specific position
    "header":   'content1',
    "pageoneimagetop" : "content2",
    "pageoneimagebottom" : "content3"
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
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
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

    var b = me.listingData.BathsCombined.split(".");
    var hb = (b.length > 0  && b != undefined) ? b[1] : b;
    var fb = (b.length > 0 && b != undefined) ? b[0] : me.listingData.Bathroom;

    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },
    {
      'id': 1,
      'text': "OFFERED FOR "+me.listingData.Price,
      'type': "single-row"
    },
    {
      'id': 2,
      'text': me.listingData.Bedroom + " BEDROOMS, "+fb + " FULL BATHROOMS, "+hb + " HALF BATHROOMS, FMLS "+me.listingData.IdMLS ,
      'type': "single-row"
    },
    {
      'id': 3,
      'text': me.listingData.Address,
      'type': "single-row"
    },
    {
      'id': 4,
      'text':me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+' '+me.listingData.AddrZip,
      'type': "single-row"
    },
    {
      'id': 5,
      'text':me.listingData.AddrDisplay,
      'type': "single-row"
    }];

    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.pageOneImageTop(me);
},
  changeHeaderLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
      p = me.currentTemplateParams,
      options = {};

    switch (layout) {
      case "0":
        options = {
          "text" : "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=250&H=0&ImageURL=https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/new-listing.png",
          "name" : "new listing"
        };
        me.renderSection(section, "#headerlayout1", options, "header");
        break;
      case "1":
        options = {
          "text" : "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=250&H=0&ImageURL=https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/just-listed.png",
          "name" : "just listed"
        };
        me.renderSection(section, "#headerlayout1", options, "header");
        break;
        case "2":
          options = {
            "text" : "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=250&H=0&ImageURL=https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/caravan.png",
            "name" : "caravan"
          };
          me.renderSection(section, "#headerlayout1", options, "header");
        break;
    }
  },
  pageOneImageTop : function(me) {
    var p = me.currentTemplateParams;
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;

    var options = {
      "agent": me.template.agentOptions(me, agentData[0], true, 130, 145, 0, "100%"),
      "text0" : me.textEditorCollection[3],
      "text1" : me.textEditorCollection[4],
      "text2" : me.textEditorCollection[2],
      "text3" : me.textEditorCollection[1],  
      "text4" : me.textEditorCollection[0],
      "text5" : me.textEditorCollection[5],
      "logo"  : { "url": p.LogoURL, "height" : 45 },
      "url"   : "http://www.atlantafinehomes.com"
     };
    me.renderSection(true, null, options, "pageoneimagetop");
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': "c. "+ agent.AgentPhonePrimary.replace(/\+1/g,"") + " o. "+ agent.AgentPhoneOffice.replace(/\+1/g,""),  
        'phoneOffice': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'AdvertiserName':agent.AdvertiserName,
        'address':agent.AgentAddressHTML.replace(/,/g, ''),
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'websiteURL': agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth
      }
    };
    return modifier(agent);
  }
}