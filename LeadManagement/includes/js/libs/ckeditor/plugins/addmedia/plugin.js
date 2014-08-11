/**
 * Plugin for inserting media element into CKEditor editing area by Yan Zhang.
 *
 * Created out of the CKEditor Plugin SDK:
 * http://docs.ckeditor.com/#!/guide/plugin_sdk_sample_1
 */

// Register the plugin within the editor.
CKEDITOR.plugins.add( 'addmedia', {

	icons: 'addmedia',

	init: function( editor ) {
		editor.addCommand( 'mediaDialog', new CKEDITOR.dialogCommand( 'mediaDialog' ) );

		editor.ui.addButton( 'AddMedia', {
			label: 'Add Media',
			command: 'mediaDialog',
			toolbar: 'insert'
		});

		CKEDITOR.dialog.add( 'mediaDialog', this.path + 'dialogs/addmedia.js' );
	}
});

