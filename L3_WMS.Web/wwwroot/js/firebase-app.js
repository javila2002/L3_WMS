import { initializeApp } from "https://www.gstatic.com/firebasejs/12.11.0/firebase-app.js";
import { getMessaging, onMessage, getToken } from "https://www.gstatic.com/firebasejs/12.11.0/firebase-messaging.js"

let firebaseApp;
let unsubscribeOnMessage;

export async function StartFirebaseApp(apiKeyVal, authDomainVal, projectIdVal, storageBucketVal, messagingSenderIdVal, appIdVal, vapidKeyVal)
{
    console.log("Start firebase called with:" + apiKeyVal);

    const firebaseConfig = {
        apiKey: apiKeyVal,
        authDomain: authDomainVal,
        projectId: projectIdVal,
        storageBucket: storageBucketVal,
        messagingSenderId: messagingSenderIdVal,
        appId: appIdVal
    };

    if (firebaseApp == null) {
        firebaseApp = initializeApp(firebaseConfig);
    }

    console.log('Requesting permission...');
    // Request notification permission from the user, it is always going to be requested at the begining of the webpage
    const permission = await Notification.requestPermission();

    const messaging = getMessaging(firebaseApp);

    //const currentToken = await getToken(messaging, { vapidKey: "BGGOaTaleQtTy7C60xUHOK5t-p1SgrjtSyTBWtTqncL5vnsioKk-xRAbFlO5AM_KRVGCk5kmI-bypDhWcKPwic0" })
    //    .then((currentToken) => {
    //        if (currentToken) {
    //            // Send the token to your server and update the UI if necessary
    //            console.log("Current Token is: " + currentToken);
    //        } else {
    //            // Show permission request UI
    //            console.log('No registration token available. Request permission to generate one.');
    //            // Notification.requestPermission().then((permission) => {
    //            //       if (permission === 'granted') {
    //            //         console.log('Notification permission granted.');
    //            //       }
    //            // });
    //        }
    //    }).catch((err) => {
    //        console.log('An error occurred while retrieving token. ', err);
    //    });
    let currentToken = "";
    try {
        currentToken = await getToken(messaging, { vapidKey: vapidKeyVal });
        if (currentToken) {
            console.log("Token received:", currentToken);
        } else {
            console.log("No registration token available.");
        }
    } catch (err) {
        console.log("An error occurred while retrieving token:", err);
    }

    // file imported as service worker
    // NOTE: Multiple calls to same file with same scope makes no new installations, unless the js file content is changed,
    // in this case, the service worker is updated to new file, but installation scope remains the same.
    navigator.serviceWorker.register('/firebase-messaging-sw.js', { updateViaCache: 'none' })
        .then((registration) => {
            // Registration was successful
            console.log('Service Worker registered with scope: ', registration.scope);
            // ... get token logic using the 'messaging' object
        }).catch((err) => {
            // registration failed :(
            console.log('Service Worker registration failed: ', err);
        });

    // Handle incoming messages. Called when:
    // - a message is received while the app has focus
    // - the user clicks on an app notification created by a service worker
    //   `messaging.onBackgroundMessage` handler.
    // Only subscribe if the handler has not been created to avoid doubles
    if (unsubscribeOnMessage == null) {
        unsubscribeOnMessage = onMessage(messaging, (payload) => {
            console.log('Message received. ', payload);

            const notificationTitle = payload.notification.title;
            const notificationOptions = {
                body: payload.notification.body
                //icon: '/firebase-logo.png'
            };

            const notification = new Notification(notificationTitle, notificationOptions);
        });
    }
    return currentToken;
}

export async function DisposeAsync() {
    // Firebase claims that firebase app does not need to be Disposed, only listeners must be cancelled 
    console.log("Cleaning OnMessage");
    if (unsubscribeOnMessage != null) {
        unsubscribeOnMessage();
        unsubscribeOnMessage = null;
    }
}