$(document).ready(function () {
    $('.input-group.date').daterangepicker({
        singleDatePicker: true,
        showDropdowns: true,
        minYear: 1901,
        maxYear: parseInt(moment().format('YYYY'), 10),
        startDate : startBirthday
    }, function (start) {
        document.getElementById("birthday").value = start.format('YYYY/MM/DD');
    });
});