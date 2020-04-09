document.getElementById("prefectureSelect").addEventListener("change", GetCity);

async function GetCity() {
    var prefecture = document.getElementById("prefectureSelect").value;
    
    var city = document.getElementById("City").value;

    var dropdown = document.getElementById("CitySelect");
    if (prefecture === "") {
        dropdown = ClearOptionsFast(dropdown);
        addOption(dropdown, "----------", "", city);
    }
    else if (prefecture === "その他") {
        dropdown = ClearOptionsFast(dropdown);
        addOption(dropdown, "その他", "その他", city);
    }
    else {

        await $.ajax({
            url: getCityUrl,
            data: { prefecture: prefecture },
            cache: false,
            type: "POST",
            success: function (data) {
                dropdown = ClearOptionsFast(dropdown);
                for (var x = 0; x < data.length; x++) {
                    addOption(dropdown, data[x].text, data[x].value, city);
                }
            }
        });
    }
}

function ClearOptionsFast(selectObj) {
    var selectParentNode = selectObj.parentNode;
    var newSelectObj = selectObj.cloneNode(false);
    selectParentNode.replaceChild(newSelectObj, selectObj);
    return newSelectObj;
}

addOption = function (selectbox, text, value, city) {
    var optn = document.createElement("OPTION");
    optn.text = text;
    optn.value = value;
    if (city === text) {
        optn.selected = true;
    }
    selectbox.options.add(optn);
};