# Get Firebase Private Key

Place in this folder the file "Firebase_PrivateKey.json"

Download this file from the app register on Firebase webpage.

Go to Project Configuration -> Service Accounts -> Create private key

Rename the file as "Firebase_PrivateKey.json" and paste it here.

# Add Path to AppSettings:

"FirebaseSettings": {
	"PrivateKeyFilePath": "C:\\filepath\\Firebase_PrivateKey.json"
}

NOTE: Never add private key information to git project.