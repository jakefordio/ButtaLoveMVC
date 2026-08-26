//displays/hides the loader that is stored on layout page
export const loader = {
    element: document.getElementById('loading_overlay'),
    show() {
        this.element.classList.remove('d-none');
    },
    hide() {
        this.element.classList.add('d-none');
    }
};

//when home content loads
document.addEventListener('DOMContentLoaded', () => {
    //create user button submit
    document.getElementById('userRegisterForm').addEventListener('submit', registerUser);
});

async function registerUser(event) {
    event.preventDefault();
    loader.show();
    const actionPath = event.target.getAttribute("data-action");
    const submitBtn = event.submitter;
    //get view model data from the form fields
    const vModel = {
        FirstName: event.target.querySelector('#FirstName').value,
        LastName: event.target.querySelector('#LastName').value,
        Email: event.target.querySelector('#Email').value,
        Password: event.target.querySelector('#Password').value,
        ConfirmPassword: event.target.querySelector('#ConfirmPassword').value,
        PhoneNumber: event.target.querySelector('#PhoneNumber').value,
        BirthMonth: event.target.querySelector('#BirthMonth').value,
        BirthDay: event.target.querySelector('#BirthDay').value
    };

    //ADD VALIDATION HERE LATER

    try {
        //validate anti forgery token
        const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
        const response = await fetch(actionPath, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Accept": "application/json",
                "X-Requested-With": "XMLHttpRequest",
                "X-XSRF-TOKEN": token
            },
            body: JSON.stringify(vModel)
        });

        if (response.ok) {
            const result = await response.json(); // This will now work!

            if (result.success) {
                loader.hide();
                // Manually redirect the browser to the Home page
                window.location.href = result.redirectUrl;
            }
        } else {
            loader.hide();
            // Handle validation errors here
        }

    } catch (err) {
        loader.hide();
        console.error("Register request failed: ", err);
    }
}