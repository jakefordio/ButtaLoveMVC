// import { loader } from './ui.js';

// export function initEvents() {

//     // --- CLICK SECTION ---
//     document.addEventListener('click', async (event) => {

//         const target = event.target;

//         const viewDetailsButton = target.closest('.viewDetails');
//         if (viewDetailsButton){
//             const actionLink = viewDetailsButton.getAttribute('data-action');
//             handleSeasonalCard(actionLink);
//             return;
//         }

//         const sizeOption = target.closest('.size-option');
//         if (sizeOption) {
//             handleSizeSelection(sizeOption);
//             return;
//         }

//         const removeBtn = target.closest('.remove-row');
//         if (removeBtn) {
//             handleRowRemoval(removeBtn);
//             return;
//         }

//         const addToCartBtn = target.closest('button.addToCart');
//         if (addToCartBtn) {
//             handleAddToCart(addToCartBtn);
//             return;
//         }


//     });

//     // --- CHANGE SECTION ---
//     document.addEventListener('change', (e) => {
//         if (e.target.classList.contains('size-selector')) {
//             updateOrderSummary();
//         }
//     });

//     // --- SUBMIT SECTION ---
//     // document.addEventListener('submit', (e) => {
//     //     const form = e.target;
//     //     if (form.tagName === "FORM" && form.hasAttribute("data-action")) {
//     //         e.preventDefault();
//     //         sendIt(form.id);
//     //     }
//     // });

//     // --- MODAL SECTION ---
//     document.addEventListener('hidden.bs.modal', (e) => {
//         if (e.target.id === 'productDetailsModal') {
//             const homeUrl = document.body.getAttribute('data-home') || '/';
//             window.history.pushState(null, null, homeUrl);

//             // Clean up rows and reset summary
//             const container = document.getElementById('selectionContainer');
//             if (container) {
//                 const rows = container.querySelectorAll('.selection-row');
//                 rows.forEach((row, index) => {
//                     index === 0 ? row.querySelector('.selected-text').innerHTML = "Choose size..." : row.remove();
//                 });
//             }
//             updateOrderSummary();
//         }
//     });
// }

// export const handleSeasonalCard = async (actionLink = "/") => {
//     loader.show();
//     const container = document.querySelector('main#content');

//     try {
//         const response = await fetch(actionLink, {
//             headers: { "X-Requested-With": "XMLHttpRequest" },
//         });
//         if (response.ok) {
//             const html = await response.text();
//             document.body.insertAdjacentHTML('beforeend', html);

//             const modalElement = document.getElementById('productDetailsModal');
//             const modalInstance = new bootstrap.Modal(modalElement);
//             modalInstance.show();

//             window.history.pushState(null, null, actionLink);
//             if (document.querySelector('#seasonals')) getProductsByCurrentSeason();
//         }
//     } catch (err) {
//         container.innerHTML = `<div class="alert alert-danger">Error navigating: (${err})</div>`;
//     } finally {
//         loader.hide();
//     }
// };

// export const handleSizeSelection = async (option) => {
//     const row = option.closest('.selection-row');
//     const weight = option.getAttribute('data-weight');
//     const price = option.getAttribute('data-price');

//     row.setAttribute('data-weight', weight);
//     row.setAttribute('data-price', price);

//     row.querySelector('.selected-text').innerHTML =
//         `<i class="bi bi-check2-circle me-2 text-success"></i> ${weight} oz — $${parseFloat(price).toFixed(2)}`;

//     const container = document.getElementById('selectionContainer');
//     const allRows = container.querySelectorAll('.selection-row');
//     if (row === allRows[allRows.length - 1]) {
//         const newRow = row.cloneNode(true);
//         newRow.setAttribute('data-weight', '0');
//         newRow.setAttribute('data-price', '0');
//         newRow.querySelector('.selected-text').innerHTML = `<i class="bi bi-box me-2"></i> Choose size...`;
//         container.appendChild(newRow);
//     }
//     updateOrderSummary();
// };

// export const handleRowRemoval = async (btn) => {
//     const container = document.getElementById('selectionContainer');
//     const allRows = container.querySelectorAll('.selection-row');
//     const rowToRemove = btn.closest('.selection-row');

//     if (allRows.length > 1) {
//         rowToRemove.remove();

//         const remainingRows = container.querySelectorAll('.selection-row');
//         const lastRow = remainingRows[remainingRows.length - 1];
//         if (parseFloat(lastRow.getAttribute('data-price') || 0) > 0) {
//             const newRow = lastRow.cloneNode(true);
//             newRow.setAttribute('data-weight', '0');
//             newRow.setAttribute('data-price', '0');
//             newRow.querySelector('.selected-text').innerHTML = `<i class="bi bi-box me-2"></i> Choose size...`;
//             container.appendChild(newRow);
//         }
//         updateOrderSummary();
//     }
// };

// // --- Create/Update the user's shopping cart ---
// export const handleAddToCart = async (addToCartBtn) => {
//     //path to controller action
//     const actionPath = window.location.hostname + addToCartBtn.getAttribute('data-action');
//     //initialize the viewmodel arguments that need to be passed
//     const vModel = {
//         CartItems: []
//     };
//     //get the list of products (cart items)
//     const selectedItems = document.querySelectorAll('.selection-row');
//     //product id required for each cart item
//     const productId = addToCartBtn.getAttribute('data-productid');

//     selectedItems.forEach(item => {
//         //create a cart item object for the selected product weight/price
//         const cartItem = {
//             Id: item.Id,
//             ProductId: productId,
//             Price: parseFloat(item.getAttribute('data-price') || 0),
//             Weight: parseFloat(item.getAttribute('data-weight') || 0)
//         };
//         //don't add the initial "choose size" row
//         if (cartItem.Weight !== 0 && cartItem.Price !== 0) {
//             vModel.CartItems.push(cartItem);
//         }
//     });

//     //BEGIN UPDATE SEASONALS SECTION OF HOME PAGE
//     // try {
//     //     //seasonals shell that we will fill in with data below
//     //     const seasonalsCtr = document.querySelector('#seasonals');
//     //     //send the data to the server
//     //     const response = await fetch(actionPath, {
//     //         method: "POST",
//     //         headers: {
//     //             "Content-Type": "application/json", //returning view
//     //             "X-Requested-With": "XMLHttpRequest"
//     //         },
//     //         credentials: "same-origin",
//     //         body: JSON.stringify(vModel)
//     //     });
//     //     const result = await response.text();
//     //     loader.hide();
//     //     if (response.ok) {
//     //         if (seasonalsCtr) {
//     //             seasonalsCtr.innerHTML = result;
//     //         }
//     //     } else {
//     //         showNotification('danger', result.message);
//     //     }
//     // } catch (err) {
//     //     console.error("Connection failed:", err);
//     // }
//     //END UPDATE SEASONALS SECTION OF HOME PAGE

//     //BEGIN SHOWING SHOPPING CART MODAL WITH UPDATES
//     try {
//         const response = await fetch(actionPath, {
//             method: "POST",
//             headers: {
//                 "X-Requested-With": "XMLHttpRequest"
//             },
//             credentials: "same-origin",
//             body: JSON.stringify(vModel),
//         });
//         if (response.ok) {
//             //once we get the shoppingcart response, hide the product details modal
//             const productDetailsModal = document.getElementById('productDetailsModal');
//             const productDetailsModalInstance = new bootstrap.Modal(productDetailsModal);
//             productDetailsModalInstance.hide();
//             //display the shoppingcart response in a modal
//             const html = await response.text();
//             document.body.insertAdjacentHTML('beforeend', html);
//             const shoppingCartModalEl = document.getElementById('shoppingCartModal');
//             const shoppingCartModalInst = new bootstrap.Modal(shoppingCartModalEl);
//             shoppingCartModalInst.show();
//             //update the browser url state
//             window.history.pushState(null, null, actionPath);
//             //if (document.querySelector('#seasonals')) getProductsByCurrentSeason();
//         }
//     } catch (err) {
//         container.innerHTML = `<div class="alert alert-danger">Error navigating: (${err})</div>`;
//     } finally {
//         loader.hide();
//     }
//     //END SHOWING SHOPPING CART MODAL WITH UPDATES

// };

// export const updateOrderSummary = async () => {
//     let totalPrice = 0;
//     let totalWeight = 0;
//     const rows = document.querySelectorAll('.selection-row');

//     rows.forEach(row => {
//         totalPrice += parseFloat(row.getAttribute('data-price') || 0);
//         totalWeight += parseFloat(row.getAttribute('data-weight') || 0);
//     });

//     const addToCartBtn = document.querySelector('button.addToCart');
//     if (addToCartBtn) {
//         totalPrice > 0 ? addToCartBtn.classList.remove('disabled') : addToCartBtn.classList.add('disabled');
//     }

//     const priceDisp = document.getElementById('totalPriceDisplay');
//     const weightDisp = document.getElementById('totalWeightDisplay');

//     if (priceDisp) priceDisp.textContent = totalPrice.toFixed(2);
//     if (weightDisp) weightDisp.textContent = totalWeight;
// };

// //export const sendIt = async (formID) => {
// //     loader.show();
// //     const form = document.querySelector(`form#${formID}`);
// //     const formData = new FormData(form);
// //     const viewModelData = Object.fromEntries(formData.entries());

// //     const rememberMe = form.querySelector('[name="RememberMe"]');
// //     if (rememberMe) viewModelData.RememberMe = rememberMe.checked;

// //     try {
// //         const response = await fetch(form.getAttribute('data-action'), {
// //             method: "POST",
// //             headers: {
// //                 "Content-Type": "application/json",
// //                 "X-Requested-With": "XMLHttpRequest"
// //             },
// //             body: JSON.stringify(viewModelData)
// //         });
// //         const result = await response.json();
// //         loader.hide();
// //         if (response.ok) {
// //             showNotification('success', result.message);
// //             window.location.reload(true);
// //         } else {
// //             showNotification('danger', result.message);
// //         }
// //     } catch (err) {
// //         console.error("Connection failed:", err);
// //     }
// // };