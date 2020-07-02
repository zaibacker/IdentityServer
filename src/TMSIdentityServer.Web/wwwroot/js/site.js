$('#backbtn').on('click', function (e) {
    e.preventDefault();
    window.history.go(-1);
});

$('#backurl').on('click', function (e) {
    e.preventDefault();
    window.history.go(-1);
    return false;
});