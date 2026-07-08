using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace FezraKeyboardPianoSetup
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SetupForm());
        }
    }

    class SetupForm : Form
    {
        private TextBox txtPath;
        private CheckBox chkDesktop;
        private CheckBox chkStartMenu;
        private CheckBox chkLaunch;
        private Button btnInstall;
        private Label lblStatus;

        public SetupForm()
        {
            this.Text = "Fezra Keyboard Piano Kurulum Sihirbaz\u0131";
            this.Size = new System.Drawing.Size(460, 310);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(32, 34, 37); // Discord theme background
            this.ForeColor = System.Drawing.Color.White;

            Label lblWelcome = new Label() { 
                Text = "Fezra Keyboard Piano Kurulumuna Ho\u015f Geldiniz!", 
                Location = new System.Drawing.Point(20, 20), 
                Size = new System.Drawing.Size(420, 30), 
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(88, 101, 242) // Discord Blurple
            };
            
            Label lblPath = new Label() { 
                Text = "Kurulum Dizinini Se\u00e7in:", 
                Location = new System.Drawing.Point(20, 65), 
                Size = new System.Drawing.Size(200, 20),
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular)
            };
            
            txtPath = new TextBox() { 
                Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "Local", "Programs", "FezraKeyboardPiano"), 
                Location = new System.Drawing.Point(20, 90), 
                Size = new System.Drawing.Size(400, 25),
                BackColor = System.Drawing.Color.FromArgb(64, 68, 75),
                ForeColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular)
            };

            chkDesktop = new CheckBox() { 
                Text = "Masa\u00fcst\u00fc k\u0131sayolu olu\u015fturulsun mu?", 
                Checked = true, 
                Location = new System.Drawing.Point(20, 135), 
                Size = new System.Drawing.Size(350, 20),
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular)
            };
            
            chkStartMenu = new CheckBox() { 
                Text = "Ba\u015flang\u0131\u00e7 Men\u00fcs\u00fc k\u0131sayolu olu\u015fturulsun mu?", 
                Checked = true, 
                Location = new System.Drawing.Point(20, 160), 
                Size = new System.Drawing.Size(350, 20),
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular)
            };

            chkLaunch = new CheckBox() { 
                Text = "Kurulum bittikten sonra uygulamay\u0131 \u00e7al\u0131\u015ft\u0131r", 
                Checked = true, 
                Location = new System.Drawing.Point(20, 185), 
                Size = new System.Drawing.Size(350, 20),
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular)
            };

            btnInstall = new Button() { 
                Text = "Kur (Install)", 
                Location = new System.Drawing.Point(300, 220), 
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.FromArgb(88, 101, 242), // Discord Blurple
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
            };
            btnInstall.FlatAppearance.BorderSize = 0;
            btnInstall.Click += BtnInstall_Click;

            lblStatus = new Label() { 
                Text = "Haz\u0131r", 
                Location = new System.Drawing.Point(20, 230), 
                Size = new System.Drawing.Size(250, 20),
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.LightGray
            };

            this.Controls.AddRange(new Control[] { lblWelcome, lblPath, txtPath, chkDesktop, chkStartMenu, chkLaunch, btnInstall, lblStatus });
        }

        private void BtnInstall_Click(object sender, EventArgs e)
        {
            btnInstall.Enabled = false;
            string targetDir = txtPath.Text.Trim();

            try
            {
                lblStatus.Text = "Kuruluyor...";
                if (!Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                string exePath = Path.Combine(targetDir, "FezraKeyboardPiano.exe");

                // Extract embedded resource
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = assembly.GetManifestResourceNames()
                    .FirstOrDefault(r => r.EndsWith("FezraKeyboardPiano.exe"));

                if (string.IsNullOrEmpty(resourceName))
                {
                    // Fallback to local files during development/testing
                    string localSource = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FezraKeyboardPiano.exe");
                    if (!File.Exists(localSource))
                    {
                        localSource = "bin\\Release\\net9.0-windows\\win-x64\\publish\\FezraKeyboardPiano.exe";
                    }

                    if (File.Exists(localSource))
                    {
                        File.Copy(localSource, exePath, true);
                    }
                    else
                    {
                        throw new Exception("Kaynak FezraKeyboardPiano.exe dosyas\u0131 bulunamad\u0131!");
                    }
                }
                else
                {
                    using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                    {
                        if (stream == null) throw new Exception("G\u00f6m\u00fcl\u00fc kaynak dosya y\u00fcklenemedi!");
                        using (FileStream fileStream = new FileStream(exePath, FileMode.Create))
                        {
                            stream.CopyTo(fileStream);
                        }
                    }
                }

                // Create desktop shortcut
                if (chkDesktop.Checked)
                {
                    Type t = Type.GetTypeFromProgID("WScript.Shell");
                    dynamic shell = Activator.CreateInstance(t);
                    var shortcut = shell.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Fezra Keyboard Piano.lnk"));
                    shortcut.TargetPath = exePath;
                    shortcut.WorkingDirectory = targetDir;
                    shortcut.Description = "Fezra Keyboard Piano - Roblox Auto Piano Player";
                    shortcut.Save();
                }

                // Create start menu program shortcut
                if (chkStartMenu.Checked)
                {
                    Type t = Type.GetTypeFromProgID("WScript.Shell");
                    dynamic shell = Activator.CreateInstance(t);
                    var shortcut = shell.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs", "Fezra Keyboard Piano.lnk"));
                    shortcut.TargetPath = exePath;
                    shortcut.WorkingDirectory = targetDir;
                    shortcut.Description = "Fezra Keyboard Piano - Roblox Auto Piano Player";
                    shortcut.Save();
                }

                lblStatus.Text = "Kurulum Tamamland\u0131!";
                MessageBox.Show("Kurulum ba\u015far\u0131yla tamamland\u0131!", "Kurulum Tamamland\u0131", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                if (chkLaunch.Checked)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = exePath,
                        WorkingDirectory = targetDir
                    });
                }
                
                Application.Exit();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Kurulum ba\u015far\u0131s\u0131z!";
                MessageBox.Show("Kurulum s\u0131ras\u0131nda hata olu\u015ftu: " + ex.Message, "Kurulum Hatas\u0131", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnInstall.Enabled = true;
            }
        }
    }
}
