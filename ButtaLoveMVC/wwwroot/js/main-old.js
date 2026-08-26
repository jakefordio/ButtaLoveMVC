import { loader, initCarousel, initCardReveal, notifyAndNavigate, showNotification } from './modules/ui.js';
import { initEvents } from './modules/events.js';

// first page load
document.addEventListener('DOMContentLoaded', () => {
    if (document.querySelector("#homeCarousel")) initCarousel();
    if (document.querySelector("#seasonals")) getProductsByCurrentSeason();
    initEvents();
});
/**
 * Pull products for the current season
 */
const getProductsByCurrentSeason = async () => {
    loader.show();
    const actionPath = "/Products/CurrentSeasonals";
    const seasonalsCtr = document.querySelector("#seasonals");
    try {
        //send the data to the server
        const response = await fetch(actionPath, {
            method: "GET",
            headers: {
                "Content-Type": "text/html", //returning view
                "X-Requested-With": "XMLHttpRequest"
            }
        });
        const result = await response.text();
        loader.hide();
        if (response.ok) {
            if (seasonalsCtr) {
                seasonalsCtr.innerHTML = result;
            }
        } else {
            showNotification('danger', result.message);
        }
    } catch (err) {
        console.error("Connection failed:", err);
    }
};




