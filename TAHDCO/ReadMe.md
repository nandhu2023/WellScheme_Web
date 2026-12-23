## Page Loader show / hide (Javascript)
--------------------------
	ShowLoader(); 
	HideLoader();


## Confirm Popup and Alert
--------------------------
	Use below link to see the implementation
	http://craftpip.github.io/jquery-confirm/


## Notification - Success/Error/Info/Warning
--------------------------------------------
	$.notify("Access granted \n for new line", "success");
	$.notify("Do not press this button", "info");
	$.notify("Warning: Self-destruct in 3.. 2..", "warn");
	$.notify("BOOM!", "error");

	Use \n for new line

## AJAX form functions
--------------------------------------------
	Data-ajax: Must be set to true to activate unobtrusive Ajax on the target element.
	data-ajax-confirm: display in a confirmation window before a request is submitted.
	data-ajax-method: specifies HTTP request method (“Get” or “Post”).
	data-ajax-begin: name of the JavaScript function to call immediately before the page is updated.
	data-ajax-complete: JavaScript function to call when response data has been instantiated but before the page is updated.
	data-ajax-failure: JavaScript function to call if the page update fails.
	data-ajax-success: JavaScript function to call after the page is successfully updated.
	data-ajax-update: ID of the DOM element to update by using the response from the server.
	data-ajax-url: URL to make the request to.