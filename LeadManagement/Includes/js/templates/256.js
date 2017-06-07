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
  "logocolor": 'white',
  "fonts": [
			{name: 'BentonSans-Bold', file: 'BentonSans-Bold.otf'},
			{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Regular', file: 'BentonSansRegular.ttf'},
            {name: 'MercuryDisplay-Roman', file: 'Mercury_Display_Roman_SC.ttf'}],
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
    "text": false,
    "agent": false,
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "pageoneimageone":'content1',
    "pagetwoimageone":'content2',
	"header":'content3'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      //'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    };
	
	var BathsFullText=NumbertoText(me.listingData.BathsFull);
	var BathsPartialText=NumbertoText(me.listingData.BathsPartial);
	var BedroomText=NumbertoText(me.listingData.Bedroom);
	
	function NumbertoText(value)
	{
		var NumValue=value;
		var TextValue="";
		
		switch (NumValue) {
			case "1":
				TextValue="ONE";
				break;
			case "2":
				TextValue="TWO";
				break;
			case "3":
				TextValue="THREE";
				break;
			case "4":
				TextValue="FOUR";
				break;
			case "5":
				TextValue="FIVE";
				break;
			case "6":
				TextValue="SIX";
				break;
			case "7":
				TextValue="SEVEN";
				break;
			case "8":
				TextValue="EIGHT";
				break;
			case "9":
				TextValue="NINE";
				break;
			default:
				TextValue=NumValue;
				break;
			 }
		return (TextValue);
	};
	 
	var date1 = "",
        date2 = "",
        time1 = "",
        p = me.currentTemplateParams,
        OpenHouse,
        OpenHouseCard;

    if (p.Listing.OpenHouseTime != '' && p.Listing.OpenHouseTime != null) {
      time1 = "" + p.Listing.OpenHouseTime;
      time1 = time1.replace(/PM/g, "P.M.");
      time1 = time1.replace(/AM/g, "A.M.");
    }

    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    var days = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    if (p.Listing.OpenHouseDate != '' && p.Listing.OpenHouseDate != null) {
      date1 = p.Listing.OpenHouseDate;
      var d = new Date(date1);
      // var date1_split = date1.split("/");
      date1 = days[d.getDay()] + ", " + monthNames[d.getMonth()] + " " + d.getFullYear().toString().substr(-2);
    }
	
    if (date1 != '' && time1 != '')
      OpenHouse = time1 + ', ' + date1;
    if (OpenHouse != '' && OpenHouse != undefined)
      OpenHouseCard ="GIFT CARD DRAWING";
  
	
	//var openhousetext=me.listingData.OpenHouseTime+((me.listingData.OpenHouseTime != '' && me.listingData.OpenHouseTime != undefined )? ", ":"")+me.listingData.OpenHouseDate;
		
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
        'type': "property-description",
        'height': 290
      },{
        'id': 3,
        'text': BedroomText,
        'type': "single-row",
        'height': 51
      },{
        'id': 4,
        'text': me.listingData.BathsCombined,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': me.listingData.IdMLS,
        'type': "single-row",
        'height': 47
      },{
        'id': 6,
        'text': "OFFERED FOR " +me.listingData.Price,
        'type': "single-row",
        'height': 47
      },{
        'id': 7,
        'text': BathsFullText,
        'type': "single-row",
        'height': 47
      },{
        'id': 8,
        'text': BathsPartialText,
        'type': "single-row",
        'height': 47
      }
      ,
	  {
        'id': 9,
        'text': OpenHouseCard,
        'type': "single-row",
		'height': 47
      },
      {
        'id': 10,
        'text': OpenHouse,
        'type': "single-row",
		'height': 47
      }
	  ];

    //load each section
	me.template.changeHeaderLayout("0", me, true); 
    me.template.PageOneImageOne(me);
    me.template.changeAgentLayout("0", me, true, "layout");
  },
  

  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
    p = me.currentTemplateParams;
	console.log('aaa'+me.textEditorCollection[10]);
    switch (layout) {
      case "0":
        var options = {
           "header":{
						"text1":"NEW LISTING",
						"font":"40px",
						"open":"",
						"text2":""
					}
				};
         me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "1":
        var options = {
          "header":{
						"text1":"NEW PRICE",
						"font":"40px",
						"open":"",
						"text2":""
					}
				};
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "2":
        var options = {
           "header": {
						"text1":"NEW LISTING & BROKER OPEN",
						"font":"24px",
						"open":me.textEditorCollection[10],
						"text2":me.textEditorCollection[9]
					}
				};
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "3":
        var options = {
           "header": {
						"text1":"NEW LISTING & OPEN HOUSE",
						"font":"24px",
						"open":me.textEditorCollection[10],
						"text2":""
					 }
				};
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
    }
  },
  
  //-------------sections--------------
  PageOneImageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1]
    };
    me.renderSection(true, null, options, "pageoneimageone");
  },
  changeAgentLayout : function(layout, me, add, action){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-one:visible"),
        p = me.currentTemplateParams;

        me.storeImages();

        switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A1 = p.Agent1, A2 = p.Agent2;
        switch (layout) {
          case "0":
                 var options = {
                          "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL),
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6],
                          "text7": me.textEditorCollection[7],
                          "text8": me.textEditorCollection[8],                          
                          "text9": me.textEditorCollection[9],
                          "Logo": { "url": p.LogoURL, "width": 359, "height" : 70 }
                        };
                console.log(".."+JSON.stringify(options));
                me.renderSection(section, "#pagetwoimageonelayout1", options, "pagetwoimageone");
          break;
          case "1": 
                 var options = {
                          "agent": me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL),
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5]
                        };
                        console.log(options);
                me.renderSection(section, "#pagetwoimageonelayout1", options, "pagetwoimageone");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
 updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('source',  1, 'active',    false);
        me.updateMenuSettings('agent', 0, 'source');
      break;
      case '[1,0,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true ),
        modifier('content', 0, 'active',    true ),
        modifier('content', 1, 'active',    false);
        me.updateMenuSettings('agent', 0, 'content');
      break;
      case '[1,0,1]':
        modifier('layout',  0, 'active',    false);
        me.updateMenuSettings('agent', 1, 'layout');
      break;
      case '[1,1,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true );
      break;
      case '[1,1,1]':
        modifier('layout',  0, 'available', false),
        modifier('layout',  0, 'active',    false),
        modifier('layout',  1, 'active',    true ),
        modifier('content', 0, 'available', false),
        modifier('content', 0, 'active',    false),
        modifier('content', 1, 'active',    true );
        me.updateMenuSettings('agent', 1, 'layout');
        me.updateMenuSettings('agent', 1, 'content');
      break;
    }
  },
 
  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 136,
        imageHeight = 170;
		
	modifier = function(agent){
	
	var AgentNameValue=(agent.AgentName != undefined && agent.AgentName != '' && AgentNameValue !=false) ? agent.AgentName : "";
	var agentnames = AgentNameValue.split(" ");
	var firstnameintial = (agentnames[0]!=undefined) ? agentnames[0].substr(0, 1):"";
	var secondnameintial = (agentnames[1]!=undefined) ? agentnames[1].substr(0, 1):"";
	var firstnameintial_lowercase = firstnameintial.toLowerCase();
	var secondnameintial_lowercase = secondnameintial.toLowerCase();

      return (agent == false) ? false : {
	
        'id': id,
        'name' : agent.AgentName,
        'phone': firstnameintial_lowercase+secondnameintial_lowercase+". "+agent.AgentPhonePrimary.replace(/\+1/g,""),
        'officephone': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        //'Logo': Logo
    }
  }
}