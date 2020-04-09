document.getElementById("cc-btn-update-redirect").addEventListener("click",
    function () {
        AddUrl('RedirectUrls', 'UrlListRedirect', 'RedirectUrl');
    });
document.getElementById("cc-btn-update-post-url").addEventListener("click",
    function () {
        AddUrl('PostLogoutUrls', 'UrlListLogout', 'PostLogoutUrl');
    });
document.getElementById("cc-btn-update-cors").addEventListener("click",
    function () {
        AddUrl('OriginCorUrls', 'UrlListCors', 'OriginCorUrl');
    });

$(document).ready(function () {
    $('.select-cc-update-redirect').select2();
    $('.select-cc-update-redirect').on("change",
        function () {
            RemoveUrl('RedirectUrls', 'UrlListRedirect');
        });
    $('.select-cc-update-post-urls').select2();
    $('.select-cc-update-post-urls').on("change",
        function () {
            RemoveUrl('PostLogoutUrls', 'UrlListLogout');
        });
    $('.select-cc-update-cors').select2();
    $('.select-cc-update-cors').on("change",
        function () {
            RemoveUrl('OriginCorUrls', 'UrlListCors');
        });
    $('.select-cc-update-scopes').select2();
    $('.select-cc-update-scopes').on("change", AddScopeValue);

    const redirectUrls = document.getElementById('RedirectUrls');
    var urlList = [];

    for (let i = 0; i < redirectUrls.length; i++) {
        if (redirectUrls[i].selected === true) {
            urlList.push(redirectUrls[i].value);
        }
    }

    document.getElementById("UrlListRedirect").value = urlList.length === 0 ? null : JSON.stringify(urlList);

    const postLogoutUrls = document.getElementById('PostLogoutUrls');
    urlList = [];

    for (let i = 0; i < postLogoutUrls.length; i++) {
        if (postLogoutUrls[i].selected === true) {
            urlList.push(postLogoutUrls[i].value);
        }
    }
    document.getElementById("UrlListLogout").value = urlList.length === 0 ? null : JSON.stringify(urlList);

    const originCorUrls = document.getElementById('OriginCorUrls');
    urlList = [];

    for (let i = 0; i < originCorUrls.length; i++) {
        if (originCorUrls[i].selected === true) {
            urlList.push(originCorUrls[i].value);
        }
    }
    document.getElementById("UrlListCors").value = urlList.length === 0 ? null : JSON.stringify(urlList);

    AddScopeValue();
});

function AddScopeValue() {
    const data = document.getElementById('select-cc-update-scopes');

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