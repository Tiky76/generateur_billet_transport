using AForge.Video;
using AForge.Video.DirectShow;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;



namespace WpfApp3
{
    public partial class ScannerWindow : Window
    {
        FilterInfoCollection cameras;
        VideoCaptureDevice cam;
        private bool isScanning;

        public ScannerWindow()
        {
            InitializeComponent();
            txtStatuts.Text = "📸 camera en cours...";

            cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (cameras.Count == 0)
            {
                MessageBox.Show("Aucune caméra détectée");
                return;
            }

            cam = new VideoCaptureDevice(cameras[0].MonikerString);
            cam.NewFrame += Cam_NewFrame;
            cam.Start();
        }

        private void Cam_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                System.Drawing.Bitmap bitmap = (System.Drawing.Bitmap)eventArgs.Frame.Clone();

                // 🔄 afficher caméra
                Dispatcher.Invoke(() =>
                {
                    imgCamera.Source = ConvertBitmap(bitmap);
                });
                // SI DÉJÀ SCANNÉ STOP
                if (isScanning) return;

                // 🔍 lire QR
                var reader = new BarcodeReader();
                zXing.result result = (zXing.result)reader.Decode(bitmap);

                if (result != null)
                {
                    isScanning = true;

                    string numTicket = result.Text;

                    Dispatcher.Invoke(() =>
                    {
                        VerifierTicket(numTicket);
                    });

                    // 🛑 stopper après scan
                    cam.SignalToStop();
                }

                Dispatcher.Invoke(() =>
                {
                    txtStatuts.Text = " QR détecté...";

                });
                
                }
            catch
            {
            }
        }

        private void VerifierTicket(string numTicket)
        {
            try
            {
                using (var conn = new System.Data.SQLite.SQLiteConnection("Data Source=billets.db;Version=3;"))
                {
                    conn.Open();

                    string query = "SELECT Utilise FROM Billets WHERE NumTicket=@num";
                    var cmd = new System.Data.SQLite.SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@num", numTicket);

                    var result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("❌ Ticket invalide");
                    }
                    else
                    {
                        int utilise = Convert.ToInt32(result);

                        if (utilise == 1)
                        {
                            MessageBox.Show("⚠️ Ticket déjà utilisé !");
                        }
                        else
                        {
                            MessageBox.Show("✅ Ticket valide");

                            string update = "UPDATE Billets SET Utilise=1 WHERE NumTicket=@num";
                            var cmd2 = new System.Data.SQLite.SQLiteCommand(update, conn);
                            cmd2.Parameters.AddWithValue("@num", numTicket);
                            cmd2.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private BitmapImage ConvertBitmap(System.Drawing.Bitmap bitmap)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                ms.Position = 0;

                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = ms;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();

                return image;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (cam != null && cam.IsRunning)
            {
                cam.SignalToStop();
                cam.WaitForStop();
            }

            base.OnClosed(e);
        }
    }
}
