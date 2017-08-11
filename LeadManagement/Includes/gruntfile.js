/* 

SAMPLE USAGE

> grunt watch		// runs the sass lint, sass compilation and postcss tasks, and watches for changes in scss and html template files and re-runs
					//		the sass lint, sass compilation and postcss tasks for scss changes, and the htmllint for html template files
> grunt sasslint	// runs the sass linter and generates the html report of issues identified
> grunt htmllint	// runs the html linter and outputs a list of issues identified
> grunt postcss		// runs the postcss processing on all css resources
> grunt sass		// runs the sass lint, sass compilation and postcss tasks

// you can separate multiple tasks
> grunt sasslint sass	// clean and compile theme hillcountry

// add --verbose to get debug information

// html lint configuration options: https://github.com/htmllint/htmllint/wiki/Options

*/

"use strict";

const configuration = {
	// folders
	folders: {
		// where the CSS will saved
		cssDir: "css", 
		// where the .scss files are
		sassDir: "sass",	
		// where the html template files are
		htmlTemplatesDir: "templates\\themes",
		// current configuration folder (this folder)
		configurationFolder: __dirname
	},
	
	// scss compilation options
	sass: {
		// indent type for output CSS; can be space (default) | tab
		indentType: "tab",
		// CSS output style; can be nested | expanded | compact (default) | compressed
		outputStyle: "expanded",
		// indent width; number of spaces or tabs (maximum value: 10); default 2
		indentWidth: 1,
		// include debug info in output; can be true | false (default)
		sourceComments: true,
		// the amount of precision allowed in decimal numbers; default 10 (in grunt-sass it's 10, even though in node-sass it's 5)
		precision: 5
	}
}

const path = require("path");
const compass = require("compass-importer");
const gruntTaskHelper = require("./.dev-utils/grunt-task-helper.js");

module.exports = function(grunt) {

	// add stats to grunt tasks
	require("time-grunt")(grunt);
	
	// load tasks
	grunt.loadTasks("./.dev-utils/");
	grunt.loadNpmTasks("grunt-postcss");
	grunt.loadNpmTasks('grunt-sass-lint');
	grunt.loadNpmTasks("grunt-sass");
	grunt.loadNpmTasks('grunt-contrib-watch');

	// build a configuration object that also references the current grunt instance (process the configuration in case it contains grunt expand templates)
	const runConfiguration = Object.assign({}, grunt.config.process(configuration), { gruntInstance: grunt });

	// project configuration
	grunt.initConfig({
		pkg: grunt.file.readJSON("package.json"),

		// compile sass
		sass: {
			options: Object.assign({}, runConfiguration.sass, {
					// define importers
					importer: compass
				}
			),
			default: {
				cwd: runConfiguration.folders.sassDir,
				dest: runConfiguration.folders.cssDir,

				expand: true,
				src: "**\\*.scss", 
				ext: ".css",

				// filter include files to only those that don"t start with an underscore
				filter: function(filePath) { return !path.basename(filePath).startsWith("_"); }
			}
		},

		// postcss processing
		postcss: {
			options: {
				processors: [
					// add fallbacks for rem units
					require("pixrem")(),
					// add vendor prefixes
					require("autoprefixer")({browsers: "last 2 versions"})
				],
			},
			default: {
				cwd: runConfiguration.folders.cssDir,
				dest: runConfiguration.folders.cssDir,
				
				expand: true,
				src: "**\\*.css"
			}
		},
		
		// sass lint
		sasslint: {
			options: {
				configFile: ".\\.dev-utils\\scss-lint.yml"
			},
			default: {
				options: {
					// if no formatter specified, use HTML
					formatter: grunt.option("sasslint-formatter") === undefined ? "html" : grunt.option("sasslint-formatter"),
					// if no output specified, use a file output - generate file extension based on formatter. output to console if output is the string "console"
					outputFile: grunt.option("sasslint-output") === undefined ? ("scsslint_report." + (grunt.option("sasslint-formatter") === undefined ? "html" : grunt.option("sasslint-formatter"))) : (grunt.option("sasslint-output") === "console" ? null : grunt.option("sasslint-output"))
				},

				// define list of files to lint
				cwd: runConfiguration.folders.sassDir,
				expand: true,
				src: "**\\*.scss",
			},
			singleFile: {
				src: grunt.option("sasslint-file") === undefined ? [] : [ grunt.option("sasslint-file") ]
			}
		},
		
		// html lint
		htmllint: {
			options: {
				force: false,
				htmllintrc: ".\\.dev-utils\\html-lint.json"
			},
			default: {
				cwd: runConfiguration.folders.htmlTemplatesDir,

				expand: true,
				src: "*.txt"
			},
			singleFile: { 
				src: grunt.option("sasslint-file") === undefined ? [] : [ grunt.option("htmllint-file") ]
			}
		},
		
		// watch
		watch: {
			scss: {
				options: {
					atBegin: true,
					spawn: false
				},
				files: [ path.join(runConfiguration.folders.sassDir, "**\\*.scss") ],
				tasks: [ 'sasslint:singleFile', 'sass' ]
			},
			html: {
				options: {
					spawn: false
				},
				files: [ path.join(runConfiguration.folders.htmlTemplatesDir, "*.txt") ],
				tasks: [ 'htmllint:singleFile' ]
			}
		}
	});
	
	// on watch events configure jshint:all to only run on changed file
	grunt.event.on("watch", function(action, filepath) {
		grunt.config.set("sasslint.singleFile.src", filepath);
		grunt.config.set("htmllint.singleFile.src", filepath);
	});
	
	// sass compilation should always run sasslint first, and postcss after
	gruntTaskHelper.EnhanceTask(grunt, "sass", function() { grunt.task.run("sasslint"); }, function() { grunt.task.run("postcss"); })
};
