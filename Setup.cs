using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

class Setup : Form {
    readonly string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "DNS Changer");
    readonly CheckBox desktop = new CheckBox();
    readonly Button install = new Button(), remove = new Button();
    readonly Label message = new Label();
    string Exe { get { return Path.Combine(folder, "DNSChanger.exe"); } }

    Setup() {
        Text = "DNS Changer | Instalação";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(460, 312);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(24,22,34);
        ForeColor = Color.White;
        Controls.Add(new PictureBox { Image = Icon.ToBitmap(), Bounds = new Rectangle(24,26,32,32) });
        Controls.Add(new Label {Text="DNS Changer", Font=new Font("Segoe UI Semibold",19), Bounds=new Rectangle(65,20,360,42)});
        Controls.Add(new Label {Text="Instalação para seu usuário   •   v1.0.0", ForeColor=Color.FromArgb(195,163,255), Bounds=new Rectangle(24,76,410,24)});
        Controls.Add(new Label {Text=folder, Bounds=new Rectangle(24,104,412,47)});
        desktop.Text = "Criar atalho na área de trabalho";
        desktop.Bounds = new Rectangle(24,153,410,28);
        desktop.Checked = true;
        Controls.Add(desktop);
        message.Bounds = new Rectangle(24,190,415,46);
        message.Text = "Um atalho será criado no menu Iniciar.";
        Controls.Add(message);
        foreach (Button b in new[]{install,remove}) {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            b.Bounds = new Rectangle(b==install?24:236,246,200,42);
            b.BackColor = b==install?Color.FromArgb(118,67,222):Color.FromArgb(56,50,72);
            b.Click += Run;
            Controls.Add(b);
        }
        remove.Text = "Desinstalar";
        UpdateButtons();
    }
    void UpdateButtons() {
        remove.Enabled = File.Exists(Exe);
        install.Text = remove.Enabled ? "Reinstalar" : "Instalar";
    }
    static void Shortcut(string directory, string exe, bool delete) {
        if (String.IsNullOrEmpty(directory)) throw new IOException("Pasta de atalhos indisponível.");
        string path = Path.Combine(directory, "DNS Changer.lnk");
        if (delete && !File.Exists(path)) return;
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
        dynamic link = shell.CreateShortcut(path);
        if (File.Exists(path) && !String.Equals((string)link.TargetPath, exe, StringComparison.OrdinalIgnoreCase)) {
            if (delete) return;
            throw new IOException("Já existe outro atalho em " + path);
        }
        if (delete) { File.Delete(path); return; }
        link.TargetPath = exe;
        link.WorkingDirectory = Path.GetDirectoryName(exe);
        link.IconLocation = exe + ",0";
        link.Save();
    }
    static void Deploy(string exe, string menu, string desk, bool delete) {
        if (delete) File.Delete(exe);
        else {
            Directory.CreateDirectory(Path.GetDirectoryName(exe));
            string tmp = exe + Guid.NewGuid().ToString("N");
            try {
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DNSChanger.exe"))
                using (var output = new FileStream(tmp,FileMode.CreateNew)) stream.CopyTo(output);
                if (File.Exists(exe)) File.Replace(tmp,exe,null);
                else File.Move(tmp,exe);
            } finally { File.Delete(tmp); }
        }
        Shortcut(menu,exe,delete);
        if (desk != null) Shortcut(desk,exe,delete);
        string dir = Path.GetDirectoryName(exe);
        if (delete && Directory.Exists(dir) && Directory.GetFileSystemEntries(dir).Length==0) Directory.Delete(dir);
    }
    void Run(object sender, EventArgs args) {
        bool delete = sender == remove;
        if (delete && MessageBox.Show(this,"Remover o aplicativo e os atalhos? O DNS configurado será mantido.",Text,MessageBoxButtons.YesNo)!=DialogResult.Yes) return;
        try {
            Deploy(Exe,Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                delete || desktop.Checked ? Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) : null,delete);
            message.Text = delete ? "Aplicativo removido." : "Instalação concluída. Abra pelo menu Iniciar.";
        } catch(Exception ex) { MessageBox.Show(this,ex.Message,Text); }
        UpdateButtons();
    }
    [STAThread] static int Main(string[] args) {
        Application.EnableVisualStyles();
        if (args.Length==1 && args[0]=="/test") {
            string root = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))).FullName;
            string desk = Directory.CreateDirectory(Path.Combine(root,"Desktop")).FullName;
            string exe = Path.Combine(root,"App","DNSChanger.exe");
            Deploy(exe,root,desk,false);
            Deploy(exe,root,desk,false);
            if (!File.Exists(Path.Combine(root,"DNS Changer.lnk")) || !File.Exists(Path.Combine(desk,"DNS Changer.lnk")) ||
                !System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(exe),File.ReadAllBytes(Path.Combine(Application.StartupPath,"DNSChanger.exe")))) return 1;
            Deploy(exe,root,desk,true);
            Directory.Delete(desk);
            Directory.Delete(root);
            return 0;
        }
        Application.Run(new Setup());
        return 0;
    }
}
