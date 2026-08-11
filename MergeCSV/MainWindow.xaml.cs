using Microsoft.Win32;
using System.IO;
using System.Windows;
using SNL;
using messagebox = System.Windows.MessageBox;

namespace MergeCSV
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public bool bFirst = true;
        private string _dir = string.Empty;
        private string[] _files = null;
        public string Dir => _dir;
        public string[] Files { get; set; }
        public string OutputFile { get; set; } = "Merged.csv";
        public string OutputPath => Path.Combine(_dir, OutputFile);
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public MainWindow()
        {
            InitializeComponent();
            Init();

        }
        //================================================================
        private void Init() { _dir = string.Empty; }
        //================================================================
        private void OnExit(object sender, RoutedEventArgs e)
        {
            Close();

        }
        //================================================================
        private void OnFolder(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dlgf = new OpenFolderDialog();
            dlgf.Title = "Select a folder";
            dlgf.Multiselect = false;
            dlgf.ShowDialog();
            if (dlgf.ShowDialog() == true)
            {
                _dir = dlgf.FolderName;
                Files = Directory.GetFiles(_dir, "*.csv");
            }
            Display();
        }
        //==================================================================
        private void Display()
        {
            Filenames.Text = string.Join("\n", Files);
        }
        //==================================================================
        private void OnReadFiles(object sender, RoutedEventArgs e)
        {
            if (Files == null || Files.Length == 0)
            {
                messagebox.Show("No files found in the selected folder.");
                return;
            }
            FileStream fso = new FileStream(OutputPath, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fso);
            FileStream fsi = null;
            StreamReader sr = null;

            //setup destiantion file
            string opath = OutputPath; int nlines = 0;

            for (int ix = 0; ix < Files.Length; ix++)
            {
                string st, path = Files[ix];
                fsi = new FileStream(path, FileMode.Open, FileAccess.Read);
                sr = new StreamReader(fsi);
                while (!sr.EndOfStream)
                {
                    st = sr.ReadLine();
                    if (st.Length < 40) continue;
                    string[] sa = CSNUtil.CSVSplit(st, ',');
                    if (sa[0].Length == 0 && !bFirst) continue;
                    nlines++;
                    sw.WriteLine(st); bFirst = false;
                }
            }
            sw.Flush();
            sw.Close();
            fsi.Close();
        }
    }
}
