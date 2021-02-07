const firstStep = 1, lastStep = 7, modal = '#append-modal', page = '#content-wrapper', createForm = '#create-form';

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

function getStepContent(step) {
    var url = '';
    switch (step) {
        case 2:
            url = '/Form/FamilyInformation'
            break;
        case 3:
            url = '/Form/EducationInformation'
            break;
        case 4:
            url = '/Form/WorkExprience'
            break;
        case 5:
            url = '/Form/LanguageSkill'
            break;
        case 6:
            url = '/Form/Skills'
            break;
        case 7:
            url = '/Form/LastStep'
            break;
        default:
            break;
    }

    $.ajax({
        type: 'POST',
        url: url,
        data: {},
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $(page).html(r);
        },
        error: function (e) {
            uiAlert(e.responseText, 'danger')
        },
        complete: function () {
            preloader();
        }
    });
}

function nextStep(currentStep) {
    var nStep = currentStep + 1;
    if (nStep > lastStep) {
        return false;
    }
    getStepContent(nStep);
}

function prevStep(currentStep) {
    var pStep = currentStep - 1;
    if (pStep < firstStep) {
        return false;
    }
    getStepContent(pStep);
}

function finalStep() {
    var form = $(page).find('form');
    if (form.valid() == true) {
        preloader();
        form.submit();
    }
}

function getCreateForm(action) {
    $.ajax({
        type: 'GET',
        url: action,
        data: { },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $(page).html(r);
        },
        error: function (e) {
            uiAlert(e.responseText, 'danger')
        },
        complete: function () {
            preloader();
            if ($(createForm).find('.date-picker').length > 0) {
                initializeDatePicker();
            }
            parseValidator(createForm);
            UIkit.modal(modal).show();
        }
    });
}

function submitCreate(action) {
    if ($(createForm).valid() == true) {
        $.ajax({
            type: 'POST',
            url: action,
            data: $(createForm).serialize(),
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $(page).html(r);
            },
            error: function (e) {
                uiAlert(e.responseText, 'danger')
            },
            complete: function () {
                preloader();
                UIkit.modal(modal).hide();
            }
        });
    }
}

function remove(id, action) {
    $('#delete-modal input').val(id);
    $('#delete-modal').data('action', action);
    UIkit.modal('#delete-modal').show();
}

function submitDelete() {
    var id = $('#delete-modal input').val();
    var action = $('#delete-modal').data('action');
    $.ajax({
        type: 'POST',
        url: action,
        data: { 'id': id },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            uiAlert(r.msg, r.status);
            $('tr-' + id).fadeOut(200);
        },
        error: function (e) {
            uiAlert(e.responseText, 'danger')
        },
        complete: function () {
            preloader();
            UIkit.modal('#delete-modal').hide();
        }
    });
}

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
    $('.date-picker').persianDatepicker({
        initialValue: true,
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
});