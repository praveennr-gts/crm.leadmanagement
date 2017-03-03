var template = {
  "version": 2,                  //version 1.1
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  }, 
  "imageasbackground": false,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'black',
  "wordsnumber": 130, 
  "listingProperties1": '',
  "listingProperties2": '',
  "menu": {
      "header":{
        "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"logo left"},
            {"id":1, "active":false, "name":"logo right"}
          ]
        }
      },
      "image":false,
      "text":false,
      "agent": {
        "active":false,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"two agents"},
            {"id":1, "active":false, "name":"one agent"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"standard a"},
            {"id":1, "active":false, "name":"standard b"}
          ]
        },
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent"},
            {"id":1, "active":false, "name":"current agent"}
          ]
        }
      },
      "footer":{
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"center"},
          {"id":1, "active":false, "name":"left aligned"}
        ]
      },
      "theme": {
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"marine blue"},
          {"id":1, "active":false, "name":"burgundy"},
          {"id":2, "active":false, "name":"wine berry"}
        ]
      },
      "page": false
  },
 "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content',
    "image":  'content',
    "text":   'content',
    "agent":  'content',
    "footer": 'content'
  },
  //-------------render--------------
  render : function (me) {
    //Layout option 'Two Agents' is available only with Source set to 'Listing Agent'

    //[layout,content,source] Example: [-1, 0, 1], we do not have any layouts available, content is set to 'Standard A' and 'Current Agent' is selected as source
    // -1: not available, 0: option #0, 1: option #1
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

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

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout");
    me.template.changeFooterLayout("0", me, true);

    //keep track of the changes done to the agent menu
    me.template.updateAgentMenu(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
        p = me.currentTemplateParams,
        options = {
          logo:  {'url': p.LogoURL},
          text1: {'id': 1, 'text': p.Listing.Address}
        };
    switch (layout) {
      case "0":
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "1":
        me.renderSection(section, "#headerlayout2", options, "header");
      break;
    }
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

    //          H  , W   , h  , w 
    var size = [524, 700, 260, 360]; 
    var images = me.renderImage(size);
    var options = {
      IMAGE: { 'height': size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
      small: { 'images': [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], containerwidth:size[3]+4, padding: '0 0 2px 4px'},
                          {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], containerwidth:size[3]+4, padding: '2px 0 0 4px'}] 
              }
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    me.template.listingProperties1 = (me.template.listingProperties1 != '') ? me.template.listingProperties1 : [
      { 'label': "Price" ,          'value': (p.Listing.Price != undefined) ? p.Listing.Price : false },
      { 'label': "Size" ,           'value': (p.Listing.listingBedroom != undefined && p.Listing.BathsCombined != undefined) ? p.Listing.listingBedroom + "Beds" + p.Listing.BathsCombined +"/Baths" : false },
      { 'label': "Taxes" ,          'value': (p.Listing.RealEstateTaxMonthly != undefined && p.Listing.RealEstateTaxMonthly != '') ? p.Listing.RealEstateTaxMonthly + "/month" : false},
      { 'label': "Common charges" , 'value': (p.Listing.MonthlyCCMaintainence != undefined) ? p.Listing.MonthlyCCMaintainence : false }
    ];

    me.template.listingProperties2 = (me.template.listingProperties2 != '') ? me.template.listingProperties2 : [
      { 'label': "Type" ,          'value': (p.Listing.DecodePropertyType != undefined) ? p.Listing.DecodePropertyType : false },
      { 'label': "Neighborhood" ,  'value': (p.Listing.Neighborhood != undefined) ? p.Listing.Neighborhood : false }
    ];

    var options = {
      text0: {'id': 0, 
              'text': (me.getEditorText({id: 0, words: 100}) != '') ? me.getEditorText({id: 0, words: 100}) : p.Listing.CommentsLong, 
              'words': 100 , 
              'wordsPerLine': 18 
      },
      text2: {
        listingProperties: me.template.listingProperties1
      },
      text3: {
        listingProperties: me.template.listingProperties2
      }
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;

    switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
                var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1": 
                var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==1);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
      //CONTENT
      case "content":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A2 = (me.agentScheme[0] == 1) ? false : A2;
        switch (layout) {
          case "0":
                var options = me.template.agentOptions(me, A1, A2, false);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1":
                var options = me.template.agentOptions(me, A1, A2, true);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[1] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
      //SOURCE
      case "source":
        me.agentScheme[0] == 1 ? (A1 = p.Agent1, A2 = false) : (A1 = p.Agent1, A2 = p.Agent2);
        switch (layout) {
          case "0":
                var options = {
                   'Agent1': (A1 == false) ? false :{
                    'AgentName': A1.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A1.AgentTitle == void 0 && A1.AgentTitle == void 0)) ? false : A1.AgentTitle,
                    'AgentEmail': A1.AgentEmail,
                    'AgentPhonePrimary': A1.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(80, 102, A1.AgentPhoto, true)
                   },
                   'Agent2': (A2 == false) ? false : {
                    'AgentName': A2.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                    'AgentEmail': A2.AgentEmail,
                    'AgentPhonePrimary': A2.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(80, 102, A2.AgentPhoto, true)
                   },
                };
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1":
                if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
                me.agentScheme[0] = 1;
                var options = {
                   'Agent1': p.DefaultAgent,
                   'Agent2': false
                };
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[2] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
  changeFooterLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;

    if(me.agentData.IdWebsite == 479){
      var options = {
        'footer': true
      };
    } else {
      var options = {
        'footer': false
      };
    };

    me.renderSection(section, "#footerlayout1", options, "footer");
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
      console.log(me.agentScheme);
    }
  },
  agentOptions: function(me, A1, A2, title){
    modifier = function(A){
      return (A == false) ? false : {
            'AgentName': A.AgentName,
            'AgentTitle': title ? false : A.AgentTitle,
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': A.AgentPhonePrimary,
            'AgentPhoto': me.generateImage(80, 102, A.AgentPhoto, true)
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  },
  textEditor: function(e, me){
    var el = $(e.currentTarget),
        content = '',
        listingData = me.listingData;
    var id = el.data("id");
    var x = [], y = [], i;

    $.each($(e.currentTarget).find(".element"), function(index, value ) {
      x[index] = $(value).find(".label").text();
      y[index] = $(value).find(".value").text();
    });

    for ( i=0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
        '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
            '<div class="js-add-info add-info">Add new</div>' +
            '<div class="wrap-btn">' +
                '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                '<button type="button" class="js-done-editing btn btn-blue" data-id="'+ id +'">Save</button>' +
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
      var listingProperties = [];
      $.each($(".js-editing-textarea > div"), function(index, value) {
        if ($(value).find('input').val() != ''){
          listingProperties[index] = { 
            'label': $(value).find('label').text(), 
            'value': $(value).find('input').val() 
          }
        }
      });
      if (parseInt($(this).data("id")) == 1){
        me.template.listingProperties1 = listingProperties;
      } else {
        me.template.listingProperties2 = listingProperties;
      };
      me.template.changeTextLayout("0", me, false);
      me.addRemoveEditButtons();
      me.addRemoveEditButtons();
      $(".js-edit-box").remove();
    });

    $('.js-add-info').on('click', function () {
      if ($(".js-editing-textarea input").length < 10){
        $(".js-info-overlay").show();
      }
    });

    $('.js-add-input').on('click', function () {
      var overlay = $(".js-info-overlay");
      var name = overlay.find("input[name='name']").val();
      var value = overlay.find("input[name='value']").val();
      if (name != '') {
        $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">'+ name +'</label><input type="text" value="'+ value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
      };
      overlay.find("input").val('');
      overlay.hide();
    });

    $('.js-cancel-adding').on('click', function () {
      $(".js-info-overlay").hide();
    });
  }
}