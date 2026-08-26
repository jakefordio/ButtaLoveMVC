// export const loader = {
//     element: document.getElementById('loading_overlay'),
//     show() {
//         this.element.classList.remove('d-none');
//     },
//     hide() {
//         this.element.classList.add('d-none');
//     }
// };
// /**
//  * Observes all .card elements and adds the 'visible' class when they enter the viewport.
//  */
// export const initCardReveal = async () => {
//     const options = {
//         threshold: 0.1, // Trigger when 10% of the card is visible
//         rootMargin: '0px 0px -50px 0px' // Triggers slightly before the card hits the bottom
//     };

//     const observer = new IntersectionObserver((entries) => {
//         entries.forEach(entry => {
//             if (entry.isIntersecting) {
//                 entry.target.classList.add('visible');
//                 // Stop observing once the animation has fired
//                 observer.unobserve(entry.target);
//             }
//         });
//     }, options);

//     // Target all cards currently in the DOM
//     const cards = document.querySelectorAll('.card');
//     cards.forEach(card => observer.observe(card));
// }

// export const initCarousel = async () => {
//         const myCarouselElement = document.querySelector('#homeCarousel');
//         if (myCarouselElement) {
//             // This ensures Bootstrap's JS engine hooks into the new HTML
//             new bootstrap.Carousel(myCarouselElement, {
//                 interval: 5000,
//                 touch: true
//             });
//         }
//     }

// /**
//  * Shows a notification and then navigates to a new view after a slight delay.
//  * @param {string} message - The text for the toast.
//  * @param {string} targetUrl - The SPA path to navigate to.
//  */
// export const notifyAndNavigate = async (message, targetUrl = '/') => {
//     // 1. Show the toast first
//     showCenteredNotification(message);

//     // 2. Wait 150ms to let the browser render the toast and start the CSS transition
//     // This prevents the navigation from "snapping" the animation away
//     setTimeout(async () => {
//         await navigate(targetUrl);
//     }, 1450);
// };

// /**
//  * Triggers the ButtaLoveMVC notification toasts
//  * @param {string} type - 'success' or 'danger'
//  * @param {string} message - The message to display to Annessia's customers
//  */
// export const showNotification = async (type, message) => {
//     const toastId = type === 'success' ? 'successToast' : 'dangerToast';
//     const messageId = type === 'success' ? 'successToastMessage' : 'dangerToastMessage';

//     const toastElement = document.getElementById(toastId);
//     const messageElement = document.getElementById(messageId);

//     if (toastElement && messageElement) {
//         // Set the message text
//         messageElement.textContent = message;

//         // Initialize and show the Bootstrap toast
//         const toast = new bootstrap.Toast(toastElement);
//         toast.show();
//     }
// };
