document.getElementById("btnRedirect").addEventListener("click",
    function () {
        AddUrl('RedirectUrls', 'UrlListRedirect', 'RedirectUrl');
    });
document.getElementById("btnLogout").addEventListener("click",
    function () {
        AddUrl('PostLogoutUrls', 'UrlListLogout', 'PostLogoutUrl');
    });
document.getElementById("btnCors").addEventListener("click",
    function () {
        AddUrl('OriginCorUrls', 'UrlListCors', 'OriginCorUrl');
    });

$(document).ready(function () {
    $('.select-cc-create-redirect').select2();
    $('.select-cc-create-redirect').on("change",
        function () {
            RemoveUrl('RedirectUrls', 'UrlListRedirect');
        });
    $('.select-cc-create-logout').select2();
    $('.select-cc-create-logout').on("change",
        function () {
            RemoveUrl('PostLogoutUrls', 'UrlListLogout');
        });
    $('.select-cc-create-cors').select2();
    $('.select-cc-create-cors').on("change",
        function () {
            RemoveUrl('OriginCorUrls', 'UrlListCors');
        });
    $('.select-cc-create-scope').select2();
    $('.select-cc-create-scope').on("change", AddScopeValue);
});

function AddScopeValue() {
    var data = document.getElementById('select-cc-create-scope');

    var scopeList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            scopeList.push(data[i].value);
        }
    }
    document.getElementById("ScopeList").value = scopeList.length === 0 ? null : JSON.stringify(scopeList);
}

function AddUrl(dropDownName, listName, urlBoxName) {
    var data = document.getElementById(urlBoxName).value;
    var select = document.getElementById(dropDownName);
    var option = document.createElement('option');

    option.text = option.value = data;
    option.selected = true;
    select.add(option, 0);

    var urlList = [];

    for (let i = 0; i < select.length; i++) {
        if (select[i].selected === true) {
            urlList.push(select[i].value);
        }
    }

    document.getElementById(urlBoxName).value = '';
    document.getElementById(listName).value = urlList.length === 0 ? null : JSON.stringify(urlList);
}

function RemoveUrl(dropDownName, listName) {
    var data = document.getElementById(dropDownName);
    var urlList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            urlList.push(data[i].value);
        }
    }

    document.getElementById(listName).value = urlList.length === 0 ? null : JSON.stringify(urlList);
}