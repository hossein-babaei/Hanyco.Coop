const firstStep = 1, lastStep = 7, modal = '#append-modal', page = '#content-wrapper', createForm = '#create-form', editForm = '#edit-form';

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
    var stateId = $(tag).val();
    var appendTag = $(tag).data('append-tag');

    if (stateId == 0) {
        $(appendTag).html('');
    } else {
        $.ajax({
            type: 'POST',
            url: '/Form/GetCities',
            data: { 'stateId': stateId },
            dataType: 'json',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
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
}

function getOrientations(tag) {
    var fieldId = $(tag).val();
    var appendTag = $(modal).find('#AcademicOrientationId');
    if (fieldId == 0) {
        $(appendTag).html('');
        return false;
    }
    $.ajax({
        type: 'POST',
        url: '/Form/GetOrientations',
        data: { 'fieldId': fieldId },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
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

function getStepContent(step) {
    var url = '';
    var hasForm = false;
    switch (step) {
        case 1:
            url = '/Form/Index';
            hasForm = true;
            break;
        case 2:
            url = '/Form/FamilyInformation';
            break;
        case 3:
            url = '/Form/EducationInformation';
            break;
        case 4:
            url = '/Form/WorkExprience';
            break;
        case 5:
            url = '/Form/LanguageSkill';
            break;
        case 6:
            url = '/Form/Skills';
            break;
        case 7:
            url = '/Form/LastStep';
            hasForm = true;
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
            if (hasForm) {
                parseValidator(page + ' form');
            }
            if (step == 1) {
                if ($('.date-picker').val() == null || $('.date-picker').val() == '') {
                    initializeDatePicker(false);
                } else {
                    initializeDatePicker(true);
                }
            }
            if (step == 7) {
                if ($('input.DrivingLicense').not('input.DrivingLicense[value="خیر"]').is(':checked')) {
                    $('input.DrivingLicense[value="خیر"]').attr('disabled', true);
                }
                if ($('input.DrivingLicense[value="خیر"]').is(':checked')) {
                    $('input.DrivingLicense').not('input.DrivingLicense[value="خیر"]').attr('disabled', true);
                }

                $(document).on('input', '#RequestedSalary', function () {
                    addCommas('#RequestedSalary');
                });
            }
            preloader();
        }
    });
}

function nextStep(currentStep) {
    if (currentStep == 1) {
        var form = $(page).find('#first-form');
        if ($('#BirthStateId').val() == 0) {
            $('#BirthStateId').focus();
            return false;
        }
        if ($('#StateId').val() == 0) {
            $('#StateId').focus();
            return false;
        }
        if (form.valid() == true) {
            $.ajax({
                type: 'POST',
                url: '/Form/SaveFirstStep',
                data: form.serialize(),
                dataType: 'json',
                beforeSend: function () {
                    preloader();
                },
                success: function (r) {
                    uiAlert(r.msg, r.status);
                    $.ajax({
                        type: 'POST',
                        url: '/Form/FamilyInformation',
                        data: {},
                        dataType: 'html',
                        beforeSend: function () {
                            $('#preloader').fadeIn();
                        },
                        success: function (r) {
                            $(page).html(r);
                        },
                        error: function (e) {
                            uiAlert(e.responseText, 'danger')
                        },
                        complete: function () {
                            $('#preloader').fadeOut();
                        }
                    });
                },
                error: function (e) {
                    uiAlert(e.responseText, 'danger')
                },
                complete: function () {
                    $('#preloader').fadeOut();
                }
            });
        }
    } else {
        var nStep = currentStep + 1;
        if (nStep > lastStep) {
            return false;
        }
        getStepContent(nStep);
    }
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
                form.submit();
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
                initializeDatePicker(false);
            }
            if ($(createForm).find('#Salary').length > 0) {
                $(createForm).on('input', '#Salary', function () {
                    addCommas('#Salary');
                });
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
                UIkit.modal(modal).hide();
            },
            error: function (e) {
                uiAlert(e.responseText, 'danger');
            },
            complete: function () {
                preloader();
            }
        });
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
                initializeDatePicker(true);
            }
            if ($(editForm).find('#Salary').length > 0) {
                $(editForm).on('input', '#Salary', function () {
                    addCommas('#Salary');
                });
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
}

function submitEdit(action) {
    if ($(editForm).valid() == true) {
        $.ajax({
            type: 'POST',
            url: action,
            data: $(editForm).serialize(),
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $(page).html(r);
                UIkit.modal(modal).hide();
            },
            error: function (e) {
                uiAlert(e.responseText, 'danger')
            },
            complete: function () {
                preloader();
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
            $('#tr-' + id).fadeOut(200);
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

function initializeDatePicker(initialValue) {
    $('.date-picker').persianDatepicker({
        initialValue: initialValue,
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

window.history.pushState(null, "", window.location.href);
window.onpopstate = function () {
    window.history.pushState(null, "", window.location.href);
};
function disableF(e) { if ((e.which || e.keyCode) == 116) e.preventDefault(); };
$(document).on('contextmenu', function (e) {
    e.preventDefault();
});

function addCommas(currencyField) {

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

$(document).ready(function () {
    $(document).on('keydown', disableF);

    getdate();

    if ($('.date-picker').val() == null || $('.date-picker').val() == '') {
        initializeDatePicker(false);
    } else {
        initializeDatePicker(true);
    }

    if ($('#RequestedSalary').length > 0) {
        $(document).on('input', '#RequestedSalary', function () {
            addCommas('#RequestedSalary');
        });
    }

    if ($('#Salary').length > 0) {
        $(document).on('input', '#Salary', function () {
            addCommas('#Salary');
        });
    }

    disableMilitary();
    if ($(page).data('step') > 0) {
        getStepContent($(page).data('step'));
    }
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

$('#imageUploadBox').change(function () {
    readURL(this);
});

$('#Gender').change(function () {
    changeAvatar(this);
    disableMilitary();
});




$('#file-form').submit(function (e) {
    e.preventDefault();
    preloader();
    $('#hb-progressbar').removeClass('uk-hidden');
    var file = $(this).find('#imageUploadBox').val();
    var formData = new FormData(e.target);
    formData.append("file", file);
    ajax = new XMLHttpRequest();
    ajax.upload.addEventListener("progress", progressHandler, false);
    ajax.addEventListener("load", completeHandler, false);
    ajax.addEventListener("error", transferFailed);
    ajax.open("POST", "/Form/UploadPersonnelPic");
    ajax.send(formData);
});
function progressHandler(event) {
    var percent = (event.loaded / event.total) * 100;
    var bar = document.getElementById('hb-progressbar');
    bar.value = percent;
}
function completeHandler() {
    uiAlert('تصویر شما بارگزاری شد.', 'success');
    preloader();
    $('#hb-progressbar').addClass('uk-hidden');
}
function transferFailed() {
    uiAlert('An error occurred while transferring the file.', 'danger');
    preloader();
    $('#hb-progressbar').addClass('uk-hidden');
}

function submitCreateAcquaintance(action) {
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
                $('#append-acquaintance').html(r);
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

function submitEditAcquaintance(action) {
    if ($(editForm).valid() == true) {
        $.ajax({
            type: 'POST',
            url: action,
            data: $(editForm).serialize(),
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#append-acquaintance').html(r);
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