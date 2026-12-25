using Android.App;
using Android.Content;

// The client connects to 127.0.0.1; creating any socket on Android still needs INTERNET.
[assembly: UsesPermission(Android.Manifest.Permission.Internet)]
// Let the app keep its loopback server alive while the player switches to the game client.
[assembly: UsesPermission(Android.Manifest.Permission.WakeLock)]