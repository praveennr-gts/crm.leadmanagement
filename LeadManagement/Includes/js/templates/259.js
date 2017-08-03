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
  "fonts": [{name: 'BentonSansRegular',   file: 'BentonSansRegular.ttf'},
			{name: 'MinionProRegular',   file: 'MinionProRegular.otf'},
			{name: 'BentonSans-Book',   file: 'BentonSans-Book.ttf'},
            {name: 'BentonSansbold',   file: 'BentonSans-Bold.otf'},
            {name: 'BentonSanslight',   file: 'BentonSans-Light.otf'},
            {name: 'MercuryDisplayBold',   file: 'MercuryDisplayBold.otf'},
            {name: 'MercuryDisplayRoman',   file: 'MercuryDisplayRoman.otf'}],
  "menu": {
     "header":{
        "active":true,
        "layout":{
          "options":[
             {"id":0, "active":true , "name":"NEW LISTING"},
             {"id":1, "active":false, "name":"NEW PRICE"},
             {"id":2, "active":false, "name":"NEW LISTING & BROKER OPEN"},
             {"id":3, "active":false, "name":"NEW LISTING & OPEN HOUSE"}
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
    "header":'content1',
    "pageoneimagetop" : "content2"
    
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
 var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        days    = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'],
		ohdate  = me.listingData.OpenHouseDate,
		ohtime	= me.listingData.OpenHouseTime,
		openhousetext='',
		openhouseextra='';		
    
	if (me.listingData.OpenHouseDate != '' && me.listingData.OpenHouseDate != null) {
      ohdate = me.listingData.OpenHouseDate;
      var d = new Date(ohdate);       
      ohdate = days[d.getDay()]+", "+monthNames[d.getMonth()] + " " + d.getDate();
	  openhousetext=(ohtime.replace(/:00/g,'')).replace(/AM/g,'A.M.').replace(/PM/g,'P.M.').replace(/\.\-/g,'. - ')+((ohtime != '' && ohtime != undefined )? ", ":"")+ohdate;
      openhouseextra = openhousetext+" // $100 DRAWING";
	} 

    me.textEditorCollection = 
    [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
    },
    {
      'id': 1,
      'text':me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
      'type': "single-row"
    },   
    {
      'id': 2,
      'text': me.listingData.Bedroom + " BEDROOMS, " + me.listingData.BathsCombined + " BATHROOMS, FMLS " + me.listingData.IdMLS ,
      'type': "single-row"
    },
    {
      'id': 3,
      'text': "OFFERED FOR "+me.listingData.Price,
      'type': "single-row"
    },
	{
      'id': 4,
      'text': openhouseextra,
      'type': "single-row"
    },
	{
      'id': 5,
      'text': openhousetext,
      'type': "single-row"
    }
	];

    //load each section	
	me.template.changeHeaderLayout("0", me, true);
    me.template.pageOneImageTop(me);
},
changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
    p = me.currentTemplateParams;
	
    switch (layout) {
      case "0":
        var options = {
           "header":{
						"text1":"JUST LISTED",
						"paddingtop":"35px",
						"paddingbottom":"25px",
						"open":""						
					}
				};
         me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "1":
        var options = {
          "header":{
						"text1":"NEW PRICE",
						"paddingtop":"30px",
						"paddingbottom":"30px",
						"open":""						
					}
				};
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "2":
        var options = {
           "header": {
						"text1":"JUST LISTED & BROKER OPEN",
						"paddingtop":"21px",
						"paddingbottom":"11px",
						"open":me.textEditorCollection[4]
					}
				};
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "3":
        var options = {
           "header": {
						"text1":"JUST LISTED & OPEN HOUSE",
						"paddingtop":"21px",
						"paddingbottom":"11px",
						"open":me.textEditorCollection[5]
					}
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
      "text0" : me.textEditorCollection[0],
      "text1" : me.textEditorCollection[1],
      "text2" : me.textEditorCollection[2],
      "text3" : me.textEditorCollection[3]
      };
    me.renderSection(true, null, options, "pageoneimagetop");
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': "c. "+ agent.AgentPhonePrimary.replace(/\+1/g,"") + "  |  o. "+ agent.AgentPhoneOffice.replace(/\+1/g,""),  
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