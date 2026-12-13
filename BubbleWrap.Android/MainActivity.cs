using Android.App;
using Android.Widget;
using Android.OS;
using Android.Graphics.Drawables;
using System;
using Android.Media;
using Android.Content;
using Android.Content.PM;
using Android.Views;
using System.IO;

namespace BubbleWrap
{
    [Activity(Label = "BubbleWrap", MainLauncher = true, Exported = true, Icon = "@mipmap/ic_launcher", ScreenOrientation = ScreenOrientation.Portrait)]
    public class MainActivity : Activity
    {


        private Action resetBubbles, clearBest;
        private MediaPlayer[] players = Array.Empty<MediaPlayer>();
        private ISharedPreferences Prefs => GetSharedPreferences(PackageName + ".xamarinessentials", FileCreationMode.Private);

        // Keep the original randomized pulse, but avoid imperceptibly short
        // pulses and classify the simulated bubble pop as interactive game media.
        private void VibratePop()
        {
            int duration = rnd.Next(25, 200);
            // Android one-shot amplitude range is 1–255; avoid extremely weak pulses.
            int strength = rnd.Next(64, 256);
            try
            {
                if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
                {
                    var manager = GetSystemService(VibratorManagerService) as VibratorManager;
                    if (manager?.DefaultVibrator?.HasVibrator == true)
                    {
                        int amplitude = manager.DefaultVibrator.HasAmplitudeControl
                            ? strength : VibrationEffect.DefaultAmplitude;
                        using var effect = VibrationEffect.CreateOneShot(duration, amplitude);
                        using var combined = CombinedVibration.CreateParallel(effect);
                        // Android 13+ exposes the media vibration usage.
                        using var builder = new VibrationAttributes.Builder();
                        using var attributes = builder.SetUsage((int)VibrationAttributesUsageType.Media).Build();
                        manager.Vibrate(combined, attributes);
                        return;
                    }
                }

                var vibrator = GetSystemService(VibratorService) as Vibrator;
                if (vibrator?.HasVibrator != true)
                    return;

                if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
                {
                    int amplitude = vibrator.HasAmplitudeControl
                        ? strength : VibrationEffect.DefaultAmplitude;
                    using var effect = VibrationEffect.CreateOneShot(duration, amplitude);
                    using var attributes = new AudioAttributes.Builder()
                        .SetUsage(AudioUsageKind.Game)
                        .SetContentType(AudioContentType.Sonification)
                        .Build();
                    vibrator.Vibrate(effect, attributes);
                }
                else
                {
                    vibrator.Vibrate(duration);
                }
            }
            catch (Exception ex)
            {
                // A haptic failure should never prevent a bubble from counting.
                Android.Util.Log.Warn("BubbleWrap", "Vibration failed: " + ex.Message);
            }
        }

        protected override void OnDestroy()
        {
            foreach (var player in players)
            {
                player?.Release();
                player?.Dispose();
            }
            base.OnDestroy();
        }

        //Set Global Variables
        public static bool B1B = false;
        public static bool B2B = false;
        public static bool B3B = false;
        public static bool B4B = false;
        public static bool B5B = false;
        public static bool B6B = false;
        public static bool B7B = false;
        public static bool B8B = false;
        public static bool B9B = false;
        public static bool B10B = false;
        public static bool B11B = false;
        public static bool B12B = false;
        public static bool B13B = false;
        public static bool B14B = false;
        public static bool B15B = false;
        public static bool B16B = false;
        public static bool B17B = false;
        public static bool B18B = false;
        public static bool B19B = false;
        public static bool B20B = false;
        public static bool B21B = false;
        public static bool B22B = false;
        public static bool B23B = false;
        public static bool B24B = false;
        public static bool B25B = false;
        public static bool B26B = false;
        public static bool B27B = false;
        public static bool B28B = false;
        public static bool B29B = false;
        public static bool B30B = false;
        public static bool B31B = false;
        public static bool B32B = false;
        public static bool B33B = false;
        public static bool B34B = false;
        public static bool B35B = false;
        public static bool B36B = false;
        public static bool B37B = false;
        public static bool B38B = false;
        public static bool B39B = false;
        public static bool B40B = false;
        public static bool B41B = false;
        public static bool B42B = false;
        public static bool B43B = false;
        public static bool B44B = false;
        public static bool B45B = false;
        public static bool B46B = false;
        public static bool B47B = false;
        public static bool B48B = false;
        public static bool B49B = false;
        public static bool B50B = false;
        public static bool B51B = false;
        public static bool B52B = false;
        public static bool B53B = false;
        public static bool B54B = false;
        public static bool B55B = false;
        public static bool B56B = false;
        public static bool B57B = false;
        public static bool B58B = false;
        public static bool B59B = false;
        public static bool B60B = false;
        public static bool B61B = false;
        public static bool B62B = false;
        public static bool B63B = false;
        public static bool B64B = false;
        public static bool B65B = false;
        public static bool B66B = false;
        public static bool B67B = false;
        public static bool B68B = false;
        public static bool B69B = false;
        public static bool B70B = false;
        public static bool B71B = false;
        public static bool B72B = false;
        public static bool B73B = false;
        public static bool B74B = false;
        public static bool B75B = false;
        public static bool B76B = false;
        public static bool B77B = false;
        public static bool B78B = false;
        public static bool B79B = false;
        public static bool B80B = false;
        public static bool B81B = false;
        public static bool B82B = false;
        public static bool B83B = false;
        public static bool B84B = false;
        public static bool B85B = false;
        public static bool B86B = false;
        public static bool B87B = false;
        public static bool B88B = false;
        public static bool B89B = false;
        public static bool B90B = false;
        public static bool B91B = false;
        public static bool B92B = false;
        public static bool B93B = false;
        public static bool B94B = false;
        public static bool B95B = false;
        public static bool B96B = false;
        public static bool B97B = false;
        public static bool B98B = false;
        public static bool B99B = false;
        public static bool B100B = false;
        public static bool B101B = false;
        public static bool B102B = false;
        public static bool B103B = false;
        public static bool B104B = false;
        public static bool B105B = false;
        public static bool B106B = false;
        public static bool B107B = false;
        public static bool B108B = false;
        public static bool B109B = false;
        public static bool B110B = false;
        public static bool B111B = false;
        public static bool B112B = false;
        public static bool B113B = false;
        public static bool B114B = false;
        public static bool B115B = false;
        public static bool B116B = false;
        public static bool B117B = false;
        public static bool B118B = false;
        public static bool B119B = false;
        public static bool B120B = false;
        public static bool B121B = false;
        public static bool B122B = false;
        public static bool B123B = false;
        public static bool B124B = false;
        public static bool B125B = false;
        public static bool B126B = false;
        public static bool B127B = false;
        public static bool B128B = false;
        public static bool B129B = false;
        public static bool B130B = false;
        public static bool B131B = false;
        public static bool B132B = false;
        public static bool B133B = false;
        public static bool B134B = false;
        public static bool B135B = false;
        public static bool B136B = false;
        public static bool B137B = false;
        public static bool B138B = false;
        public static bool B139B = false;
        public static bool B140B = false;
        public static bool B141B = false;
        public static bool B142B = false;
        public static bool B143B = false;
        public static bool B144B = false;
        public static bool B145B = false;
        public static bool B146B = false;
        public static bool B147B = false;
        public static bool B148B = false;
        public static bool B149B = false;
        public static bool B150B = false;
        public static bool B151B = false;
        public static bool B152B = false;
        public static bool B153B = false;
        public static bool B154B = false;
        public static bool B155B = false;
        public static bool B156B = false;
        public static bool B157B = false;
        public static bool B158B = false;
        public static bool B159B = false;
        public static bool B160B = false;
        public static bool B161B = false;
        public static bool B162B = false;
        public static bool B163B = false;
        public static bool B164B = false;
        public static bool B165B = false;
        public static bool B166B = false;
        public static bool B167B = false;
        public static bool B168B = false;
        public static bool B169B = false;
        public static bool B170B = false;
        public static bool B171B = false;
        public static bool B172B = false;
        public static bool B173B = false;
        public static bool B174B = false;
        public static bool B175B = false;
        public static bool B176B = false;
        public static bool B177B = false;
        public static bool B178B = false;
        public static bool B179B = false;
        public static bool B180B = false;
        public static bool B181B = false;
        public static bool B182B = false;
        public static bool B183B = false;
        public static bool B184B = false;
        public static bool B185B = false;
        public static bool B186B = false;
        public static bool B187B = false;
        public static bool B188B = false;
        public static bool B189B = false;
        public static bool B190B = false;
        public static bool B191B = false;
        public static bool B192B = false;
        public static bool B193B = false;
        public static bool B194B = false;
        public static bool B195B = false;
        public static bool B196B = false;
        public static bool B197B = false;
        public static bool B198B = false;
        public static bool B199B = false;
        public static bool B200B = false;
        public static bool B201B = false;
        public static bool B202B = false;
        public static bool B203B = false;
        public static bool B204B = false;
        public static bool B205B = false;
        public static bool B206B = false;
        public static bool B207B = false;
        public static bool B208B = false;
        public static bool B209B = false;
        public static bool B210B = false;
        public static bool B211B = false;
        public static bool B212B = false;
        public static bool B213B = false;
        public static bool B214B = false;
        public static bool B215B = false;
        public static bool B216B = false;
        public static bool B217B = false;
        public static bool B218B = false;
        public static bool B219B = false;
        public static bool B220B = false;
        public static bool B221B = false;
        public static bool B222B = false;
        public static bool B223B = false;
        public static bool B224B = false;
        public static bool B225B = false;
        public static bool B226B = false;
        public static bool B227B = false;
        public static bool B228B = false;
        public static bool B229B = false;
        public static bool B230B = false;
        public static bool B231B = false;
        public static bool B232B = false;
        public static bool B233B = false;
        public static bool B234B = false;
        public static bool B235B = false;
        public static bool B236B = false;
        public static bool B237B = false;
        public static bool B238B = false;
        public static bool B239B = false;
        public static bool B240B = false;
        public static bool B241B = false;
        public static bool B242B = false;
        public static bool B243B = false;
        public static bool B244B = false;
        public static bool B245B = false;
        public static bool B246B = false;
        public static bool B247B = false;
        public static bool B248B = false;
        public static bool B249B = false;
        public static bool B250B = false;
        public static bool B251B = false;
        public static bool B252B = false;
        public static bool B253B = false;
        public static bool B254B = false;
        public static bool B255B = false;
        public static bool B256B = false;
        public static bool B257B = false;
        public static bool B258B = false;
        public static bool B259B = false;
        public static bool B260B = false;
        public static bool ClearScore = false;
        public static bool ResetBool = false;
        public static bool SoundBool = true;
        public static bool VibrateBool = true;
        public static int PoppedCount = 0;
        public static int Total = 260;
        public static double PoppedPercent = 0;
        public Random rnd = new Random();
        public static string HiScore;

        //Top Menu
        /// <summary>
        /// 
        /// </summary>
        /// <param name="menu"></param>
        /// <returns></returns>
        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.top_menus, menu);

            return base.OnCreateOptionsMenu(menu);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {

            string MenuItem = item.TitleFormatted?.ToString() ?? "";

            if (MenuItem == "About")
            {
                var Version = PackageManager.GetPackageInfo(PackageName, 0).VersionName;
                Android.App.AlertDialog.Builder builder = new Android.App.AlertDialog.Builder(this);
                builder.SetTitle("About BubbleWrap");
                builder.SetMessage(Version + (Char)10 + "Created by Alex Moir" + (Char)10 + "Alex@Moir.pw" + (Char)10);
                Android.App.AlertDialog dialog = builder.Create();
                dialog.Show();
            }

            if (MenuItem == "Exit")
            {
                Finish();
                return true;
            }

            if (MenuItem == "Vibrate")
            {
                if (VibrateBool == false)
                {
                    VibrateBool = true;
                    Prefs.Edit().PutBoolean("VibrateBool", VibrateBool).Apply();
                    VibratePop();
                    Toast.MakeText(this, "Vibrate: ON", ToastLength.Short).Show();
                }
                else
                {
                    VibrateBool = false;
                    Prefs.Edit().PutBoolean("VibrateBool", VibrateBool).Apply();
                    Toast.MakeText(this, "Vibrate: OFF", ToastLength.Short).Show();
                }
            }

            if (MenuItem == "Sound")
            {
                if (SoundBool == false)
                {
                    SoundBool = true;
                    Prefs.Edit().PutBoolean("SoundBool", SoundBool).Apply();
                    Toast.MakeText(this, "Sound: ON", ToastLength.Short).Show();
                }
                else
                {
                    SoundBool = false;
                    Prefs.Edit().PutBoolean("SoundBool", SoundBool).Apply();
                    Toast.MakeText(this, "Sound: OFF", ToastLength.Short).Show();
                }
            }

            if (MenuItem == "Reset")
            {

                resetBubbles?.Invoke();

                Toast.MakeText(this, "Resetting", ToastLength.Short).Show();
            }

            if (MenuItem == "Clear Best")
            {

                clearBest?.Invoke();

            }

            return base.OnOptionsItemSelected(item);
        }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);


            // Set Resources
            SetContentView(Resource.Layout.main);
            TextView B1 = FindViewById<TextView>(Resource.Id.B1);
            TextView B2 = FindViewById<TextView>(Resource.Id.B2);
            TextView B3 = FindViewById<TextView>(Resource.Id.B3);
            TextView B4 = FindViewById<TextView>(Resource.Id.B4);
            TextView B5 = FindViewById<TextView>(Resource.Id.B5);
            TextView B6 = FindViewById<TextView>(Resource.Id.B6);
            TextView B7 = FindViewById<TextView>(Resource.Id.B7);
            TextView B8 = FindViewById<TextView>(Resource.Id.B8);
            TextView B9 = FindViewById<TextView>(Resource.Id.B9);
            TextView B10 = FindViewById<TextView>(Resource.Id.B10);
            TextView B11 = FindViewById<TextView>(Resource.Id.B11);
            TextView B12 = FindViewById<TextView>(Resource.Id.B12);
            TextView B13 = FindViewById<TextView>(Resource.Id.B13);
            TextView B14 = FindViewById<TextView>(Resource.Id.B14);
            TextView B15 = FindViewById<TextView>(Resource.Id.B15);
            TextView B16 = FindViewById<TextView>(Resource.Id.B16);
            TextView B17 = FindViewById<TextView>(Resource.Id.B17);
            TextView B18 = FindViewById<TextView>(Resource.Id.B18);
            TextView B19 = FindViewById<TextView>(Resource.Id.B19);
            TextView B20 = FindViewById<TextView>(Resource.Id.B20);
            TextView B21 = FindViewById<TextView>(Resource.Id.B21);
            TextView B22 = FindViewById<TextView>(Resource.Id.B22);
            TextView B23 = FindViewById<TextView>(Resource.Id.B23);
            TextView B24 = FindViewById<TextView>(Resource.Id.B24);
            TextView B25 = FindViewById<TextView>(Resource.Id.B25);
            TextView B26 = FindViewById<TextView>(Resource.Id.B26);
            TextView B27 = FindViewById<TextView>(Resource.Id.B27);
            TextView B28 = FindViewById<TextView>(Resource.Id.B28);
            TextView B29 = FindViewById<TextView>(Resource.Id.B29);
            TextView B30 = FindViewById<TextView>(Resource.Id.B30);
            TextView B31 = FindViewById<TextView>(Resource.Id.B31);
            TextView B32 = FindViewById<TextView>(Resource.Id.B32);
            TextView B33 = FindViewById<TextView>(Resource.Id.B33);
            TextView B34 = FindViewById<TextView>(Resource.Id.B34);
            TextView B35 = FindViewById<TextView>(Resource.Id.B35);
            TextView B36 = FindViewById<TextView>(Resource.Id.B36);
            TextView B37 = FindViewById<TextView>(Resource.Id.B37);
            TextView B38 = FindViewById<TextView>(Resource.Id.B38);
            TextView B39 = FindViewById<TextView>(Resource.Id.B39);
            TextView B40 = FindViewById<TextView>(Resource.Id.B40);
            TextView B41 = FindViewById<TextView>(Resource.Id.B41);
            TextView B42 = FindViewById<TextView>(Resource.Id.B42);
            TextView B43 = FindViewById<TextView>(Resource.Id.B43);
            TextView B44 = FindViewById<TextView>(Resource.Id.B44);
            TextView B45 = FindViewById<TextView>(Resource.Id.B45);
            TextView B46 = FindViewById<TextView>(Resource.Id.B46);
            TextView B47 = FindViewById<TextView>(Resource.Id.B47);
            TextView B48 = FindViewById<TextView>(Resource.Id.B48);
            TextView B49 = FindViewById<TextView>(Resource.Id.B49);
            TextView B50 = FindViewById<TextView>(Resource.Id.B50);
            TextView B51 = FindViewById<TextView>(Resource.Id.B51);
            TextView B52 = FindViewById<TextView>(Resource.Id.B52);
            TextView B53 = FindViewById<TextView>(Resource.Id.B53);
            TextView B54 = FindViewById<TextView>(Resource.Id.B54);
            TextView B55 = FindViewById<TextView>(Resource.Id.B55);
            TextView B56 = FindViewById<TextView>(Resource.Id.B56);
            TextView B57 = FindViewById<TextView>(Resource.Id.B57);
            TextView B58 = FindViewById<TextView>(Resource.Id.B58);
            TextView B59 = FindViewById<TextView>(Resource.Id.B59);
            TextView B60 = FindViewById<TextView>(Resource.Id.B60);
            TextView B61 = FindViewById<TextView>(Resource.Id.B61);
            TextView B62 = FindViewById<TextView>(Resource.Id.B62);
            TextView B63 = FindViewById<TextView>(Resource.Id.B63);
            TextView B64 = FindViewById<TextView>(Resource.Id.B64);
            TextView B65 = FindViewById<TextView>(Resource.Id.B65);
            TextView B66 = FindViewById<TextView>(Resource.Id.B66);
            TextView B67 = FindViewById<TextView>(Resource.Id.B67);
            TextView B68 = FindViewById<TextView>(Resource.Id.B68);
            TextView B69 = FindViewById<TextView>(Resource.Id.B69);
            TextView B70 = FindViewById<TextView>(Resource.Id.B70);
            TextView B71 = FindViewById<TextView>(Resource.Id.B71);
            TextView B72 = FindViewById<TextView>(Resource.Id.B72);
            TextView B73 = FindViewById<TextView>(Resource.Id.B73);
            TextView B74 = FindViewById<TextView>(Resource.Id.B74);
            TextView B75 = FindViewById<TextView>(Resource.Id.B75);
            TextView B76 = FindViewById<TextView>(Resource.Id.B76);
            TextView B77 = FindViewById<TextView>(Resource.Id.B77);
            TextView B78 = FindViewById<TextView>(Resource.Id.B78);
            TextView B79 = FindViewById<TextView>(Resource.Id.B79);
            TextView B80 = FindViewById<TextView>(Resource.Id.B80);
            TextView B81 = FindViewById<TextView>(Resource.Id.B81);
            TextView B82 = FindViewById<TextView>(Resource.Id.B82);
            TextView B83 = FindViewById<TextView>(Resource.Id.B83);
            TextView B84 = FindViewById<TextView>(Resource.Id.B84);
            TextView B85 = FindViewById<TextView>(Resource.Id.B85);
            TextView B86 = FindViewById<TextView>(Resource.Id.B86);
            TextView B87 = FindViewById<TextView>(Resource.Id.B87);
            TextView B88 = FindViewById<TextView>(Resource.Id.B88);
            TextView B89 = FindViewById<TextView>(Resource.Id.B89);
            TextView B90 = FindViewById<TextView>(Resource.Id.B90);
            TextView B91 = FindViewById<TextView>(Resource.Id.B91);
            TextView B92 = FindViewById<TextView>(Resource.Id.B92);
            TextView B93 = FindViewById<TextView>(Resource.Id.B93);
            TextView B94 = FindViewById<TextView>(Resource.Id.B94);
            TextView B95 = FindViewById<TextView>(Resource.Id.B95);
            TextView B96 = FindViewById<TextView>(Resource.Id.B96);
            TextView B97 = FindViewById<TextView>(Resource.Id.B97);
            TextView B98 = FindViewById<TextView>(Resource.Id.B98);
            TextView B99 = FindViewById<TextView>(Resource.Id.B99);
            TextView B100 = FindViewById<TextView>(Resource.Id.B100);
            TextView B101 = FindViewById<TextView>(Resource.Id.B101);
            TextView B102 = FindViewById<TextView>(Resource.Id.B102);
            TextView B103 = FindViewById<TextView>(Resource.Id.B103);
            TextView B104 = FindViewById<TextView>(Resource.Id.B104);
            TextView B105 = FindViewById<TextView>(Resource.Id.B105);
            TextView B106 = FindViewById<TextView>(Resource.Id.B106);
            TextView B107 = FindViewById<TextView>(Resource.Id.B107);
            TextView B108 = FindViewById<TextView>(Resource.Id.B108);
            TextView B109 = FindViewById<TextView>(Resource.Id.B109);
            TextView B110 = FindViewById<TextView>(Resource.Id.B110);
            TextView B111 = FindViewById<TextView>(Resource.Id.B111);
            TextView B112 = FindViewById<TextView>(Resource.Id.B112);
            TextView B113 = FindViewById<TextView>(Resource.Id.B113);
            TextView B114 = FindViewById<TextView>(Resource.Id.B114);
            TextView B115 = FindViewById<TextView>(Resource.Id.B115);
            TextView B116 = FindViewById<TextView>(Resource.Id.B116);
            TextView B117 = FindViewById<TextView>(Resource.Id.B117);
            TextView B118 = FindViewById<TextView>(Resource.Id.B118);
            TextView B119 = FindViewById<TextView>(Resource.Id.B119);
            TextView B120 = FindViewById<TextView>(Resource.Id.B120);
            TextView B121 = FindViewById<TextView>(Resource.Id.B121);
            TextView B122 = FindViewById<TextView>(Resource.Id.B122);
            TextView B123 = FindViewById<TextView>(Resource.Id.B123);
            TextView B124 = FindViewById<TextView>(Resource.Id.B124);
            TextView B125 = FindViewById<TextView>(Resource.Id.B125);
            TextView B126 = FindViewById<TextView>(Resource.Id.B126);
            TextView B127 = FindViewById<TextView>(Resource.Id.B127);
            TextView B128 = FindViewById<TextView>(Resource.Id.B128);
            TextView B129 = FindViewById<TextView>(Resource.Id.B129);
            TextView B130 = FindViewById<TextView>(Resource.Id.B130);
            TextView B131 = FindViewById<TextView>(Resource.Id.B131);
            TextView B132 = FindViewById<TextView>(Resource.Id.B132);
            TextView B133 = FindViewById<TextView>(Resource.Id.B133);
            TextView B134 = FindViewById<TextView>(Resource.Id.B134);
            TextView B135 = FindViewById<TextView>(Resource.Id.B135);
            TextView B136 = FindViewById<TextView>(Resource.Id.B136);
            TextView B137 = FindViewById<TextView>(Resource.Id.B137);
            TextView B138 = FindViewById<TextView>(Resource.Id.B138);
            TextView B139 = FindViewById<TextView>(Resource.Id.B139);
            TextView B140 = FindViewById<TextView>(Resource.Id.B140);
            TextView B141 = FindViewById<TextView>(Resource.Id.B141);
            TextView B142 = FindViewById<TextView>(Resource.Id.B142);
            TextView B143 = FindViewById<TextView>(Resource.Id.B143);
            TextView B144 = FindViewById<TextView>(Resource.Id.B144);
            TextView B145 = FindViewById<TextView>(Resource.Id.B145);
            TextView B146 = FindViewById<TextView>(Resource.Id.B146);
            TextView B147 = FindViewById<TextView>(Resource.Id.B147);
            TextView B148 = FindViewById<TextView>(Resource.Id.B148);
            TextView B149 = FindViewById<TextView>(Resource.Id.B149);
            TextView B150 = FindViewById<TextView>(Resource.Id.B150);
            TextView B151 = FindViewById<TextView>(Resource.Id.B151);
            TextView B152 = FindViewById<TextView>(Resource.Id.B152);
            TextView B153 = FindViewById<TextView>(Resource.Id.B153);
            TextView B154 = FindViewById<TextView>(Resource.Id.B154);
            TextView B155 = FindViewById<TextView>(Resource.Id.B155);
            TextView B156 = FindViewById<TextView>(Resource.Id.B156);
            TextView B157 = FindViewById<TextView>(Resource.Id.B157);
            TextView B158 = FindViewById<TextView>(Resource.Id.B158);
            TextView B159 = FindViewById<TextView>(Resource.Id.B159);
            TextView B160 = FindViewById<TextView>(Resource.Id.B160);
            TextView B161 = FindViewById<TextView>(Resource.Id.B161);
            TextView B162 = FindViewById<TextView>(Resource.Id.B162);
            TextView B163 = FindViewById<TextView>(Resource.Id.B163);
            TextView B164 = FindViewById<TextView>(Resource.Id.B164);
            TextView B165 = FindViewById<TextView>(Resource.Id.B165);
            TextView B166 = FindViewById<TextView>(Resource.Id.B166);
            TextView B167 = FindViewById<TextView>(Resource.Id.B167);
            TextView B168 = FindViewById<TextView>(Resource.Id.B168);
            TextView B169 = FindViewById<TextView>(Resource.Id.B169);
            TextView B170 = FindViewById<TextView>(Resource.Id.B170);
            TextView B171 = FindViewById<TextView>(Resource.Id.B171);
            TextView B172 = FindViewById<TextView>(Resource.Id.B172);
            TextView B173 = FindViewById<TextView>(Resource.Id.B173);
            TextView B174 = FindViewById<TextView>(Resource.Id.B174);
            TextView B175 = FindViewById<TextView>(Resource.Id.B175);
            TextView B176 = FindViewById<TextView>(Resource.Id.B176);
            TextView B177 = FindViewById<TextView>(Resource.Id.B177);
            TextView B178 = FindViewById<TextView>(Resource.Id.B178);
            TextView B179 = FindViewById<TextView>(Resource.Id.B179);
            TextView B180 = FindViewById<TextView>(Resource.Id.B180);
            TextView B181 = FindViewById<TextView>(Resource.Id.B181);
            TextView B182 = FindViewById<TextView>(Resource.Id.B182);
            TextView B183 = FindViewById<TextView>(Resource.Id.B183);
            TextView B184 = FindViewById<TextView>(Resource.Id.B184);
            TextView B185 = FindViewById<TextView>(Resource.Id.B185);
            TextView B186 = FindViewById<TextView>(Resource.Id.B186);
            TextView B187 = FindViewById<TextView>(Resource.Id.B187);
            TextView B188 = FindViewById<TextView>(Resource.Id.B188);
            TextView B189 = FindViewById<TextView>(Resource.Id.B189);
            TextView B190 = FindViewById<TextView>(Resource.Id.B190);
            TextView B191 = FindViewById<TextView>(Resource.Id.B191);
            TextView B192 = FindViewById<TextView>(Resource.Id.B192);
            TextView B193 = FindViewById<TextView>(Resource.Id.B193);
            TextView B194 = FindViewById<TextView>(Resource.Id.B194);
            TextView B195 = FindViewById<TextView>(Resource.Id.B195);
            TextView B196 = FindViewById<TextView>(Resource.Id.B196);
            TextView B197 = FindViewById<TextView>(Resource.Id.B197);
            TextView B198 = FindViewById<TextView>(Resource.Id.B198);
            TextView B199 = FindViewById<TextView>(Resource.Id.B199);
            TextView B200 = FindViewById<TextView>(Resource.Id.B200);
            TextView B201 = FindViewById<TextView>(Resource.Id.B201);
            TextView B202 = FindViewById<TextView>(Resource.Id.B202);
            TextView B203 = FindViewById<TextView>(Resource.Id.B203);
            TextView B204 = FindViewById<TextView>(Resource.Id.B204);
            TextView B205 = FindViewById<TextView>(Resource.Id.B205);
            TextView B206 = FindViewById<TextView>(Resource.Id.B206);
            TextView B207 = FindViewById<TextView>(Resource.Id.B207);
            TextView B208 = FindViewById<TextView>(Resource.Id.B208);
            TextView B209 = FindViewById<TextView>(Resource.Id.B209);
            TextView B210 = FindViewById<TextView>(Resource.Id.B210);
            TextView B211 = FindViewById<TextView>(Resource.Id.B211);
            TextView B212 = FindViewById<TextView>(Resource.Id.B212);
            TextView B213 = FindViewById<TextView>(Resource.Id.B213);
            TextView B214 = FindViewById<TextView>(Resource.Id.B214);
            TextView B215 = FindViewById<TextView>(Resource.Id.B215);
            TextView B216 = FindViewById<TextView>(Resource.Id.B216);
            TextView B217 = FindViewById<TextView>(Resource.Id.B217);
            TextView B218 = FindViewById<TextView>(Resource.Id.B218);
            TextView B219 = FindViewById<TextView>(Resource.Id.B219);
            TextView B220 = FindViewById<TextView>(Resource.Id.B220);
            TextView B221 = FindViewById<TextView>(Resource.Id.B221);
            TextView B222 = FindViewById<TextView>(Resource.Id.B222);
            TextView B223 = FindViewById<TextView>(Resource.Id.B223);
            TextView B224 = FindViewById<TextView>(Resource.Id.B224);
            TextView B225 = FindViewById<TextView>(Resource.Id.B225);
            TextView B226 = FindViewById<TextView>(Resource.Id.B226);
            TextView B227 = FindViewById<TextView>(Resource.Id.B227);
            TextView B228 = FindViewById<TextView>(Resource.Id.B228);
            TextView B229 = FindViewById<TextView>(Resource.Id.B229);
            TextView B230 = FindViewById<TextView>(Resource.Id.B230);
            TextView B231 = FindViewById<TextView>(Resource.Id.B231);
            TextView B232 = FindViewById<TextView>(Resource.Id.B232);
            TextView B233 = FindViewById<TextView>(Resource.Id.B233);
            TextView B234 = FindViewById<TextView>(Resource.Id.B234);
            TextView B235 = FindViewById<TextView>(Resource.Id.B235);
            TextView B236 = FindViewById<TextView>(Resource.Id.B236);
            TextView B237 = FindViewById<TextView>(Resource.Id.B237);
            TextView B238 = FindViewById<TextView>(Resource.Id.B238);
            TextView B239 = FindViewById<TextView>(Resource.Id.B239);
            TextView B240 = FindViewById<TextView>(Resource.Id.B240);
            TextView B241 = FindViewById<TextView>(Resource.Id.B241);
            TextView B242 = FindViewById<TextView>(Resource.Id.B242);
            TextView B243 = FindViewById<TextView>(Resource.Id.B243);
            TextView B244 = FindViewById<TextView>(Resource.Id.B244);
            TextView B245 = FindViewById<TextView>(Resource.Id.B245);
            TextView B246 = FindViewById<TextView>(Resource.Id.B246);
            TextView B247 = FindViewById<TextView>(Resource.Id.B247);
            TextView B248 = FindViewById<TextView>(Resource.Id.B248);
            TextView B249 = FindViewById<TextView>(Resource.Id.B249);
            TextView B250 = FindViewById<TextView>(Resource.Id.B250);
            TextView B251 = FindViewById<TextView>(Resource.Id.B251);
            TextView B252 = FindViewById<TextView>(Resource.Id.B252);
            TextView B253 = FindViewById<TextView>(Resource.Id.B253);
            TextView B254 = FindViewById<TextView>(Resource.Id.B254);
            TextView B255 = FindViewById<TextView>(Resource.Id.B255);
            TextView B256 = FindViewById<TextView>(Resource.Id.B256);
            TextView B257 = FindViewById<TextView>(Resource.Id.B257);
            TextView B258 = FindViewById<TextView>(Resource.Id.B258);
            TextView B259 = FindViewById<TextView>(Resource.Id.B259);
            TextView B260 = FindViewById<TextView>(Resource.Id.B260);
            TextView PoppedCountView = FindViewById<TextView>(Resource.Id.PoppedCountView);
            TextView PercentView = FindViewById<TextView>(Resource.Id.PercentView);
            TextView HiScoreView = FindViewById<TextView>(Resource.Id.HiScoreView);
            TextView textPopped = FindViewById<TextView>(Resource.Id.textPopped);
            TextView textBest = FindViewById<TextView>(Resource.Id.textBest);
            TextView textSec = FindViewById<TextView>(Resource.Id.textSec);
            Chronometer chronometer1 = FindViewById<Chronometer>(Resource.Id.chronometer1);

            // The original 13 x 20 layout now uses equal weights to fit the window.
            //Set Images

            // Reset static state when Android recreates this Activity.
            PoppedCount = 0;
            PoppedPercent = 0;
            B1B = false;
            B2B = false;
            B3B = false;
            B4B = false;
            B5B = false;
            B6B = false;
            B7B = false;
            B8B = false;
            B9B = false;
            B10B = false;
            B11B = false;
            B12B = false;
            B13B = false;
            B14B = false;
            B15B = false;
            B16B = false;
            B17B = false;
            B18B = false;
            B19B = false;
            B20B = false;
            B21B = false;
            B22B = false;
            B23B = false;
            B24B = false;
            B25B = false;
            B26B = false;
            B27B = false;
            B28B = false;
            B29B = false;
            B30B = false;
            B31B = false;
            B32B = false;
            B33B = false;
            B34B = false;
            B35B = false;
            B36B = false;
            B37B = false;
            B38B = false;
            B39B = false;
            B40B = false;
            B41B = false;
            B42B = false;
            B43B = false;
            B44B = false;
            B45B = false;
            B46B = false;
            B47B = false;
            B48B = false;
            B49B = false;
            B50B = false;
            B51B = false;
            B52B = false;
            B53B = false;
            B54B = false;
            B55B = false;
            B56B = false;
            B57B = false;
            B58B = false;
            B59B = false;
            B60B = false;
            B61B = false;
            B62B = false;
            B63B = false;
            B64B = false;
            B65B = false;
            B66B = false;
            B67B = false;
            B68B = false;
            B69B = false;
            B70B = false;
            B71B = false;
            B72B = false;
            B73B = false;
            B74B = false;
            B75B = false;
            B76B = false;
            B77B = false;
            B78B = false;
            B79B = false;
            B80B = false;
            B81B = false;
            B82B = false;
            B83B = false;
            B84B = false;
            B85B = false;
            B86B = false;
            B87B = false;
            B88B = false;
            B89B = false;
            B90B = false;
            B91B = false;
            B92B = false;
            B93B = false;
            B94B = false;
            B95B = false;
            B96B = false;
            B97B = false;
            B98B = false;
            B99B = false;
            B100B = false;
            B101B = false;
            B102B = false;
            B103B = false;
            B104B = false;
            B105B = false;
            B106B = false;
            B107B = false;
            B108B = false;
            B109B = false;
            B110B = false;
            B111B = false;
            B112B = false;
            B113B = false;
            B114B = false;
            B115B = false;
            B116B = false;
            B117B = false;
            B118B = false;
            B119B = false;
            B120B = false;
            B121B = false;
            B122B = false;
            B123B = false;
            B124B = false;
            B125B = false;
            B126B = false;
            B127B = false;
            B128B = false;
            B129B = false;
            B130B = false;
            B131B = false;
            B132B = false;
            B133B = false;
            B134B = false;
            B135B = false;
            B136B = false;
            B137B = false;
            B138B = false;
            B139B = false;
            B140B = false;
            B141B = false;
            B142B = false;
            B143B = false;
            B144B = false;
            B145B = false;
            B146B = false;
            B147B = false;
            B148B = false;
            B149B = false;
            B150B = false;
            B151B = false;
            B152B = false;
            B153B = false;
            B154B = false;
            B155B = false;
            B156B = false;
            B157B = false;
            B158B = false;
            B159B = false;
            B160B = false;
            B161B = false;
            B162B = false;
            B163B = false;
            B164B = false;
            B165B = false;
            B166B = false;
            B167B = false;
            B168B = false;
            B169B = false;
            B170B = false;
            B171B = false;
            B172B = false;
            B173B = false;
            B174B = false;
            B175B = false;
            B176B = false;
            B177B = false;
            B178B = false;
            B179B = false;
            B180B = false;
            B181B = false;
            B182B = false;
            B183B = false;
            B184B = false;
            B185B = false;
            B186B = false;
            B187B = false;
            B188B = false;
            B189B = false;
            B190B = false;
            B191B = false;
            B192B = false;
            B193B = false;
            B194B = false;
            B195B = false;
            B196B = false;
            B197B = false;
            B198B = false;
            B199B = false;
            B200B = false;
            B201B = false;
            B202B = false;
            B203B = false;
            B204B = false;
            B205B = false;
            B206B = false;
            B207B = false;
            B208B = false;
            B209B = false;
            B210B = false;
            B211B = false;
            B212B = false;
            B213B = false;
            B214B = false;
            B215B = false;
            B216B = false;
            B217B = false;
            B218B = false;
            B219B = false;
            B220B = false;
            B221B = false;
            B222B = false;
            B223B = false;
            B224B = false;
            B225B = false;
            B226B = false;
            B227B = false;
            B228B = false;
            B229B = false;
            B230B = false;
            B231B = false;
            B232B = false;
            B233B = false;
            B234B = false;
            B235B = false;
            B236B = false;
            B237B = false;
            B238B = false;
            B239B = false;
            B240B = false;
            B241B = false;
            B242B = false;
            B243B = false;
            B244B = false;
            B245B = false;
            B246B = false;
            B247B = false;
            B248B = false;
            B249B = false;
            B250B = false;
            B251B = false;
            B252B = false;
            B253B = false;
            B254B = false;
            B255B = false;
            B256B = false;
            B257B = false;
            B258B = false;
            B259B = false;
            B260B = false;
            //Set Sounds
            MediaPlayer Pop1 = MediaPlayer.Create(this, Resource.Raw.pop1);
            MediaPlayer Pop2 = MediaPlayer.Create(this, Resource.Raw.pop2);
            MediaPlayer Pop3 = MediaPlayer.Create(this, Resource.Raw.pop3);
            MediaPlayer Pop4 = MediaPlayer.Create(this, Resource.Raw.pop4);
            MediaPlayer Inflate = MediaPlayer.Create(this, Resource.Raw.inflate);
            players = new[] { Pop1, Pop2, Pop3, Pop4, Inflate };

            //Prefrences
            HiScore = Prefs.GetString("HiScore", "0");
            HiScoreView.Text = HiScore.ToString();
            VibrateBool = Prefs.GetBoolean("VibrateBool", true);
            SoundBool = Prefs.GetBoolean("SoundBool", true);


            //Reset Action
            resetBubbles = () =>
            {

                //Sound
                if (SoundBool == true)
                {
                    Inflate.SeekTo(0);
                    Inflate.Start();
                }

                //Reset View
                chronometer1.Stop();
                chronometer1.Text = "00:00";
                PoppedCount = 0;
                PoppedCountView.Text = "0";
                PoppedPercent = 0;
                PercentView.Text = "0%";

                //Reset button status 
                B1B = false; B1.Enabled = true;
                B2B = false; B2.Enabled = true;
                B3B = false; B3.Enabled = true;
                B4B = false; B4.Enabled = true;
                B5B = false; B5.Enabled = true;
                B6B = false; B6.Enabled = true;
                B7B = false; B7.Enabled = true;
                B8B = false; B8.Enabled = true;
                B9B = false; B9.Enabled = true;
                B10B = false; B10.Enabled = true;
                B11B = false; B11.Enabled = true;
                B12B = false; B12.Enabled = true;
                B13B = false; B13.Enabled = true;
                B14B = false; B14.Enabled = true;
                B15B = false; B15.Enabled = true;
                B16B = false; B16.Enabled = true;
                B17B = false; B17.Enabled = true;
                B18B = false; B18.Enabled = true;
                B19B = false; B19.Enabled = true;
                B20B = false; B20.Enabled = true;
                B21B = false; B21.Enabled = true;
                B22B = false; B22.Enabled = true;
                B23B = false; B23.Enabled = true;
                B24B = false; B24.Enabled = true;
                B25B = false; B25.Enabled = true;
                B26B = false; B26.Enabled = true;
                B27B = false; B27.Enabled = true;
                B28B = false; B28.Enabled = true;
                B29B = false; B29.Enabled = true;
                B30B = false; B30.Enabled = true;
                B31B = false; B31.Enabled = true;
                B32B = false; B32.Enabled = true;
                B33B = false; B33.Enabled = true;
                B34B = false; B34.Enabled = true;
                B35B = false; B35.Enabled = true;
                B36B = false; B36.Enabled = true;
                B37B = false; B37.Enabled = true;
                B38B = false; B38.Enabled = true;
                B39B = false; B39.Enabled = true;
                B40B = false; B40.Enabled = true;
                B41B = false; B41.Enabled = true;
                B42B = false; B42.Enabled = true;
                B43B = false; B43.Enabled = true;
                B44B = false; B44.Enabled = true;
                B45B = false; B45.Enabled = true;
                B46B = false; B46.Enabled = true;
                B47B = false; B47.Enabled = true;
                B48B = false; B48.Enabled = true;
                B49B = false; B49.Enabled = true;
                B50B = false; B50.Enabled = true;
                B51B = false; B51.Enabled = true;
                B52B = false; B52.Enabled = true;
                B53B = false; B53.Enabled = true;
                B54B = false; B54.Enabled = true;
                B55B = false; B55.Enabled = true;
                B56B = false; B56.Enabled = true;
                B57B = false; B57.Enabled = true;
                B58B = false; B58.Enabled = true;
                B59B = false; B59.Enabled = true;
                B60B = false; B60.Enabled = true;
                B61B = false; B61.Enabled = true;
                B62B = false; B62.Enabled = true;
                B63B = false; B63.Enabled = true;
                B64B = false; B64.Enabled = true;
                B65B = false; B65.Enabled = true;
                B66B = false; B66.Enabled = true;
                B67B = false; B67.Enabled = true;
                B68B = false; B68.Enabled = true;
                B69B = false; B69.Enabled = true;
                B70B = false; B70.Enabled = true;
                B71B = false; B71.Enabled = true;
                B72B = false; B72.Enabled = true;
                B73B = false; B73.Enabled = true;
                B74B = false; B74.Enabled = true;
                B75B = false; B75.Enabled = true;
                B76B = false; B76.Enabled = true;
                B77B = false; B77.Enabled = true;
                B78B = false; B78.Enabled = true;
                B79B = false; B79.Enabled = true;
                B80B = false; B80.Enabled = true;
                B81B = false; B81.Enabled = true;
                B82B = false; B82.Enabled = true;
                B83B = false; B83.Enabled = true;
                B84B = false; B84.Enabled = true;
                B85B = false; B85.Enabled = true;
                B86B = false; B86.Enabled = true;
                B87B = false; B87.Enabled = true;
                B88B = false; B88.Enabled = true;
                B89B = false; B89.Enabled = true;
                B90B = false; B90.Enabled = true;
                B91B = false; B91.Enabled = true;
                B92B = false; B92.Enabled = true;
                B93B = false; B93.Enabled = true;
                B94B = false; B94.Enabled = true;
                B95B = false; B95.Enabled = true;
                B96B = false; B96.Enabled = true;
                B97B = false; B97.Enabled = true;
                B98B = false; B98.Enabled = true;
                B99B = false; B99.Enabled = true;
                B100B = false; B100.Enabled = true;
                B101B = false; B101.Enabled = true;
                B102B = false; B102.Enabled = true;
                B103B = false; B103.Enabled = true;
                B104B = false; B104.Enabled = true;
                B105B = false; B105.Enabled = true;
                B106B = false; B106.Enabled = true;
                B107B = false; B107.Enabled = true;
                B108B = false; B108.Enabled = true;
                B109B = false; B109.Enabled = true;
                B110B = false; B110.Enabled = true;
                B111B = false; B111.Enabled = true;
                B112B = false; B112.Enabled = true;
                B113B = false; B113.Enabled = true;
                B114B = false; B114.Enabled = true;
                B115B = false; B115.Enabled = true;
                B116B = false; B116.Enabled = true;
                B117B = false; B117.Enabled = true;
                B118B = false; B118.Enabled = true;
                B119B = false; B119.Enabled = true;
                B120B = false; B120.Enabled = true;
                B121B = false; B121.Enabled = true;
                B122B = false; B122.Enabled = true;
                B123B = false; B123.Enabled = true;
                B124B = false; B124.Enabled = true;
                B125B = false; B125.Enabled = true;
                B126B = false; B126.Enabled = true;
                B127B = false; B127.Enabled = true;
                B128B = false; B128.Enabled = true;
                B129B = false; B129.Enabled = true;
                B130B = false; B130.Enabled = true;
                B131B = false; B131.Enabled = true;
                B132B = false; B132.Enabled = true;
                B133B = false; B133.Enabled = true;
                B134B = false; B134.Enabled = true;
                B135B = false; B135.Enabled = true;
                B136B = false; B136.Enabled = true;
                B137B = false; B137.Enabled = true;
                B138B = false; B138.Enabled = true;
                B139B = false; B139.Enabled = true;
                B140B = false; B140.Enabled = true;
                B141B = false; B141.Enabled = true;
                B142B = false; B142.Enabled = true;
                B143B = false; B143.Enabled = true;
                B144B = false; B144.Enabled = true;
                B145B = false; B145.Enabled = true;
                B146B = false; B146.Enabled = true;
                B147B = false; B147.Enabled = true;
                B148B = false; B148.Enabled = true;
                B149B = false; B149.Enabled = true;
                B150B = false; B150.Enabled = true;
                B151B = false; B151.Enabled = true;
                B152B = false; B152.Enabled = true;
                B153B = false; B153.Enabled = true;
                B154B = false; B154.Enabled = true;
                B155B = false; B155.Enabled = true;
                B156B = false; B156.Enabled = true;
                B157B = false; B157.Enabled = true;
                B158B = false; B158.Enabled = true;
                B159B = false; B159.Enabled = true;
                B160B = false; B160.Enabled = true;
                B161B = false; B161.Enabled = true;
                B162B = false; B162.Enabled = true;
                B163B = false; B163.Enabled = true;
                B164B = false; B164.Enabled = true;
                B165B = false; B165.Enabled = true;
                B166B = false; B166.Enabled = true;
                B167B = false; B167.Enabled = true;
                B168B = false; B168.Enabled = true;
                B169B = false; B169.Enabled = true;
                B170B = false; B170.Enabled = true;
                B171B = false; B171.Enabled = true;
                B172B = false; B172.Enabled = true;
                B173B = false; B173.Enabled = true;
                B174B = false; B174.Enabled = true;
                B175B = false; B175.Enabled = true;
                B176B = false; B176.Enabled = true;
                B177B = false; B177.Enabled = true;
                B178B = false; B178.Enabled = true;
                B179B = false; B179.Enabled = true;
                B180B = false; B180.Enabled = true;
                B181B = false; B181.Enabled = true;
                B182B = false; B182.Enabled = true;
                B183B = false; B183.Enabled = true;
                B184B = false; B184.Enabled = true;
                B185B = false; B185.Enabled = true;
                B186B = false; B186.Enabled = true;
                B187B = false; B187.Enabled = true;
                B188B = false; B188.Enabled = true;
                B189B = false; B189.Enabled = true;
                B190B = false; B190.Enabled = true;
                B191B = false; B191.Enabled = true;
                B192B = false; B192.Enabled = true;
                B193B = false; B193.Enabled = true;
                B194B = false; B194.Enabled = true;
                B195B = false; B195.Enabled = true;
                B196B = false; B196.Enabled = true;
                B197B = false; B197.Enabled = true;
                B198B = false; B198.Enabled = true;
                B199B = false; B199.Enabled = true;
                B200B = false; B200.Enabled = true;
                B201B = false; B201.Enabled = true;
                B202B = false; B202.Enabled = true;
                B203B = false; B203.Enabled = true;
                B204B = false; B204.Enabled = true;
                B205B = false; B205.Enabled = true;
                B206B = false; B206.Enabled = true;
                B207B = false; B207.Enabled = true;
                B208B = false; B208.Enabled = true;
                B209B = false; B209.Enabled = true;
                B210B = false; B210.Enabled = true;
                B211B = false; B211.Enabled = true;
                B212B = false; B212.Enabled = true;
                B213B = false; B213.Enabled = true;
                B214B = false; B214.Enabled = true;
                B215B = false; B215.Enabled = true;
                B216B = false; B216.Enabled = true;
                B217B = false; B217.Enabled = true;
                B218B = false; B218.Enabled = true;
                B219B = false; B219.Enabled = true;
                B220B = false; B220.Enabled = true;
                B221B = false; B221.Enabled = true;
                B222B = false; B222.Enabled = true;
                B223B = false; B223.Enabled = true;
                B224B = false; B224.Enabled = true;
                B225B = false; B225.Enabled = true;
                B226B = false; B226.Enabled = true;
                B227B = false; B227.Enabled = true;
                B228B = false; B228.Enabled = true;
                B229B = false; B229.Enabled = true;
                B230B = false; B230.Enabled = true;
                B231B = false; B231.Enabled = true;
                B232B = false; B232.Enabled = true;
                B233B = false; B233.Enabled = true;
                B234B = false; B234.Enabled = true;
                B235B = false; B235.Enabled = true;
                B236B = false; B236.Enabled = true;
                B237B = false; B237.Enabled = true;
                B238B = false; B238.Enabled = true;
                B239B = false; B239.Enabled = true;
                B240B = false; B240.Enabled = true;
                B241B = false; B241.Enabled = true;
                B242B = false; B242.Enabled = true;
                B243B = false; B243.Enabled = true;
                B244B = false; B244.Enabled = true;
                B245B = false; B245.Enabled = true;
                B246B = false; B246.Enabled = true;
                B247B = false; B247.Enabled = true;
                B248B = false; B248.Enabled = true;
                B249B = false; B249.Enabled = true;
                B250B = false; B250.Enabled = true;
                B251B = false; B251.Enabled = true;
                B252B = false; B252.Enabled = true;
                B253B = false; B253.Enabled = true;
                B254B = false; B254.Enabled = true;
                B255B = false; B255.Enabled = true;
                B256B = false; B256.Enabled = true;
                B257B = false; B257.Enabled = true;
                B258B = false; B258.Enabled = true;
                B259B = false; B259.Enabled = true;
                B260B = false; B260.Enabled = true;

                //Reset Button Backgrounds
                B1.SetBackgroundResource(Resource.Drawable.bubble);
                B2.SetBackgroundResource(Resource.Drawable.bubble);
                B3.SetBackgroundResource(Resource.Drawable.bubble);
                B4.SetBackgroundResource(Resource.Drawable.bubble);
                B5.SetBackgroundResource(Resource.Drawable.bubble);
                B6.SetBackgroundResource(Resource.Drawable.bubble);
                B7.SetBackgroundResource(Resource.Drawable.bubble);
                B8.SetBackgroundResource(Resource.Drawable.bubble);
                B9.SetBackgroundResource(Resource.Drawable.bubble);
                B10.SetBackgroundResource(Resource.Drawable.bubble);
                B11.SetBackgroundResource(Resource.Drawable.bubble);
                B12.SetBackgroundResource(Resource.Drawable.bubble);
                B13.SetBackgroundResource(Resource.Drawable.bubble);
                B14.SetBackgroundResource(Resource.Drawable.bubble);
                B15.SetBackgroundResource(Resource.Drawable.bubble);
                B16.SetBackgroundResource(Resource.Drawable.bubble);
                B17.SetBackgroundResource(Resource.Drawable.bubble);
                B18.SetBackgroundResource(Resource.Drawable.bubble);
                B19.SetBackgroundResource(Resource.Drawable.bubble);
                B20.SetBackgroundResource(Resource.Drawable.bubble);
                B21.SetBackgroundResource(Resource.Drawable.bubble);
                B22.SetBackgroundResource(Resource.Drawable.bubble);
                B23.SetBackgroundResource(Resource.Drawable.bubble);
                B24.SetBackgroundResource(Resource.Drawable.bubble);
                B25.SetBackgroundResource(Resource.Drawable.bubble);
                B26.SetBackgroundResource(Resource.Drawable.bubble);
                B27.SetBackgroundResource(Resource.Drawable.bubble);
                B28.SetBackgroundResource(Resource.Drawable.bubble);
                B29.SetBackgroundResource(Resource.Drawable.bubble);
                B30.SetBackgroundResource(Resource.Drawable.bubble);
                B31.SetBackgroundResource(Resource.Drawable.bubble);
                B32.SetBackgroundResource(Resource.Drawable.bubble);
                B33.SetBackgroundResource(Resource.Drawable.bubble);
                B34.SetBackgroundResource(Resource.Drawable.bubble);
                B35.SetBackgroundResource(Resource.Drawable.bubble);
                B36.SetBackgroundResource(Resource.Drawable.bubble);
                B37.SetBackgroundResource(Resource.Drawable.bubble);
                B38.SetBackgroundResource(Resource.Drawable.bubble);
                B39.SetBackgroundResource(Resource.Drawable.bubble);
                B40.SetBackgroundResource(Resource.Drawable.bubble);
                B41.SetBackgroundResource(Resource.Drawable.bubble);
                B42.SetBackgroundResource(Resource.Drawable.bubble);
                B43.SetBackgroundResource(Resource.Drawable.bubble);
                B44.SetBackgroundResource(Resource.Drawable.bubble);
                B45.SetBackgroundResource(Resource.Drawable.bubble);
                B46.SetBackgroundResource(Resource.Drawable.bubble);
                B47.SetBackgroundResource(Resource.Drawable.bubble);
                B48.SetBackgroundResource(Resource.Drawable.bubble);
                B49.SetBackgroundResource(Resource.Drawable.bubble);
                B50.SetBackgroundResource(Resource.Drawable.bubble);
                B51.SetBackgroundResource(Resource.Drawable.bubble);
                B52.SetBackgroundResource(Resource.Drawable.bubble);
                B53.SetBackgroundResource(Resource.Drawable.bubble);
                B54.SetBackgroundResource(Resource.Drawable.bubble);
                B55.SetBackgroundResource(Resource.Drawable.bubble);
                B56.SetBackgroundResource(Resource.Drawable.bubble);
                B57.SetBackgroundResource(Resource.Drawable.bubble);
                B58.SetBackgroundResource(Resource.Drawable.bubble);
                B59.SetBackgroundResource(Resource.Drawable.bubble);
                B60.SetBackgroundResource(Resource.Drawable.bubble);
                B61.SetBackgroundResource(Resource.Drawable.bubble);
                B62.SetBackgroundResource(Resource.Drawable.bubble);
                B63.SetBackgroundResource(Resource.Drawable.bubble);
                B64.SetBackgroundResource(Resource.Drawable.bubble);
                B65.SetBackgroundResource(Resource.Drawable.bubble);
                B66.SetBackgroundResource(Resource.Drawable.bubble);
                B67.SetBackgroundResource(Resource.Drawable.bubble);
                B68.SetBackgroundResource(Resource.Drawable.bubble);
                B69.SetBackgroundResource(Resource.Drawable.bubble);
                B70.SetBackgroundResource(Resource.Drawable.bubble);
                B71.SetBackgroundResource(Resource.Drawable.bubble);
                B72.SetBackgroundResource(Resource.Drawable.bubble);
                B73.SetBackgroundResource(Resource.Drawable.bubble);
                B74.SetBackgroundResource(Resource.Drawable.bubble);
                B75.SetBackgroundResource(Resource.Drawable.bubble);
                B76.SetBackgroundResource(Resource.Drawable.bubble);
                B77.SetBackgroundResource(Resource.Drawable.bubble);
                B78.SetBackgroundResource(Resource.Drawable.bubble);
                B79.SetBackgroundResource(Resource.Drawable.bubble);
                B80.SetBackgroundResource(Resource.Drawable.bubble);
                B81.SetBackgroundResource(Resource.Drawable.bubble);
                B82.SetBackgroundResource(Resource.Drawable.bubble);
                B83.SetBackgroundResource(Resource.Drawable.bubble);
                B84.SetBackgroundResource(Resource.Drawable.bubble);
                B85.SetBackgroundResource(Resource.Drawable.bubble);
                B86.SetBackgroundResource(Resource.Drawable.bubble);
                B87.SetBackgroundResource(Resource.Drawable.bubble);
                B88.SetBackgroundResource(Resource.Drawable.bubble);
                B89.SetBackgroundResource(Resource.Drawable.bubble);
                B90.SetBackgroundResource(Resource.Drawable.bubble);
                B91.SetBackgroundResource(Resource.Drawable.bubble);
                B92.SetBackgroundResource(Resource.Drawable.bubble);
                B93.SetBackgroundResource(Resource.Drawable.bubble);
                B94.SetBackgroundResource(Resource.Drawable.bubble);
                B95.SetBackgroundResource(Resource.Drawable.bubble);
                B96.SetBackgroundResource(Resource.Drawable.bubble);
                B97.SetBackgroundResource(Resource.Drawable.bubble);
                B98.SetBackgroundResource(Resource.Drawable.bubble);
                B99.SetBackgroundResource(Resource.Drawable.bubble);
                B100.SetBackgroundResource(Resource.Drawable.bubble);
                B101.SetBackgroundResource(Resource.Drawable.bubble);
                B102.SetBackgroundResource(Resource.Drawable.bubble);
                B103.SetBackgroundResource(Resource.Drawable.bubble);
                B104.SetBackgroundResource(Resource.Drawable.bubble);
                B105.SetBackgroundResource(Resource.Drawable.bubble);
                B106.SetBackgroundResource(Resource.Drawable.bubble);
                B107.SetBackgroundResource(Resource.Drawable.bubble);
                B108.SetBackgroundResource(Resource.Drawable.bubble);
                B109.SetBackgroundResource(Resource.Drawable.bubble);
                B110.SetBackgroundResource(Resource.Drawable.bubble);
                B111.SetBackgroundResource(Resource.Drawable.bubble);
                B112.SetBackgroundResource(Resource.Drawable.bubble);
                B113.SetBackgroundResource(Resource.Drawable.bubble);
                B114.SetBackgroundResource(Resource.Drawable.bubble);
                B115.SetBackgroundResource(Resource.Drawable.bubble);
                B116.SetBackgroundResource(Resource.Drawable.bubble);
                B117.SetBackgroundResource(Resource.Drawable.bubble);
                B118.SetBackgroundResource(Resource.Drawable.bubble);
                B119.SetBackgroundResource(Resource.Drawable.bubble);
                B120.SetBackgroundResource(Resource.Drawable.bubble);
                B121.SetBackgroundResource(Resource.Drawable.bubble);
                B122.SetBackgroundResource(Resource.Drawable.bubble);
                B123.SetBackgroundResource(Resource.Drawable.bubble);
                B124.SetBackgroundResource(Resource.Drawable.bubble);
                B125.SetBackgroundResource(Resource.Drawable.bubble);
                B126.SetBackgroundResource(Resource.Drawable.bubble);
                B127.SetBackgroundResource(Resource.Drawable.bubble);
                B128.SetBackgroundResource(Resource.Drawable.bubble);
                B129.SetBackgroundResource(Resource.Drawable.bubble);
                B130.SetBackgroundResource(Resource.Drawable.bubble);
                B131.SetBackgroundResource(Resource.Drawable.bubble);
                B132.SetBackgroundResource(Resource.Drawable.bubble);
                B133.SetBackgroundResource(Resource.Drawable.bubble);
                B134.SetBackgroundResource(Resource.Drawable.bubble);
                B135.SetBackgroundResource(Resource.Drawable.bubble);
                B136.SetBackgroundResource(Resource.Drawable.bubble);
                B137.SetBackgroundResource(Resource.Drawable.bubble);
                B138.SetBackgroundResource(Resource.Drawable.bubble);
                B139.SetBackgroundResource(Resource.Drawable.bubble);
                B140.SetBackgroundResource(Resource.Drawable.bubble);
                B141.SetBackgroundResource(Resource.Drawable.bubble);
                B142.SetBackgroundResource(Resource.Drawable.bubble);
                B143.SetBackgroundResource(Resource.Drawable.bubble);
                B144.SetBackgroundResource(Resource.Drawable.bubble);
                B145.SetBackgroundResource(Resource.Drawable.bubble);
                B146.SetBackgroundResource(Resource.Drawable.bubble);
                B147.SetBackgroundResource(Resource.Drawable.bubble);
                B148.SetBackgroundResource(Resource.Drawable.bubble);
                B149.SetBackgroundResource(Resource.Drawable.bubble);
                B150.SetBackgroundResource(Resource.Drawable.bubble);
                B151.SetBackgroundResource(Resource.Drawable.bubble);
                B152.SetBackgroundResource(Resource.Drawable.bubble);
                B153.SetBackgroundResource(Resource.Drawable.bubble);
                B154.SetBackgroundResource(Resource.Drawable.bubble);
                B155.SetBackgroundResource(Resource.Drawable.bubble);
                B156.SetBackgroundResource(Resource.Drawable.bubble);
                B157.SetBackgroundResource(Resource.Drawable.bubble);
                B158.SetBackgroundResource(Resource.Drawable.bubble);
                B159.SetBackgroundResource(Resource.Drawable.bubble);
                B160.SetBackgroundResource(Resource.Drawable.bubble);
                B161.SetBackgroundResource(Resource.Drawable.bubble);
                B162.SetBackgroundResource(Resource.Drawable.bubble);
                B163.SetBackgroundResource(Resource.Drawable.bubble);
                B164.SetBackgroundResource(Resource.Drawable.bubble);
                B165.SetBackgroundResource(Resource.Drawable.bubble);
                B166.SetBackgroundResource(Resource.Drawable.bubble);
                B167.SetBackgroundResource(Resource.Drawable.bubble);
                B168.SetBackgroundResource(Resource.Drawable.bubble);
                B169.SetBackgroundResource(Resource.Drawable.bubble);
                B170.SetBackgroundResource(Resource.Drawable.bubble);
                B171.SetBackgroundResource(Resource.Drawable.bubble);
                B172.SetBackgroundResource(Resource.Drawable.bubble);
                B173.SetBackgroundResource(Resource.Drawable.bubble);
                B174.SetBackgroundResource(Resource.Drawable.bubble);
                B175.SetBackgroundResource(Resource.Drawable.bubble);
                B176.SetBackgroundResource(Resource.Drawable.bubble);
                B177.SetBackgroundResource(Resource.Drawable.bubble);
                B178.SetBackgroundResource(Resource.Drawable.bubble);
                B179.SetBackgroundResource(Resource.Drawable.bubble);
                B180.SetBackgroundResource(Resource.Drawable.bubble);
                B181.SetBackgroundResource(Resource.Drawable.bubble);
                B182.SetBackgroundResource(Resource.Drawable.bubble);
                B183.SetBackgroundResource(Resource.Drawable.bubble);
                B184.SetBackgroundResource(Resource.Drawable.bubble);
                B185.SetBackgroundResource(Resource.Drawable.bubble);
                B186.SetBackgroundResource(Resource.Drawable.bubble);
                B187.SetBackgroundResource(Resource.Drawable.bubble);
                B188.SetBackgroundResource(Resource.Drawable.bubble);
                B189.SetBackgroundResource(Resource.Drawable.bubble);
                B190.SetBackgroundResource(Resource.Drawable.bubble);
                B191.SetBackgroundResource(Resource.Drawable.bubble);
                B192.SetBackgroundResource(Resource.Drawable.bubble);
                B193.SetBackgroundResource(Resource.Drawable.bubble);
                B194.SetBackgroundResource(Resource.Drawable.bubble);
                B195.SetBackgroundResource(Resource.Drawable.bubble);
                B196.SetBackgroundResource(Resource.Drawable.bubble);
                B197.SetBackgroundResource(Resource.Drawable.bubble);
                B198.SetBackgroundResource(Resource.Drawable.bubble);
                B199.SetBackgroundResource(Resource.Drawable.bubble);
                B200.SetBackgroundResource(Resource.Drawable.bubble);
                B201.SetBackgroundResource(Resource.Drawable.bubble);
                B202.SetBackgroundResource(Resource.Drawable.bubble);
                B203.SetBackgroundResource(Resource.Drawable.bubble);
                B204.SetBackgroundResource(Resource.Drawable.bubble);
                B205.SetBackgroundResource(Resource.Drawable.bubble);
                B206.SetBackgroundResource(Resource.Drawable.bubble);
                B207.SetBackgroundResource(Resource.Drawable.bubble);
                B208.SetBackgroundResource(Resource.Drawable.bubble);
                B209.SetBackgroundResource(Resource.Drawable.bubble);
                B210.SetBackgroundResource(Resource.Drawable.bubble);
                B211.SetBackgroundResource(Resource.Drawable.bubble);
                B212.SetBackgroundResource(Resource.Drawable.bubble);
                B213.SetBackgroundResource(Resource.Drawable.bubble);
                B214.SetBackgroundResource(Resource.Drawable.bubble);
                B215.SetBackgroundResource(Resource.Drawable.bubble);
                B216.SetBackgroundResource(Resource.Drawable.bubble);
                B217.SetBackgroundResource(Resource.Drawable.bubble);
                B218.SetBackgroundResource(Resource.Drawable.bubble);
                B219.SetBackgroundResource(Resource.Drawable.bubble);
                B220.SetBackgroundResource(Resource.Drawable.bubble);
                B221.SetBackgroundResource(Resource.Drawable.bubble);
                B222.SetBackgroundResource(Resource.Drawable.bubble);
                B223.SetBackgroundResource(Resource.Drawable.bubble);
                B224.SetBackgroundResource(Resource.Drawable.bubble);
                B225.SetBackgroundResource(Resource.Drawable.bubble);
                B226.SetBackgroundResource(Resource.Drawable.bubble);
                B227.SetBackgroundResource(Resource.Drawable.bubble);
                B228.SetBackgroundResource(Resource.Drawable.bubble);
                B229.SetBackgroundResource(Resource.Drawable.bubble);
                B230.SetBackgroundResource(Resource.Drawable.bubble);
                B231.SetBackgroundResource(Resource.Drawable.bubble);
                B232.SetBackgroundResource(Resource.Drawable.bubble);
                B233.SetBackgroundResource(Resource.Drawable.bubble);
                B234.SetBackgroundResource(Resource.Drawable.bubble);
                B235.SetBackgroundResource(Resource.Drawable.bubble);
                B236.SetBackgroundResource(Resource.Drawable.bubble);
                B237.SetBackgroundResource(Resource.Drawable.bubble);
                B238.SetBackgroundResource(Resource.Drawable.bubble);
                B239.SetBackgroundResource(Resource.Drawable.bubble);
                B240.SetBackgroundResource(Resource.Drawable.bubble);
                B241.SetBackgroundResource(Resource.Drawable.bubble);
                B242.SetBackgroundResource(Resource.Drawable.bubble);
                B243.SetBackgroundResource(Resource.Drawable.bubble);
                B244.SetBackgroundResource(Resource.Drawable.bubble);
                B245.SetBackgroundResource(Resource.Drawable.bubble);
                B246.SetBackgroundResource(Resource.Drawable.bubble);
                B247.SetBackgroundResource(Resource.Drawable.bubble);
                B248.SetBackgroundResource(Resource.Drawable.bubble);
                B249.SetBackgroundResource(Resource.Drawable.bubble);
                B250.SetBackgroundResource(Resource.Drawable.bubble);
                B251.SetBackgroundResource(Resource.Drawable.bubble);
                B252.SetBackgroundResource(Resource.Drawable.bubble);
                B253.SetBackgroundResource(Resource.Drawable.bubble);
                B254.SetBackgroundResource(Resource.Drawable.bubble);
                B255.SetBackgroundResource(Resource.Drawable.bubble);
                B256.SetBackgroundResource(Resource.Drawable.bubble);
                B257.SetBackgroundResource(Resource.Drawable.bubble);
                B258.SetBackgroundResource(Resource.Drawable.bubble);
                B259.SetBackgroundResource(Resource.Drawable.bubble);
                B260.SetBackgroundResource(Resource.Drawable.bubble);

            };


            // Menu callbacks run on the UI thread; no polling timer is needed.
            clearBest = () =>
            {
                HiScore = "0";
                Prefs.Edit().PutString("HiScore", HiScore).Apply();
                HiScoreView.Text = HiScore;
            };

            //Click Actions
            Action POPSound = () =>
            {

                //Sound
                if (SoundBool == true)
                {
                    MediaPlayer PopSound = Pop1;

                    int PickPop = rnd.Next(1, 5);

                    switch (PickPop)
                    {
                        case 1:
                            PopSound = Pop1;
                            break;

                        case 2:
                            PopSound = Pop2;
                            break;

                        case 3:
                            PopSound = Pop3;
                            break;

                        case 4:
                            PopSound = Pop4;
                            break;
                    }

                    PopSound.SeekTo(0);
                    PopSound.Start();
                }

                //Vibrate
                if (VibrateBool == true)
                {
                    VibratePop();
                }

                //Count
                PoppedCount++;

                //View
                PoppedCountView.Text = PoppedCount.ToString();
                PoppedPercent = ((double)PoppedCount / Total);
                PercentView.Text = PoppedPercent.ToString("0.0%");

                //Chonometer Start Stop
                if (PoppedCount == 1)
                {
                    chronometer1.Base = SystemClock.ElapsedRealtime();
                    chronometer1.Start();
                }
                if (PoppedCount == Total)//Total
                {
                    chronometer1.Stop();

                    int NewScore = Convert.ToInt32(Math.Round(((SystemClock.ElapsedRealtime() - chronometer1.Base) / 1000.0 ) - 0.5 ));
                    int OldScore = Convert.ToInt32(HiScoreView.Text);

                    if(NewScore < OldScore || OldScore == 0)
                    {
                        HiScore = NewScore.ToString();
                        Prefs.Edit().PutString("HiScore", HiScore).Apply();
                        HiScoreView.Text = HiScore.ToString();
                        Toast.MakeText(this, HiScore + "s New Best!", ToastLength.Long).Show();
                    }                    
                }
            };


            //Bubbles
            B1.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B1B) { B1B = true; B1.SetBackgroundResource(Resource.Drawable.bubblepop); B1.Enabled = false; POPSound(); } };
            B2.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B2B) { B2B = true; B2.SetBackgroundResource(Resource.Drawable.bubblepop); B2.Enabled = false; POPSound(); } };
            B3.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B3B) { B3B = true; B3.SetBackgroundResource(Resource.Drawable.bubblepop); B3.Enabled = false; POPSound(); } };
            B4.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B4B) { B4B = true; B4.SetBackgroundResource(Resource.Drawable.bubblepop); B4.Enabled = false; POPSound(); } };
            B5.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B5B) { B5B = true; B5.SetBackgroundResource(Resource.Drawable.bubblepop); B5.Enabled = false; POPSound(); } };
            B6.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B6B) { B6B = true; B6.SetBackgroundResource(Resource.Drawable.bubblepop); B6.Enabled = false; POPSound(); } };
            B7.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B7B) { B7B = true; B7.SetBackgroundResource(Resource.Drawable.bubblepop); B7.Enabled = false; POPSound(); } };
            B8.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B8B) { B8B = true; B8.SetBackgroundResource(Resource.Drawable.bubblepop); B8.Enabled = false; POPSound(); } };
            B9.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B9B) { B9B = true; B9.SetBackgroundResource(Resource.Drawable.bubblepop); B9.Enabled = false; POPSound(); } };
            B10.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B10B) { B10B = true; B10.SetBackgroundResource(Resource.Drawable.bubblepop); B10.Enabled = false; POPSound(); } };
            B11.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B11B) { B11B = true; B11.SetBackgroundResource(Resource.Drawable.bubblepop); B11.Enabled = false; POPSound(); } };
            B12.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B12B) { B12B = true; B12.SetBackgroundResource(Resource.Drawable.bubblepop); B12.Enabled = false; POPSound(); } };
            B13.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B13B) { B13B = true; B13.SetBackgroundResource(Resource.Drawable.bubblepop); B13.Enabled = false; POPSound(); } };
            B14.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B14B) { B14B = true; B14.SetBackgroundResource(Resource.Drawable.bubblepop); B14.Enabled = false; POPSound(); } };
            B15.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B15B) { B15B = true; B15.SetBackgroundResource(Resource.Drawable.bubblepop); B15.Enabled = false; POPSound(); } };
            B16.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B16B) { B16B = true; B16.SetBackgroundResource(Resource.Drawable.bubblepop); B16.Enabled = false; POPSound(); } };
            B17.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B17B) { B17B = true; B17.SetBackgroundResource(Resource.Drawable.bubblepop); B17.Enabled = false; POPSound(); } };
            B18.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B18B) { B18B = true; B18.SetBackgroundResource(Resource.Drawable.bubblepop); B18.Enabled = false; POPSound(); } };
            B19.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B19B) { B19B = true; B19.SetBackgroundResource(Resource.Drawable.bubblepop); B19.Enabled = false; POPSound(); } };
            B20.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B20B) { B20B = true; B20.SetBackgroundResource(Resource.Drawable.bubblepop); B20.Enabled = false; POPSound(); } };
            B21.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B21B) { B21B = true; B21.SetBackgroundResource(Resource.Drawable.bubblepop); B21.Enabled = false; POPSound(); } };
            B22.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B22B) { B22B = true; B22.SetBackgroundResource(Resource.Drawable.bubblepop); B22.Enabled = false; POPSound(); } };
            B23.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B23B) { B23B = true; B23.SetBackgroundResource(Resource.Drawable.bubblepop); B23.Enabled = false; POPSound(); } };
            B24.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B24B) { B24B = true; B24.SetBackgroundResource(Resource.Drawable.bubblepop); B24.Enabled = false; POPSound(); } };
            B25.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B25B) { B25B = true; B25.SetBackgroundResource(Resource.Drawable.bubblepop); B25.Enabled = false; POPSound(); } };
            B26.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B26B) { B26B = true; B26.SetBackgroundResource(Resource.Drawable.bubblepop); B26.Enabled = false; POPSound(); } };
            B27.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B27B) { B27B = true; B27.SetBackgroundResource(Resource.Drawable.bubblepop); B27.Enabled = false; POPSound(); } };
            B28.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B28B) { B28B = true; B28.SetBackgroundResource(Resource.Drawable.bubblepop); B28.Enabled = false; POPSound(); } };
            B29.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B29B) { B29B = true; B29.SetBackgroundResource(Resource.Drawable.bubblepop); B29.Enabled = false; POPSound(); } };
            B30.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B30B) { B30B = true; B30.SetBackgroundResource(Resource.Drawable.bubblepop); B30.Enabled = false; POPSound(); } };
            B31.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B31B) { B31B = true; B31.SetBackgroundResource(Resource.Drawable.bubblepop); B31.Enabled = false; POPSound(); } };
            B32.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B32B) { B32B = true; B32.SetBackgroundResource(Resource.Drawable.bubblepop); B32.Enabled = false; POPSound(); } };
            B33.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B33B) { B33B = true; B33.SetBackgroundResource(Resource.Drawable.bubblepop); B33.Enabled = false; POPSound(); } };
            B34.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B34B) { B34B = true; B34.SetBackgroundResource(Resource.Drawable.bubblepop); B34.Enabled = false; POPSound(); } };
            B35.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B35B) { B35B = true; B35.SetBackgroundResource(Resource.Drawable.bubblepop); B35.Enabled = false; POPSound(); } };
            B36.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B36B) { B36B = true; B36.SetBackgroundResource(Resource.Drawable.bubblepop); B36.Enabled = false; POPSound(); } };
            B37.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B37B) { B37B = true; B37.SetBackgroundResource(Resource.Drawable.bubblepop); B37.Enabled = false; POPSound(); } };
            B38.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B38B) { B38B = true; B38.SetBackgroundResource(Resource.Drawable.bubblepop); B38.Enabled = false; POPSound(); } };
            B39.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B39B) { B39B = true; B39.SetBackgroundResource(Resource.Drawable.bubblepop); B39.Enabled = false; POPSound(); } };
            B40.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B40B) { B40B = true; B40.SetBackgroundResource(Resource.Drawable.bubblepop); B40.Enabled = false; POPSound(); } };
            B41.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B41B) { B41B = true; B41.SetBackgroundResource(Resource.Drawable.bubblepop); B41.Enabled = false; POPSound(); } };
            B42.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B42B) { B42B = true; B42.SetBackgroundResource(Resource.Drawable.bubblepop); B42.Enabled = false; POPSound(); } };
            B43.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B43B) { B43B = true; B43.SetBackgroundResource(Resource.Drawable.bubblepop); B43.Enabled = false; POPSound(); } };
            B44.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B44B) { B44B = true; B44.SetBackgroundResource(Resource.Drawable.bubblepop); B44.Enabled = false; POPSound(); } };
            B45.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B45B) { B45B = true; B45.SetBackgroundResource(Resource.Drawable.bubblepop); B45.Enabled = false; POPSound(); } };
            B46.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B46B) { B46B = true; B46.SetBackgroundResource(Resource.Drawable.bubblepop); B46.Enabled = false; POPSound(); } };
            B47.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B47B) { B47B = true; B47.SetBackgroundResource(Resource.Drawable.bubblepop); B47.Enabled = false; POPSound(); } };
            B48.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B48B) { B48B = true; B48.SetBackgroundResource(Resource.Drawable.bubblepop); B48.Enabled = false; POPSound(); } };
            B49.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B49B) { B49B = true; B49.SetBackgroundResource(Resource.Drawable.bubblepop); B49.Enabled = false; POPSound(); } };
            B50.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B50B) { B50B = true; B50.SetBackgroundResource(Resource.Drawable.bubblepop); B50.Enabled = false; POPSound(); } };
            B51.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B51B) { B51B = true; B51.SetBackgroundResource(Resource.Drawable.bubblepop); B51.Enabled = false; POPSound(); } };
            B52.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B52B) { B52B = true; B52.SetBackgroundResource(Resource.Drawable.bubblepop); B52.Enabled = false; POPSound(); } };
            B53.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B53B) { B53B = true; B53.SetBackgroundResource(Resource.Drawable.bubblepop); B53.Enabled = false; POPSound(); } };
            B54.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B54B) { B54B = true; B54.SetBackgroundResource(Resource.Drawable.bubblepop); B54.Enabled = false; POPSound(); } };
            B55.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B55B) { B55B = true; B55.SetBackgroundResource(Resource.Drawable.bubblepop); B55.Enabled = false; POPSound(); } };
            B56.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B56B) { B56B = true; B56.SetBackgroundResource(Resource.Drawable.bubblepop); B56.Enabled = false; POPSound(); } };
            B57.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B57B) { B57B = true; B57.SetBackgroundResource(Resource.Drawable.bubblepop); B57.Enabled = false; POPSound(); } };
            B58.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B58B) { B58B = true; B58.SetBackgroundResource(Resource.Drawable.bubblepop); B58.Enabled = false; POPSound(); } };
            B59.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B59B) { B59B = true; B59.SetBackgroundResource(Resource.Drawable.bubblepop); B59.Enabled = false; POPSound(); } };
            B60.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B60B) { B60B = true; B60.SetBackgroundResource(Resource.Drawable.bubblepop); B60.Enabled = false; POPSound(); } };
            B61.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B61B) { B61B = true; B61.SetBackgroundResource(Resource.Drawable.bubblepop); B61.Enabled = false; POPSound(); } };
            B62.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B62B) { B62B = true; B62.SetBackgroundResource(Resource.Drawable.bubblepop); B62.Enabled = false; POPSound(); } };
            B63.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B63B) { B63B = true; B63.SetBackgroundResource(Resource.Drawable.bubblepop); B63.Enabled = false; POPSound(); } };
            B64.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B64B) { B64B = true; B64.SetBackgroundResource(Resource.Drawable.bubblepop); B64.Enabled = false; POPSound(); } };
            B65.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B65B) { B65B = true; B65.SetBackgroundResource(Resource.Drawable.bubblepop); B65.Enabled = false; POPSound(); } };
            B66.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B66B) { B66B = true; B66.SetBackgroundResource(Resource.Drawable.bubblepop); B66.Enabled = false; POPSound(); } };
            B67.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B67B) { B67B = true; B67.SetBackgroundResource(Resource.Drawable.bubblepop); B67.Enabled = false; POPSound(); } };
            B68.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B68B) { B68B = true; B68.SetBackgroundResource(Resource.Drawable.bubblepop); B68.Enabled = false; POPSound(); } };
            B69.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B69B) { B69B = true; B69.SetBackgroundResource(Resource.Drawable.bubblepop); B69.Enabled = false; POPSound(); } };
            B70.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B70B) { B70B = true; B70.SetBackgroundResource(Resource.Drawable.bubblepop); B70.Enabled = false; POPSound(); } };
            B71.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B71B) { B71B = true; B71.SetBackgroundResource(Resource.Drawable.bubblepop); B71.Enabled = false; POPSound(); } };
            B72.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B72B) { B72B = true; B72.SetBackgroundResource(Resource.Drawable.bubblepop); B72.Enabled = false; POPSound(); } };
            B73.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B73B) { B73B = true; B73.SetBackgroundResource(Resource.Drawable.bubblepop); B73.Enabled = false; POPSound(); } };
            B74.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B74B) { B74B = true; B74.SetBackgroundResource(Resource.Drawable.bubblepop); B74.Enabled = false; POPSound(); } };
            B75.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B75B) { B75B = true; B75.SetBackgroundResource(Resource.Drawable.bubblepop); B75.Enabled = false; POPSound(); } };
            B76.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B76B) { B76B = true; B76.SetBackgroundResource(Resource.Drawable.bubblepop); B76.Enabled = false; POPSound(); } };
            B77.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B77B) { B77B = true; B77.SetBackgroundResource(Resource.Drawable.bubblepop); B77.Enabled = false; POPSound(); } };
            B78.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B78B) { B78B = true; B78.SetBackgroundResource(Resource.Drawable.bubblepop); B78.Enabled = false; POPSound(); } };
            B79.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B79B) { B79B = true; B79.SetBackgroundResource(Resource.Drawable.bubblepop); B79.Enabled = false; POPSound(); } };
            B80.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B80B) { B80B = true; B80.SetBackgroundResource(Resource.Drawable.bubblepop); B80.Enabled = false; POPSound(); } };
            B81.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B81B) { B81B = true; B81.SetBackgroundResource(Resource.Drawable.bubblepop); B81.Enabled = false; POPSound(); } };
            B82.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B82B) { B82B = true; B82.SetBackgroundResource(Resource.Drawable.bubblepop); B82.Enabled = false; POPSound(); } };
            B83.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B83B) { B83B = true; B83.SetBackgroundResource(Resource.Drawable.bubblepop); B83.Enabled = false; POPSound(); } };
            B84.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B84B) { B84B = true; B84.SetBackgroundResource(Resource.Drawable.bubblepop); B84.Enabled = false; POPSound(); } };
            B85.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B85B) { B85B = true; B85.SetBackgroundResource(Resource.Drawable.bubblepop); B85.Enabled = false; POPSound(); } };
            B86.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B86B) { B86B = true; B86.SetBackgroundResource(Resource.Drawable.bubblepop); B86.Enabled = false; POPSound(); } };
            B87.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B87B) { B87B = true; B87.SetBackgroundResource(Resource.Drawable.bubblepop); B87.Enabled = false; POPSound(); } };
            B88.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B88B) { B88B = true; B88.SetBackgroundResource(Resource.Drawable.bubblepop); B88.Enabled = false; POPSound(); } };
            B89.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B89B) { B89B = true; B89.SetBackgroundResource(Resource.Drawable.bubblepop); B89.Enabled = false; POPSound(); } };
            B90.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B90B) { B90B = true; B90.SetBackgroundResource(Resource.Drawable.bubblepop); B90.Enabled = false; POPSound(); } };
            B91.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B91B) { B91B = true; B91.SetBackgroundResource(Resource.Drawable.bubblepop); B91.Enabled = false; POPSound(); } };
            B92.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B92B) { B92B = true; B92.SetBackgroundResource(Resource.Drawable.bubblepop); B92.Enabled = false; POPSound(); } };
            B93.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B93B) { B93B = true; B93.SetBackgroundResource(Resource.Drawable.bubblepop); B93.Enabled = false; POPSound(); } };
            B94.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B94B) { B94B = true; B94.SetBackgroundResource(Resource.Drawable.bubblepop); B94.Enabled = false; POPSound(); } };
            B95.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B95B) { B95B = true; B95.SetBackgroundResource(Resource.Drawable.bubblepop); B95.Enabled = false; POPSound(); } };
            B96.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B96B) { B96B = true; B96.SetBackgroundResource(Resource.Drawable.bubblepop); B96.Enabled = false; POPSound(); } };
            B97.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B97B) { B97B = true; B97.SetBackgroundResource(Resource.Drawable.bubblepop); B97.Enabled = false; POPSound(); } };
            B98.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B98B) { B98B = true; B98.SetBackgroundResource(Resource.Drawable.bubblepop); B98.Enabled = false; POPSound(); } };
            B99.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B99B) { B99B = true; B99.SetBackgroundResource(Resource.Drawable.bubblepop); B99.Enabled = false; POPSound(); } };
            B100.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B100B) { B100B = true; B100.SetBackgroundResource(Resource.Drawable.bubblepop); B100.Enabled = false; POPSound(); } };
            B101.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B101B) { B101B = true; B101.SetBackgroundResource(Resource.Drawable.bubblepop); B101.Enabled = false; POPSound(); } };
            B102.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B102B) { B102B = true; B102.SetBackgroundResource(Resource.Drawable.bubblepop); B102.Enabled = false; POPSound(); } };
            B103.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B103B) { B103B = true; B103.SetBackgroundResource(Resource.Drawable.bubblepop); B103.Enabled = false; POPSound(); } };
            B104.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B104B) { B104B = true; B104.SetBackgroundResource(Resource.Drawable.bubblepop); B104.Enabled = false; POPSound(); } };
            B105.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B105B) { B105B = true; B105.SetBackgroundResource(Resource.Drawable.bubblepop); B105.Enabled = false; POPSound(); } };
            B106.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B106B) { B106B = true; B106.SetBackgroundResource(Resource.Drawable.bubblepop); B106.Enabled = false; POPSound(); } };
            B107.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B107B) { B107B = true; B107.SetBackgroundResource(Resource.Drawable.bubblepop); B107.Enabled = false; POPSound(); } };
            B108.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B108B) { B108B = true; B108.SetBackgroundResource(Resource.Drawable.bubblepop); B108.Enabled = false; POPSound(); } };
            B109.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B109B) { B109B = true; B109.SetBackgroundResource(Resource.Drawable.bubblepop); B109.Enabled = false; POPSound(); } };
            B110.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B110B) { B110B = true; B110.SetBackgroundResource(Resource.Drawable.bubblepop); B110.Enabled = false; POPSound(); } };
            B111.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B111B) { B111B = true; B111.SetBackgroundResource(Resource.Drawable.bubblepop); B111.Enabled = false; POPSound(); } };
            B112.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B112B) { B112B = true; B112.SetBackgroundResource(Resource.Drawable.bubblepop); B112.Enabled = false; POPSound(); } };
            B113.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B113B) { B113B = true; B113.SetBackgroundResource(Resource.Drawable.bubblepop); B113.Enabled = false; POPSound(); } };
            B114.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B114B) { B114B = true; B114.SetBackgroundResource(Resource.Drawable.bubblepop); B114.Enabled = false; POPSound(); } };
            B115.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B115B) { B115B = true; B115.SetBackgroundResource(Resource.Drawable.bubblepop); B115.Enabled = false; POPSound(); } };
            B116.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B116B) { B116B = true; B116.SetBackgroundResource(Resource.Drawable.bubblepop); B116.Enabled = false; POPSound(); } };
            B117.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B117B) { B117B = true; B117.SetBackgroundResource(Resource.Drawable.bubblepop); B117.Enabled = false; POPSound(); } };
            B118.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B118B) { B118B = true; B118.SetBackgroundResource(Resource.Drawable.bubblepop); B118.Enabled = false; POPSound(); } };
            B119.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B119B) { B119B = true; B119.SetBackgroundResource(Resource.Drawable.bubblepop); B119.Enabled = false; POPSound(); } };
            B120.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B120B) { B120B = true; B120.SetBackgroundResource(Resource.Drawable.bubblepop); B120.Enabled = false; POPSound(); } };
            B121.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B121B) { B121B = true; B121.SetBackgroundResource(Resource.Drawable.bubblepop); B121.Enabled = false; POPSound(); } };
            B122.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B122B) { B122B = true; B122.SetBackgroundResource(Resource.Drawable.bubblepop); B122.Enabled = false; POPSound(); } };
            B123.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B123B) { B123B = true; B123.SetBackgroundResource(Resource.Drawable.bubblepop); B123.Enabled = false; POPSound(); } };
            B124.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B124B) { B124B = true; B124.SetBackgroundResource(Resource.Drawable.bubblepop); B124.Enabled = false; POPSound(); } };
            B125.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B125B) { B125B = true; B125.SetBackgroundResource(Resource.Drawable.bubblepop); B125.Enabled = false; POPSound(); } };
            B126.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B126B) { B126B = true; B126.SetBackgroundResource(Resource.Drawable.bubblepop); B126.Enabled = false; POPSound(); } };
            B127.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B127B) { B127B = true; B127.SetBackgroundResource(Resource.Drawable.bubblepop); B127.Enabled = false; POPSound(); } };
            B128.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B128B) { B128B = true; B128.SetBackgroundResource(Resource.Drawable.bubblepop); B128.Enabled = false; POPSound(); } };
            B129.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B129B) { B129B = true; B129.SetBackgroundResource(Resource.Drawable.bubblepop); B129.Enabled = false; POPSound(); } };
            B130.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B130B) { B130B = true; B130.SetBackgroundResource(Resource.Drawable.bubblepop); B130.Enabled = false; POPSound(); } };
            B131.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B131B) { B131B = true; B131.SetBackgroundResource(Resource.Drawable.bubblepop); B131.Enabled = false; POPSound(); } };
            B132.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B132B) { B132B = true; B132.SetBackgroundResource(Resource.Drawable.bubblepop); B132.Enabled = false; POPSound(); } };
            B133.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B133B) { B133B = true; B133.SetBackgroundResource(Resource.Drawable.bubblepop); B133.Enabled = false; POPSound(); } };
            B134.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B134B) { B134B = true; B134.SetBackgroundResource(Resource.Drawable.bubblepop); B134.Enabled = false; POPSound(); } };
            B135.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B135B) { B135B = true; B135.SetBackgroundResource(Resource.Drawable.bubblepop); B135.Enabled = false; POPSound(); } };
            B136.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B136B) { B136B = true; B136.SetBackgroundResource(Resource.Drawable.bubblepop); B136.Enabled = false; POPSound(); } };
            B137.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B137B) { B137B = true; B137.SetBackgroundResource(Resource.Drawable.bubblepop); B137.Enabled = false; POPSound(); } };
            B138.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B138B) { B138B = true; B138.SetBackgroundResource(Resource.Drawable.bubblepop); B138.Enabled = false; POPSound(); } };
            B139.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B139B) { B139B = true; B139.SetBackgroundResource(Resource.Drawable.bubblepop); B139.Enabled = false; POPSound(); } };
            B140.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B140B) { B140B = true; B140.SetBackgroundResource(Resource.Drawable.bubblepop); B140.Enabled = false; POPSound(); } };
            B141.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B141B) { B141B = true; B141.SetBackgroundResource(Resource.Drawable.bubblepop); B141.Enabled = false; POPSound(); } };
            B142.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B142B) { B142B = true; B142.SetBackgroundResource(Resource.Drawable.bubblepop); B142.Enabled = false; POPSound(); } };
            B143.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B143B) { B143B = true; B143.SetBackgroundResource(Resource.Drawable.bubblepop); B143.Enabled = false; POPSound(); } };
            B144.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B144B) { B144B = true; B144.SetBackgroundResource(Resource.Drawable.bubblepop); B144.Enabled = false; POPSound(); } };
            B145.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B145B) { B145B = true; B145.SetBackgroundResource(Resource.Drawable.bubblepop); B145.Enabled = false; POPSound(); } };
            B146.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B146B) { B146B = true; B146.SetBackgroundResource(Resource.Drawable.bubblepop); B146.Enabled = false; POPSound(); } };
            B147.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B147B) { B147B = true; B147.SetBackgroundResource(Resource.Drawable.bubblepop); B147.Enabled = false; POPSound(); } };
            B148.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B148B) { B148B = true; B148.SetBackgroundResource(Resource.Drawable.bubblepop); B148.Enabled = false; POPSound(); } };
            B149.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B149B) { B149B = true; B149.SetBackgroundResource(Resource.Drawable.bubblepop); B149.Enabled = false; POPSound(); } };
            B150.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B150B) { B150B = true; B150.SetBackgroundResource(Resource.Drawable.bubblepop); B150.Enabled = false; POPSound(); } };
            B151.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B151B) { B151B = true; B151.SetBackgroundResource(Resource.Drawable.bubblepop); B151.Enabled = false; POPSound(); } };
            B152.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B152B) { B152B = true; B152.SetBackgroundResource(Resource.Drawable.bubblepop); B152.Enabled = false; POPSound(); } };
            B153.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B153B) { B153B = true; B153.SetBackgroundResource(Resource.Drawable.bubblepop); B153.Enabled = false; POPSound(); } };
            B154.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B154B) { B154B = true; B154.SetBackgroundResource(Resource.Drawable.bubblepop); B154.Enabled = false; POPSound(); } };
            B155.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B155B) { B155B = true; B155.SetBackgroundResource(Resource.Drawable.bubblepop); B155.Enabled = false; POPSound(); } };
            B156.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B156B) { B156B = true; B156.SetBackgroundResource(Resource.Drawable.bubblepop); B156.Enabled = false; POPSound(); } };
            B157.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B157B) { B157B = true; B157.SetBackgroundResource(Resource.Drawable.bubblepop); B157.Enabled = false; POPSound(); } };
            B158.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B158B) { B158B = true; B158.SetBackgroundResource(Resource.Drawable.bubblepop); B158.Enabled = false; POPSound(); } };
            B159.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B159B) { B159B = true; B159.SetBackgroundResource(Resource.Drawable.bubblepop); B159.Enabled = false; POPSound(); } };
            B160.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B160B) { B160B = true; B160.SetBackgroundResource(Resource.Drawable.bubblepop); B160.Enabled = false; POPSound(); } };
            B161.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B161B) { B161B = true; B161.SetBackgroundResource(Resource.Drawable.bubblepop); B161.Enabled = false; POPSound(); } };
            B162.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B162B) { B162B = true; B162.SetBackgroundResource(Resource.Drawable.bubblepop); B162.Enabled = false; POPSound(); } };
            B163.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B163B) { B163B = true; B163.SetBackgroundResource(Resource.Drawable.bubblepop); B163.Enabled = false; POPSound(); } };
            B164.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B164B) { B164B = true; B164.SetBackgroundResource(Resource.Drawable.bubblepop); B164.Enabled = false; POPSound(); } };
            B165.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B165B) { B165B = true; B165.SetBackgroundResource(Resource.Drawable.bubblepop); B165.Enabled = false; POPSound(); } };
            B166.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B166B) { B166B = true; B166.SetBackgroundResource(Resource.Drawable.bubblepop); B166.Enabled = false; POPSound(); } };
            B167.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B167B) { B167B = true; B167.SetBackgroundResource(Resource.Drawable.bubblepop); B167.Enabled = false; POPSound(); } };
            B168.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B168B) { B168B = true; B168.SetBackgroundResource(Resource.Drawable.bubblepop); B168.Enabled = false; POPSound(); } };
            B169.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B169B) { B169B = true; B169.SetBackgroundResource(Resource.Drawable.bubblepop); B169.Enabled = false; POPSound(); } };
            B170.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B170B) { B170B = true; B170.SetBackgroundResource(Resource.Drawable.bubblepop); B170.Enabled = false; POPSound(); } };
            B171.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B171B) { B171B = true; B171.SetBackgroundResource(Resource.Drawable.bubblepop); B171.Enabled = false; POPSound(); } };
            B172.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B172B) { B172B = true; B172.SetBackgroundResource(Resource.Drawable.bubblepop); B172.Enabled = false; POPSound(); } };
            B173.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B173B) { B173B = true; B173.SetBackgroundResource(Resource.Drawable.bubblepop); B173.Enabled = false; POPSound(); } };
            B174.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B174B) { B174B = true; B174.SetBackgroundResource(Resource.Drawable.bubblepop); B174.Enabled = false; POPSound(); } };
            B175.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B175B) { B175B = true; B175.SetBackgroundResource(Resource.Drawable.bubblepop); B175.Enabled = false; POPSound(); } };
            B176.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B176B) { B176B = true; B176.SetBackgroundResource(Resource.Drawable.bubblepop); B176.Enabled = false; POPSound(); } };
            B177.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B177B) { B177B = true; B177.SetBackgroundResource(Resource.Drawable.bubblepop); B177.Enabled = false; POPSound(); } };
            B178.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B178B) { B178B = true; B178.SetBackgroundResource(Resource.Drawable.bubblepop); B178.Enabled = false; POPSound(); } };
            B179.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B179B) { B179B = true; B179.SetBackgroundResource(Resource.Drawable.bubblepop); B179.Enabled = false; POPSound(); } };
            B180.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B180B) { B180B = true; B180.SetBackgroundResource(Resource.Drawable.bubblepop); B180.Enabled = false; POPSound(); } };
            B181.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B181B) { B181B = true; B181.SetBackgroundResource(Resource.Drawable.bubblepop); B181.Enabled = false; POPSound(); } };
            B182.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B182B) { B182B = true; B182.SetBackgroundResource(Resource.Drawable.bubblepop); B182.Enabled = false; POPSound(); } };
            B183.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B183B) { B183B = true; B183.SetBackgroundResource(Resource.Drawable.bubblepop); B183.Enabled = false; POPSound(); } };
            B184.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B184B) { B184B = true; B184.SetBackgroundResource(Resource.Drawable.bubblepop); B184.Enabled = false; POPSound(); } };
            B185.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B185B) { B185B = true; B185.SetBackgroundResource(Resource.Drawable.bubblepop); B185.Enabled = false; POPSound(); } };
            B186.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B186B) { B186B = true; B186.SetBackgroundResource(Resource.Drawable.bubblepop); B186.Enabled = false; POPSound(); } };
            B187.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B187B) { B187B = true; B187.SetBackgroundResource(Resource.Drawable.bubblepop); B187.Enabled = false; POPSound(); } };
            B188.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B188B) { B188B = true; B188.SetBackgroundResource(Resource.Drawable.bubblepop); B188.Enabled = false; POPSound(); } };
            B189.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B189B) { B189B = true; B189.SetBackgroundResource(Resource.Drawable.bubblepop); B189.Enabled = false; POPSound(); } };
            B190.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B190B) { B190B = true; B190.SetBackgroundResource(Resource.Drawable.bubblepop); B190.Enabled = false; POPSound(); } };
            B191.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B191B) { B191B = true; B191.SetBackgroundResource(Resource.Drawable.bubblepop); B191.Enabled = false; POPSound(); } };
            B192.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B192B) { B192B = true; B192.SetBackgroundResource(Resource.Drawable.bubblepop); B192.Enabled = false; POPSound(); } };
            B193.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B193B) { B193B = true; B193.SetBackgroundResource(Resource.Drawable.bubblepop); B193.Enabled = false; POPSound(); } };
            B194.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B194B) { B194B = true; B194.SetBackgroundResource(Resource.Drawable.bubblepop); B194.Enabled = false; POPSound(); } };
            B195.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B195B) { B195B = true; B195.SetBackgroundResource(Resource.Drawable.bubblepop); B195.Enabled = false; POPSound(); } };
            B196.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B196B) { B196B = true; B196.SetBackgroundResource(Resource.Drawable.bubblepop); B196.Enabled = false; POPSound(); } };
            B197.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B197B) { B197B = true; B197.SetBackgroundResource(Resource.Drawable.bubblepop); B197.Enabled = false; POPSound(); } };
            B198.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B198B) { B198B = true; B198.SetBackgroundResource(Resource.Drawable.bubblepop); B198.Enabled = false; POPSound(); } };
            B199.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B199B) { B199B = true; B199.SetBackgroundResource(Resource.Drawable.bubblepop); B199.Enabled = false; POPSound(); } };
            B200.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B200B) { B200B = true; B200.SetBackgroundResource(Resource.Drawable.bubblepop); B200.Enabled = false; POPSound(); } };
            B201.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B201B) { B201B = true; B201.SetBackgroundResource(Resource.Drawable.bubblepop); B201.Enabled = false; POPSound(); } };
            B202.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B202B) { B202B = true; B202.SetBackgroundResource(Resource.Drawable.bubblepop); B202.Enabled = false; POPSound(); } };
            B203.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B203B) { B203B = true; B203.SetBackgroundResource(Resource.Drawable.bubblepop); B203.Enabled = false; POPSound(); } };
            B204.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B204B) { B204B = true; B204.SetBackgroundResource(Resource.Drawable.bubblepop); B204.Enabled = false; POPSound(); } };
            B205.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B205B) { B205B = true; B205.SetBackgroundResource(Resource.Drawable.bubblepop); B205.Enabled = false; POPSound(); } };
            B206.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B206B) { B206B = true; B206.SetBackgroundResource(Resource.Drawable.bubblepop); B206.Enabled = false; POPSound(); } };
            B207.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B207B) { B207B = true; B207.SetBackgroundResource(Resource.Drawable.bubblepop); B207.Enabled = false; POPSound(); } };
            B208.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B208B) { B208B = true; B208.SetBackgroundResource(Resource.Drawable.bubblepop); B208.Enabled = false; POPSound(); } };
            B209.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B209B) { B209B = true; B209.SetBackgroundResource(Resource.Drawable.bubblepop); B209.Enabled = false; POPSound(); } };
            B210.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B210B) { B210B = true; B210.SetBackgroundResource(Resource.Drawable.bubblepop); B210.Enabled = false; POPSound(); } };
            B211.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B211B) { B211B = true; B211.SetBackgroundResource(Resource.Drawable.bubblepop); B211.Enabled = false; POPSound(); } };
            B212.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B212B) { B212B = true; B212.SetBackgroundResource(Resource.Drawable.bubblepop); B212.Enabled = false; POPSound(); } };
            B213.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B213B) { B213B = true; B213.SetBackgroundResource(Resource.Drawable.bubblepop); B213.Enabled = false; POPSound(); } };
            B214.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B214B) { B214B = true; B214.SetBackgroundResource(Resource.Drawable.bubblepop); B214.Enabled = false; POPSound(); } };
            B215.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B215B) { B215B = true; B215.SetBackgroundResource(Resource.Drawable.bubblepop); B215.Enabled = false; POPSound(); } };
            B216.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B216B) { B216B = true; B216.SetBackgroundResource(Resource.Drawable.bubblepop); B216.Enabled = false; POPSound(); } };
            B217.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B217B) { B217B = true; B217.SetBackgroundResource(Resource.Drawable.bubblepop); B217.Enabled = false; POPSound(); } };
            B218.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B218B) { B218B = true; B218.SetBackgroundResource(Resource.Drawable.bubblepop); B218.Enabled = false; POPSound(); } };
            B219.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B219B) { B219B = true; B219.SetBackgroundResource(Resource.Drawable.bubblepop); B219.Enabled = false; POPSound(); } };
            B220.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B220B) { B220B = true; B220.SetBackgroundResource(Resource.Drawable.bubblepop); B220.Enabled = false; POPSound(); } };
            B221.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B221B) { B221B = true; B221.SetBackgroundResource(Resource.Drawable.bubblepop); B221.Enabled = false; POPSound(); } };
            B222.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B222B) { B222B = true; B222.SetBackgroundResource(Resource.Drawable.bubblepop); B222.Enabled = false; POPSound(); } };
            B223.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B223B) { B223B = true; B223.SetBackgroundResource(Resource.Drawable.bubblepop); B223.Enabled = false; POPSound(); } };
            B224.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B224B) { B224B = true; B224.SetBackgroundResource(Resource.Drawable.bubblepop); B224.Enabled = false; POPSound(); } };
            B225.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B225B) { B225B = true; B225.SetBackgroundResource(Resource.Drawable.bubblepop); B225.Enabled = false; POPSound(); } };
            B226.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B226B) { B226B = true; B226.SetBackgroundResource(Resource.Drawable.bubblepop); B226.Enabled = false; POPSound(); } };
            B227.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B227B) { B227B = true; B227.SetBackgroundResource(Resource.Drawable.bubblepop); B227.Enabled = false; POPSound(); } };
            B228.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B228B) { B228B = true; B228.SetBackgroundResource(Resource.Drawable.bubblepop); B228.Enabled = false; POPSound(); } };
            B229.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B229B) { B229B = true; B229.SetBackgroundResource(Resource.Drawable.bubblepop); B229.Enabled = false; POPSound(); } };
            B230.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B230B) { B230B = true; B230.SetBackgroundResource(Resource.Drawable.bubblepop); B230.Enabled = false; POPSound(); } };
            B231.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B231B) { B231B = true; B231.SetBackgroundResource(Resource.Drawable.bubblepop); B231.Enabled = false; POPSound(); } };
            B232.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B232B) { B232B = true; B232.SetBackgroundResource(Resource.Drawable.bubblepop); B232.Enabled = false; POPSound(); } };
            B233.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B233B) { B233B = true; B233.SetBackgroundResource(Resource.Drawable.bubblepop); B233.Enabled = false; POPSound(); } };
            B234.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B234B) { B234B = true; B234.SetBackgroundResource(Resource.Drawable.bubblepop); B234.Enabled = false; POPSound(); } };
            B235.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B235B) { B235B = true; B235.SetBackgroundResource(Resource.Drawable.bubblepop); B235.Enabled = false; POPSound(); } };
            B236.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B236B) { B236B = true; B236.SetBackgroundResource(Resource.Drawable.bubblepop); B236.Enabled = false; POPSound(); } };
            B237.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B237B) { B237B = true; B237.SetBackgroundResource(Resource.Drawable.bubblepop); B237.Enabled = false; POPSound(); } };
            B238.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B238B) { B238B = true; B238.SetBackgroundResource(Resource.Drawable.bubblepop); B238.Enabled = false; POPSound(); } };
            B239.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B239B) { B239B = true; B239.SetBackgroundResource(Resource.Drawable.bubblepop); B239.Enabled = false; POPSound(); } };
            B240.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B240B) { B240B = true; B240.SetBackgroundResource(Resource.Drawable.bubblepop); B240.Enabled = false; POPSound(); } };
            B241.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B241B) { B241B = true; B241.SetBackgroundResource(Resource.Drawable.bubblepop); B241.Enabled = false; POPSound(); } };
            B242.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B242B) { B242B = true; B242.SetBackgroundResource(Resource.Drawable.bubblepop); B242.Enabled = false; POPSound(); } };
            B243.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B243B) { B243B = true; B243.SetBackgroundResource(Resource.Drawable.bubblepop); B243.Enabled = false; POPSound(); } };
            B244.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B244B) { B244B = true; B244.SetBackgroundResource(Resource.Drawable.bubblepop); B244.Enabled = false; POPSound(); } };
            B245.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B245B) { B245B = true; B245.SetBackgroundResource(Resource.Drawable.bubblepop); B245.Enabled = false; POPSound(); } };
            B246.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B246B) { B246B = true; B246.SetBackgroundResource(Resource.Drawable.bubblepop); B246.Enabled = false; POPSound(); } };
            B247.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B247B) { B247B = true; B247.SetBackgroundResource(Resource.Drawable.bubblepop); B247.Enabled = false; POPSound(); } };
            B248.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B248B) { B248B = true; B248.SetBackgroundResource(Resource.Drawable.bubblepop); B248.Enabled = false; POPSound(); } };
            B249.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B249B) { B249B = true; B249.SetBackgroundResource(Resource.Drawable.bubblepop); B249.Enabled = false; POPSound(); } };
            B250.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B250B) { B250B = true; B250.SetBackgroundResource(Resource.Drawable.bubblepop); B250.Enabled = false; POPSound(); } };
            B251.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B251B) { B251B = true; B251.SetBackgroundResource(Resource.Drawable.bubblepop); B251.Enabled = false; POPSound(); } };
            B252.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B252B) { B252B = true; B252.SetBackgroundResource(Resource.Drawable.bubblepop); B252.Enabled = false; POPSound(); } };
            B253.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B253B) { B253B = true; B253.SetBackgroundResource(Resource.Drawable.bubblepop); B253.Enabled = false; POPSound(); } };
            B254.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B254B) { B254B = true; B254.SetBackgroundResource(Resource.Drawable.bubblepop); B254.Enabled = false; POPSound(); } };
            B255.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B255B) { B255B = true; B255.SetBackgroundResource(Resource.Drawable.bubblepop); B255.Enabled = false; POPSound(); } };
            B256.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B256B) { B256B = true; B256.SetBackgroundResource(Resource.Drawable.bubblepop); B256.Enabled = false; POPSound(); } };
            B257.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B257B) { B257B = true; B257.SetBackgroundResource(Resource.Drawable.bubblepop); B257.Enabled = false; POPSound(); } };
            B258.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B258B) { B258B = true; B258.SetBackgroundResource(Resource.Drawable.bubblepop); B258.Enabled = false; POPSound(); } };
            B259.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B259B) { B259B = true; B259.SetBackgroundResource(Resource.Drawable.bubblepop); B259.Enabled = false; POPSound(); } };
            B260.Touch += (sender, e) => { e.Handled = true; if (e.Event.ActionMasked == MotionEventActions.Down && !B260B) { B260B = true; B260.SetBackgroundResource(Resource.Drawable.bubblepop); B260.Enabled = false; POPSound(); } };
        }

    }
}

