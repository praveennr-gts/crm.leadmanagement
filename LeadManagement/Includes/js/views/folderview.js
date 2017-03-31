define(["uimanager", "api", "config", "mustache", "backbone"], function (UIManager, api, config, Mustache) {
    return Backbone.View.extend({
        el: "#jsfilemanager",
        initialize: function (options) {
            this.setOptions(options);
            
            this.render();
            return this;
        },
        render: function () {
            console.log("in render");

            //this.undelegateEvents();
            //$(this.el).empty();

            this.renderTree(this.options);            
        },
        setOptions:function(options){
            this.options = $.extend({
                data: null,
                allowUpload: false,
                type: "files",                
            }, options);
            //start rendering..
            //we will create for now private view variables ..
            this.data = {};
            this.response = [];
            this.currentPath = this.currentPath || "";           
            this.filemanager = null;
            this.breadcrumbsUrls = [];
            this.folders = [];
            this.files = [];
            
        },
        renderTree : function(options) {
            
            //this.undelegateEvents();
            //$(this.el).empty();

            console.log("emptying an element suppose to remove all event bindings from the elements...");
            this.setOptions(options);
            var html = UIManager.getTemplate({ template: "folderview", data: options });
            this.$el.html(html);
           

            var elements = options.data.elements;
            var groups = options.data.groups;

            groups.forEach(group => {
                if (elements.filter(f => { return f._tag === group }).length == 0) {
                    elements.push({ "_name": "", "_path": group, "_tag": group, "_type": "folder" });
                }
            });
            this.response = this.buildTree(elements);
            this.data = this.buildTree(elements)[0];
            this.filemanager = this.$el.find(".filemanager");
            this.goto(this.currentPath);
        },
        events: {
            "click .jsfolders": "browseFolder",
            "click .search": "showSearch",
            "input input": "search",
            "keyup input": "checkEsc",
            "focusout input": "cancelSearch",
            "click .jsbreadcrumbs":"browseFolderPath"
        },
        browseFolderPath: function (e) {
            e.preventDefault();
            var breadcrumbs = this.filemanager.find('.breadcrumbs');
            var index = breadcrumbs.find('a').index($(e.currentTarget));          
			var nextDir = this.breadcrumbsUrls[index];
            this.breadcrumbsUrls.length = Number(index);            
            this.goto(nextDir);
        },
        cancelSearch: function (e) {
            console.log("focusout");
            var search = $(e.currentTarget);

            if (!search.val().trim().length) {
                
                this.goto(this.currentPath);
                search.hide();
                search.parent().find('span').show();
            }
        },
        checkEsc: function (e) {
            if (e.keyCode == 27) {
                //this.cancelSearch(e);
                $(e.currentTarget).trigger("focusout");
                //we can call cancerSearch(e)?
            }
        },
        search: function (e) {

            //api.setViewCache("folders", []);
            //api.setViewCache("files", []);

            this.files = [];
            this.folders = [];

            var value = $(e.currentTarget).val().trim();
            console.log(value);
            if (value.length) {
                this.filemanager.addClass("searching");
                this.goto("search=" + value.trim());
            } else {
                this.filemanager.removeClass("searching");
                this.goto(this.currentPath);
            }
        },
        showSearch: function (e) {
            var search = this.filemanager.find(".search");
            search.find('span').hide();
            this.filemanager.find('input[type=search]').show().focus();
        },
        browseFolder: function (e) {
            console.log("browseFolder");
            e.preventDefault();
            
            var nextDir = $(e.currentTarget).find('a').attr('href');
            console.log(nextDir);
            if (this.filemanager.hasClass('searching')) {

                // Building the breadcrumbs

                this.breadcrumbsUrls = this.generateBreadcrumbs(nextDir);

                this.filemanager.removeClass('searching');
                this.filemanager.find('input[type=search]').val('').hide();
                this.filemanager.find('span').show();
            }
            else {
             this.breadcrumbsUrls.push(nextDir);
            }
            this.goto(nextDir);
            this.currentPath = nextDir;
        },
        buildTree : function(files) {
            var result = { '_path': '', items: [] },
                i = 0;
    
            if (!files.length) return [];
            // Sort items so they get processed in folder order
            files.sort( (a, b) => a._path.localeCompare(b._path) );
    
            (function recurse(curr) {
                var tag = files[i]._tag;
                var length = curr._path.length + (curr._path == "" ? 0 : 1); //cool! curr.path.length+!!curr.path
                
                tag.substr(length).split('/').forEach(folder => {
                    
                    var obj = {
                        _name: folder,
                        _path: (curr._path ? curr._path + '/' : '') + folder,
                        _type: 'folder',
                        items: []
                    };
                    curr.items.push(obj);
                    curr = obj;
                });
                while (i < files.length) {
                    var file = files[i];
                    if (file._tag.indexOf(tag + '/') === 0) {
                        recurse(curr);
                    } else if (file._tag === tag) {
                        //at this point we skip the folder as folder has not name according to our definition
                        if(file._name){
                            curr.items.push($.extend({}, file, {
                                _name: file._name,
                                _path: file._path,
                                _type: 'file'
                            }));
                        }            	
                        i++;
                    } else {
                        break;
                    }
                }
            })(result);
            return result.items;
        },
        goto : function(hash) {
            hash = hash.split("=");               
            if (hash.length) {
                var rendered = '';
                // if hash has search in it
                if (hash[0] === 'search') {

                    this.filemanager.addClass('searching');
                    rendered = this.searchData(this.response, hash[1].toLowerCase());
                    console.log(rendered);
                    if (rendered.length) {
                        this.currentPath = hash[0];
                        this.renderData(rendered);
                    }
                    else {
                        this.renderData(rendered);
                    }

                } 
                else if (hash[0].trim().length) { 
                    // if hash is some path                    
                    rendered = this.searchByPath(hash[0]);
                    if (rendered.length) {
                        this.currentPath = hash[0];
                        this.breadcrumbsUrls = this.generateBreadcrumbs(hash[0]);
                        this.renderData(rendered);
                    }
                    else {
                        this.currentPath = hash[0];
                        this.breadcrumbsUrls = this.generateBreadcrumbs(hash[0]);
                        this.renderData(rendered);
                    }

                } 
                else{ 
                    // if there is no hash 
                    this.currentPath = this.data._path;
                    this.breadcrumbsUrls.push(this.data._path);
                    this.renderData(this.searchByPath(this.data._path));
                }
            }
        },               
        
    generateBreadcrumbs : function (nextDir){
        var path = nextDir.split('/').slice(0);               
        for(var i=1;i<path.length;i++) {
            path[i] = path[i-1]+ '/' +path[i];
        }
        return path;
    },
    searchByPath:function (dir) {
        var path = dir.split('/'),
            demo = this.response,
            flag = 0;

        for(var i=0;i<path.length;i++){
            for(var j=0;j<demo.length;j++){
                if(demo[j]._name === path[i]){
                    flag = 1;
                    demo = demo[j].items;
                    break;
                }
            }
        }
        demo = flag ? demo : [];
        return demo;
    },
   // Recursively search through the file tree
    searchData: function (data, searchTerms) {
        //this is not workign...
        var searchData = $.proxy(this.searchData, this);
        var addToFolders = $.proxy(this.addToFolders, this);
        var addToFiles = $.proxy(this.addToFiles, this);
        data.forEach(function (d) {
            if (d._type === 'folder') {
                searchData(d.items, searchTerms);
                if (d._name.toLowerCase().match(searchTerms)) {
                    addToFolders(d);                    
                }
            }
            else if (d._type === 'file') {
                if (d._name.toLowerCase().match(searchTerms)) {
                    addToFiles(d);
                }
            }
        });
        return { folders: this.folders, files: this.files };
    },
    addToFolders: function (folder) {
        this.folders.push(folder);
    },
    addToFiles: function (file) {
        this.files.push(file);
    },    
    renderData: function (data) {
        var fileList = this.filemanager.find('.data');
        var breadcrumbs = this.filemanager.find('.breadcrumbs');
        var scannedFolders = [],
            scannedFiles = [];

        if(Array.isArray(data)) {
            data.forEach(function (d) {                 
                if (d._type === 'folder') {
                    scannedFolders.push(d);
                }
                else if (d._type === 'file') {
                    scannedFiles.push(d);
                }
            });
        }
        else if(typeof data === 'object') {
            scannedFolders = data.folders;
            scannedFiles = data.files;
        }

        // Empty the old result and make the new one
        fileList.empty().hide();
        if(!scannedFolders.length && !scannedFiles.length) {
            this.filemanager.find('.nothingfound').show();
        }
        else {
            this.filemanager.find('.nothingfound').hide();
        }
        var escapeHTML = $.proxy(this.escapeHTML, this);
        //to show download box...
        //if(scannedFolders.length) {
            var folders = [];
            scannedFolders.forEach(function(ele) {
                var temp = {};
                var itemsLength = ele.items.length;
                if (itemsLength == 1) {
                    temp["_length"] = itemsLength + ' item';
                }
                else if (itemsLength > 1) {
                    temp["_length"] = itemsLength + ' items';
                }
                else {
                    temp["_length"] = "Empty";
                }                
                temp["_name"] = escapeHTML(ele._name);
                temp["_class"] = itemsLength ? "full" : "";
                temp["_path"] = ele._path;

                folders.push(temp);

            });           
           
            var foldershtml = Mustache.render(this.$el.find("#tpl_folders").html(), { folders: folders, allowUpload: this.options.allowUpload });
            fileList.append(foldershtml);
            
        //}
        if (scannedFiles.length) {
            var files = [];
            scannedFiles.forEach(function (ele) {
                var temp = {};
                var fileType = ele._name.split('.');
                fileType = fileType[fileType.length-1];
                temp["_fileSize"] = ele._size ? bytesToSize(ele._size) : "";
                temp["_name"] = escapeHTML(ele._name);
                temp["_fileType"] = fileType;
                temp["_path"] = ele._path;
                
                files.push($.extend({}, ele, temp));              
            });
            var idtemplate = "#tpl_" + this.options.type;
            var fileshtml = Mustache.render(this.$el.find(idtemplate).html(), { files: files, allowUpload: this.options.allowUpload });
            fileList.append(fileshtml);            
        }
        // Generate the breadcrumbs
        var url = '';
        if(this.filemanager.hasClass('searching')){
            url = '<span>Search results: </span>';
            fileList.removeClass('animated');
        }
        else {
            fileList.addClass('animated');
            var breadcrumbsUrls = this.breadcrumbsUrls;
            breadcrumbsUrls.forEach(function (u, i) {
                var name = u.split('/');
                if (i !== breadcrumbsUrls.length - 1) {
                    url += '<a href="' + u + '" class="jsbreadcrumbs"><span class="folderName">' + name[name.length - 1] + '</span></a> <span class="arrow">→</span> ';
                }
                else {
                    url += '<span class="folderName">' + name[name.length-1] + '</span>';
                }
            });
        }
        breadcrumbs.text('').append(url);
        // Show the generated elements
        fileList.show();
        fileList.animate();
    },

    escapeHTML:function (text) {
        return text.replace(/\&/g,'&amp;').replace(/\</g,'&lt;').replace(/\>/g,'&gt;');
    },
    // Convert file sizes from bytes to human readable units

    bytesToSize:function (bytes) {
        var sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
        if (bytes == 0) return '0 Bytes';
        var i = parseInt(Math.floor(Math.log(bytes) / Math.log(1024)));
        return Math.round(bytes / Math.pow(1024, i), 2) + ' ' + sizes[i];
    }
        
    });
});