$('select[multiple]').multiselect();

$('#langOpt').multiselect({
    columns: 1,
    placeholder: 'Select Languages'
});

$('#langOpt').multiselect({
    columns: 1,
    placeholder: 'Select Languages',
    search: true
});

$('#langOpt').multiselect({
    columns: 1,
    placeholder: 'Select Languages',
    search: true,
    selectAll: true
});

$('#langOptgroup').multiselect({
    columns: 4,
    placeholder: 'Select Languages',
    search: true,
    selectAll: true
});

https://www.codexworld.com/multi-select-dropdown-list-with-checkbox-jquery/#:~:text=jQuery%20MultiSelect%20is%20a%20jquery,select%20box%20with%20the%20checkbox.

<select name="langOptgroup[]" multiple="" id="langOptgroup" class="jqmsLoaded" style="display: none;">
    <optgroup label="Programming Languages">
        <option value="C++ / C#">C++ / C#</option>
        <option value="Java">Java</option>
        <option value="Objective-C">Objective-C</option>
    </optgroup>
    <optgroup label="Client-side scripting Languages">
        <option value="JavaScript">JavaScript</option>
    </optgroup>
    <optgroup label="Server-side scripting Languages">
        <option value="Perl">Perl</option>
        <option value="PHP">PHP</option>
        <option value="Ruby on Rails">Ruby on Rails</option>
    </optgroup>
    <optgroup label="Mobile Platforms">
        <option value="Android">Android</option>
        <option value="iOS">iOS</option>
    </optgroup>
    <optgroup label="Document Markup Languages">
        <option value="HTML">HTML</option>
        <option value="XML">XML</option>
    </optgroup>
</select>