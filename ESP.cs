using AotForms;
using AotForms;
using Client;
using Client.Properties;
using Guna.UI2.WinForms;
using ImGuiNET;
using ImGuiNET;
using Memory;
using Memory;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.Logging;
using Newtonsoft.Json;
using Reborn;
using System;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms; // Required for Keys
using System.Windows.Forms;
using System.Windows.Forms;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using static DarknetHaxor.WinAPI;
using static Reborn.api;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Color = System.Drawing.Color;
using Size = System.Drawing.Size;

namespace DarknetHaxor
{
    internal class ESP : ClickableTransparentOverlay.Overlay
    {
        IntPtr hWnd;
        private bool rememberMe = false;
        private string username = string.Empty;
        private string password = string.Empty;
        IntPtr HDPlayer;


        public static api KeyAuthApp = new api(
    name: "FATHER CHEAT", // Application Name
    ownerid: "mgTwGx2Hed", // Owner ID
    secret: "7a050722e9411654b0572849c35f57858091b04c52421e0d18095ba9858b9d16", // Application Secret
    version: "1.0" // Application Version /*
                   //path: @"Your_Path_Here" // (OPTIONAL) see tutorial here https://www.youtube.com/watch?v=I9rxt821gMk&t=1s
);

        private void KillHDPlayerProcess()
        {
            try
            {
                // Get all processes with the name "HD-Player"
                var processes = Process.GetProcessesByName("HD-Player");

                foreach (var process in processes)
                {
                    // Kill the process
                    process.Kill();
                    process.WaitForExit(); // Optionally wait for the process to exit
                }


            }
            catch (Exception ex)
            {

            }
        }
        private void Text(string text, float opacity = 1)
        {
            var textColor = ImGui.GetColorU32(ImGuiCol.Text);
            var textColorVec = ImGui.ColorConvertU32ToFloat4(textColor);
            textColorVec.W = opacity;
            ImGui.PushStyleColor(ImGuiCol.Text, textColorVec);
            {
                ImGui.Text(text);
            }
            ImGui.PopStyleColor();
        }

        private async void CameraOn()
        {
            string[] processname = { "HD-Player" };
            bool success = memoryfast.SetProcess(processname);

            if (!success)
            {
                return;
            }

            if (cameraResult == null)
            {
                cameraResult = await memoryfast.AoBScan("00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 80 7f 00 00 80 7f 00 00 80 7f 00 00 80 ff");
            }

            if (cameraResult != null && cameraResult.Any())
            {
                foreach (long id in cameraResult)
                {
                    memoryfast.AobReplace(id, "00 00 00 00 CD CC 2C 40 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF");
                }
                Console.Beep(250, 300);
            }
        }



        private async void CameraOff()
        {
            foreach (long id in cameraResult)
            {
                memoryfast.AobReplace(id, "00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 80 7f 00 00 80 7f 00 00 80 7f 00 00 80 ff");
            }
            Console.Beep(250, 300);
        }

        private async void flyhackon()
        {
            string[] processname = { "HD-Player" };
            bool success = memoryfast.SetProcess(processname);

            if (!success)
            {
                return;
            }

            if (cameraResult == null)
            {
                cameraResult = await memoryfast.AoBScan("AC C5 27 37 00 10 A0 E1");
            }

            if (cameraResult != null && cameraResult.Any())
            {
                foreach (long id in cameraResult)
                {
                    memoryfast.AobReplace(id, "AC C5 A9 3F 00 10 A0 E1");
                }
                Console.Beep(250, 300);
            }
        }

        private async void flyhackoff()
        {
            foreach (long id in cameraResult)
            {
                memoryfast.AobReplace(id, "AC C5 27 37 00 10 A0 E1");
            }
            Console.Beep(250, 300);
        }

        //private async void Speed()
        //{
        //    string[] processname = { "HD-Player" };
        //    bool success = memoryfast.SetProcess(processname);

        //    if (!success)
        //    {
        //        return;
        //    }

        //    if (speedResult == null)
        //    {
        //        speedResult = await memoryfast.AoBScan("01 00 00 00 02 2B 07 3D");
        //    }

        //    if (speedResult != null && speedResult.Any())
        //    {
        //        foreach (long id in speedResult)
        //        {
        //            memoryfast.AobReplace(id, "01 00 00 00 02 2B 85 3D");
        //        }
        //        Console.Beep(250, 300);
        //    }
        //}

        //private async void speedOff()
        //{
        //    foreach (long id in speedResult)
        //    {
        //        memoryfast.AobReplace(id, "01 00 00 00 02 2B 07 3D");
        //    }
        //    Console.Beep(250, 300);
        //}
        private async Task ScanSpeed()
        {
            string[] processname = { "HD-Player" };
            bool success = memoryfast.SetProcess(processname);
            if (!success)
            {
                Console.WriteLine("Process not found.");
                return;
            }

            speedResult = await memoryfast.AoBScan("01 00 00 00 02 2B 07 3D");
            if (speedResult == null || !speedResult.Any())
            {
                Console.WriteLine("Pattern not found.");
                return;
            }

            Console.Beep(500, 100);
            Console.WriteLine("Scan success, ready to toggle.");
        }

        private void ToggleSpeed()
        {
            if (speedResult == null || !speedResult.Any())
            {
                Console.WriteLine("No scan result. Press F2 first.");
                return;
            }

            string patch = speed ? "01 00 00 00 02 2B 07 3D" : "01 00 00 00 02 2B 85 3D";

            foreach (long id in speedResult)
            {
                memoryfast.AobReplace(id, patch);
            }

            speed = !speed;
            Console.Beep(speed ? 800 : 300, 100);
            Console.WriteLine($"Speed {(speed ? "ON" : "OFF")}");
        }


        private async Task Scanflyhack()
        {
            string[] processname = { "HD-Player" };
            bool success = memoryfast.SetProcess(processname);
            if (!success)
            {
                Console.WriteLine("Process not found.");
                return;
            }

            speedResult = await memoryfast.AoBScan("AC C5 27 37 00 10 A0 E1");
            if (speedResult == null || !speedResult.Any())
            {
                Console.WriteLine("Pattern not found.");
                return;
            }

            Console.Beep(500, 100);
            Console.WriteLine("Scan success, ready to toggle.");
        }

        private void toogleflyhack()
        {
            if (speedResult == null || !speedResult.Any())
            {
                Console.WriteLine("No scan result. Press F2 first.");
                return;
            }

            string patch = speed ? "AC C5 A9 3F 00 10 A0 E1" : "AC C5 27 37 00 10 A0 E1";

            foreach (long id in speedResult)
            {
                memoryfast.AobReplace(id, patch);
            }

            speed = !speed;
            Console.Beep(speed ? 800 : 300, 100);
            Console.WriteLine($"Speed {(speed ? "ON" : "OFF")}");
        }



        //private void Kh_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.F2)
        //    {
        //        Config.CameraD = -4.0f;
        //    }
        //}

        //private void Kh_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.F3)
        //    {
        //        Config.CameraD = 2.0f; // Set the value when F3 is pressed
        //    }
        //}



        private bool anticheat = false;
        private bool glitch = false;
        private bool camera = false;
        private bool speed = false;
        private bool vision = false;
        private bool speedEnabled = false;
        private bool Wall = false;
        private bool ghost = false;
        

        private bool speedKeyPressed = false; // To prevent repeat toggles
        private bool scanKeyPressed = false;
        private bool teleportKeyPressed = false;
        private IEnumerable<long> visionResult;
        private IEnumerable<long> cameraResult;
        private IEnumerable<long> speedResult;
        private IEnumerable<long> WallHack1;

        private ConcurrentDictionary<int, EntityRenderData> processedEntities = new();
        private Task entityProcessingTask;

        private async void glitchfire()
        {
            string[] pocessname = { "HD-Player" };
            bool success = memoryfast.SetProcess(pocessname);

            if (!success)
            {
                return;
            }

            IEnumerable<long> result = await memoryfast.AoBScan("C0 3F 00 00 00 3F 00 00 80 3F 00 00 00 40 CD CC CC 3D 01 00 00 00 CD CC CC 3D 01");

            foreach (long id in result)
            {
                memoryfast.AobReplace(id, "00 00");
            }
            Console.Beep(2000, 600);
        }
        private struct EntityRenderData
        {
            public Vector2 headScreenPos;
            public Vector2 bottomScreenPos;
            public float Distance;
            public bool IsValid;
        }

        private void StartEntityProcessing()
        {
            entityProcessingTask = Task.Run(async () =>
            {
                while (true)
                {
                    if (!Core.HaveMatrix)
                    {
                        continue;
                    }

                    var newEntities = new ConcurrentDictionary<int, EntityRenderData>();

                    Parallel.ForEach(Core.Entities.Values, entity =>
                    {
                        if (entity.IsDead || !entity.IsKnown) return;

                        var dist = Vector3.Distance(Core.LocalMainCamera, entity.Head);
                        if (dist > 200) return;

                        var headScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Head, Core.Width, Core.Height);
                        var bottomScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Root, Core.Width, Core.Height);
                        if (headScreenPos.X < 1 || headScreenPos.Y < 1 || bottomScreenPos.X < 1 || bottomScreenPos.Y < 1) return;

                        newEntities[entity.GetHashCode()] = new EntityRenderData
                        {
                            headScreenPos = headScreenPos,
                            bottomScreenPos = bottomScreenPos,
                            Distance = dist,
                            IsValid = true
                        };
                    });

                    processedEntities = newEntities;
                    await Task.Delay(20);
                }
            });
        }

        private bool isProcessing = false;
        private float progress = 0.0f;
      


        // Glowing effect parameters
        internal static float GlowRadius = 20f;
        internal static float FeatherAmount = 2f;

        private readonly string[] _comboItems2 = { "Closest To Crosshair", "Target 360", "Closest To Player", "Lowest Health" };
        private readonly string[] _comboItems1 = { "Silent Aim", "Aimbot Ai" };
        private readonly string[] _comboItems = { "Top", "Center", "Bottom" };
        private readonly string[] _headerItems = { "Aim", "Esp", "Colors", "Extras", "Misc" };
        private int _selectedHeader, _comboBox, _comboBox1, _comboBox2;

        private static Random random = new Random();
        private static bool aimBotEnabled = false; // Tracks AimBot state
        private static bool waitingForKeybind = false; // Tracks if we are waiting for the user to press a key
        private static string keybindLabel = "None"; // Displays the selected key
        private static ConsoleKey selectedKey = ConsoleKey.None; // Stores the selected key for the keybind
        private CancellationTokenSource _cancellationTokenSource;
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(Keys vKey);
        public static bool IsKeyDown(Keys key)
        {
            return (GetAsyncKeyState(key) & 0x8000) != 0;
        }
        // Start a background task to listen for key presses
        private void StartKeyListener()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            Task.Run(() =>
            {
                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    // Check if the AimBot key is pressed
                    if (KeyHelper.IsKeyDown(Config.AimBotKey))
                    {

                        if (!Config.KeyAlreadyPressed)
                        {
                            Config.AimBot = !Config.AimBot; // Toggle AimBot
                            Config.KeyAlreadyPressed = true;

                            // Optional: Log or notify the AimBot status
                            Console.WriteLine($"AimBot {(Config.AimBot ? "Enabled" : "Disabled")}");
                        }
                    }

                    // Check if the Speed Hack key is pressed


                }
            }, _cancellationTokenSource.Token);
        }

        // Stop the background task when the form is closed




        // Import GetSystemMetrics from user32.dll
        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(SystemMetric smIndex);

        // SystemMetric enum for GetSystemMetrics
        private enum SystemMetric
        {
            SM_CXSCREEN = 0, // Screen width
            SM_CYSCREEN = 1  // Screen height
        }

        // Global variables for customization
        static int selectedTab = -1;
        string licenseKey = "";
        string user = "";
        string pass = "";
        bool ShowPanelZ = true;
        private static int loginCount = 0;

        private CX memoryfast = new CX();
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        // Virtual-Key Code for the Insert key
        private const int VK_INSERT = 0x2D;
       // private const int VK_DELETE = 0x2E; // Virtual key code for DELETE
        bool ShowPanelz()
        {
            return ShowPanelZ == true;
        }

        bool Logins = false;
        bool saveKey = false; // Checkbox to save the key

        Vector4 formColor = new Vector4(0.1f, 0.1f, 0.1f, 1.0f);
        Vector4 borderColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
        Vector4 buttonColor = new Vector4(0.2f, 0.2f, 0.2f, 0.8f);
        Vector4 buttonHoverColor = new Vector4(0.4f, 0.4f, 1.0f, 1.0f);



        // Function to load saved license key
        void LoadLicenseKey()
        {
            if (System.IO.File.Exists("saved_key.txt"))
            {
                user = System.IO.File.ReadAllText("saved_key.txt");

                pass = System.IO.File.ReadAllText("saved_key.txt");
                saveKey = true;
            }
        }



        // Render function
        protected override void Render()
        {
            KeyAuthApp.init();

            // Apply ImGui style
            ImGui.StyleColorsDark();
            var style = ImGui.GetStyle();
            style.WindowRounding = 12;
            style.FrameRounding = 6;
            style.Alpha = 0.98f;
            style.Colors[(int)ImGuiCol.WindowBg] = formColor;
            style.Colors[(int)ImGuiCol.Border] = borderColor;
            style.Colors[(int)ImGuiCol.Button] = buttonColor;
            style.Colors[(int)ImGuiCol.ButtonHovered] = buttonHoverColor;
            //style.Colors[(int)ImGuiCol.Text] = textColor;
            if (ShowPanelz())
            {

                LoadLicenseKey();
                LoadCredentialsFromFile();


                if (Logins == false) // Login screen
                {
                    var mainViewport = ImGui.GetMainViewport();

                    ImGui.Begin("Kanishk Cheat", ImGuiWindowFlags.NoResize);

                    IntPtr mainHandle = WinAPI.FindWindow(null, "Overlay");
                    Core.Overlay = mainHandle;

                    ImGui.SetNextWindowPos(new Vector2(mainViewport.WorkPos.X + 650, mainViewport.WorkPos.Y + 20), ImGuiCond.FirstUseEver);
                    ImGui.SetWindowSize(new Vector2(400, 300));



                    ImGui.Text("Login Required");
                    ImGui.Separator();

                    // Username and Password Input Fields
                    ImGui.InputText("Key", ref username, 50);
                    // ImGui.InputText("Password", ref password, 50, ImGuiInputTextFlags.Password);

                    ImGui.Checkbox("Remember Me", ref rememberMe);

                    if (ImGui.Button("Login", new Vector2(140, 30)))
                    {

                        KeyAuthApp.license(username);
                        if (KeyAuthApp.response.success)
                        {


                            // Increment login counter
                            loginCount++;

                            // Get Microsoft account details (example, you might need to implement logic for fetching these details)
                            // string microsoftName = GetMicrosoftUserName(); // Fetch Microsoft username
                            // string microsoftEmail = GetMicrosoftUserEmail(); // Fetch Microsoft email
                            string pcName = Environment.MachineName;

                            // Take a screenshot of the display
                            string screenshotPath = CaptureScreenshot(); // Capture screenshot

                            // Create an embed with login details
                            var embed = new Embed
                            {
                                Title = "New Login Detected",
                                Description = $"You have successfully logged in!\n\nTotal Logins: {loginCount}\nPC Name: {pcName}",
                                Color = 0x00FF00, // Green color
                                ImageUrl = screenshotPath // URL or path to the screenshot image
                            };



                            if (rememberMe)
                            {
                                SaveCredentialsToFile(username); // Save credentials securely
                            }

                            Logins = true;

                        }
                        else
                        {
                            MessageBox.Show("Invalid Key. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }
                }
                if (Logins == true)
                {
                   
                    var mainViewport = ImGui.GetMainViewport();
                    ImGui.SetNextWindowPos(new Vector2(mainViewport.WorkPos.X + 650, mainViewport.WorkPos.Y + 20), ImGuiCond.FirstUseEver);
                    ImGui.SetWindowSize(new Vector2(400, 300));

                    //if (IsKeyDown(Keys.Escape))
                    //{
                    //    if (!scanKeyPressed)
                    //    {
                    //        _ = ScanSpeed();
                    //        scanKeyPressed = true;
                    //    }
                    //}
                    //else scanKeyPressed = false;

                    //if (IsKeyDown(Keys.F3))
                    //{
                    //    if (!speedKeyPressed)
                    //    {
                    //        ToggleSpeed();
                    //        speedKeyPressed = true;
                    //    }
                    //}
                    //else speedKeyPressed = false;

                    bool isDownPlayerRunning = false;

                    if (IsKeyDown(Keys.F5))
                    {
                        if (!scanKeyPressed)
                        {
                            scanKeyPressed = true;

                            if (!isDownPlayerRunning)
                            {
                                Config.teliport = true;
                                isDownPlayerRunning = true;
                            }
                            else
                            {
                                Config.teliport = false;


                                isDownPlayerRunning = false;
                            }
                        }
                    }
                    else
                    {
                        scanKeyPressed = false;
                    }


                    if (IsKeyDown(Keys.F2))
                    {
                        if (!scanKeyPressed)
                        {
                            scanKeyPressed = true;

                            if (!isDownPlayerRunning)
                            {
                                Config.ClimbUpEnabled = true;
                                isDownPlayerRunning = true;
                            }
                            else
                            {
                                Config.ClimbUpEnabled = false;


                                isDownPlayerRunning = false;
                            }
                        }
                    }
                    else
                    {
                        scanKeyPressed = false;
                    }






                    ImGui.Begin("Kanishk Cheat", ImGuiWindowFlags.NoResize);



                    if (ImGui.CollapsingHeader("Aim Functions"))
                    {

                        ImGui.Text("Aim Functions");

                        ImGui.Checkbox("Enable Selected Aim Type", ref Config.enableAimBot);


                        ImGui.Separator();


                        Text("Select Aim Type", 0.6f);
                        ImGui.PushStyleColor(ImGuiCol.PopupBg,
                        new Vector4(0.1725490242242813f, 0.1921568661928177f, 0.2352941185235977f, 1.0f));
                        ImGui.Combo("", ref _comboBox1, _comboItems1, _comboItems1.Length, 10);
                        ImGui.PopStyleColor();
                        Config.AimBotType = (AimBotType)_comboBox1;

                        switch (Config.AimBotType)
                        {
                            case AimBotType.AimSilent:
                                Config.AimSilent = true;

                                Config.Aimbotai = false;
                                break;

                            case AimBotType.Ai:
                                Config.AimSilent = false;

                                Config.Aimbotai = true;
                                break;


                        }

                        Text("Target Selection Mode", 0.6f);
                        ImGui.PushStyleColor(ImGuiCol.PopupBg,
                            new Vector4(0.1725490242242813f, 0.1921568661928177f, 0.2352941185235977f, 1.0f));
                        if (ImGui.Combo("##targetMode", ref _comboBox2, _comboItems2, _comboItems2.Length))
                        {
                            Config.TargetingMode = (TargetingMode)_comboBox2;
                        }
                        ImGui.PopStyleColor();

                        ImGui.NewLine();


                       

                       
                        ImGui.Checkbox(" Ignore Knocked", ref Config.IgnoreKnocked);
                        ImGui.Checkbox(" Fast Reload", ref Config.FastReload);
                        ImGui.Checkbox(" No Recoil", ref Config.NoRecoil);
                        ImGui.Checkbox(" Aimfov Circle", ref Config.FOVEnabled);
                        Text("Fov Size");
                        ImGui.SliderFloat("Fov Size", ref Config.AimFov, 0, 1000);
                        Text("Smoothness");
                        ImGui.SliderFloat("Smoothness", ref Config.AimBotSmooth, 0, 30);

                        Text("Max Distance");
                        ImGui.SliderInt("Max Distance", ref Config.AimBotMaxDistance, 100, 2000);

                        ImGui.NewLine();
                    }

                    if (ImGui.CollapsingHeader("Esp Functions"))
                    {
                        ImGui.Text("ESP Functions");
                        ImGui.Separator();



                        ImGui.Checkbox("ESP Line", ref Config.ESPLine);
                        ImGui.Checkbox("ESP Full Box", ref Config.ESPFullBox);
                        ImGui.Checkbox("ESP Fill Box", ref Config.ESPFillBox);
                        ImGui.Checkbox("ESP Corner Box", ref Config.ESPCorneredBox);
                        ImGui.Checkbox("ESP Moco", ref Config.ESPMoco);

                        bool espMaster = Config.ESPName && Config.ESPHealth && Config.espbg;
                        if (ImGui.Checkbox("ESP Info", ref espMaster))
                        {
                            Config.ESPName = espMaster;
                            Config.ESPHealth = espMaster;
                            Config.ESPDistance = espMaster;
                            Config.espbg = espMaster;
                        }

                        ImGui.Checkbox("ESP Skeleton", ref Config.Skeleton);
                    }

                    if (ImGui.CollapsingHeader("Brutal Functions"))
                    {

                        ImGui.Text("Brutal Functions");
                        ImGui.Separator();





                        if (ImGui.Checkbox(" Telekill", ref Config.Tele))
                        {

                            if (Config.Tele)
                            {
                                TeleKil.Work(); // Start task if turned ON
                            }
                            else
                            {
                                TeleKil.Stop(); // Stop — add this to prevent it from running forever
                            }
                        }

                        ImGui.Checkbox(" Spawn Kill", ref Config.spawnkill);
                

                        if (ImGui.Checkbox(" Player Down", ref Config.DownPlayer))
                        {
                            if (Config.DownPlayer)
                            {
                                CameraOn();
                                DownPlayer.Start(); // Optional if needed
                            }
                            else
                            {
                                CameraOff();
                                DownPlayer.Stop(); // Optional if needed
                            }
                        }
                        ImGui.Checkbox(" Shake Kil", ref Config.shakekill);
                        ImGui.Checkbox(" Enemy Pull 360", ref Config.EnemyPullEnabled);
                        ImGui.Checkbox(" Teleport", ref Config.teliport);
                        ImGui.Checkbox(" Climb Up", ref Config.ClimbUpEnabled); 
                        ImGui.Checkbox(" Dive Kill", ref Config.ClimbDownEnabled);
                        if (ImGui.Checkbox(" Fly Hack", ref Config.flyhack))
                        {
                            if (Config.flyhack)
                            {
                                flyhackon();
                            }
                            else
                            {
                                flyhackoff();

                            }
                        }
                        ImGui.Checkbox(" Rapid Fire", ref Config.RapidFire);





                        Text("Enemy Up Down Value");
                        ImGui.SliderFloat("Distance", ref Config.CameraD, -4.0f, 2.0f, "%.3f");
                        //Text("Enemy Down Value");
                        //ImGui.SliderFloat("Down Distance", ref Config.DownValue, 0, 100, "%.2f");
                        ImGui.Text("Press F2 to  climb up ON/OFF");
                        ImGui.Text("Press F5 to Teleport ON/OFF");






                    }

                    if (ImGui.CollapsingHeader("Settings"))
                    {
                        ImGui.Text("UI Customization");
                        ImGui.Separator();
                        ImGui.Checkbox("Stream Mode", ref Config.StreamMode);

                        bool resetCacheChecked = false;
                        System.Timers.Timer timer = new System.Timers.Timer(1000); // 1 seconds

                        void SetupTimer()
                        {
                            timer.Elapsed += (sender, e) =>
                            {
                                resetCacheChecked = true;
                            };
                            timer.AutoReset = true;
                            timer.Start();
                        }

                        // Call this in your initialization method
                        SetupTimer();


                        if (ImGui.Checkbox("Reset Cache", ref resetCacheChecked))
                        {
                            if (resetCacheChecked)
                            {
                                SetupTimer();
                                ResetCache();
                                resetCacheChecked = false;


                            }
                        }

                        bool kill = false;

                        ImGui.Checkbox("Kill Emulator", ref kill);
                        {
                            if (kill)
                            {
                                KillHDPlayerProcess();
                                Environment.Exit(0);

                            }
                        }

                        ImGui.Separator();



                        // Optional: Add vertical spacing between label and button
                        ImGui.Spacing(); // or ImGui.Dummy(new Vector2(0, 5));

                        Vector2 buttonSize = new Vector2(140, 22);

                        // Get current cursor position after text
                        float x = ImGui.GetCursorPosX();
                        float y = ImGui.GetCursorPosY();

                        // Align button under the text
                        ImGui.SetCursorPos(new Vector2(x, y));

                        // Apply green color if anticheat is already bypassed
                        if (anticheat)
                        {
                      


                        }

                        if (!isProcessing)
                        {
                            // if (ImGui.Button(anticheat ? "AntiCheat Bypassed !" : "Bypass AntiCheat", buttonSize))
                            {
                                if (!anticheat)
                                {
                                    isProcessing = true;
                                    progress = 0.0f;
                                  //  AntiCheat();
                                }
                            }
                        }
                        else
                        {
                            // Progress bar style
                            if (progress >= 1.0f)
                                ImGui.PushStyleColor(ImGuiCol.PlotHistogram, new Vector4(0.0f, 0.8f, 0.0f, 1.0f));
                            else
                                ImGui.PushStyleColor(ImGuiCol.PlotHistogram, new Vector4(0.0f, 0.8f, 0.1f, 1.0f));

                            // Show progress bar under button
                            ImGui.ProgressBar(progress, new Vector2(buttonSize.X, buttonSize.Y / 2), "");
                            ImGui.PopStyleColor();

                            // Display % text beside the progress bar
                            float yy = ImGui.GetCursorPosY();
                            ImGui.SetCursorPos(new Vector2(x + buttonSize.X + 10, yy));
                            ImGui.Text($"{progress * 100:F1}%");
                        }
                        if (anticheat)
                        {
                            ImGui.PopStyleColor(3); // Revert button colors
                        }

                    }

                    ImGui.EndChild();
                }
                ImGui.End();



            }

            if ((GetAsyncKeyState(VK_INSERT) & 1) != 0) // Check if key was just pressed
            {
                ShowPanelZ = !ShowPanelZ; // Toggle the panel visibility

            }

            //if ((GetAsyncKeyState(VK_DELETE) & 1) != 0) // Check if key was just pressed
            //{
            //    Application.Exit();
            //    Environment.Exit(0);

            //}




            // Set up main text and outline colors
            uint mainTextColor = ImGui.ColorConvertFloat4ToU32(ESPCOLOR);  // Main text color (ESPCOLOR should be defined in your config)
            uint outlineTextColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0, 0, 0, 1)); // Black outline

            // Get the draw list for drawing the text
            ImDrawListPtr drawList = ImGui.GetForegroundDrawList();

            // Set positions for the text on screen
            Vector2 pos1 = new Vector2(Core.Width / 2.0f - 60, 80);  // Adjusted position for "Kanishk Cheat "
            Vector2 pos2 = new Vector2(Core.Width / 2.0f - 80, 100); // Adjusted position for "DEV ~ Kanishk Cheat "

            // Use DrawTextWithOutline to draw the first text ("Kanishk Cheat ")
            // DrawTextWithOutline(pos1, "Kanishk Cheat ", mainTextColor);

            // Use DrawTextWithOutline to draw the second text ("DEV ~ Kanishk Cheat ")
            // DrawTextWithOutline(pos2, "</Dev: Luffy.cpp>", mainTextColor);


            if (!Core.HaveMatrix) return;

            CreateHandle();
            string text = "</> Dev : Kanishk Cheat "; ;
            var windowWidth = Core.Width;
            var windowHeight = Core.Height;
            var textSize = ImGui.CalcTextSize(text);
            var textPosX = (windowWidth - textSize.X) / 2;
            var textPosY = 80;
            uint textColor = ImGui.ColorConvertFloat4ToU32(new Vector4(1.0f, 1.0f, 1.0f, 1.0f));
            uint shadowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0.0f, 0.0f, 0.0f, 0.5f));

            //var drawList = ImGui.GetBackgroundDrawList();
            var offsets = new[] { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1) };
            foreach (var offset in offsets)
            {
                drawList.AddText(new Vector2(textPosX + offset.X, textPosY + offset.Y), shadowColor, text);
            }
            drawList.AddText(new Vector2(textPosX, textPosY), textColor, text);
            var tmp = Core.Entities;

            string windowName = "Overlay";
            hWnd = FindWindow(null, windowName);
            HDPlayer = FindWindow("BlueStacksApp", null);

            if (hWnd != IntPtr.Zero)
            {
                long extendedStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
                SetWindowLong(hWnd, GWL_EXSTYLE, (extendedStyle | WS_EX_TOOLWINDOW) & ~WS_EX_APPWINDOW);
            }
            else
            {

            }

            if (Config.FOVEnabled)
            {
                DrawGlowingFOVCircle(Config.AimFov);
            }



            foreach (var entity in tmp.Values)
            {
                var dist = Vector3.Distance(Core.LocalMainCamera, entity.Head);

                if (entity.IsDead || !entity.IsKnown) continue;

                if (dist > 145) continue;



                var headScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Head, Core.Width, Core.Height);
                var bottomScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Root, Core.Width, Core.Height);
                var leftShoulderScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftShoulder, Core.Width, Core.Height);
                var rightShoulderScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightShoulder, Core.Width, Core.Height);
                var leftHandScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftHand, Core.Width, Core.Height);
                var rightHandScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightWrist, Core.Width, Core.Height);
                var leftLegScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftCalf, Core.Width, Core.Height);
                var rightLegScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightCalf, Core.Width, Core.Height);
                var leftFootScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftFoot, Core.Width, Core.Height);
                var rightFootScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightFoot, Core.Width, Core.Height);
                var rightAnkleScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightElbow, Core.Width, Core.Height);
                var leftAnkleScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftElbow, Core.Width, Core.Height);
                var breastScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Spine, Core.Width, Core.Height); // New line for breast
                var hipScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Hip, Core.Width, Core.Height); // New line for hip

                if (headScreenPos.X < 1 || headScreenPos.Y < 1) continue;
                if (bottomScreenPos.X < 1 || bottomScreenPos.Y < 1) continue;
                if (leftShoulderScreenPos.X < 1 || leftShoulderScreenPos.Y < 1) continue;
                if (rightShoulderScreenPos.X < 1 || rightShoulderScreenPos.Y < 1) continue;
                if (leftHandScreenPos.X < 1 || leftHandScreenPos.Y < 1) continue;
                if (rightHandScreenPos.X < 1 || rightHandScreenPos.Y < 1) continue;
                if (leftLegScreenPos.X < 1 || leftLegScreenPos.Y < 1) continue;
                if (rightLegScreenPos.X < 1 || rightLegScreenPos.Y < 1) continue;
                if (leftFootScreenPos.X < 1 || leftFootScreenPos.Y < 1) continue;
                if (rightFootScreenPos.X < 1 || rightFootScreenPos.Y < 1) continue;
                if (rightAnkleScreenPos.X < 1 || rightAnkleScreenPos.Y < 1) continue;
                if (breastScreenPos.X < 1 || breastScreenPos.Y < 1) continue; // New line for breast

                if (leftAnkleScreenPos.X < 1 || leftAnkleScreenPos.Y < 1) continue;
                if (hipScreenPos.X < 1 || hipScreenPos.Y < 1) continue; // New line for hip
                float CornerHeight = Math.Abs(headScreenPos.Y - bottomScreenPos.Y);
                float CornerWidth = (float)(CornerHeight * 0.65);

                if (Config.ESPCorneredBox)
                {

                    uint boxColor = ImGui.ColorConvertFloat4ToU32(ESPCOLOR);
                    boxColor = entity.IsKnocked ? ColorToUint32(Color.Red) : boxColor;
                    DrawGlowCorneredBox(new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y), CornerWidth, CornerHeight, boxColor, 2f, Config.GlowRadius, Config.FeatherAmount);

                    //DrawFullBox(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y, CornerWidth, CornerHeight, ColorToUint32(Config.ESpboxcolorrrrr), 0.3f); /// ok done

                }

                if (Config.ESPFillBox)
                {
                    // GRADIENT BOX

                    // Define colors
                    Color topColor = Color.FromArgb(0, 255, 0, 0);    // Fully Transparent Red (Top)
                    Color midColor = Color.FromArgb(150, 255, 0, 0);  // Light Red (Middle)
                    Color bottomColor = Color.FromArgb(255, 255, 0, 0); // Full Red (Bottom)

                    Vector2 topLeft = new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y);
                    Vector2 bottomRight = new Vector2(headScreenPos.X + (CornerWidth / 2), headScreenPos.Y + CornerHeight);

                    // **Smooth Gradient Fill**
                    drawList.AddRectFilledMultiColor(
                        topLeft,
                        bottomRight,
                        ColorToUint32(topColor),    // Top-left (Transparent)
                        ColorToUint32(topColor),    // Top-right (Transparent)
                        ColorToUint32(bottomColor), // Bottom-right (Full Red)
                        ColorToUint32(bottomColor)  // Bottom-left (Full Red)
                    );


                }

                if (Config.ESPFullBox)
                {
                    uint boxColor = ImGui.ColorConvertFloat4ToU32(ESPCOLOR);
                    boxColor = entity.IsKnocked ? ColorToUint32(Color.Red) : boxColor; // Apply knockdown color if needed


                    DrawGlowFullBox(new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y), CornerWidth, CornerHeight, boxColor, 2f, Config.GlowRadius, Config.FeatherAmount);
                    //uint boxColor = ColorToUint32(Config.ESPFullBoxColor);
                    //ImGui.GetForegroundDrawList().AddRect(
                    //    new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y),new Vector2(headScreenPos.X + (CornerWidth / 2), headScreenPos.Y + CornerHeight), boxColor, 0f,   ImDrawFlags.None,1f // Espessura
                    //);
                    // Full Box Glow effect code

                    //    
                    //    DrawGlowCorneredBox( new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y), CornerWidth, CornerHeight, boxColor,  1f, Config.GlowRadius,  Config.FeatherAmount );

                }
                if (Config.ESPMoco)
                {
                    // Assuming Config.MocoColor is a Vector4 (RGBA format)
                    uint colorUint32 = ColorToUint32(Config.MocoColor);
                    uint outlineColor = ColorToUint32(Color.Black); // Black outline color

                    // Reduced triangle dimensions
                    float reducedCornerWidth = CornerWidth * 0.5f;  // Reduce the width
                    float reducedHeight = 10f;                       // Reduce the height (previously 40f)

                    // Draw glow first (if glow function exists)
                    DrawGlowTriangle(
                        new Vector2(headScreenPos.X - (reducedCornerWidth / 2f), headScreenPos.Y - reducedHeight),  // First vertex
                        new Vector2(headScreenPos.X + (reducedCornerWidth / 2f), headScreenPos.Y - reducedHeight),  // Second vertex
                        new Vector2(headScreenPos.X, headScreenPos.Y),  // Third vertex (apex)
                        colorUint32,                                  // Glow color
                        1f,                                           // Thickness of the glow
                        Config.GlowRadius,                             // Glow radius
                        Config.FeatherAmount                          // Feathering for smoothness
                    );

                    // Draw the black outline of the triangle
                    ImGui.GetBackgroundDrawList().AddTriangle(
                        new Vector2(headScreenPos.X - (reducedCornerWidth / 2f), headScreenPos.Y - reducedHeight),  // First vertex
                        new Vector2(headScreenPos.X + (reducedCornerWidth / 2f), headScreenPos.Y - reducedHeight),  // Second vertex
                        new Vector2(headScreenPos.X, headScreenPos.Y),  // Third vertex (apex)
                        outlineColor,  // Outline color (black)
                        2f            // Thickness of the outline
                    );

                    // Now draw the filled triangle in the original color
                    ImGui.GetBackgroundDrawList().AddTriangleFilled(
                        new Vector2(headScreenPos.X - (reducedCornerWidth / 2f), headScreenPos.Y - reducedHeight),  // First vertex
                        new Vector2(headScreenPos.X + (reducedCornerWidth / 2f), headScreenPos.Y - reducedHeight),  // Second vertex
                        new Vector2(headScreenPos.X, headScreenPos.Y),  // Third vertex (apex)
                        colorUint32   // Fill color
                    );
                }

                if (Config.ESPLine)
                {
                    // Ensure the position is valid and within screen bounds
                    if (headScreenPos == null || headScreenPos.X < 0 || headScreenPos.X > Core.Width || headScreenPos.Y < 0 || headScreenPos.Y > Core.Height)
                    {
                        continue; // Skip rendering for entities outside the screen
                    }

                    // Determine line color based on entity state
                    uint lineColor = entity.IsKnocked ? ColorToUint32(Color.Red) : ImGui.ColorConvertFloat4ToU32(ESPCOLOR);

                    // Draw a line from a fixed position to the entity's head screen position
                    // ImGui.GetBackgroundDrawList().AddLine(new Vector2(Core.Width / 2f, 90), headScreenPos, lineColor, Config.EspLineThickNess);
                    DrawGlowLine(new Vector2(Core.Width / 2f, 25f), headScreenPos, lineColor, Config.EspLineThickNess, Config.GlowRadius, Config.FeatherAmount);
                    // Draw a dot at the starting point of the line
                    DrawGlowCircle(new Vector2(Core.Width / 2f, 25f), Config.dotRadius, ColorToUint32(Color.Red), Config.EspLineThickNess, Config.GlowRadiusdot, Config.FeatherAmount);

                }

                if (Config.ESPBox)
                {
                    uint boxColor = ColorToUint32(Config.ESPBoxColor);
                    boxColor = entity.IsKnocked ? ColorToUint32(Color.White) : boxColor;
                    DrawGlowCorneredBox(new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y), CornerWidth, CornerHeight, boxColor, 1f, Config.GlowRadius1, Config.FeatherAmount);

                }

                var nameText = string.IsNullOrWhiteSpace(entity.Name) ? "BOT" : entity.Name;
                var namePosition = new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y - 30);
                var nameSize = ImGui.CalcTextSize($"      {MathF.Round(dist)}M" + nameText);

                if (Config.espbg)
                {
                    // Draw the black background with 50% opacity
                    drawList.AddRectFilled(
                        namePosition - new Vector2(10, 4), // Padding for background
                        namePosition + nameSize + new Vector2(6, 4), // Padding for background
                        ColorToUint32(Color.FromArgb((int)(0.8f * 255), 0, 0, 0)) // Black with 50% opacity
                    );

                    // Draw the red stroke (border)
                    drawList.AddRect(
                        namePosition - new Vector2(10, 4), // Padding for stroke
                        namePosition + nameSize + new Vector2(6, 4), // Padding for stroke
                        ColorToUint32(Color.FromArgb((int)(1f * 255), 100, 0, 0)), // Red stroke
                        0.2f, // No rounding on corners
                        ImDrawFlags.None,
                        0.05f // Stroke thickness
                    );
                }

                if (Config.ESPName)
                {
                    // Draw the nameText in white
                    drawList.AddText(namePosition, ColorToUint32(Color.White), nameText);

                    // Calculate the size of the nameText to determine where to position the distance text
                    Vector2 nameTextSize = ImGui.CalcTextSize(nameText);

                    // Adjust the position for the distance text, shifting it to the right of the nameText
                    Vector2 distancePosition = new Vector2(namePosition.X + nameTextSize.X, namePosition.Y);

                    // Draw the distance in yellow
                    drawList.AddText(distancePosition, ColorToUint32(Color.Yellow), $"     {MathF.Round(dist)}M");
                }

                if (Config.ESPHealth)
                {
                    // Define fixed size for the health bar
                    float healthBarHeight = 6; // Fixed height
                    float healthBarWidth = nameSize.X + 16; // Match width to the name text

                    // Position of the health bar above the ESP name with a clear gap
                    var healthBarPosition = new Vector2(namePosition.X - 10, namePosition.Y - healthBarHeight + 26); // Increase gap to avoid collapsing
                    if (!entity.IsKnocked)
                    {

                        DrawHealthBar(entity.Health, DefaultMaxHealth, healthBarPosition.X, healthBarPosition.Y, healthBarHeight, healthBarWidth);
                    }
                    else
                    {
                        DrawHealthBarK(entity.Health, DefaultMaxHealth, healthBarPosition.X, healthBarPosition.Y, healthBarHeight, healthBarWidth);
                    }

                }

                if (Config.Cross)
                {
                    // Assuming Config.ESPLineColor is a Vector4 (RGBA format)
                    uint colorUint32 = ImGui.ColorConvertFloat4ToU32(ESPCOLOR1);

                    ImGui.GetBackgroundDrawList().AddCircle(new Vector2(Core.Width / 2f, Core.Height / 2f), Config.AimFovCircle, colorUint32, 200, 2.0f);

                    // Add glow effect to the circle
                    DrawGlowCirclefov(new Vector2(Core.Width / 2f, Core.Height / 2f), Config.AimFovCircle, colorUint32, Config.GlowRadius, Config.FeatherAmount);

                }
                // Check if skeleton drawing is enabled
                if (Config.Skeleton)
                {


                    DrawSkeleton(
                   new Vector2(headScreenPos.X, headScreenPos.Y),
                   new Vector2(bottomScreenPos.X, bottomScreenPos.Y),
                   new Vector2(leftShoulderScreenPos.X, leftShoulderScreenPos.Y),
                   new Vector2(rightShoulderScreenPos.X, rightShoulderScreenPos.Y),
                   new Vector2(leftHandScreenPos.X, leftHandScreenPos.Y),
                   new Vector2(rightHandScreenPos.X, rightHandScreenPos.Y),
                   new Vector2(leftLegScreenPos.X, leftLegScreenPos.Y),
                   new Vector2(rightLegScreenPos.X, rightLegScreenPos.Y),
                   new Vector2(leftAnkleScreenPos.X, leftAnkleScreenPos.Y), // Left Ankle
                   new Vector2(rightAnkleScreenPos.X, rightAnkleScreenPos.Y), // Right Ankle
                   new Vector2(breastScreenPos.X, breastScreenPos.Y), // New line for breast
                    new Vector2(hipScreenPos.X, hipScreenPos.Y) // New line for hip
               );

                }




                ImFontPtr boldFont = ImGui.GetIO().Fonts.AddFontFromFileTTF("bold_font.ttf", 18);

                Vector2 fixedNameSize = new Vector2(95, 16);
                //float healthBarHeight = 4;


                if (entity.Name == "")
                    entity.Name = "GAME BOT ";

                if (headScreenPos.X >= 0 && headScreenPos.Y >= 0 && headScreenPos.X <= Core.Width && headScreenPos.Y <= Core.Height)
                {
                    Vector2 boxTopPos = new Vector2(headScreenPos.X - fixedNameSize.X / 2, headScreenPos.Y - fixedNameSize.Y - 15);
                    Vector2 boxBottomPos = new Vector2(headScreenPos.X - fixedNameSize.X / 2, headScreenPos.Y + CornerHeight + 5);

                    Vector2 textSizeName = ImGui.CalcTextSize(entity.Name);
                    Vector2 textSizeDistance = ImGui.CalcTextSize($" ({MathF.Round(Vector3.Distance(Core.LocalMainCamera, entity.Head))}m)");

                    Vector2 textPosName = new Vector2(boxTopPos.X + (fixedNameSize.X - textSizeName.X) / 2, boxTopPos.Y);
                    Vector2 textPosDistance = new Vector2(boxBottomPos.X + (fixedNameSize.X - textSizeDistance.X) / 2, boxBottomPos.Y);





                    var vList = ImGui.GetForegroundDrawList();







                    if (Config.StreamMode)
                    {
                        SetWindowDisplayAffinity(Core.Overlay, WDA_EXCLUDEFROMCAPTURE);
                    }
                    else
                    {
                        SetWindowDisplayAffinity(Core.Overlay, WDA_NONE);
                    }



                }

            }
        }


        static void ResetCache()
        {
            Core.Entities = new();
            InternalMemory.Cache = new();
        }


        public void DrawGlowingFOVCircle(float radius)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            var center = new Vector2(Core.Width / 2f, Core.Height / 2f);
            uint color = ColorToUint32(Config.FOVColor);
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Draw outer glow layers
            for (float i = GlowRadius; i > 0; i -= FeatherAmount)
            {
                // Calculate alpha for each layer based on distance from main circle
                float alpha = colorVec.W * (i / GlowRadius) * 0.03f;
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(
                    colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Draw each glow layer with increasing radius
                drawList.AddCircle(center, radius + i, glowColor, 0, 1f);
            }

            // Draw the main circle on top
            drawList.AddCircle(center, radius, color, 0, 1f);
        }









        public void DrawGlowingBall(Vector2 position, Color color, float radius)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            uint ballColor = ColorToUint32(color);

            for (int i = 0; i < 5; i++)
            {
                float glowRadius = radius + (i * 2);
                float alpha = 1.0f - (i * 0.2f);

                drawList.AddCircleFilled(
                    position,
                    glowRadius,
                    ImGui.ColorConvertFloat4ToU32(new Vector4(color.R / 255f, color.G / 255f, color.B / 255f, alpha)),
                    50
                );
            }

            drawList.AddCircleFilled(position, radius, ballColor, 50);
        }


        private void SaveCredentialsToFile(string username)
        {
            try
            {
                string filePath = Path.Combine("C:\\Program Files", "credentials.txt");
                string credentials = $"Username: {username}";

                File.WriteAllText(filePath, credentials);

             //   MessageBox.Show("Credentials saved successfully to C:\\Program Files!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
               // MessageBox.Show($"Failed to save credentials: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCredentialsFromFile()
        {
            try
            {
                string filePath = Path.Combine("C:\\Program Files", "credentials.txt");

                if (File.Exists(filePath))
                {
                    string[] lines = File.ReadAllLines(filePath);
                    username = lines.Length > 0 ? lines[0].Replace("Username: ", "") : string.Empty;
                    //password = lines.Length > 1 ? lines[1].Replace("Password: ", "") : string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load credentials: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Example method to capture a screenshot
        private static string CaptureScreenshot()
        {
            string screenshotPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "screenshot.png");

            // Capture the screenshot of the primary screen
            using (var bmp = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height))
            {
                using (var gfx = Graphics.FromImage(bmp))
                {
                    gfx.CopyFromScreen(0, 0, 0, 0, bmp.Size);
                }
                bmp.Save(screenshotPath, System.Drawing.Imaging.ImageFormat.Png); // Save the screenshot
            }

            return screenshotPath;
        }

        // Example method to fetch the Microsoft username (you need to implement this according to your system)
        private static string GetMicrosoftUserName()
        {
            // Logic to fetch the Microsoft username
            // This is a placeholder, adjust to your needs
            return "John Doe"; // Replace with actual Microsoft username retrieval method
        }

        // Example method to fetch the Microsoft email (you need to implement this according to your system)
        private static string GetMicrosoftUserEmail()
        {
            // Logic to fetch the Microsoft email
            // This is a placeholder, adjust to your needs
            return "john.doe@microsoft.com"; // Replace with actual Microsoft email retrieval method
        }


        // Example method to save credentials securely
        //private static void SaveCredentialsToFile(string username, string password)
        /// {
        //     string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "credentials.txt");
        //     File.WriteAllText(path, $"{username}\n{password}");
        // }

        
       

        public void DrawHealthBarK(short health, short maxHealth, float X, float Y, float height, float width)
        {
            var vList = ImGui.GetForegroundDrawList();

            // Prevent division by zero and ensure healthPercentage is between 0 and 1
            if (maxHealth <= 0) maxHealth = 100; // Fallback to a default max health
            float healthPercentage = Math.Clamp((float)health / maxHealth, 0f, 1f);
            float healthWidth = width * healthPercentage;

            // Determine the color based on health percentage
            Color healthColor;


            if (healthPercentage < 0.3f)
            {
                healthColor = Color.FromArgb((int)(1f * 255), 255, 0, 0); // Red for health < 20%
            }
            else if (healthPercentage < 0.8f)
            {
                healthColor = Color.FromArgb((int)(1f * 255), 255, 0, 0); // Yellow for health < 70%
            }
            else
            {
                healthColor = Color.FromArgb((int)(1f * 255), 255, 0, 0); // Green for health >= 70%
            }

            // Draw the full health bar background (unfilled part)
            vList.AddRectFilled(new Vector2(X, Y - height), new Vector2(X + width, Y), ColorToUint32(Color.FromArgb((int)(1f * 255), 99, 0, 0))); // Background for health bar

            // Draw the health portion representing current health
            vList.AddRectFilled(new Vector2(X, Y - height), new Vector2(X + healthWidth, Y), ColorToUint32(healthColor)); // Health portion

            // Draw the black outline around the health bar
            vList.AddRect(new Vector2(X, Y - height), new Vector2(X + width, Y), ColorToUint32(Color.Black), 1f); // Black outline
        }


        public void DrawHealthBar(short health, short maxHealth, float X, float Y, float height, float width)
        {
            var vList = ImGui.GetForegroundDrawList();

            // Prevent division by zero and ensure healthPercentage is between 0 and 1
            if (maxHealth <= 0) maxHealth = 100; // Fallback to a default max health
            float healthPercentage = Math.Clamp((float)health / maxHealth, 0f, 1f);
            float healthWidth = width * healthPercentage;

            // Determine the color based on health percentage
            Color healthColor;


            if (healthPercentage < 0.3f)
            {
                healthColor = Color.FromArgb((int)(1f * 255), 255, 0, 0); // Red for health < 20%
            }
            else if (healthPercentage < 0.8f)
            {
                healthColor = Color.FromArgb((int)(1f * 255), 255, 255, 0); // Yellow for health < 70%
            }
            else
            {
                healthColor = Color.FromArgb((int)(1f * 255), 86, 255, 43); // Green for health >= 70%
            }

            // Draw the full health bar background (unfilled part)
            vList.AddRectFilled(new Vector2(X, Y - height), new Vector2(X + width, Y), ColorToUint32(Color.FromArgb((int)(1f * 255), 99, 0, 0))); // Background for health bar

            // Draw the health portion representing current health
            vList.AddRectFilled(new Vector2(X, Y - height), new Vector2(X + healthWidth, Y), ColorToUint32(healthColor)); // Health portion

            // Draw the black outline around the health bar
            vList.AddRect(new Vector2(X, Y - height), new Vector2(X + width, Y), ColorToUint32(Color.Black), 1f); // Black outline
        }

        // Embed structure to match Discord's webhook API
        public class Embed
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public int Color { get; set; }
            public string ImageUrl { get; set; }
        }


        private Vector4 ESPCOLOR = new Vector4(1.0f, 1.0f, 1.0f, 1.0f); // Initial color: Red

        private Vector4 ESPCOLOR1 = new Vector4(1.0f, 1.0f, 1.0f, 1.0f); // Initial color: Red

        private void DrawSkeleton(Vector2 head, Vector2 bottomScreen, Vector2 leftShoulderScreenPos, Vector2 rightShoulderScreenPos, Vector2 leftHandScreenPos, Vector2 rightHandScreenPos, Vector2 leftLegScreenPos, Vector2 rightLegScreenPos, Vector2 leftAnkleScreenPos, Vector2 rightAnkleScreenPos, Vector2 breastScreenPos, Vector2 hipScreenPos)
        {
            // Assuming Config.ESPLineColor is a Vector4 (RGBA format)
            uint colorUint32 = ImGui.ColorConvertFloat4ToU32(ESPCOLOR);

            var drawList = ImGui.GetBackgroundDrawList();

            // Draw Head to breast
            drawList.AddLine(head, breastScreenPos, colorUint32, 1);

            drawList.AddLine(breastScreenPos, hipScreenPos, colorUint32, 1);



            // Draw breast to Shoulders
            drawList.AddLine(breastScreenPos, leftShoulderScreenPos, colorUint32, 1);
            drawList.AddLine(breastScreenPos, rightShoulderScreenPos, colorUint32, 1);


            // draw shoulder to ankle
            drawList.AddLine(leftShoulderScreenPos, leftAnkleScreenPos, colorUint32, 1);
            drawList.AddLine(rightShoulderScreenPos, rightAnkleScreenPos, colorUint32, 1);



            //    // Draw Shoulders to Hands
            // Draw Ankles to Hands
            drawList.AddLine(leftAnkleScreenPos, leftHandScreenPos, colorUint32, 1);
            drawList.AddLine(rightAnkleScreenPos, rightHandScreenPos, colorUint32, 1);

            //    // Draw Legs
            drawList.AddLine(hipScreenPos, leftLegScreenPos, colorUint32, 1);
            drawList.AddLine(hipScreenPos, rightLegScreenPos, colorUint32, 1);
        }
        public class Particle
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public Vector4 Color;
            public float Lifetime;
            public ParticleShape Shape;

            public Particle(Vector2 position, Vector2 velocity, Vector4 color, float lifetime, ParticleShape shape)
            {
                Position = position;
                Velocity = velocity;
                Color = color;
                Lifetime = lifetime;
                Shape = shape;
            }
        }

        public enum ParticleShape
        {
            Triangle
        }

        public class ParticleSystem
        {
            private Random rand = new Random();
            private List<Particle> particles = new List<Particle>();

            // Render Particle Effects
            public void RenderParticles()
            {
                if (Config.PARTICLE_OFF)
                    return; // Skip rendering if particles are disabled

                // Create new particles with random properties
                if (rand.NextDouble() < 0.1) // Increased spawn rate to generate more particles
                {
                    // Fixed shape as Triangle
                    ParticleShape shape = ParticleShape.Triangle;

                    // Random angle for direction of fall (360-degree)
                    float angle = (float)(rand.NextDouble() * 2 * Math.PI); // Random angle between 0 and 2*PI
                    Vector2 velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * rand.Next(3, 5); // Slightly faster fall

                    // Dynamic color change (if enabled)
                    Vector4 color = Config.ColorChange
                        ? new Vector4(rand.Next(0, 255) / 255f, rand.Next(0, 255) / 255f, rand.Next(0, 255) / 255f, 0.8f) // Random color
                        : new Vector4(0.2f, 0.4f, 1f, 0.8f); // Default blue glow

                    // Particle spawn position centered at the top and then scattered
                    Vector2 position = new Vector2(rand.Next(200, 400), 0); // Spawn in the top middle part of the screen

                    // Add new particle with random position, velocity, and other properties
                    particles.Add(new Particle(
                        position,
                        velocity,
                        color,
                        6f, // Lifetime of particle
                        shape
                    ));
                }


                // Update and draw particles
                for (int i = particles.Count - 1; i >= 0; i--)
                {
                    var particle = particles[i];
                    particle.Position += particle.Velocity;
                    particle.Lifetime -= 0.1f;

                    if (particle.Lifetime <= 0f)
                    {
                        particles.RemoveAt(i);
                    }

                    // Draw particle (always a triangle)
                    if (particle.Shape == ParticleShape.Triangle)
                    {
                        // Add a glow effect using lighter colors and larger size
                        Vector2 vertex1 = particle.Position;
                        Vector2 vertex2 = particle.Position + new Vector2(15f, 0f); // Right point, larger triangle
                        Vector2 vertex3 = particle.Position + new Vector2(7f, 15f); // Bottom point, larger triangle

                        // Add glow effect (lighter color with some alpha transparency)
                        ImGui.GetWindowDrawList().AddTriangleFilled(vertex1, vertex2, vertex3, ImGui.ColorConvertFloat4ToU32(particle.Color));
                    }
                }
            }

        }

        public void DrawHealthBarK(short health, short maxHealth, float X, float Y, float boxHeight)
        {
            var vList = ImGui.GetForegroundDrawList();

            if (maxHealth <= 0) maxHealth = 200;
            float healthPercentage = Math.Clamp((float)health / maxHealth, 0f, 1f);

            float barWidth = 8f;
            float padding = 3f;
            float healthHeight = boxHeight * healthPercentage;

            // **Corrected Gradient Colors (Green → Yellow → Orange → Red)**
            Color topColor = Color.FromArgb(255, 0, 255, 0);    // Green (Full HP)
            Color midColor1 = Color.FromArgb(255, 255, 255, 0); // Yellow
            Color midColor2 = Color.FromArgb(255, 255, 140, 0); // Orange
            Color bottomColor = Color.FromArgb(255, 255, 0, 0); // Red (Low HP)

            float barX = X - barWidth - padding;
            float barY = Y;

            // **Draw Background (Gray)**
            vList.AddRectFilled(new Vector2(barX, barY),
                                new Vector2(barX + barWidth, barY + boxHeight),
                                ColorToUint32(Color.FromArgb(255, 50, 50, 50)));

            // **Smooth Gradient Drawing with Corrected Color Order**
            int segments = 50; // More segments = smoother gradient
            float segmentHeight = boxHeight / segments;

            for (int i = 0; i < segments; i++)
            {
                float t = (float)i / (segments - 1); // Normalized position (0 to 1)
                Color lerpedColor;

                // **Correct color blending for Green → Yellow → Orange → Red**
                if (t < 0.33f) // Green to Yellow
                    lerpedColor = LerpColor(topColor, midColor1, t / 0.33f);
                else if (t < 0.66f) // Yellow to Orange
                    lerpedColor = LerpColor(midColor1, midColor2, (t - 0.33f) / 0.33f);
                else // Orange to Red
                    lerpedColor = LerpColor(midColor2, bottomColor, (t - 0.66f) / 0.34f);

                float segmentTop = barY + i * segmentHeight;
                float segmentBottom = segmentTop + segmentHeight;

                // **Draw only within the health range**
                if (segmentBottom > barY + boxHeight - healthHeight)
                {
                    vList.AddRectFilled(new Vector2(barX, segmentTop),
                                        new Vector2(barX + barWidth, segmentBottom),
                                        ColorToUint32(lerpedColor));
                }
            }



            // **Health Bar Outline**
            vList.AddRect(new Vector2(barX, barY),
                          new Vector2(barX + barWidth, barY + boxHeight),
                          ColorToUint32(Color.Black), 2.0f);

            //// **HP Text Below**
            //string hpText = $"{health} HP";
            //Vector2 textSize = ImGui.CalcTextSize(hpText);
            //Vector2 textPos = new Vector2(X + (boxHeight / 2) - (textSize.X / 2), Y + boxHeight + 8);

            //// **Text Outline**
            //vList.AddText(new Vector2(textPos.X - 2, textPos.Y - 2), ColorToUint32(Color.Black), hpText);
            //vList.AddText(new Vector2(textPos.X + 2, textPos.Y - 2), ColorToUint32(Color.Black), hpText);
            //vList.AddText(new Vector2(textPos.X - 2, textPos.Y + 2), ColorToUint32(Color.Black), hpText);
            //vList.AddText(new Vector2(textPos.X + 2, textPos.Y + 2), ColorToUint32(Color.Black), hpText);

            //// **White HP Text**
            //vList.AddText(textPos, ColorToUint32(Color.White), hpText);
        }


        private Color LerpColor(Color color1, Color color2, float t)
        {
            return Color.FromArgb(
                255,
                (int)(color1.R + (color2.R - color1.R) * t),
                (int)(color1.G + (color2.G - color1.G) * t),
                (int)(color1.B + (color2.B - color1.B) * t)
            );
        }

        void DrawTextWithOutline(Vector2 pos, string text, uint textColor, uint outlineColor)
        {
            var vList = ImGui.GetForegroundDrawList();
            float outlineThickness = 1.6f; // Border thickness
            float boldOffset = 0.6f; // Extra layers for bold effect

            // Create a smooth black outline by drawing multiple layers
            for (float x = -outlineThickness; x <= outlineThickness; x += 1.0f)
            {
                for (float y = -outlineThickness; y <= outlineThickness; y += 1.0f)
                {
                    if (x == 0 && y == 0) continue; // Skip center
                    vList.AddText(new Vector2(pos.X + x, pos.Y + y), outlineColor, text);
                }
            }

            // Fake bold effect: Layer multiple times for thickness
            vList.AddText(new Vector2(pos.X - boldOffset, pos.Y), textColor, text);
            vList.AddText(new Vector2(pos.X + boldOffset, pos.Y), textColor, text);
            vList.AddText(new Vector2(pos.X, pos.Y - boldOffset), textColor, text);
            vList.AddText(new Vector2(pos.X, pos.Y + boldOffset), textColor, text);

            // Draw the main text on top for maximum clarity
            vList.AddText(pos, textColor, text);
        }

        public void DrawGlowFullBox(Vector2 topLeft, float width, float height, uint color, float thickness, float glowRadius, float feather)
        {
            var vList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Outer glow layers (for edges and corners)
            for (float i = glowRadius; i > 0; i -= feather)
            {
                // Calculate alpha for the outer layers based on the current radius and feathering
                float alpha = colorVec.W * (i / glowRadius) * 0.02f; // Adjust glow strength with 0.02f factor
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Outer glow on the edges, adjusting thickness for each layer
                // Top-left corner lines
                vList.AddLine(topLeft, new Vector2(topLeft.X + width / 2, topLeft.Y), glowColor, thickness + i);
                vList.AddLine(topLeft, new Vector2(topLeft.X, topLeft.Y + height / 2), glowColor, thickness + i);

                // Top-right corner lines
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width - width / 2, topLeft.Y), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width, topLeft.Y + height / 2), glowColor, thickness + i);

                // Bottom-left corner lines
                vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X + width / 2, topLeft.Y + height), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X, topLeft.Y + height - height / 2), glowColor, thickness + i);

                // Bottom-right corner lines
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width - width / 2, topLeft.Y + height), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width, topLeft.Y + height - height / 2), glowColor, thickness + i);

                // Outer glow on the corners (glowing corner dots)
                // Top-left corner glow
                vList.AddCircleFilled(topLeft, i, glowColor);
                // Top-right corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y), i, glowColor);
                // Bottom-left corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X, topLeft.Y + height), i, glowColor);
                // Bottom-right corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y + height), i, glowColor);
            }

            // Main box lines (center)
            vList.AddLine(topLeft, new Vector2(topLeft.X + width / 2, topLeft.Y), color, thickness);
            vList.AddLine(topLeft, new Vector2(topLeft.X, topLeft.Y + height / 2), color, thickness);

            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width - width / 2, topLeft.Y), color, thickness);
            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width, topLeft.Y + height / 2), color, thickness);

            vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X + width / 2, topLeft.Y + height), color, thickness);
            vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X, topLeft.Y + height - height / 2), color, thickness);

            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width - width / 2, topLeft.Y + height), color, thickness);
            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width, topLeft.Y + height - height / 2), color, thickness);
        }

        void DrawGlowTriangle(Vector2 vertex1, Vector2 vertex2, Vector2 vertex3, uint color, float thickness, float glowRadius, float featherAmount)
        {
            // Implement glow effect for the triangle, similar to how lines or circles are handled
            // Use the same color but with higher alpha values for the glow and soft feathering
        }

        public void DrawGlowCircle(Vector2 start, float radius, uint color, float thickness, float glowRadius, float feather, float glowStrength = 0.02f, uint outlineColor = 0xFF000000)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Outer glow layers
            for (float i = glowRadius; i > 0; i -= feather)
            {
                // Calculate alpha for the outer layers based on the current radius and feathering
                float alpha = colorVec.W * (i / glowRadius) * glowStrength; // Adjust glow strength with glowStrength factor
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Draw each outer layer with increasing radius to create a soft glow effect
                drawList.AddCircleFilled(start, radius + i, glowColor);
            }

            // Highlighted outline
            drawList.AddCircle(start, radius + thickness, outlineColor, 64, thickness);

            // Main circle at the center
            drawList.AddCircleFilled(start, radius, color);
        }

        public void DrawGlowLine(Vector2 start, Vector2 end, uint color, float thickness, float glowRadius, float feather)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Outer glow layers
            for (float i = glowRadius; i > 0; i -= feather)
            {
                // Calculate alpha for the outer layers based on the current radius and feathering
                float alpha = colorVec.W * (i / glowRadius) * 0.02f; // Adjust glow strength with 0.6f factor
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Draw each outer layer with increasing thickness to create a soft glow effect
                drawList.AddLine(start, end, glowColor, thickness + i);
            }

            // Main line at the center
            drawList.AddLine(start, end, color, thickness);
        }

        public void DrawGlowCirclefov(Vector2 center, float radius, uint color, float glowRadius, float feather)
        {
            var vList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Outer glow layers for the circle
            for (float i = glowRadius; i > 0; i -= feather)
            {
                // Calculate alpha for the outer layers based on the current radius and feathering
                float glowAlpha = colorVec.W * (i / glowRadius) * 0.02f; // Adjust glow strength with 0.02f factor
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, glowAlpha));

                // Draw glow effect around the circle
                vList.AddCircle(center, radius + i, glowColor, 200, 1.0f);
            }

            // Main circle with original color and alpha
            vList.AddCircle(center, radius, color, 200, 1.0f);
        }

        public void DrawGlowCorneredBox(Vector2 topLeft, float width, float height, uint color, float thickness, float glowRadius, float feather)
        {
            var vList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Outer glow layers (for edges and corners)
            for (float i = glowRadius; i > 0; i -= feather)
            {
                // Calculate alpha for the outer layers based on the current radius and feathering
                float alpha = colorVec.W * (i / glowRadius) * 0.02f; // Adjust glow strength with 0.02f factor
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Outer glow on the edges, adjusting thickness for each layer
                // Top-left corner lines
                vList.AddLine(topLeft, new Vector2(topLeft.X + width / 3, topLeft.Y), glowColor, thickness + i);
                vList.AddLine(topLeft, new Vector2(topLeft.X, topLeft.Y + height / 3), glowColor, thickness + i);

                // Top-right corner lines
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width - width / 3, topLeft.Y), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width, topLeft.Y + height / 3), glowColor, thickness + i);

                // Bottom-left corner lines
                vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X + width / 3, topLeft.Y + height), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X, topLeft.Y + height - height / 3), glowColor, thickness + i);

                // Bottom-right corner lines
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width - width / 3, topLeft.Y + height), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width, topLeft.Y + height - height / 3), glowColor, thickness + i);

                // Outer glow on the corners (glowing corner dots)
                // Top-left corner glow
                vList.AddCircleFilled(topLeft, i, glowColor);
                // Top-right corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y), i, glowColor);
                // Bottom-left corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X, topLeft.Y + height), i, glowColor);
                // Bottom-right corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y + height), i, glowColor);
            }

            // Main box lines (center)
            vList.AddLine(topLeft, new Vector2(topLeft.X + width / 3, topLeft.Y), color, thickness);
            vList.AddLine(topLeft, new Vector2(topLeft.X, topLeft.Y + height / 3), color, thickness);

            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width - width / 3, topLeft.Y), color, thickness);
            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width, topLeft.Y + height / 3), color, thickness);

            vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X + width / 3, topLeft.Y + height), color, thickness);
            vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X, topLeft.Y + height - height / 3), color, thickness);

            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width - width / 3, topLeft.Y + height), color, thickness);
            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width, topLeft.Y + height - height / 3), color, thickness);
        }


        public void DrawFullBox(float X, float Y, float W, float H, uint color, float alpha)
        {
            var vList = ImGui.GetForegroundDrawList();


            vList.AddRectFilled(new Vector2(X, Y), new Vector2(X + W, Y + H), color & 0x00FFFFFF | ((uint)(alpha * 255) << 24));
        }

        public void DrawCorneredBoxByBim(float X, float Y, float W, float H, uint color, float thickness)
        {
            var vList = ImGui.GetForegroundDrawList();

            float lineW = W / 3;
            float lineH = H / 3;

            vList.AddRectFilled(new Vector2(X, Y), new Vector2(X + W, Y + H), color & 0x00FFFFFF); // Đặt alpha thành 0 để có độ trong suốt




            vList.AddLine(new Vector2(X, Y - thickness / 2), new Vector2(X, Y + lineH), color, thickness);
            vList.AddLine(new Vector2(X - thickness / 2, Y), new Vector2(X + lineW, Y), color, thickness);
            vList.AddLine(new Vector2(X + W - lineW, Y), new Vector2(X + W + thickness / 2, Y), color, thickness);
            vList.AddLine(new Vector2(X + W, Y - thickness / 2), new Vector2(X + W, Y + lineH), color, thickness);
            vList.AddLine(new Vector2(X, Y + H - lineH), new Vector2(X, Y + H + thickness / 2), color, thickness);
            vList.AddLine(new Vector2(X - thickness / 2, Y + H), new Vector2(X + lineW, Y + H), color, thickness);
            vList.AddLine(new Vector2(X + W - lineW, Y + H), new Vector2(X + W + thickness / 2, Y + H), color, thickness);
            vList.AddLine(new Vector2(X + W, Y + H - lineH), new Vector2(X + W, Y + H + thickness / 2), color, thickness);
        }

        public void DrawCorneredBox(float X, float Y, float W, float H, uint color, float thickness)
        {
            var vList = ImGui.GetForegroundDrawList();

            float lineW = W / 3;
            float lineH = H / 3;

            vList.AddLine(new Vector2(X, Y - thickness / 2), new Vector2(X, Y + lineH), color, thickness);
            vList.AddLine(new Vector2(X - thickness / 2, Y), new Vector2(X + lineW, Y), color, thickness);
            vList.AddLine(new Vector2(X + W - lineW, Y), new Vector2(X + W + thickness / 2, Y), color, thickness);
            vList.AddLine(new Vector2(X + W, Y - thickness / 2), new Vector2(X + W, Y + lineH), color, thickness);
            vList.AddLine(new Vector2(X, Y + H - lineH), new Vector2(X, Y + H + thickness / 2), color, thickness);
            vList.AddLine(new Vector2(X - thickness / 2, Y + H), new Vector2(X + lineW, Y + H), color, thickness);
            vList.AddLine(new Vector2(X + W - lineW, Y + H), new Vector2(X + W + thickness / 2, Y + H), color, thickness);
            vList.AddLine(new Vector2(X + W, Y + H - lineH), new Vector2(X + W, Y + H + thickness / 2), color, thickness);
        }

        public void Draw3dBox(float X, float Y, float W, float H, uint color, float thickness)
        {

            var vList = ImGui.GetForegroundDrawList();

            Vector3[] screentions = new Vector3[]
            {
        new Vector3(X, Y, 0),                // Top-left front
        new Vector3(X, Y + H, 0),            // Bottom-left front
        new Vector3(X + W, Y + H, 0),        // Bottom-right front
        new Vector3(X + W, Y, 0),            // Top-right front
        new Vector3(X, Y, -W),               // Top-left back
        new Vector3(X, Y + H, -W),           // Bottom-left back
        new Vector3(X + W, Y + H, -W),       // Bottom-right back
        new Vector3(X + W, Y, -W)            // Top-right back
            };

            // Draw front face
            vList.AddLine(new Vector2(screentions[0].X, screentions[0].Y), new Vector2(screentions[1].X, screentions[1].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[1].X, screentions[1].Y), new Vector2(screentions[2].X, screentions[2].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[2].X, screentions[2].Y), new Vector2(screentions[3].X, screentions[3].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[3].X, screentions[3].Y), new Vector2(screentions[0].X, screentions[0].Y), color, thickness);

            // Draw back face
            vList.AddLine(new Vector2(screentions[4].X, screentions[4].Y), new Vector2(screentions[5].X, screentions[5].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[5].X, screentions[5].Y), new Vector2(screentions[6].X, screentions[6].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[6].X, screentions[6].Y), new Vector2(screentions[7].X, screentions[7].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[7].X, screentions[7].Y), new Vector2(screentions[4].X, screentions[4].Y), color, thickness);

            // Draw connecting lines
            vList.AddLine(new Vector2(screentions[0].X, screentions[0].Y), new Vector2(screentions[4].X, screentions[4].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[1].X, screentions[1].Y), new Vector2(screentions[5].X, screentions[5].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[2].X, screentions[2].Y), new Vector2(screentions[6].X, screentions[6].Y), color, thickness);
            vList.AddLine(new Vector2(screentions[3].X, screentions[3].Y), new Vector2(screentions[7].X, screentions[7].Y), color, thickness);

        }

        private const short DefaultMaxHealth = 200; // Default maximum health

        public void DrawHealthBar(short health, short maxHealth, float X, float Y, float height)
        {
            var vList = ImGui.GetForegroundDrawList();
            float healthPercentage = (float)health / maxHealth;
            float barHeight = height * healthPercentage;

            vList.AddRectFilled(new Vector2(X - 5, Y - 5), new Vector2(X + 120, Y + 20), ColorToUint32(Color.Black));

            vList.AddRectFilled(new Vector2(X - 5, Y), new Vector2(X + height, Y + 4), ColorToUint32(Color.White));
            vList.AddRectFilled(new Vector2(X + (height - barHeight), Y), new Vector2(X + height, Y + 4), ColorToUint32(Color.Red));
        }
        static uint ColorToUint32(Color color)
        {
            return ImGui.ColorConvertFloat4ToU32(new Vector4(
            (float)(color.R / 255.0),
                (float)(color.G / 255.0),
                (float)(color.B / 255.0),
                (float)(color.A / 255.0)));
        }

        void CreateHandle()
        {


            RECT rect;
            GetWindowRect(Core.Handle, out rect);
            int x = rect.Left;
            int y = rect.Top;
            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;
            ImGui.SetWindowSize(new Vector2((float)width, (float)height));
            ImGui.SetWindowPos(new Vector2((float)x, (float)y));
            Size = new Size(width, height);
            Position = new Point(x, y);

            Core.Width = width;
            Core.Height = height;
        }
        [DllImport("user32.dll")]
        static extern uint SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);
        const uint WDA_NONE = 0x00000000;
        const uint WDA_MONITOR = 0x00000001;
        const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011;
    }
}
