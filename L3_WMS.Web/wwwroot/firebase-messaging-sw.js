/*
*   DO NOT MOVE THIS FILE FROM WWWROOT AS IT IS NEEDED BY FIREBASE CLOUD MESSAGE
*/

importScripts('https://www.gstatic.com/firebasejs/12.11.0/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/12.11.0/firebase-messaging-compat.js');

console.log("Service Worker started");
// Initialize the Firebase app in the service worker by passing in
// your app's Firebase config object.
// https://firebase.google.com/docs/web/setup#config-object
// Your web app's Firebase configuration

//FIREBASE ALLOWS THIS DATA TO BE EXPOSED
firebase.initializeApp({
    apiKey: "AIzaSyAu9AxbJk7EJ8RfxfBw1z_QCvp64kCMF6M",
    authDomain: "l3-wms.firebaseapp.com",
    projectId: "l3-wms",
    storageBucket: "l3-wms.firebasestorage.app",
    messagingSenderId: "533745410328",
    appId: "1:533745410328:web:47e27d81761b9454e6fe6d"
});
// Retrieve an instance of Firebase Messaging so that it can handle background
// messages.
const messaging = firebase.messaging();

messaging.onBackgroundMessage((payload) => {
    console.log(
        '[firebase-messaging-sw.js] Received background message ',
        payload
    );
    // Customize notification here
    //const notificationTitle = 'Background Message Title';
    //const notificationOptions = {
    //    body: 'Background Message body.',
    //    icon: '/firebase-logo.png'
    //};

    //self.registration.showNotification(notificationTitle, notificationOptions);
});