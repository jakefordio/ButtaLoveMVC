// // Example usage within your login form listener
// document.addEventListener('submit', async (e) => {
//     if (e.target.id === 'login-form') {
//         e.preventDefault();

//         const email = document.getElementById('email').value;
//         const password = document.getElementById('password').value;

//         await loginUser(email, password);
//     }
// });


// //User Login, Registration, Roles, etc.
// export const login = async (email, password) => {

//     const url = '/api/user/login'; // Adjust based on your [Route] attribute

//     loader.show();

//     try {
//         const response = await fetch(url, {
//             method: 'POST',
//             headers: {
//                 'Content-Type': 'application/json'
//             },
//             body: JSON.stringify({ email, password })
//         });

//         if (response.ok) {
//             const data = await response.json();

//             // If using JWT, store it
//             if (data.token) {
//                 localStorage.setItem('buttalove_token', data.token);
//             }

//             toastr.success('Welcome back to ButtaLoveMVC Products!', 'Login Successful');

//             // Redirect to home or load the home partial in your SPA
//             await loadPartial('home', 'content');

//         } else if (response.status === 401) {
//             toastr.error('Invalid email or password.', 'Login Failed');
//         } else {
//             const errorText = await response.text();
//             toastr.error(errorText || 'An unexpected error occurred.', 'Error');
//         }
//     } catch (error) {
//         console.error('Fetch error:', error);
//         toastr.error('Could not connect to the server.', 'Connection Error');
//     } finally {
//         loader.hide();
//     }
// };

// export const register = async (first, last, email, pass, bday) => {

//     const uri = '/user/register'; // Adjust based on your [Route] attribute

//     loader.show();

//     try {
//         const response = await fetch(url, {
//             method: 'POST',
//             headers: {
//                 'Content-Type': 'application/json'
//             },
//             body: JSON.stringify({ email, password })
//         });

//         if (response.ok) {
//             const data = await response.json();

//             // If using JWT, store it
//             if (data.token) {
//                 localStorage.setItem('buttalove_token', data.token);
//             }

//             toastr.success('Welcome back to ButtaLoveMVC Products!', 'Login Successful');

//             // Redirect to home or load the home partial in your SPA
//             await loadPartial('home', 'content');

//         } else if (response.status === 401) {
//             toastr.error('Invalid email or password.', 'Login Failed');
//         } else {
//             const errorText = await response.text();
//             toastr.error(errorText || 'An unexpected error occurred.', 'Error');
//         }
//     } catch (error) {
//         console.error('Fetch error:', error);
//         toastr.error('Could not connect to the server.', 'Connection Error');
//     } finally {
//         loader.hide();
//     }
// };