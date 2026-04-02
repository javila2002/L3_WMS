// NOTE: THIS FILE IS ONLY USED AS REFERENCE, IT IS NOT LOADED IN THE APP
// Import the functions you need from the SDKs you need
import { initializeApp } from "https://www.gstatic.com/firebasejs/12.11.0/firebase-app.js";
// TODO: Add SDKs for Firebase products that you want to use
import { getMessaging, onMessage, getToken } from "https://www.gstatic.com/firebasejs/12.11.0/firebase-messaging.js"

// Your web app's Firebase configuration
const firebaseConfig = {
    apiKey: "AIzaSyAu9AxbJk7EJ8RfxfBw1z_QCvp64kCMF6M",
    authDomain: "l3-wms.firebaseapp.com",
    projectId: "l3-wms",
    storageBucket: "l3-wms.firebasestorage.app",
    messagingSenderId: "533745410328",
    appId: "1:533745410328:web:47e27d81761b9454e6fe6d"
};
// Initialize Firebase
const app = initializeApp(firebaseConfig);

console.log('Requesting permission...');

// Request notification permission from the user, it is always going to be requested at the begining of the webpage
const permission = await Notification.requestPermission();

const messaging = getMessaging(app);
getToken(messaging, { vapidKey: "BGGOaTaleQtTy7C60xUHOK5t-p1SgrjtSyTBWtTqncL5vnsioKk-xRAbFlO5AM_KRVGCk5kmI-bypDhWcKPwic0" })
    .then((currentToken) => {
        if (currentToken) {
            // Send the token to your server and update the UI if necessary
            console.log("Current Token is: " + currentToken);
        } else {
            // Show permission request UI
            console.log('No registration token available. Request permission to generate one.');
            // Notification.requestPermission().then((permission) => {
            //       if (permission === 'granted') {
            //         console.log('Notification permission granted.');
            //       }
            // });
        }
    }).catch((err) => {
        console.log('An error occurred while retrieving token. ', err);
    });

// file imported as service worker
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

onMessage(messaging, (payload) => {
    console.log('Message received. ', payload);

    const notificationTitle = payload.notification.title;
    const notificationOptions = {
        body: payload.notification.body
        //icon: '/firebase-logo.png'
    };

    const notification = new Notification(notificationTitle, notificationOptions);
});

// Notification.requestPermission().then((permission) => {
//       if (permission === 'granted') {
//         console.log('Notification permission granted.');
//       }
// });

//   const requestNotificationPermission = async () => {
//   console.log('Requesting permission...');
//   // Request notification permission from the user
//   const permission = await Notification.requestPermission();

//   if (permission === 'granted') {
//     console.log('Notification permission granted.');
//     // Get the FCM device token
//     try {
//       const token = await getToken(messaging, {
//         vapidKey: "YOUR_VAPID_KEY" // Get this from Firebase console > Cloud Messaging > Web Push Certificates
//       });
//       if (token) {
//         console.log('FCM Token:', token);
//         // Send this token to your backend server to store it
//       } else {
//         console.log('No FCM token received.');
//       }
//     } catch (error) {
//       console.error('Error getting FCM token:', error);
//     }
//   } else {
//     console.log('Notification permission denied.');
//   }
// };