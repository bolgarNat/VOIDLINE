// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const sidebar = document.getElementById("sidebar");

const add_button_container = document.getElementById("add_button_container")

const container_change_amount = document.getElementById("container-change-amount");

const fpModalForm = document.getElementById("fp-modal-form");
const cvModalForm = document.getElementById("cv-modal-form");
const npModalForm = document.getElementById("np-modal-form");

function openModal(modal) {
    document.getElementById(modal).showModal();
    document.body.classList.add("scroll-lock");
}
function closeModal(modal) {
    document.getElementById(modal).close();
    document.body.classList.remove("scroll-lock");
}

if (fpModalForm) {
    fpModalForm.addEventListener("submit", event => {
        submitModalForm(
            fpModalForm.parentElement,
            event,
            fpModalForm,
            validationErrorFields = {
                fpEmail: document.getElementById("fp-email-error")
            },
            document.getElementById("fp-error")
        );
    });
}
if (cvModalForm) {
    cvModalForm.addEventListener("submit", event => {
        submitModalForm(
            cvModalForm.parentElement,
            event,
            cvModalForm,
            null,
            document.getElementById("cv-error")
        );
    });
}
if (npModalForm) {
    npModalForm.addEventListener("submit", event => {
        submitModalForm(
            npModalForm.parentElement,
            event,
            npModalForm,
            validationErrorFields = {
                Password: document.getElementById("cv-password-1-error"),
                ConfirmPassword: document.getElementById("cv-password-2-error"),
            },
            document.getElementById("np-error")
        );
    });
}

changeEmailBtn = document.getElementById("change-email")
if (changeEmailBtn) {
    changeEmailBtn.addEventListener("click", () => {
        fpModalForm.parentElement.showModal();

        cvModalForm.parentElement.close();
    });
}

resentCodeBtn = document.getElementById("resent-code");
if (resentCodeBtn) {
    resentCodeBtn.addEventListener("click", event => {
        resentCode(
            event,
            document.getElementById("cv-error")
        );
    });
}


// resent code logic
async function resentCode(event, errorField) {
    event.preventDefault();

    try {
        const response = await fetch("/login/resent-code", {
            method: "GET"
        });

        const result = await response.json();

        if (!response.ok || !result.success) {
            if (result.error) {
                errorField.textContent = result.error;
            }
        }
    } catch {
        console.log("Server connection error.");

        if (errorField) {
            errorField.textContent = "Server connection error.";
        }
    }
}


// keep modal open after submit
async function submitModalForm(modal, event, form, validationErrorFields, errorField) {
    event.preventDefault();

    try {
        const response = await fetch(form.action, {
            method: "POST",
            body: new FormData(form)
        });

        const result = await response.json();

        // return errors
        if (!response.ok || !result.success) {
            if (result.validationErrors) {
                for (const [fieldName, errors] of Object.entries(result.validationErrors)) {
                    const field = validationErrorFields[fieldName];

                    if (field) {
                        field.textContent = errors.join(" ");
                    }
                }
            }
            else if (result.error) {
                errorField.textContent = result.error;
            }
            return;
        }

        // open next modal
        if (result.nextModal) {
            document.getElementById(result.nextModal).showModal();
        }

        modal.close();

    } catch {
        console.log("Server connection error.");

        if (errorField) {
            errorField.textContent = "Server connection error.";
        }
    }
}

$(function () {
    'use strict';

    var form = $('#cv-modal-form');

    function goToNextInput(e) {
        var key = e.which,
            t = $(e.target),
            sib = t.next('input');

        if (key != 9 && (key < 48 || key > 57)) {
            e.preventDefault();
            return false;
        }

        if (key === 9) {
            return true;
        }

        if (sib.length) {
            sib.select().focus();
        }
    }

    function onKeyDown(e) {
        var key = e.which;

        if (key === 9 || (key >= 48 && key <= 57)) {
            return true;
        }

        e.preventDefault();
        return false;
    }

    function onFocus(e) {
        $(e.target).select();
    }

    form.on('keyup', 'input', goToNextInput);
    form.on('keydown', 'input', onKeyDown);
    form.on('click', 'input', onFocus);
});

function sidebar_change() {
    sidebar.classList.toggle("active");
}
function change_amount() {
    add_button_container.replaceChildren();
    container_change_amount.style.visibility = "visible";
}