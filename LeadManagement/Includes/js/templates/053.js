var template = {
  "version": 2.1,                   //version 2.1
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": true,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px
    "page-width" : "8.63in"       //1124px
  },
  "logocolor": 'white',
  "fonts": [{name: 'GillSansLight',   file: 'GillSansLight.ttf'},
            {name: 'GillSans',   file: 'GillsansBold.otf'}],
   "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": {
      "active":true,
      "layout": false,
      "content" : false,
      "source":{
        "options":[
          { "id":0, "active":true , "name":"Agent"},
          { "id":1, "active":false, "name":"Company"}
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "text":  'content2',
    "agent":   'content3'
    // "image":  'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1];
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, 'black'), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 
    console.log(AD,A1,A2)
    //load agentScheme array with the initial settings - this should be custom for every theme 
    if (A2 != false) { 
      me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
      A1.AgentTitle!=void 0 || A2.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
      me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
    } else {
      if (A1!=false){
        A1.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 0;
      } else {
        AD.AgentTitle!=void 0? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 1;
      }
    };
  

      var LotSizeDisp = me.listingData.LotSizeDisplay;
      var lotSize = parseInt(LotSizeDisp).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
      var lotSize1 = parseInt(LotSizeDisp * 43560).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    var l = me.currentTemplateParams.Listing;
    me.textEditorCollection = [{
      'id': 0,
      'text': l.AddrDisplay,
      'type': "single-row"
    }, {
      'id': 1,
      'text': l.AddrState + ', ' + l.AddrCity,
      'type': "single-row"
    }, {
      'id': 2,
      'text': (l.IdMLS == "")? false : l.IdMLS,
      'type': "single-row"
    },{
      'id': 3,
      'text': 'For Sale ',
      'type': "single-row"
    },{
      'id': 4,
      'text': me.textRemoveHTMLTags(l.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 5,
      'text': l.DecodePropertyType,
      'type': "single-row"
    },{
      'id': 7,
      'text': lotSize1,
      'type': "single-row"
    },{
      'id': 8 ,
      'text': l.Price,
      'type': "single-row"
    }];

    //load each section
     me.template.changeHeaderLayout("0", me, true);  
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "source");

    //keep track of the changes done to the agent menu
    me.template.updateAgentMenu(me);
  },

  changeHeaderLayout :function(layout, me, add) {

      var section = (add == true) ? true : me.modal.find(".js-header:visible");
    
    var options = {         
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "text2": me.textEditorCollection[2],
      "text3": me.textEditorCollection[3],
        logo: "https://xcelerate-us.s3.amazonaws.com/logos/dark/morleyrealty_green.png"
      };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeTextLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var sqftvalue1 = me.listingData.SqFeetInteriorDisplay.split('.');
      var sqftvalue = sqftvalue1[0];
      sqftvalue = parseInt(sqftvalue).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    var options = {
      "text4": me.textEditorCollection[4],
      "text5": me.textEditorCollection[5],
      "text7": me.textEditorCollection[7],
      "text8": me.textEditorCollection[8],
       "text6": {'id': 6, 
               'SquareFootage': sqftvalue,
               'LeaseTerm':  '',
               'AnnualRentRate':'',
               'AnnualCAMCharge':'',
               'Total':'',
               'AnnualElectricityRate':'',
               'Parking':'',
               'Other':'',
               'Buildings':'',
               'TenantBusinesses':'',
               'Standbygenerator':'',
               'Security':''               
             },
      
       "agent": me.template.agentOptions(me, A1, A2, me.agentScheme[0]==1)
    };
    me.renderSection(section,"#textlayout1", options, "text");
  },
   textEditor : function(e, me){
    var el = $(e.currentTarget),
        content = '',
        listingData = me.listingData;
    var x = [], y = [], i;
    var classname = (el.data("id") == "1") ? ".js-property-details" : ".js-property-details1";
    console.log(classname);
    $.each($(classname+" tr"), function(index, value ) {
      x[index] = $(value).find("td:first-child").text();
      y[index] = $(value).find("td:last-child").text();
    });

    for ( i=0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
        '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
            '<div class="js-add-info add-info">Add new</div>' +
            '<div class="wrap-btn">' +
                '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
            '</div>' +
            '<div class="js-info-overlay info-overlay">'+
              '<div><input name="name" type="text" placeholder="Name"></div>' +
              '<div><input name="value" type="text" placeholder="Value"></div>' +
              '<div>' +
                '<button style="margin-right: 4px;" type="button" class="js-cancel-adding btn btn-default">Cancel</button>' +
                '<button type="button" class="js-add-input btn btn-blue">Add</button>' +
              '</div>' +
            '</div>'
        '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
        $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function () {
        $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function () {
        $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function () {
        var content = '',i = 0,j = 0,x = [],y = [],color;
        $.each($(".js-editing-textarea > div"), function(index, value ) {
          if ($(value).find('input').val() != ''){
            x[index] = $(value).find('input').val();
            y[index] = $(value).find('label').text();
          };
        });
        $(".js-edit-box").remove();
        
        for ( i=0; i < x.length; i++) {
          color =  (i % 2 === 0)  ? '#fff' : '#fff';
           //if(y[i].toLowerCase().trim() == "amenities") 
            x[i] = x[i].split(";").join(";<br>");
          
          content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="'+color+'"><td align="left" width="50%" style="color:#000;"><div style="line-height:40px;font-size:21px;color:#000;">'+y[i]+'</div></td><td align="center" style="font-size: 21px;color:#000;"  width="50%"><div style="line-height:40px;font-size:21px;color:#000;">'+ x[i]+'</div></td></tr>' : '';
        };
        $(classname+" tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function () {
      if ($(".js-editing-textarea input").length < 7){
        $(".js-info-overlay").show();
      }
    });

    $('.js-add-input').on('click', function () {
      var overlay = $(".js-info-overlay");
      var name = overlay.find("input[name='name']").val();
      var value = overlay.find("input[name='value']").val();
      if (name != '') {
        $(".js-editing-textarea").append('<div><i class="icon-move"></i><label>'+ name +'</label><input type="text" value="'+ value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
      };
      overlay.find("input").val('');
      overlay.hide();
    });

    $('.js-cancel-adding').on('click', function () {
      $(".js-info-overlay").hide();
    });
  },

  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;
    
    switch (action){
      //LAYOUT
      case "source":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
          console.log("0...");
                var options = {
                  "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL)
                };
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1": 
          console.log("1...");
                var options = false;
                me.renderSection(section, "#agentlayout2", options, "agent");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
  //-------------helpers--------------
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
    var imageWidth = 110,
        imageHeight = 120;
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'AgentName' : agent.AgentName, 
        'AgentPhonePrimary': agent.AgentPhonePrimary, 
        'AgentPhoneMobile': agent.AgentPhoneMobile, 
        'AgentPhoneOffice': agent.AgentPhoneOffice, 
        'AgentTitle': agent.AgentTitle, 
        'AgentEmail': agent.AgentEmail, 
        'websiteURL': me.listingData.SeoURL, 
        'AgentPhoto': image && agent.AgentPhoto != '' ? me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true) : false,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
      console.log(agent);
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        //'Logo': Logo
    }
  }
}