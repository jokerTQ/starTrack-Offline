using Android.App;
using Android.Content;

// The client connects to 127.0.0.1; creating any socket on Android still needs INTERNET.
[assembly: UsesPermission(Android.Manifest.Permission.Internet)]
// Let the app keep its loopback server alive while the player switches to the game client.
[assembly: UsesPermission(Android.Manifest.Permission.WakeLock)]
// Foreground service (the offline server) must declare a type on Android 14+ and hold this permission.
[assembly: UsesPermission(Android.Manifest.Permission.ForegroundService)]
[assembly: UsesPermission(Android.Manifest.Permission.ForegroundServiceSpecialUse)]
// Android 13+ hides the foreground notification without this runtime permission (asked at launch).
[assembly: UsesPermission(Android.Manifest.Permission.PostNotifications)]
// The host installs the game client embedded in its own assets via PackageInstaller.
[assembly: UsesPermission(Android.Manifest.Permission.RequestInstallPackages)]