var template = {
  "version": 2.1,                   //version 2.0
  "documenttype":"newsletter",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": false,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'black',
  "fonts": [
			{name: 'BentonSans-Bold', file: 'BentonSans-Bold.otf'},
			{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Regular', file: 'BentonSansRegular.ttf'},
            {name: 'MercuryDisplay-Roman', file: 'Mercury_Display_Roman_SC.ttf'}],
  "menu": {
	"header": false,
    "image": false,
    "text": false,
    "agent": false,
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "pageoneimageone":'content1'
},
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD = (me.newAgentData[0]!=undefined) ? me.newAgentData[0] : false,
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        
    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor,true), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    };
	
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
	
    me.textEditorCollection = [
      {
        'id': 0,
        'text': me.listingData.Address,
        'type': "single-row"
      },{
        'id': 1,
        'text': me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
        'type': "single-row"
      },{
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description"
        },{
        'id': 3,
        'text': me.listingData.Bedroom,
        'type': "single-row"
      },{
        'id': 4,
        'text': me.listingData.SqFeetInteriorDisplay,
        'type': "single-row"
      },{
        'id': 5,
        'text': me.listingData.SeoURL,
        'type': "single-row"
      },{
        'id': 6,
        'text': me.listingData.Price,
        'type': "single-row"
      },{
        'id': 7,
        'text': me.listingData.BathsFull,
        'type': "single-row"
      },{
        'id': 8,
        'text': me.listingData.BathsPartial,
        'type': "single-row"
      },{
        'id': 9,
        'text': me.listingData.AddrDisplay,
        'type': "single-row"
      }
     ];

    //load each section
	me.template.PageOneImageOne(me);
  },
  
//-------------sections--------------
  PageOneImageOne : function (me){
    var p = me.currentTemplateParams;
	var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData];
    var options = {
	  "agent": me.template.agentOptions(me, agentData[0], true, 130, 145, 0, "100%"),
	  "logo"  :{ "url": p.LogoURL, "height" : 45 },
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
	  "text2": me.textEditorCollection[2],
	  "text3": me.textEditorCollection[3],
	  "text4": me.textEditorCollection[4],
	  "text5": me.textEditorCollection[5],
	  "text6": me.textEditorCollection[6],
	  "text7": me.textEditorCollection[7],
	  "text8": me.textEditorCollection[8],
	  "text9": me.textEditorCollection[9]
    };
    me.renderSection(true, null, options, "pageoneimageone");
  },
  
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'AdvertiserName': me.listingData.AdvertiserName,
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