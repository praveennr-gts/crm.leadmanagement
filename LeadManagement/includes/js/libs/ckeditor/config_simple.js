/**
 * @license Copyright (c) 2003-2014, CKSource - Frederico Knabben. All rights reserved.
 * For licensing, see LICENSE.md or http://ckeditor.com/license
 */

CKEDITOR.editorConfig = function( config ) {
    // Define changes to default configuration here. 
    config.height = 200;
    config.allowedContent = true; /* disable Advanced Content Filter so that input data will not be filtered. */
    config.enterMode = CKEDITOR.ENTER_BR; /* Set the behavior of the Enter key, lines are broken with <br> elements. */
    config.toolbarGroups = [
        { name: 'document', groups: ['mode'] },
        { name: 'clipboard', groups: ['clipboard', 'undo'] },
        { name: 'basicstyles', groups: ['basicstyles', 'cleanup'] },
        '/',	
        { name: 'paragraph', groups: ['list', 'indent', 'blocks', 'align'] },
        //{ name: 'forms' },
        { name: 'links' },
        { name: 'insert' },
        '/',	
        { name: 'styles' },
        { name: 'tools' }
    ],
    config.removePlugins = "image, flash, pagebreak, smiley, pastefromword";
    config.extraPlugins = "addmedia"; /* Add additional plugin. */
};
