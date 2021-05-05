const createForm = '#create-form', editForm = '#edit-form', modal = '#append-modal';

function readURL(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#personnelImageBox').attr('src', e.target.result);
        }

        reader.readAsDataURL(input.files[0]);
    }
}

function changeAvatar() {
    if ($('#personnelImageBox').data('has-pic') == 0) {
        if ($('#Gender').val() == 'آقا')
            $('#personnelImageBox').attr('src', "/img/male.jpg");
        else
            $('#personnelImageBox').attr('src', "/img/female.jpg");
    }
}

$('#imageUploadBox').change(function () {
    readURL(this);
});

function disableMilitary() {
    var ctrl = $('#MilitaryServiceStatus');
    if ($('#Gender').val() == 'خانم') {
        ctrl.val("مستثنی");
        ctrl.attr('disabled', true);
        $('#first-form').append('<input id="hidden-input-mss" type="hidden" name="MilitaryServiceStatus" value="مستثنی" />');
    }
    else {
        ctrl.attr('disabled', false);
        $('#first-form #hidden-input-mss').remove();
    }
}

$('#Gender').change(function () {
    changeAvatar(this);
    disableMilitary();
});

function getdate() {
    var today = new Date();
    var h = today.getHours();
    var m = today.getMinutes();
    var s = today.getSeconds();
    if (s < 10) {
        s = "0" + s;
    }
    if (m < 10) {
        m = "0" + m;
    }
    if (h < 10) {
        h = "0" + h;
    }
    $(".main-clock").text(h + ":" + m + ":" + s);
    setTimeout(function () { getdate() }, 500);
}

function initializeDatePicker() {
    if ($(createForm).find('.date-picker').length > 0) {
        $('.date-picker').persianDatepicker({
            initialValue: true,
            initialValueType: 'persian',
            autoClose: true,
            timePicker: {
                enabled: false
            },
            format: 'YYYY/MM/DD',
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": true
                },
                text: {
                    btnNextText: '>',
                    btnPrevText: '<'
                }
            },
            toolbox: {
                calendarSwitch: {
                    enabled: false
                }
            }

        });
    }
}

window.history.pushState(null, "", window.location.href);
window.onpopstate = function () {
    window.history.pushState(null, "", window.location.href);
};
function disableF(e) { if ((e.which || e.keyCode) == 116) e.preventDefault(); };
$(document).on('contextmenu', function (e) {
    e.preventDefault();
});



$(document).ready(function () {
    $(document).on('keydown', disableF);

    getdate();


    initializeDatePicker();

    disableMilitary();






});






$(document).on('change', 'input.DrivingLicense', function () {
    if ($(this).val() == 'خیر') {
        if (this.checked) {
            $('input.DrivingLicense').not(this).attr('disabled', true);
        } else {
            $('input.DrivingLicense').not(this).attr('disabled', false);
        }
    } else {
        if (this.checked) {
            $('input.DrivingLicense[value="خیر"]').attr('disabled', true);
        } else {
            if (!$('input.DrivingLicense').not('input.DrivingLicense[value="خیر"]').is(':checked')) {
                $('input.DrivingLicense[value="خیر"]').attr('disabled', false);
            }
        }
    }
});

function preloader() {
    $('#preloader').fadeToggle();
}

function parseValidator(t) {
    $(t).data('validator', null);
    $.validator.unobtrusive.parse($(t));
}

function uiAlert(msg, status) {
    UIkit.notification.closeAll();
    UIkit.notification({ message: msg, status: status, pos: 'bottom-right', timeout: 6000 });
}

function getCities(tag) {
    $.ajax({
        type: 'POST',
        url: '/Form/GetCities',
        data: { 'stateId': $(tag).val() },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            var appendTag = $(tag).data('append-tag');
            $(appendTag).html('');
            $.each(r, function (i, v) {
                $(appendTag).append('<option value="' + v.id + '">' + v.name + '</option>');
            })
        },
        error: function (e) {
            uiAlert(e.responseText, 'danger')
        },
        complete: function () {
            preloader();
        }
    });
}

function getOrientations(tag) {
    $.ajax({
        type: 'POST',
        url: '/Form/GetOrientations',
        data: { 'fieldId': $(tag).val() },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            var appendTag = $(modal).find('#AcademicOrientationId');
            $(appendTag).html('');
            $.each(r, function (i, v) {
                $(appendTag).append('<option value="' + v.id + '">' + v.name + '</option>');
            })
        },
        error: function (e) {
            uiAlert(e.responseText, 'danger')
        },
        complete: function () {
            preloader();
        }
    });
}

function submitFirstStep() {
    if ($('#first-form').valid() == true) {
        preloader();
        $('#first-form').submit();
    }
}

function submitLastStep() {
    if ($('#last-step').valid() == true) {
        var DrivingLicenses = $('input[name="DrivingLicense[]"]');
        var $checked = DrivingLicenses.filter(":checked"),
            checkedValues = $checked.map(function () {
                return this.value;
            }).get();

        if (checkedValues.length > 0) {

            var Guarantees = $('input[name="PossibilityOfGuarantee[]"]');
            $checked = Guarantees.filter(":checked"),
                checkedValues = $checked.map(function () {
                    return this.value;
                }).get();

            if (checkedValues.length > 0) {
                preloader();
                $('#last-step').submit();
            } else {
                $('input[name="PossibilityOfGuarantee[]"]').focus();
                uiAlert('لطفا به سوال "ضمانت" پاسخ دهید.', 'danger');
            }

        } else {
            $('input[name="DrivingLicense[]"]').focus();
            uiAlert('لطفا به سوال "آیا گواهینامه دارید:" پاسخ دهید.', 'danger');
        }
    }
}

function getCreateForm(action) {
    $.ajax({
        type: 'GET',
        url: action,
        data: {},
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $(modal).html(r);
            if ($(createForm).find('.date-picker').length > 0) {
                initializeDatePicker();
            }
            if ($(createForm).find('#Salary').length > 0) {
                $(createForm).on('input', '#Salary', addCommas('#Salary'));
            }

            parseValidator(createForm);
            UIkit.modal(modal).show();
        },
        error: function (e) {
            uiAlert(e.responseText, 'danger')
        },
        complete: function () {
            preloader();
        }
    });
}

function submitCreate(action) {
    if ($(createForm).valid() == true) {
        $(createForm).attr('action', action);
        preloader();
        $(createForm).submit();
    }
}

function getEditForm(id, action) {
    $.ajax({
        type: 'GET',
        url: action,
        data: { 'id': id },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $(modal).html(r);
            if ($(editForm).find('.date-picker').length > 0) {
                initializeDatePicker();
            }
            if ($(editForm).find('#Salary').length > 0) {
                $(editForm).on('input', '#Salary', addCommas('#Salary'));
            }
            parseValidator(editForm);
            UIkit.modal(modal).show();
        },
        error: function (e) {
            uiAlert(e.responseText, 'danger')
        },
        complete: function () {
            preloader();
        }
    });
} function addCommas(currencyField) {

    var nStr = $(currencyField).val();
    nStr = nStr.replace(/,/g, '');
    nStr += '';
    x = nStr.split('.');
    x1 = x[0];
    x2 = x.length > 1 ? '.' + x[1] : '';
    var rgx = /(\d+)(\d{3})/;
    while (rgx.test(x1)) {
        x1 = x1.replace(rgx, '$1' + ',' + '$2');
    }
    $(currencyField).val(x1 + x2);


}

function submitEdit(action) {
    if ($(editForm).valid() == true) {
        $(editForm).attr('action', action);
        preloader();
        $(editForm).submit();
    }
}

function remove(id) {
    $('#delete-modal input').val(id);
    UIkit.modal('#delete-modal').show();
}

function submitDelete() {
    preloader();
    $('#delete-form').submit();
}

function submitCreateAcquaintance(action) {
    if ($(createForm).valid() == true) {
        $(createForm).attr('action', action);
        preloader();
        $(createForm).submit();
    }
}

function submitEditAcquaintance(action) {
    if ($(editForm).valid() == true) {
        $(editForm).attr('action', action);
        preloader();
        $(editForm).submit();
    }
}
